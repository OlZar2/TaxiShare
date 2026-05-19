import {test, expect, Page} from "@playwright/test";

const FORM_URL = "/request/create";
const CREATE_REQUEST_ROUTE = "http://api.localtest.me/api/request/";
const ME_INFO_ROUTE = "http://api.localtest.me/api/auth/me";
const SELECT_LIST_ROUTE = "http://api.localtest.me/api/place/select-list";
const PLACES_ROUTE = "http://api.localtest.me/api/place";

async function mockFormApi(page: Page) {
    await page.route(ME_INFO_ROUTE, async (route) => {
        await route.fulfill({
            status: 200,
            contentType: "application/json",
            body: JSON.stringify({
                id: "u1",
                role: "User",
                avatarUrl: null,
                externalProviders: [], // важно! всегда массив
            }),
        });
    });

    await page.route(SELECT_LIST_ROUTE, async (route) => {
        await route.fulfill({
            status: 200,
            contentType: "application/json",
            body: JSON.stringify([
                { id: "p1", name: "Place 1" },
                { id: "p2", name: "Place 2" }
            ]),
        });
    });

    await page.route(PLACES_ROUTE, async (route) => {
        await route.fulfill({
            status: 200,
            contentType: "application/json",
            body: JSON.stringify([
                { id: "p1", name: "Place 1", "coordinates": [
                        {
                            "longitude": 92.75554809610992,
                            "latitude": 56.00713509231023
                        },
                        {
                            "longitude": 92.77141354056847,
                            "latitude": 56.008495029644195
                        },
                        {
                            "longitude": 92.76153309611007,
                            "latitude": 56.01056802145481
                        },
                        {
                            "longitude": 92.75554809610992,
                            "latitude": 56.00713509231023
                        }
                    ] },
                { id: "p2", name: "Place 2", "coordinates": [
                        {
                            "longitude": 92.75554809610992,
                            "latitude": 56.00713509231023
                        },
                        {
                            "longitude": 92.75218433531614,
                            "latitude": 56.006572000058746
                        },
                        {
                            "longitude": 92.76153309611007,
                            "latitude": 56.01056802145481
                        },
                        {
                            "longitude": 92.75554809610992,
                            "latitude": 56.00713509231023
                        }
                    ] },
            ]),
        });
    });
}

async function fillMinimalForm(page: Page) {
    const pickOnMapCheckbox = page.getByText("Выбирать точки на карте");
    if (await pickOnMapCheckbox.isVisible().catch(() => false)) {
        await pickOnMapCheckbox.click();
    }

    const choseSeatsCheckbox = page.getByText("Выбрать место в машине");
    await choseSeatsCheckbox.click();

    await page.getByLabel("Место старта").click();
    await page.getByText("Place 1").click();

    await page.getByTestId("endPlaceSelect").click();
    const dropdown = page.locator(".ant-select-dropdown:visible").last();
    await dropdown.getByText("Другое", { exact: true }).click();

    const dateInput = page.getByPlaceholder("Выберите дату");
    await dateInput.fill("20-02 12:00");
    await page.keyboard.press("Escape");
}

test("RequestForm: happy path create request (no map, no seats)", async ({ page }) => {
    await mockFormApi(page);

    await page.route(CREATE_REQUEST_ROUTE, async (route) => {
        const req = route.request();

        if (req.method() === "OPTIONS") {
            return route.fulfill({ status: 204 });
        }

        if (req.method() !== "POST") return route.continue();

        const body = req.postDataJSON();
        expect(body).toBeTruthy();
        expect(body.freeSeats).toBe(3);
        expect(body.startDate).toBeTruthy();

        await route.fulfill({
            status: 200,
            contentType: "application/json",
            body: JSON.stringify({ ok: true }),
        });
    });

    await page.goto(FORM_URL);

    await fillMinimalForm(page);

    await page.getByTestId("submitButton").click();

    await expect(page).toHaveURL("");
});

test("401 → redirect to /login", async ({ page }) => {
    await mockFormApi(page);

    await page.route(CREATE_REQUEST_ROUTE, async (route) => {
        await route.fulfill({
            status: 401,
            contentType: "application/json",
            body: JSON.stringify({
                error: { code: "UNAUTHORIZED" },
            }),
        });
    });

    await page.goto(FORM_URL);

    await fillMinimalForm(page);

    await page.getByTestId("submitButton").click();

    await expect(page).toHaveURL("/login");
});

test("validation start=end → error under endPlaceId", async ({ page }) => {
    await mockFormApi(page);

    await page.goto(FORM_URL);

    const choseSeatsCheckbox = page.getByText("Выбрать место в машине");
    await choseSeatsCheckbox.click();

    const pickOnMapCheckbox = page.getByText("Выбирать точки на карте");
    if (await pickOnMapCheckbox.isVisible().catch(() => false)) {
        await pickOnMapCheckbox.click();
    }

    await page.getByLabel("Место старта").click();
    await page.getByText("Place 1").click();

    await page.getByLabel("Место приезда").click();
    const dropdown = page.locator(".ant-select-dropdown:visible").last();
    await dropdown.getByText("Place 1", { exact: true }).click();

    const dateInput = page.getByPlaceholder("Выберите дату");
    await dateInput.fill("20-02 12:00");
    await dateInput.press("Enter");

    await page.getByTestId("submitButton").click();

    await expect(page.getByText("Место старта и приезда не должны совпадать")).toBeVisible();
});

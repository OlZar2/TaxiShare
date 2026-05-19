import {
    Alert,
    AutoComplete,
    Button,
    Card,
    Collapse,
    DatePicker,
    Form,
    InputNumber,
    type InputNumberProps,
    Segmented,
    Spin,
    Typography,
    Upload
} from "antd";
import { useLists } from "@/shared/lists";
import styles from "./RequestForm.module.scss";
import dayjs, { type Dayjs } from "dayjs";
import { useCallback, useEffect, useMemo, useState } from "react";
import {
    fetchAddressSuggestions,
    fetchCoordsBySuggestionUri,
    fetchCreateRequest,
    fetchUploadImage,
    type YandexSuggestItem
} from "../api/client.ts";
import axios from "axios";
import type { ApiErrorResponse } from "@/shared/api";
import { useNotification } from "@/shared/notifications";
import { useNavigate } from "react-router-dom";
import useBreakpoint from "antd/es/grid/hooks/useBreakpoint";
import { MobileTimePickerAdapter } from "@/pages/requestForm/ui/MobileTimePickerAdapater.tsx";
import timezone from "dayjs/plugin/timezone";
import {
    reactify,
    YMap,
    YMapDefaultFeaturesLayer,
    YMapDefaultSchemeLayer,
    YMapListener,
    YMapMarker
} from "../../../../lib/ymaps.ts";
import { BEHAVIORS } from "@/pages/my-areas-redactor/AreasRedactor.tsx";
import type { LngLat, YMapLocationRequest } from "@yandex/ymaps3-types";
import { useQuery } from "@tanstack/react-query";
import { fetchAreas } from "@/pages/my-areas-redactor/api/client.ts";
import {
    GeometryEditor,
    type GeometryEditorGeometry
} from "@/pages/my-areas-redactor/my-geometry-editor.tsx";
import * as turf from "@turf/turf";
import { CarSeatPicker } from "@/features/CarSeatPicker/CarSeatPicker.tsx";
import type { CreateRequestData } from "@/pages/requestForm/models/types";

type RequestRole = "passenger" | "driver";
type PriceMode = "fixed" | "suggested";
type MapPointMode = "start" | "end";

const OTHER_PLACE_VALUE = "__other__";
const TOTAL_PASSENGER_SEATS = 4;

type CreateRequestFormValues = {
    startPlaceId?: string;
    endPlaceId?: string;
    startDate?: Dayjs;
    startDateDay?: Dayjs;
    startTimeSec?: number | null;
    freeSeats?: number;
    occupiedSeats?: number[];
    driverPrice?: number | null;
    isSeatsFeatureEnabled?: boolean;
    isDriverSearchFeatureEnabled?: boolean;
};

type AreaData = {
    id: string;
    title: string;
    coordinates: { longitude: number; latitude: number }[];
};

type AreaItem = {
    serverId?: string;
    mapId: string;
    title: string;
    geometry: GeometryEditorGeometry;
    color: string;
    isGeometryChanged?: boolean;
    isTitleChanged?: boolean;
    isNew?: boolean;
};

type AddressOption = {
    value: string;
    uri?: string;
    label: React.ReactNode;
};

dayjs.extend(timezone);

const LOCATION: YMapLocationRequest = {
    center: [92.852581, 56.010543],
    zoom: 16
};

const PALETTE = [
    "#FF6B6B",
    "#4D96FF",
    "#6BCB77",
    "#F5B700",
    "#B980F0",
    "#FF8E72",
    "#00C2A8",
    "#D66EFF",
    "#FFCD29",
    "#2BB0ED"
];

function nextColor(idx: number) {
    return PALETTE[idx % PALETTE.length];
}

function mapAreaToPolygon(area: AreaData) {
    const ring: [number, number][] = area.coordinates.map((c) => [
        c.longitude,
        c.latitude
    ]);

    return turf.polygon([ring.reverse()]).geometry as GeometryEditorGeometry;
}

const isPointInPolygon = (point: LngLat, polygonCoords: LngLat[][]) => {
    const [x, y] = point;
    let inside = false;

    const ring = polygonCoords[0];

    for (let i = 0, j = ring.length - 1; i < ring.length; j = i++) {
        const [xi, yi] = ring[i];
        const [xj, yj] = ring[j];

        const intersect =
            yi > y !== yj > y &&
            x < ((xj - xi) * (y - yi)) / (yj - yi) + xi;

        if (intersect) inside = !inside;
    }

    return inside;
};

const disabledDate = (current?: dayjs.Dayjs) =>
    !!current && current < dayjs().startOf("day");

const disabledTime = (date?: dayjs.Dayjs) => {
    const now = dayjs();

    if (!date || !date.isSame(now, "day")) return {};

    const hours = Array.from({ length: now.hour() }, (_, i) => i);

    const minutes = (selectedHour: number) =>
        selectedHour === now.hour()
            ? Array.from({ length: now.minute() }, (_, i) => i)
            : [];

    const seconds = (selectedHour: number, selectedMinute: number) =>
        selectedHour === now.hour() && selectedMinute === now.minute()
            ? Array.from({ length: now.second() + 1 }, (_, i) => i)
            : [];

    return {
        disabledHours: () => hours,
        disabledMinutes: minutes,
        disabledSeconds: seconds
    };
};

function combineDateAndSeconds(date: dayjs.Dayjs, seconds: number): dayjs.Dayjs {
    const h = Math.floor(seconds / 3600);
    const m = Math.floor((seconds % 3600) / 60);

    return date
        .hour(h)
        .minute(m)
        .second(0)
        .millisecond(0)
        .tz("Asia/Krasnoyarsk", true);
}

const formatter: InputNumberProps<number>["formatter"] = (value) => {
    const [start, end] = `${value}`.split(".") || [];
    const v = `${start}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    return `₽ ${end ? `${v}.${end}` : `${v}`}`;
};

const errorMap: Record<string, { header: string; message: string }> = {
    TOO_MANY_REQUESTS: {
        header: "Вы участвуете в слишком большом количестве заявок",
        message: "Вы не можете участвовать более чем в 3 заявках"
    },
    TOO_LATE: {
        header: "Слишком поздно",
        message: "Дата старта не должна быть позже, чем через 1 месяц"
    },
    DRIVER_ACCOUNT_EMPTY: {
        header: "Заполните аккаунт",
        message:
            "Чтобы создать заявку от лица водителя заполните имя, фамилию и модель авто"
    }
};

export function RequestForm() {
    const screens = useBreakpoint();
    const { places } = useLists();
    const [form] = Form.useForm<CreateRequestFormValues>();

    const { isPending, isError, data: areas } = useQuery({
        queryKey: ["areas"],
        queryFn: async (): Promise<AreaItem[]> => {
            const areas = await fetchAreas();

            return areas.map((area, index) => ({
                ...area,
                mapId: area.id,
                serverId: area.id,
                geometry: mapAreaToPolygon(area as unknown as AreaData),
                color: nextColor(index)
            }));
        },
        staleTime: 0
    });

    const [requestRole, setRequestRole] = useState<RequestRole>("passenger");
    const [priceMode, setPriceMode] = useState<PriceMode>("fixed");
    const [mapSelectionMode, setMapSelectionMode] =
        useState<MapPointMode>("start");

    const [mapLocation, setMapLocation] =
        useState<YMapLocationRequest>(LOCATION);

    const [startMarkerCoords, setStartMarkerCoords] =
        useState<LngLat | null>(null);
    const [endMarkerCoords, setEndMarkerCoords] =
        useState<LngLat | null>(null);

    const [startAddressSearch, setStartAddressSearch] = useState("");
    const [endAddressSearch, setEndAddressSearch] = useState("");

    const [addressSuggestions, setAddressSuggestions] = useState<YandexSuggestItem[]>([]);
    const [addressLoading, setAddressLoading] = useState(false);
    const [addressResolveLoading, setAddressResolveLoading] = useState(false);

    const [submitting, setSubmitting] = useState(false);
    const [submitError, setSubmitError] = useState<string | null>(null);
    const [submitErrorHeader, setSubmitErrorHeader] =
        useState<string | null>(null);

    const [imageId, setImageId] = useState<string | null>(null);
    const [imageUploading, setImageUploading] = useState(false);

    const { showSuccess } = useNotification();
    const navigate = useNavigate();

    const currentAddressSearch =
        mapSelectionMode === "start" ? startAddressSearch : endAddressSearch;

    const setCurrentAddressSearch =
        mapSelectionMode === "start" ? setStartAddressSearch : setEndAddressSearch;

    const isMobile = !screens.md;

    const isDriver = requestRole === "driver";
    const isFixedPrice = priceMode === "fixed";

    const placeNameById = useMemo(() => {
        const map = new Map<string, string>();

        places.forEach((p) => {
            map.set(p.id.toString(), p.name);
        });

        map.set(OTHER_PLACE_VALUE, "Другое");

        return map;
    }, [places]);

    useEffect(() => {
        const text = currentAddressSearch.trim();

        if (text.length < 3) {
            setAddressSuggestions([]);
            setAddressLoading(false);
            return;
        }

        const controller = new AbortController();

        const timer = window.setTimeout(async () => {
            try {
                setAddressLoading(true);

                const items = await fetchAddressSuggestions(
                    text,
                    controller.signal
                );

                setAddressSuggestions(items.filter((item) => !!item.uri));
            } catch (e) {
                if (!axios.isCancel(e)) {
                    setAddressSuggestions([]);
                }
            } finally {
                setAddressLoading(false);
            }
        }, 350);

        return () => {
            controller.abort();
            window.clearTimeout(timer);
        };
    }, [currentAddressSearch]);

    useEffect(() => {
        const coords =
            mapSelectionMode === "start" ? startMarkerCoords : endMarkerCoords;

        if (!coords) {
            return;
        }

        setMapLocation({
            center: coords,
            zoom: 17,
            duration: 400
        });
    }, [mapSelectionMode, startMarkerCoords, endMarkerCoords]);

    const resetMapRoute = useCallback(() => {
        setStartMarkerCoords(null);
        setEndMarkerCoords(null);
        setStartAddressSearch("");
        setEndAddressSearch("");
        setAddressSuggestions([]);
        setMapLocation(LOCATION);

        form.setFieldsValue({
            startPlaceId: undefined,
            endPlaceId: undefined
        });

        form.validateFields(["startPlaceId", "endPlaceId"]).catch(() => {});
    }, [form]);

    const resolvePlaceIdByCoords = useCallback(
        (coords: LngLat) => {
            const hitArea = areas?.find((a) => {
                const g: any = a.geometry;

                if (!g || g.type !== "Polygon" || !g.coordinates) {
                    return false;
                }

                return isPointInPolygon(coords, g.coordinates as LngLat[][]);
            });

            return hitArea?.serverId ?? OTHER_PLACE_VALUE;
        },
        [areas]
    );

    const applyCoordsToCurrentPoint = useCallback(
        (coords: LngLat) => {
            const placeId = resolvePlaceIdByCoords(coords);

            if (mapSelectionMode === "start") {
                setStartMarkerCoords(coords);
                form.setFieldsValue({ startPlaceId: placeId });
            } else {
                setEndMarkerCoords(coords);
                form.setFieldsValue({ endPlaceId: placeId });
            }

            setMapLocation({
                center: coords,
                zoom: 17,
                duration: 400
            });

            form.validateFields(["startPlaceId", "endPlaceId"]).catch(() => {});
        },
        [form, mapSelectionMode, resolvePlaceIdByCoords]
    );

    const handleMapClick = useCallback(
        (_object: any, event: { coordinates: LngLat }) => {
            applyCoordsToCurrentPoint(event.coordinates);
        },
        [applyCoordsToCurrentPoint]
    );

    const handleAddressSelect = useCallback(
        async (_: string, option: AddressOption) => {
            const uri = option.uri;

            if (!uri) {
                setSubmitErrorHeader("Адрес не найден");
                setSubmitError("У выбранной подсказки нет URI для геокодирования");
                return;
            }

            const controller = new AbortController();

            try {
                setAddressResolveLoading(true);
                setSubmitError(null);
                setSubmitErrorHeader(null);

                setStartAddressSearch("");
                setEndAddressSearch("");

                const coords = await fetchCoordsBySuggestionUri(
                    uri,
                    controller.signal
                );

                if (!coords) {
                    setSubmitErrorHeader("Адрес не найден");
                    setSubmitError(
                        "Не удалось получить координаты выбранного адреса"
                    );
                    return;
                }

                applyCoordsToCurrentPoint(coords);
            } catch (e) {
                if (!axios.isCancel(e)) {
                    setSubmitErrorHeader("Ошибка адреса");
                    setSubmitError(
                        "Не удалось получить координаты выбранного адреса"
                    );
                }
            } finally {
                setAddressResolveLoading(false);
            }
        },
        [applyCoordsToCurrentPoint, mapSelectionMode]
    );

    const addressOptions = useMemo<AddressOption[]>(
        () =>
            addressSuggestions.map((item) => ({
                value: item.title.text,
                uri: item.uri,
                label: (
                    <div>
                        <div>{item.title.text}</div>

                        {item.subtitle?.text && (
                            <Typography.Text
                                type="secondary"
                                style={{ fontSize: 12 }}
                            >
                                {item.subtitle.text}
                            </Typography.Text>
                        )}
                    </div>
                )
            })),
        [addressSuggestions]
    );

    const renderMapMarker = (coords: LngLat, className?: string) => (
        <YMapMarker coordinates={reactify.useDefault(coords, [coords])}>
            <div
                className={className}
                style={{
                    width: 16,
                    height: 16,
                    borderRadius: "50%",
                    background: "red",
                    border: "2px solid white",
                    boxSizing: "border-box"
                }}
            />
        </YMapMarker>
    );

    const renderDateTimeFields = () => {
        if (!isMobile) {
            return (
                <Form.Item
                    label="Время старта (по Красноярску)"
                    name="startDate"
                    rules={[
                        {
                            required: true,
                            message: "Выберите дату и время старта"
                        },
                        () => ({
                            validator(_, v?: dayjs.Dayjs) {
                                if (!v) return Promise.resolve();

                                const now = dayjs().tz("Asia/Krasnoyarsk");

                                if (!v.tz("Asia/Krasnoyarsk", true).isAfter(now)) {
                                    return Promise.reject(
                                        new Error(
                                            "Время старта должно быть в будущем"
                                        )
                                    );
                                }

                                if (v.isAfter(now.add(1, "month"))) {
                                    return Promise.reject(
                                        new Error(
                                            "Дата старта не должна быть позже, чем через 1 месяц"
                                        )
                                    );
                                }

                                return Promise.resolve();
                            }
                        })
                    ]}
                >
                    <DatePicker
                        placeholder="Выберите дату"
                        showTime={{ format: "HH:mm" }}
                        format="DD-MM HH:mm"
                        disabledDate={disabledDate}
                        disabledTime={disabledTime}
                    />
                </Form.Item>
            );
        }

        return (
            <>
                <Form.Item
                    label="Дата старта"
                    name="startDateDay"
                    rules={[
                        { required: true, message: "Выберите дату старта" }
                    ]}
                >
                    <DatePicker
                        placeholder="Выберите дату"
                        format="DD-MM"
                        disabledDate={disabledDate}
                        inputReadOnly={true}
                    />
                </Form.Item>

                <Form.Item
                    style={{ margin: 0 }}
                    label="Время старта (по Красноярску)"
                    shouldUpdate={(prev, curr) =>
                        prev.startDateDay !== curr.startDateDay
                    }
                >
                    {() => {
                        const selectedDay: dayjs.Dayjs | undefined =
                            form.getFieldValue("startDateDay");

                        return (
                            <Form.Item
                                name="startTimeSec"
                                className={styles.timePickerFormItem}
                                rules={[
                                    {
                                        required: true,
                                        message: "Выберите время старта"
                                    },
                                    () => ({
                                        validator(_, v: number | null) {
                                            if (v == null || !selectedDay) {
                                                return Promise.resolve();
                                            }

                                            const now =
                                                dayjs().tz("Asia/Krasnoyarsk");

                                            const dt =
                                                combineDateAndSeconds(
                                                    selectedDay,
                                                    v
                                                ).tz("Asia/Krasnoyarsk", true);

                                            if (!dt.isAfter(now)) {
                                                return Promise.reject(
                                                    new Error(
                                                        "Время старта должно быть в будущем"
                                                    )
                                                );
                                            }

                                            if (dt.isAfter(now.add(1, "month"))) {
                                                return Promise.reject(
                                                    new Error(
                                                        "Дата старта не должна быть позже, чем через 1 месяц"
                                                    )
                                                );
                                            }

                                            return Promise.resolve();
                                        }
                                    })
                                ]}
                                valuePropName="valueSeconds"
                                trigger="onChangeSeconds"
                            >
                                <MobileTimePickerAdapter
                                    className={styles.timePicker}
                                />
                            </Form.Item>
                        );
                    }}
                </Form.Item>
            </>
        );
    };

    const onFinish = async (values: CreateRequestFormValues) => {
        try {
            setSubmitting(true);
            setSubmitError(null);
            setSubmitErrorHeader(null);

            let start: dayjs.Dayjs | undefined;

            if (isMobile) {
                if (
                    values.startDateDay &&
                    typeof values.startTimeSec === "number"
                ) {
                    start = combineDateAndSeconds(
                        values.startDateDay,
                        values.startTimeSec
                    );
                }
            } else {
                start = values.startDate;
            }

            if (!start) {
                setSubmitError("Заполните дату и время старта");
                return;
            }

            if (!startMarkerCoords || !endMarkerCoords) {
                setSubmitError("Выберите точки старта и прибытия на карте");
                return;
            }

            const payload: CreateRequestData = {
                startCoordinates: {
                    longitude: startMarkerCoords[0],
                    latitude: startMarkerCoords[1]
                },
                endCoordinates: {
                    longitude: endMarkerCoords[0],
                    latitude: endMarkerCoords[1]
                },

                startPlaceId: undefined,
                endPlaceId: undefined,

                startDate: start.tz("Asia/Krasnoyarsk", true).toISOString(),
                freeSeats: values.freeSeats!,
                imageId,
                isSeatsFeatureEnabled: !!values.isSeatsFeatureEnabled,
                isDriverSearchFeatureEnabled:
                    !!values.isDriverSearchFeatureEnabled,
                occupiedSeats: values.isSeatsFeatureEnabled
                    ? values.occupiedSeats ?? undefined
                    : undefined,
                requestType: isDriver ? 1 : 0,
                driverPrice:
                    isDriver && isFixedPrice
                        ? values.driverPrice ?? null
                        : null
            };

            await fetchCreateRequest(payload);

            showSuccess("Заявка создана");
            navigate("/");
            form.resetFields();
            setStartMarkerCoords(null);
            setEndMarkerCoords(null);
            setStartAddressSearch("");
            setEndAddressSearch("");
            setAddressSuggestions([]);
            setMapLocation(LOCATION);
        } catch (e: unknown) {
            if (axios.isAxiosError<ApiErrorResponse>(e)) {
                const code = e.response?.data?.error?.code;
                const mapped = code ? errorMap[code] : null;

                if (mapped) {
                    setSubmitErrorHeader(mapped.header);
                    setSubmitError(mapped.message);
                } else if (e.status === 401) {
                    setSubmitErrorHeader("Вы неавторизованы");
                    setSubmitError("Войдите в аккаунт и попробуйте еще раз");
                } else {
                    setSubmitError(
                        "Не удалось создать заявку. Попробуйте позже."
                    );
                }
            } else {
                setSubmitError("Не удалось создать заявку. Попробуйте позже.");
            }
        } finally {
            setSubmitting(false);
        }
    };

    if (isPending) {
        return <div className={styles.skeletonCard}></div>;
    }

    if (isError || !areas) {
        return <span>Error</span>;
    }

    const choosingStartText = screens.sm ? "Выбираю старт" : "Старт";
    const choosingFinishText = screens.sm ? "Выбираю прибытие" : "Прибытие";

    return (
        <Card
            title="Создание заявки"
            variant="borderless"
            className={styles.requestFormCard}
        >
            <Form
                id="create-request-form"
                form={form}
                layout="vertical"
                style={{ maxWidth: isMobile ? "100%" : 640 }}
                autoComplete="off"
                onFinish={onFinish}
                onValuesChange={(changed, all) => {
                    if (changed.freeSeats != null) {
                        const free = all.freeSeats ?? 3;

                        const need = Math.max(
                            0,
                            Math.min(
                                TOTAL_PASSENGER_SEATS - free,
                                TOTAL_PASSENGER_SEATS
                            )
                        );

                        const current = all.occupiedSeats ?? [];

                        if (current.length > need) {
                            form.setFieldsValue({
                                occupiedSeats: current.slice(0, need)
                            });
                        }

                        if (need === 0) {
                            form.setFieldsValue({ occupiedSeats: [] });
                        }
                    }

                    if (changed.isSeatsFeatureEnabled === false) {
                        form.setFieldsValue({ occupiedSeats: undefined });
                    }

                    if (changed.requestRole === "driver") {
                        form.setFieldsValue({
                            isDriverSearchFeatureEnabled: false
                        });
                    }

                    if (changed.isSeatsFeatureEnabled === true) {
                        const free = all.freeSeats ?? 3;

                        const need = Math.max(
                            0,
                            Math.min(
                                TOTAL_PASSENGER_SEATS - free,
                                TOTAL_PASSENGER_SEATS
                            )
                        );

                        if (need === 0) {
                            form.setFieldsValue({ occupiedSeats: [] });
                        }
                    }
                }}
                initialValues={{
                    freeSeats: 3,
                    occupiedSeats: [],
                    driverPrice: 100,
                    isSeatsFeatureEnabled: false,
                    isDriverSearchFeatureEnabled: false
                }}
                className={styles.requestForm}
            >
                <section className={styles.section}>
                    <Typography.Title level={5}>Тип заявки</Typography.Title>

                    <Segmented
                        block
                        value={requestRole}
                        onChange={(value) => {
                            const nextRole = value as RequestRole;
                            setRequestRole(nextRole);

                            if (nextRole === "driver") {
                                form.setFieldsValue({
                                    freeSeats: 4
                                });
                            } else {
                                setPriceMode("fixed");
                                form.setFieldsValue({
                                    driverPrice: null,
                                    freeSeats: 3
                                });
                            }
                        }}
                        options={[
                            { label: "Пассажир", value: "passenger" },
                            { label: "Водитель", value: "driver" }
                        ]}
                    />
                </section>

                <section className={styles.section}>
                    <Typography.Title level={5}>Маршрут</Typography.Title>

                    <Form.Item
                        name="startPlaceId"
                        hidden
                        rules={[
                            {
                                required: true,
                                message: "Выберите точку старта на карте"
                            }
                        ]}
                    >
                        <input />
                    </Form.Item>

                    <Form.Item
                        name="endPlaceId"
                        hidden
                        rules={[
                            {
                                required: true,
                                message: "Выберите точку прибытия на карте"
                            },
                            ({ getFieldValue }) => ({
                                validator(_, value) {
                                    const start = getFieldValue("startPlaceId");

                                    if (!value || !start) {
                                        return Promise.resolve();
                                    }

                                    if (
                                        value === OTHER_PLACE_VALUE ||
                                        start === OTHER_PLACE_VALUE
                                    ) {
                                        return Promise.resolve();
                                    }

                                    if (value === start) {
                                        return Promise.reject(
                                            new Error(
                                                "Место старта и прибытия не должны совпадать"
                                            )
                                        );
                                    }

                                    return Promise.resolve();
                                }
                            })
                        ]}
                    >
                        <input />
                    </Form.Item>

                    <Form.Item
                        noStyle
                        shouldUpdate={(prev, curr) =>
                            prev.startPlaceId !== curr.startPlaceId ||
                            prev.endPlaceId !== curr.endPlaceId
                        }
                    >
                        {({ getFieldValue }) => {
                            const startPlaceId =
                                getFieldValue("startPlaceId");
                            const endPlaceId = getFieldValue("endPlaceId");

                            return (
                                <div style={{ marginBottom: 16 }}>
                                    <div>
                                        <Typography.Text strong>
                                            Старт:{" "}
                                        </Typography.Text>
                                        <Typography.Text>
                                            {startPlaceId
                                                ? placeNameById.get(
                                                startPlaceId
                                            ) ?? "Другое"
                                                : "не выбран"}
                                        </Typography.Text>
                                    </div>

                                    <div>
                                        <Typography.Text strong>
                                            Прибытие:{" "}
                                        </Typography.Text>
                                        <Typography.Text>
                                            {endPlaceId
                                                ? placeNameById.get(
                                                endPlaceId
                                            ) ?? "Другое"
                                                : "не выбрано"}
                                        </Typography.Text>
                                    </div>

                                    <div style={{ marginTop: 8 }}>
                                        <Typography.Text type="secondary">
                                            Выберите, какую точку задаёте, и
                                            найдите адрес через поиск или
                                            нажмите на карту.
                                        </Typography.Text>
                                    </div>
                                </div>
                            );
                        }}
                    </Form.Item>

                    <div style={{ marginBottom: 12 }}>
                        <Segmented
                            block
                            value={mapSelectionMode}
                            onChange={(value) =>
                                setMapSelectionMode(value as MapPointMode)
                            }
                            options={[
                                {
                                    label: choosingStartText,
                                    value: "start"
                                },
                                {
                                    label: choosingFinishText,
                                    value: "end"
                                }
                            ]}
                        />
                    </div>

                    <div style={{ marginBottom: 12 }}>
                        <AutoComplete
                            value={currentAddressSearch}
                            onSearch={setCurrentAddressSearch}
                            onChange={setCurrentAddressSearch}
                            onSelect={handleAddressSelect}
                            options={addressOptions}
                            notFoundContent={
                                addressLoading ? (
                                    <Spin size="small" />
                                ) : (
                                    "Ничего не найдено"
                                )
                            }
                            style={{ width: "100%" }}
                            placeholder={
                                "Поиск на карте"
                            }
                            disabled={addressResolveLoading}
                            allowClear
                        />
                    </div>

                    <div
                        style={{
                            marginBottom: 12,
                            color: "rgba(0,0,0,0.65)"
                        }}
                    >
                        {mapSelectionMode === "start"
                            ? "Найдите адрес старта или нажмите на карту"
                            : "Найдите адрес прибытия или нажмите на карту"}
                    </div>

                    <div className={styles.mapPlaceContainer}>
                        <YMap
                            behaviors={BEHAVIORS}
                            location={reactify.useDefault(mapLocation, [
                                mapLocation
                            ])}
                            showScaleInCopyrights
                        >
                            <YMapDefaultFeaturesLayer />
                            <YMapDefaultSchemeLayer />
                            <YMapListener onClick={handleMapClick} />

                            {startMarkerCoords &&
                                renderMapMarker(
                                    startMarkerCoords,
                                    styles.startMarker
                                )}

                            {endMarkerCoords &&
                                renderMapMarker(
                                    endMarkerCoords,
                                    styles.endMarker
                                )}

                            {areas.map((a) => (
                                <GeometryEditor
                                    key={a.mapId}
                                    featureIdPrefix={`AREA_${a.mapId}`}
                                    geometry={a.geometry}
                                    strokeColor={a.color}
                                    fillColor={a.color}
                                />
                            ))}
                        </YMap>
                    </div>

                    <div style={{ marginTop: 12 }}>
                        <Button onClick={resetMapRoute}>Сбросить точки</Button>
                    </div>
                </section>

                <section className={styles.section}>
                    <Typography.Title level={5}>Дата и время</Typography.Title>
                    {renderDateTimeFields()}
                </section>

                <section className={styles.section}>
                    <Typography.Title level={5}>Места</Typography.Title>

                    <Form.Item
                        label={
                            isDriver
                                ? "Сколько пассажиров ищете"
                                : "Сколько человек ищете"
                        }
                        name="freeSeats"
                        rules={[
                            {
                                required: true,
                                message: "Укажите количество мест"
                            }
                        ]}
                    >
                        <InputNumber min={1} max={isDriver ? 4 : 3} />
                    </Form.Item>

                    <Form.Item
                        label="Выбор мест в машине"
                        name="isSeatsFeatureEnabled"
                    >
                        <Segmented
                            block
                            options={[
                                { label: "Выключен", value: false },
                                { label: "Включен", value: true }
                            ]}
                        />
                    </Form.Item>

                    <div style={{ marginBottom: 24 }}>
                        <Typography.Text type="secondary">
                            Если включить эту опцию, в заявке будет доступен
                            выбор мест в машине.
                        </Typography.Text>
                    </div>

                    <Form.Item
                        noStyle
                        shouldUpdate={(prev, curr) =>
                            prev.freeSeats !== curr.freeSeats ||
                            prev.isSeatsFeatureEnabled !==
                            curr.isSeatsFeatureEnabled
                        }
                    >
                        {({ getFieldValue }) => {
                            const free = getFieldValue("freeSeats") ?? 3;

                            const isSeatsFeatureEnabled =
                                !!getFieldValue("isSeatsFeatureEnabled");

                            const need = Math.max(
                                0,
                                Math.min(
                                    TOTAL_PASSENGER_SEATS - free,
                                    TOTAL_PASSENGER_SEATS
                                )
                            );

                            if (!isSeatsFeatureEnabled) {
                                return null;
                            }

                            return (
                                <div style={{ marginTop: 16 }}>
                                    <Collapse
                                        ghost
                                        defaultActiveKey={["seats"]}
                                        items={[
                                            {
                                                key: "seats",
                                                label: "Настройка занятых мест",
                                                children:
                                                    need === 0 ? (
                                                        <div>
                                                            Все пассажирские
                                                            места свободны.
                                                        </div>
                                                    ) : (
                                                        <Form.Item
                                                            label={`Какие места заняты (${need})`}
                                                            name="occupiedSeats"
                                                            rules={[
                                                                () => ({
                                                                    validator(
                                                                        _,
                                                                        v?: number[]
                                                                    ) {
                                                                        const arr =
                                                                            v ??
                                                                            [];

                                                                        if (
                                                                            arr.length !==
                                                                            need
                                                                        ) {
                                                                            return Promise.reject(
                                                                                new Error(
                                                                                    `Нужно выбрать занятых мест: ${need}. Сейчас выбрано: ${arr.length}`
                                                                                )
                                                                            );
                                                                        }

                                                                        return Promise.resolve();
                                                                    }
                                                                })
                                                            ]}
                                                        >
                                                            <CarSeatPicker
                                                                maxSelected={
                                                                    need
                                                                }
                                                            />
                                                        </Form.Item>
                                                    )
                                            }
                                        ]}
                                    />
                                </div>
                            );
                        }}
                    </Form.Item>
                </section>

                {requestRole !== "driver" && (
                    <section>
                        <Form.Item
                            label="Разрешить водителям откликаться на заявку"
                            name="isDriverSearchFeatureEnabled"
                        >
                            <Segmented
                                block
                                options={[
                                    { label: "Нет", value: false },
                                    { label: "Да", value: true }
                                ]}
                            />
                        </Form.Item>

                        <Typography.Text type="secondary">
                            Если включить эту опцию, водители смогут
                            откликаться на вашу заявку, предлагая свою цену. Вы
                            сможете выбрать одного из водителей.
                        </Typography.Text>
                    </section>
                )}

                {isDriver && (
                    <section className={styles.section}>
                        <Typography.Title level={5}>
                            Стоимость
                        </Typography.Title>

                        <Segmented
                            block
                            value={priceMode}
                            onChange={(value) => {
                                const nextMode = value as PriceMode;
                                setPriceMode(nextMode);

                                if (nextMode === "suggested") {
                                    form.setFieldsValue({
                                        driverPrice: null
                                    });
                                } else if (
                                    form.getFieldValue("driverPrice") == null
                                ) {
                                    form.setFieldsValue({
                                        driverPrice: 100
                                    });
                                }
                            }}
                            options={[
                                {
                                    label: "Указать цену",
                                    value: "fixed"
                                },
                                {
                                    label: "На усмотрение пассажиров",
                                    value: "suggested"
                                }
                            ]}
                        />

                        {isFixedPrice && (
                            <Form.Item
                                style={{ marginTop: 16 }}
                                label="Цена за заказ (в сумме со всех участников)"
                                name="driverPrice"
                                rules={[
                                    {
                                        required: true,
                                        message: "Укажите цену"
                                    }
                                ]}
                            >
                                <InputNumber<number>
                                    min={0}
                                    formatter={formatter}
                                    style={{ width: "100%" }}
                                />
                            </Form.Item>
                        )}
                    </section>
                )}

                <section className={styles.section}>
                    <Typography.Title level={5}>
                        Дополнительно
                    </Typography.Title>

                    <Form.Item label="Фото места отправки">
                        <Upload
                            showUploadList={{ showPreviewIcon: false }}
                            accept="image/*"
                            maxCount={1}
                            listType="picture-card"
                            customRequest={async (options) => {
                                const { file, onSuccess, onError } = options;

                                try {
                                    setImageUploading(true);

                                    const id = await fetchUploadImage(
                                        file as File
                                    );

                                    setImageId(id);
                                    onSuccess?.(id as any);
                                } catch (e) {
                                    onError?.(e as any);
                                } finally {
                                    setImageUploading(false);
                                }
                            }}
                            onRemove={() => {
                                setImageId(null);
                            }}
                        >
                            {!imageId && !imageUploading && (
                                <div>Загрузить</div>
                            )}
                        </Upload>
                    </Form.Item>
                </section>

                {submitError && (
                    <Form.Item className={styles.errorAlert}>
                        <Alert
                            type="error"
                            showIcon
                            message={submitErrorHeader}
                            description={submitError}
                            className={styles.errorAlert}
                        />
                    </Form.Item>
                )}

                <Form.Item className={styles.submitBlock}>
                    <Button
                        form="create-request-form"
                        loading={submitting}
                        type="primary"
                        htmlType="submit"
                        variant="solid"
                        className={styles.requestFormSubmitButton}
                        block
                        size="large"
                    >
                        Создать
                    </Button>
                </Form.Item>
            </Form>
        </Card>
    );
}
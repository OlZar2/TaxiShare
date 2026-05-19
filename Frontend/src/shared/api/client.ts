
import axios, { AxiosError, type AxiosRequestConfig, type AxiosResponse } from "axios";

declare module "axios" {
    interface AxiosRequestConfig {
        requireAuth?: boolean;
        skipAuthRefresh?: boolean;
        shouldRedirectWhen401?: boolean;
        shouldRedirectWhen404?: boolean;
        _retry?: boolean;
    }
}

type AuthEvent = "authenticated" | "unauthenticated";
type Listener = (ev: AuthEvent) => void;

const listeners = new Set<Listener>();
export function onAuthEvent(fn: Listener) {
    listeners.add(fn);
    return () => {
        listeners.delete(fn);
    };
}
function emitAuthEvent(ev: AuthEvent) {
    for (const fn of listeners) fn(ev);
}

function redirectToLogin(shouldRedirect : boolean | undefined) {
    if(
        !location.pathname.startsWith("/login") &&
        !location.pathname.startsWith("/callback") &&
        !location.pathname.startsWith("/blocked")) {
        sessionStorage.setItem("lastUnauthorizedPage", location.pathname + location.search);
    }

    if (shouldRedirect) {
        window.location.assign("/login");
    }
}

function redirectToBlock(message: string){
    if(!location.pathname.startsWith("/blocked")) {
        sessionStorage.setItem("block_reason", message);
        window.location.assign("/blocked");
    }
}

function redirectToNotFound(shouldRedirect: boolean | undefined) {
    if (shouldRedirect) {
        window.location.assign("/notfound");
    }
}

function redirectToError() {
    window.location.assign("/error");
}

function isRefreshUrl(url?: string) {
    return !!url && url.includes("/connect/token");
}

export const authApi = axios.create({
    baseURL: import.meta.env.VITE_AUTH_API,
    withCredentials: true,
});

export const api = axios.create({
    baseURL: import.meta.env.VITE_API,
    withCredentials: true,
});

let isRefreshing = false;
let refreshPromise: Promise<void> | null = null;

type QueueItem = {
    resolve: (value?: unknown) => void;
    reject: (err: any) => void;
    req: AxiosRequestConfig;
};

let waitQueue: QueueItem[] = [];

function retryRequest(cfg: AxiosRequestConfig) {
    return api.request(cfg);
}

async function doRefresh(): Promise<void> {
    const form = new URLSearchParams();
    form.set("grant_type", "refresh_token");
    form.set("client_id", "spa");
    try{
        await authApi.post("/connect/token", form, {
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
        });
        emitAuthEvent("authenticated");
    }
    catch(err) {
        if(axios.isAxiosError(err)) {
            if(err.response?.data.error == "USER_BLOCKED"){
                redirectToBlock(err.response.data.error_description);
            }
        }
    }
}

api.interceptors.request.use((config) => {
    if (config.shouldRedirectWhen401 === undefined) {
        config.shouldRedirectWhen401 = true;
    }
    if (config.shouldRedirectWhen404 === undefined) {
        config.shouldRedirectWhen404 = false;
    }
    return config;
});

api.interceptors.response.use(
    (res: AxiosResponse) => {
        const cfg = res.config as AxiosRequestConfig | undefined;
        if (cfg?.requireAuth) {
            emitAuthEvent("authenticated");
        }
        return res;
    },
    async (error: AxiosError) => {
        const status = error.response?.status;
        const original = error.config as AxiosRequestConfig | undefined;

        if (original && status === 404) {
            redirectToNotFound(original.shouldRedirectWhen404);
            return Promise.reject(error);
        }

        if(original && (status === 500 || status === 502)) {
            redirectToError();
            return Promise.reject(error);
        }

        if (!original || status !== 401) {
            return Promise.reject(error);
        }

        if (isRefreshUrl(original.url) || original._retry) {
            emitAuthEvent("unauthenticated");
            redirectToLogin(original?.shouldRedirectWhen401);
            return Promise.reject(error);
        }

        if (original.skipAuthRefresh) {
            emitAuthEvent("unauthenticated");
            return Promise.reject(error);
        }

        original._retry = true;

        if (isRefreshing && refreshPromise) {
            return new Promise((resolve, reject) => {
                waitQueue.push({
                    resolve: () => retryRequest(original).then(resolve).catch(reject),
                    reject,
                    req: original,
                });
            });
        }

        isRefreshing = true;
        refreshPromise = (async () => {
            try {
                await doRefresh();
                const queue = waitQueue.slice();
                waitQueue = [];
                queue.forEach(({ resolve }) => resolve());
            } catch (e) {
                const queue = waitQueue.slice();
                waitQueue = [];
                queue.forEach(({ reject }) => reject(e));
                emitAuthEvent("unauthenticated");
                redirectToLogin(original?.shouldRedirectWhen401);
                if(axios.isAxiosError(e)){
                    e.status = 401;
                }
                throw e;
            } finally {
                isRefreshing = false;
                refreshPromise = null;
            }
        })();

        try {
            await refreshPromise;
            return retryRequest(original);
        } catch (e) {
            return Promise.reject(e);
        }
    }
);
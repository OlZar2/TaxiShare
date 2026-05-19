import {api} from "@/shared/api";
import type {FetchedUserInfo} from "@/shared/auth";
import axios from "axios";

export async function fetchMe(opts?: { shouldRedirect?: boolean }): Promise<FetchedUserInfo | null> {
    try {
        const { data } = await api.get<FetchedUserInfo>("auth/me", {
            shouldRedirectWhen401: opts?.shouldRedirect ?? false,
        });
        return data;
    } catch (e) {
        if (axios.isAxiosError(e) && e.response?.status === 401) return null;
        throw e;
    }
}
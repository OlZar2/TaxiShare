import {api} from "@/shared/api";
import type {Notification} from "@/widgests/header/models/types.ts";

export async function fetchNotifications() : Promise<Notification[]>{
    const response = await api.get(`/notification`, {shouldRedirectWhen401: false,});
    return response.data;
}

export async function fetchReadNotifications(){
    const response = await api.post(`/notification/read`);
    return response.data;
}
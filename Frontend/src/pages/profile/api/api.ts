import type {CarSuggestion, UpdateUserAvatar, UpdateUserInfo} from "@/pages/profile/models/types.ts";
import {api} from "@/shared/api";

export async function fetchUpdateUserInfo(data: UpdateUserInfo): Promise<void> {
    const response = await api.patch(`/user/${data.userId}/main-info`, data);
    return response.data;
}

export async function fetchUpdateUserAvatar(data: UpdateUserAvatar): Promise<void> {
    const response = await api.patch(`/user/${data.userId}/image`, data);
    return response.data;
}

export async function fetchCarSuggestions(searchString: string): Promise<CarSuggestion[]> {
    const response = await api.get(`/cars/suggestions/${searchString}`);
    return response.data;
}

export async function fetchLinkVk(){
    window.location.href = `${import.meta.env.VITE_AUTH_API}/link/vk`;
}

export async function fetchLinkTg(){
    window.location.href = `${import.meta.env.VITE_AUTH_API}/link/tg`;
}
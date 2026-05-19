import {api} from "@/shared/api";
import type {UserCardInfo} from "@/features/UserPopup/models/types.ts";

export async function fetchUserInfo(userId: string): Promise<UserCardInfo>{
    const response = await api.get(`/user/${userId}`);
    return response.data;
}
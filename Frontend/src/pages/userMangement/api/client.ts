import {api} from "@/shared/api";
import type {UserAdminPageData} from "@/pages/userMangement/models/types.ts";

export async function fetchUsers(page: number, searchString?: string): Promise<UserAdminPageData>{
    const pageSize = 100;

    const response = await api.get(`/user/for-admin?page=${page}&searchString=${searchString}`)
    const hasNext = response.data.length > pageSize;
    const visibleItems = hasNext ? response.data.slice(0, pageSize) : response.data;

    return { items: visibleItems, hasNext, pageSize };
}

export async function blockUser(id: string, message: string){
    const response = await api.post(`/user/${id}/block/`, { message });
    return response.data;
}

export async function unblockUser(id: string){
    const response = await api.post(`/user/${id}/unblock/`);
    return response.data;
}
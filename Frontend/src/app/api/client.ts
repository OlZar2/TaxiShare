import {api} from "@/shared/api";
import type {SimpleItem} from "@/shared/models";

export async function fetchPlaces(): Promise<SimpleItem[]>{
    const response = await api.get(`/place/select-list`);
    return response.data;
}
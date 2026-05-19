import {api} from "@/shared/api";

export async function fetchUpdateAreas(data: UpdateAreaData[]){
    const response = await api.post(`place`, data);
    return response.data;
}

export async function fetchAreas(): Promise<AreaData[]> {
    const response = await api.get(`place`);
    return response.data;
}
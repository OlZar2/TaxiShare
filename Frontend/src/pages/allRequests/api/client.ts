import type { OrderMainListItem } from "../models/types";
import {api} from "@/shared/api";

export async function fetchActiveRequests(): Promise<OrderMainListItem[]>{
    const response = await api.get(`/request/`);
    return response.data;
}

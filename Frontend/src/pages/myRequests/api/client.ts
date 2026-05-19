import type { OrderMainListItem } from "@/pages/allRequests/models/types";
import { api } from "@/shared/api";

export interface RequestsListFilter {
    pageNumber: number;
    pageSize: number;
}

export interface RequestsCalendarFilter {
    year: number;
    month: number;
}

export interface RequestsPaginatedResponse {
    requests: OrderMainListItem[];
    total?: number;
}

export interface RequestsPageResult {
    items: OrderMainListItem[];
    hasNextPage: boolean;
    total?: number;
}

export async function fetchMyRequestsPage(
    filter: RequestsListFilter
): Promise<RequestsPageResult> {
    const response = await api.get<RequestsPaginatedResponse>("request/my-requests", {
        params: {
            pageNumber: filter.pageNumber,
            pageSize: filter.pageSize,
        },
    });

    const rows = response.data.requests;

    return {
        items: rows.slice(0, filter.pageSize),
        hasNextPage: rows.length > filter.pageSize,
        total: response.data.total
    };
}

export async function fetchMyRequestsCalendar(
    filter: RequestsCalendarFilter
): Promise<OrderMainListItem[]> {
    const response = await api.get<RequestsPaginatedResponse>("request/my-requests", {
        params: {
            year: filter.year,
            month: filter.month,
        },
    });

    return response.data.requests;
}
export interface UserAdminListItem{
    id: string;
    name: string;
    surname: string;
    isBlocked: boolean;
}

export interface UserAdminPageData{
    items: UserAdminListItem[];
    hasNext: boolean;
    pageSize: number;
}
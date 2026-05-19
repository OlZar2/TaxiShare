export interface Notification{
    id: string;
    entityId: string;
    isRead: boolean;
    type: number;
    publishedAt: string;
}

export interface RenderedNotification{
    title: string;
    text: string;
    isRead: boolean;
    uri: string;
    publishedAt: string;
}
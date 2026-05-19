import { Badge, Button, Dropdown, List, Spin, Typography } from 'antd'
import { BellOutlined } from '@ant-design/icons'
import { useEffect, useMemo } from 'react'
import { useAuth } from "@/shared/auth";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { fetchNotifications, fetchReadNotifications } from "@/widgests/header/api/client.tsx";
import type { Notification, RenderedNotification } from "@/widgests/header/models/types.ts";
import { useNavigate } from "react-router-dom";
import * as signalR from "@microsoft/signalr";

import dayjs from "dayjs";
import utc from "dayjs/plugin/utc";
import timezone from "dayjs/plugin/timezone";

dayjs.extend(utc);
dayjs.extend(timezone);

const KRASNOYARSK_TIMEZONE = 'Asia/Krasnoyarsk';

function formatPublishedAtKrasnoyarsk(dateString: string) {
    return dayjs
        .utc(dateString)
        .tz(KRASNOYARSK_TIMEZONE)
        .format('DD.MM HH:mm');
}

function getKrasnoyarskTimestamp(dateString: string) {
    return dayjs
        .utc(dateString)
        .tz(KRASNOYARSK_TIMEZONE)
        .valueOf();
}

function mapNotification(notification: Notification): RenderedNotification | undefined {
    switch (notification.type) {
        case 0:
            return {
                title: "Оставить отзыв",
                isRead: notification.isRead,
                text: "Вы можете поставить оценки в завершенной заявке",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 1:
            return {
                title: "Вас выбрали исполнителем заявки",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 2:
            return {
                title: "На вашу заявку откликнулся водитель. Вы можете назначить его исполнителем",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 3:
            return {
                title: "Водитель покинул заявку",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 4:
            return {
                title: "Лидер покинул заявку. Вы назначены новым лидером",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 5:
            return {
                title: "Лидер исключил вас из заявки",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 6:
            return {
                title: "Пользователь покинул вашу заявку",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        case 7:
            return {
                title: "Пользователь присоединился к вашей заявке",
                isRead: notification.isRead,
                text: "Нажмите чтобы открыть заявку",
                uri: `/request/${notification.entityId}`,
                publishedAt: notification.publishedAt,
            }
        default:
            return undefined;
    }
}

export function NotificationBell() {
    const { user } = useAuth();
    const queryClient = useQueryClient();
    const navigate = useNavigate();

    useEffect(() => {
        if (!user) return;

        const connection = new signalR.HubConnectionBuilder()
            .withUrl(`${import.meta.env.VITE_HUBS}/notifications`)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveNotification", (notification: Notification) => {
            queryClient.setQueryData<Notification[]>(["notifications"], (old) => {
                const current = old ?? [];

                const alreadyExists = current.some(x => x.id === notification.id);

                if (alreadyExists) {
                    return current;
                }

                return [notification, ...current];
            });
        });

        connection
            .start()
            .catch((error) => {
                console.error("SignalR connection error:", error);
            });

        return () => {
            connection.stop();
        };
    }, [user, queryClient]);

    const { data, isFetching } = useQuery<Notification[], Error, RenderedNotification[]>({
        queryKey: ["notifications"],
        queryFn: fetchNotifications,
        staleTime: 1000 * 60 * 5,
        select: (notifications) =>
            [...notifications]
                .sort(
                    (a, b) =>
                        getKrasnoyarskTimestamp(b.publishedAt) -
                        getKrasnoyarskTimestamp(a.publishedAt)
                )
                .map((notification) => mapNotification(notification))
                .filter((notification): notification is RenderedNotification => Boolean(notification)),
    });

    const markAsReadMutation = useMutation({
        mutationFn: fetchReadNotifications,
        onSuccess: () => {
            queryClient.setQueryData<Notification[]>(["notifications"], (old) =>
                old?.map((n) => ({
                    ...n,
                    isRead: true,
                })) ?? []
            );
        },
    });

    const unreadCount = useMemo(
        () => data?.filter((x) => !x.isRead).length ?? 0,
        [data]
    );

    const markAllAsRead = () => {
        markAsReadMutation.mutate();
    };

    const menuContent = (
        <div
            style={{
                width: 320,
                maxHeight: 400,
                overflow: 'auto',
                background: '#fff',
                borderRadius: 8,
            }}
        >
            <div
                style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    padding: '12px 16px',
                    borderBottom: '1px solid #f0f0f0',
                }}
            >
                <Typography.Text strong>Уведомления</Typography.Text>
                {unreadCount > 0 && (
                    <Button type="link" size="small" onClick={markAllAsRead}>
                        Прочитать все
                    </Button>
                )}
            </div>

            <Spin spinning={isFetching}>
                <List
                    dataSource={data ?? []}
                    locale={{ emptyText: 'Нет уведомлений' }}
                    renderItem={(item) => (
                        <List.Item
                            style={{
                                padding: '12px 16px',
                                background: item.isRead ? '#fff' : '#f6ffed',
                                cursor: 'pointer',
                            }}
                            onClick={() => navigate(item.uri)}
                        >
                            <List.Item.Meta
                                title={
                                    <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                                        <span>{item.title}</span>
                                        {!item.isRead && (
                                            <span
                                                style={{
                                                    width: 8,
                                                    height: 8,
                                                    borderRadius: '50%',
                                                    background: '#52c41a',
                                                    display: 'inline-block',
                                                }}
                                            />
                                        )}
                                    </div>
                                }
                                description={
                                    <div>
                                        <div>{item.text}</div>
                                        <div
                                            style={{
                                                marginTop: 4,
                                                fontSize: 12,
                                                color: '#8c8c8c',
                                            }}
                                        >
                                            {formatPublishedAtKrasnoyarsk(item.publishedAt)}
                                        </div>
                                    </div>
                                }
                            />
                        </List.Item>
                    )}
                />
            </Spin>
        </div>
    );

    return (
        user && (
            <Dropdown
                popupRender={() => menuContent}
                trigger={['click']}
                placement="bottomRight"
            >
                <Badge count={unreadCount} size="small" overflowCount={99}>
                    <Button
                        type="text"
                        shape="circle"
                        icon={<BellOutlined style={{ fontSize: 20 }} />}
                    />
                </Badge>
            </Dropdown>
        )
    );
}
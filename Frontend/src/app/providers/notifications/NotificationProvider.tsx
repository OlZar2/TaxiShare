import React from 'react';
import { notification } from 'antd';
import { NotificationContext, type NotificationType } from '@/shared/notifications'

interface NotificationProviderProps {
    children: React.ReactNode;
}

export const NotificationProvider: React.FC<NotificationProviderProps> = ({ children }) => {
    const [api, contextHolder] = notification.useNotification();

    const showNotification = (type: NotificationType, message: string, description?: string) => {
        api[type]({
            message,
            description,
            placement: 'bottomLeft',
            duration: 4.5,
        });
    };

    const showSuccess = (message: string, description?: string) => {
        showNotification('success', message, description);
    };

    const showError = (message: string, description?: string) => {
        showNotification('error', message, description);
    };

    const showInfo = (message: string, description?: string) => {
        showNotification('info', message, description);
    };

    const showWarning = (message: string, description?: string) => {
        showNotification('warning', message, description);
    };

    const value = {
        showNotification,
        showSuccess,
        showError,
        showInfo,
        showWarning,
    };

    return (
        <NotificationContext.Provider value={value}>
            {contextHolder}
            {children}
        </NotificationContext.Provider>
    );
};

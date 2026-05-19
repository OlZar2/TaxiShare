import {createContext, useContext} from 'react';

export type NotificationType = 'success' | 'info' | 'warning' | 'error';

export interface NotificationContextProps {
    showNotification: (type: NotificationType, message: string, description?: string) => void;
    showSuccess: (message: string, description?: string) => void;
    showError: (message: string, description?: string) => void;
    showInfo: (message: string, description?: string) => void;
    showWarning: (message: string, description?: string) => void;
}

export const NotificationContext = createContext<NotificationContextProps>({
    showNotification: () => {},
    showSuccess: () => {},
    showError: () => {},
    showInfo: () => {},
    showWarning: () => {},
});

export const useNotification = () => {
    return useContext(NotificationContext);
};

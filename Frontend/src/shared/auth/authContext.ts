import { createContext, useContext } from "react";

export interface FetchedUserInfo {
    id: string;
    name: string;
    surname: string;
    externalAvatarUrl?: string;
    customAvatarPath?: string;
    role: string;
    externalProviders: number[];
    car?: CarInfo;
    ratingAsDriver?: number;
    ratingAsPassenger?: number;
    driversReviews?: number;
    passengerReviews?: number;
}

export interface UserInfo {
    id: string;
    name: string;
    surname: string;
    avatarUrl?: string;
    role: string;
    externalProviders: number[];
    car?: CarInfo
    ratingAsDriver?: number;
    ratingAsPassenger?: number;
    driversReviews?: number;
    passengerReviews?: number;
}

export interface CarInfo{
    id: string;
    model: string,
    brand: string
}

export interface AuthContextValue {
    user: UserInfo | null;
    refreshUserInfo: () => Promise<void>;
    logout: () => Promise<void>;
    loading: boolean;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function useAuth(): AuthContextValue {
    const ctx = useContext(AuthContext);
    if (!ctx) {
        throw new Error("useAuth must be used inside <AuthProvider>");
    }
    return ctx;
}
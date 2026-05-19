import { type ReactNode, useCallback, useEffect, useRef, useState } from "react";
import { AuthContext, } from "@/shared/auth";
import {fetchMe} from "@/app/providers/requiredAuth/api";
import { onAuthEvent } from "@/shared/api/client";
import {fetchCreateWebPushSubscription, unsubscribeWebPush} from "@/features/WebPush";
import { getPushStatus } from "@/features/WebPush/model/enablePush";
import type {UserInfo} from "@/shared/auth/authContext.ts";

function toBase64(u8arr: ArrayBuffer | null | undefined) {
    if(u8arr == null) return null;
    return btoa(String.fromCharCode(...new Uint8Array(u8arr)));
}

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setUser] = useState<UserInfo | null>(null);
    const [loading, setLoading] = useState(false);
    const meLoadInFlight = useRef(false);

    const refreshUserInfo = useCallback(async (opts?: { shouldRedirect?: boolean }) => {
        setLoading(true);
        if (meLoadInFlight.current) return;
        meLoadInFlight.current = true;
        try {
            const me = await fetchMe({ shouldRedirect: opts?.shouldRedirect });
            const pushStatus = await getPushStatus();
            if(pushStatus.status == 'subscribed' && me != null) {
                const subscription = pushStatus.subscription;
                const p256dh = toBase64(subscription?.getKey("p256dh"));
                const auth = toBase64(subscription?.getKey("auth"));
                if(subscription && p256dh && auth) {
                    await fetchCreateWebPushSubscription({
                        endpoint: subscription.endpoint,
                        p256dh: p256dh,
                        auth: auth});
                }
            }

            if(me != null) {
                const user = {
                    id: me.id,
                    name: me.name,
                    surname: me.surname,
                    avatarUrl: me.externalAvatarUrl ?? me.customAvatarPath,
                    role: me.role,
                    externalProviders: me.externalProviders,
                    car: {
                        id: me.car?.id,
                        model: me.car?.model,
                        brand: me.car?.brand,
                    },
                    driversReviews: me.driversReviews,
                    passengerReviews: me.passengerReviews,
                    ratingAsDriver: me.ratingAsDriver,
                    ratingAsPassenger: me.ratingAsPassenger,
                } as UserInfo;
                setUser(user);
            }
        } finally {
            meLoadInFlight.current = false;
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        void refreshUserInfo({ shouldRedirect: false });
    }, [refreshUserInfo]);

    useEffect(() => {
        return onAuthEvent((ev) => {
            if (ev === "authenticated") {
                void refreshUserInfo({ shouldRedirect: false });
            } else if (ev === "unauthenticated") {
                setUser(null);
            }
        });
    }, [refreshUserInfo]);

    async function logout(){
        setUser(null);
        const pushStatus = await getPushStatus();
        if(pushStatus.subscription?.endpoint){
            await unsubscribeWebPush({
                endpoint : pushStatus.subscription.endpoint,
            });
        }
    }

    return (
        <AuthContext.Provider value={{
            user,
            logout,
            loading,
            refreshUserInfo
        }}>
            {children}
        </AuthContext.Provider>
    );
}
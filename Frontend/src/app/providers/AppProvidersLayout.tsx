import React from "react";
import {Outlet, useLoaderData} from "react-router-dom";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { NotificationProvider } from "@/app/providers/notifications/NotificationProvider";
import { AuthProvider } from "@/app/providers";
import { ListsProvider } from "@/app/providers/lists/ListsProvider";
import { fetchPlaces } from "@/app/api/client";

export async function appProvidersLoader() {
    const places = await fetchPlaces();
    return { places };
}

export function AppProvidersLayout() {
    const { places } = useLoaderData() as { places: any[] };
    const queryClientRef = React.useRef(new QueryClient());

    return (
        <NotificationProvider>
            <AuthProvider>
                <ListsProvider places={places}>
                    <QueryClientProvider client={queryClientRef.current}>
                        <Outlet />
                    </QueryClientProvider>
                </ListsProvider>
            </AuthProvider>
        </NotificationProvider>
    );
}

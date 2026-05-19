import { createBrowserRouter, RouterProvider } from "react-router-dom";

const router = createBrowserRouter([
    {
        path: "/callback",
        lazy: async () =>
            import("@/pages/callback").then(m => ({ Component: m.CallbackPage })),
    },
    {
        path: "/error",
        lazy: async () =>
            import("@/pages/server-error").then(m => ({ Component: m.ServerError })),
    },
    {
        path: "/",
        lazy: async () =>
            import("@/app/providers/AppProvidersLayout").then(m => ({
                Component: m.AppProvidersLayout,
                loader: m.appProvidersLoader,
            })),
        children: [
            {
                lazy: async () =>
                    import("@/widgests/header").then(m => ({ Component: m.Header })),
                children: [
                    {
                        index: true,
                        lazy: async () =>
                            import("@/pages/allRequests/ui/AllRequests").then(m => ({
                                Component: m.AllRequests,
                            })),
                    },
                    {
                        path: "/request/create",
                        lazy: async () =>
                            import("@/pages/requestForm").then(m => ({
                                Component: m.RequestForm,
                            })),
                    },
                    {
                        path: "/request/:requestId",
                        lazy: async () =>
                            import("@/pages/requestCard/ui/RequestCardPage").then(m => ({
                                Component: m.RequestCardPage,
                            })),
                    },
                    {
                        path: "/request/mine",
                        lazy: async () =>
                            import("@/pages/myRequests").then(m => ({
                                Component: m.MyRequests,
                            })),
                    },
                    {
                        path: "/login",
                        lazy: async () =>
                            import("@/pages/auth").then(m => ({ Component: m.AuthPage })),
                    },
                    {
                        path: "/notfound",
                        lazy: async () =>
                            import("@/pages/not-found").then(m => ({ Component: m.NotFound })),
                    },
                    {
                        path: "/blocked",
                        lazy: async () =>
                            import("@/pages/blocked").then(m => ({ Component: m.UserBlockedPage })),
                    },
                    {
                        path: "/areas",
                        lazy: async () =>
                            import("@/pages/my-areas-redactor").then(m => ({ Component: m.AreasRedactor })),
                    },
                    {
                        path: "/dev",
                        lazy: async () =>
                            import("@/pages/dev/DevAuth.tsx").then(m => ({ Component: m.DevLoginPage })),
                    },
                    {
                        path: "/profile",
                        lazy: async () =>
                            import("@/pages/profile/ui/UserProfilePage.tsx").then(m => ({ Component: m.UserProfilePage })),
                    },
                    {
                        path: "*",
                        lazy: async () =>
                            import("@/pages/not-found").then(m => ({ Component: m.NotFound })),
                    },
                    {
                        lazy: async () =>
                            import("@/widgests/admin-layout").then(m => ({ Component: m.AdminLayout })),
                        children: [
                            {
                                path: "/admin/areas",
                                lazy: async () =>
                                    import("@/pages/my-areas-redactor").then(m => ({ Component: m.AreasRedactor })),
                            },
                            {
                                path: "/admin/users",
                                lazy: async () =>
                                    import("@/pages/userMangement").then(m => ({ Component: m.UserManagement })),
                            },
                        ]
                    },
                ],
            },
        ],
    },
]);

export default function AppRouter() {
    return (
        <RouterProvider router={router} />
    );
}
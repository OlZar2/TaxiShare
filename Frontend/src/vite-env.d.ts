interface ImportMetaEnv {
    readonly VITE_E2E?: string;
    readonly VITE_API?: string;
    readonly VITE_AUTH_API?: string;
}

interface ImportMeta {
    readonly env: ImportMetaEnv;
}
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'
import tsconfigPaths from "vite-tsconfig-paths"
import compression2 from "vite-plugin-compression2";
import path from "node:path";

export default defineConfig({
    plugins: [
      react(),
      tsconfigPaths(),
      compression2({ algorithms: ["gzip"], threshold: 1024 })
    ],
    resolve: {
        alias: {
            "@": path.resolve(__dirname, "src"),
        },
    },
    server: {
        host: true,
        port: 5173,
        allowedHosts: ['app.localtest.me'],
        hmr: {
            host: 'app.localtest.me',
            protocol: 'ws',
            clientPort: 80
        }
    }
})
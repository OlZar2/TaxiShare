import { defineConfig } from "vitest/config";
import * as path from "node:path";

export default defineConfig({
    test: {
        environment: "jsdom",
        setupFiles: ["src/vitest.setup.ts"],
    },
    resolve: {
        alias: {
            "@": path.resolve(__dirname, "src"),
        },
    },
});
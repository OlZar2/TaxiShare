import { createRoot } from "react-dom/client";
import {StrictMode} from "react";
import AppRouter from "@/app/router/routes.tsx";
import dayjs from "dayjs";
import timezone from "dayjs/plugin/timezone";
import utc from "dayjs/plugin/utc";

dayjs.extend(timezone);
dayjs.extend(utc);

createRoot(document.getElementById('root')!).render(
    <StrictMode>
        <AppRouter/>
    </StrictMode>
)
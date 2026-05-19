import { oidc } from "@/shared/api";
import {useEffect, useState} from "react";
import {Link, useNavigate} from "react-router-dom";
import {ErrorResponse} from "oidc-client-ts";


function isUserBlockedFromError(err: unknown): boolean {
    if(err instanceof ErrorResponse){
        if(err?.error == "USER_BLOCKED"){
            return true;
        }
    }
    return false;
}

export function CallbackPage() {
    const [showHint, setShowHint] = useState(false);
    const navigate = useNavigate();

    useEffect(() => {
        const t = window.setTimeout(() => setShowHint(true), 5000);

        (async () => {
            try{
                await oidc.signinRedirectCallback();
                const raw = sessionStorage.getItem("lastUnauthorizedPage");
                sessionStorage.removeItem("lastUnauthorizedPage");
                window.location.replace(raw ?? "/");
            }
            catch (e) {
                if (isUserBlockedFromError(e) && e instanceof ErrorResponse) {
                    const blockingMessage = e.error_description ?? "";
                    sessionStorage.setItem("block_reason", blockingMessage);
                    await oidc.removeUser();
                    navigate("/blocked", { replace: true });
                    return;
                }
            }
        })();

        return () => window.clearTimeout(t);
    }, []);

    return (
        <div
            style={{
                minHeight: "60vh",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                fontFamily: "system-ui, -apple-system, BlinkMacSystemFont, 'Inter', sans-serif",
                padding: "1.5rem",
                textAlign: "center",
            }}
        >
            <div>
                <p style={{ fontSize: "1rem", color: "#0f172a" }}>Завершаем вход…</p>

                {showHint && (
                    <div style={{ marginTop: "1.25rem", fontSize: "0.95rem", color: "#334155" }}>
                        <div style={{ marginBottom: "0.5rem" }}>
                            Застряли? Попробуйте ещё раз.
                        </div>
                        <Link
                            to="/"
                            style={{
                                display: "inline-block",
                                marginTop: "0.25rem",
                                backgroundColor: "#52C41A",
                                color: "white",
                                fontWeight: 600,
                                borderRadius: "0.75rem",
                                padding: "0.6rem 0.9rem",
                                textDecoration: "none",
                            }}
                        >
                            ⬅ На главную
                        </Link>
                    </div>
                )}
            </div>
        </div>
    );
}
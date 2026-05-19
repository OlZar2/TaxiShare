import { Link } from "react-router-dom";
import {oidc} from "@/shared/api";

export function AuthPage() {

    return (
        <div
            style={{
                minHeight: "70vh",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                backgroundColor: "#eaeefe",
                color: "black",
                fontFamily: "system-ui, -apple-system, BlinkMacSystemFont, 'Inter', sans-serif",
                padding: "2rem",
            }}
        >
            <div style={{ textAlign: "center", maxWidth: "28rem" }}>
                <div
                    style={{
                        fontSize: "3rem",
                        fontWeight: "700",
                        lineHeight: "1",
                        color: "black",
                        letterSpacing: "-0.05em",
                    }}
                >
                    🔒
                </div>

                <h1
                    style={{
                        fontSize: "1.25rem",
                        fontWeight: "600",
                        marginTop: "1rem",
                        color: "black",
                    }}
                >
                    Необходимо авторизоваться
                </h1>

                <p style={{ fontSize: "1rem", color: "#94a3b8", marginTop: "0.75rem" }}>
                    Для совершения данного действия требуется войти в аккаунт. Пожалуйста, войдите, чтобы продолжить.
                </p>

                <div style={{ marginTop: "1.5rem", display: "flex", gap: "0.75rem", justifyContent: "center", alignItems: "center" }}>
                    <button
                        onClick={() => oidc.signinRedirect()}
                        style={{
                            display: "inline-flex",
                            alignItems: "center",
                            gap: "0.5rem",
                            backgroundColor: "#5181B8",
                            color: "white",
                            fontWeight: "600",
                            borderRadius: "0.75rem",
                            padding: "0.75rem 1rem",
                            border: "none",
                            cursor: "pointer",
                            textDecoration: "none",
                        }}
                        aria-label="Войти через VK"
                    >
                        Войти
                    </button>

                    <Link
                        to="/"
                        style={{
                            display: "inline-block",
                            marginLeft: "0.25rem",
                            backgroundColor: "transparent",
                            color: "#475569",
                            fontWeight: "600",
                            borderRadius: "0.75rem",
                            padding: "0.75rem 1rem",
                            textDecoration: "none",
                            border: "1px solid rgba(71,85,105,0.08)",
                        }}
                    >
                        На главную
                    </Link>
                </div>

                <div style={{ fontSize: "0.75rem", color: "#475569", marginTop: "2rem" }}>
                    код: AUTH_REQUIRED
                </div>
            </div>
        </div>
    );
}
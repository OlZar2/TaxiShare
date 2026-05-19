import { Link } from "react-router-dom";

export function ServerError({
                                        title = "Ошибка сервера",
                                        message =
                                        "На сервере что-то пошло не так. Попробуйте зайти позже.",
                                        errorCode = "500_INTERNAL_SERVER_ERROR"}) {
    return (
        <div
            style={{
                minHeight: "70vh",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                backgroundColor: "#eaeefe",
                color: "black",
                fontFamily:
                    "system-ui, -apple-system, BlinkMacSystemFont, 'Inter', sans-serif",
                padding: "2rem",
            }}
        >
            <div style={{ textAlign: "center", maxWidth: "28rem" }}>
                <div
                    style={{
                        fontSize: "4rem",
                        fontWeight: 700,
                        lineHeight: 1,
                        color: "black",
                        letterSpacing: "-0.05em",
                    }}
                >
                    500
                </div>

                <h1
                    style={{
                        fontSize: "1.5rem",
                        fontWeight: 600,
                        marginTop: "1rem",
                        color: "black",
                    }}
                >
                    {title}
                </h1>

                <p style={{ fontSize: "1rem", color: "#475569", marginTop: "0.75rem" }}>
                    {message}
                </p>

                <div style={{ display: "flex", gap: "0.75rem", justifyContent: "center" }}>
                    <Link
                        to="/"
                        style={{
                            display: "inline-block",
                            marginTop: "2rem",
                            backgroundColor: "#52C41A",
                            color: "white",
                            fontWeight: 600,
                            borderRadius: "0.75rem",
                            padding: "0.75rem 1rem",
                            textDecoration: "none",
                        }}
                    >
                        ⬅ На главную
                    </Link>
                </div>

                <div style={{ fontSize: "0.75rem", color: "#475569", marginTop: "2rem" }}>
                    код ошибки: {errorCode}
                </div>
            </div>
        </div>
    );
}

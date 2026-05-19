import {Link} from "react-router-dom";

export function NotFound() {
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
                        fontSize: "4rem",
                        fontWeight: "700",
                        lineHeight: "1",
                        color: "black",
                        letterSpacing: "-0.05em",
                    }}
                >
                    404
                </div>

                <h1
                    style={{
                        fontSize: "1.5rem",
                        fontWeight: "600",
                        marginTop: "1rem",
                        color: "black",
                    }}
                >
                    Страница не найдена
                </h1>

                <p style={{ fontSize: "1rem", color: "#94a3b8", marginTop: "0.75rem" }}>
                    Похоже, вы перешли по несуществующему адресу или эта страница была
                    удалена.
                </p>

                <Link
                    to="/"
                    style={{
                        display: "inline-block",
                        marginTop: "2rem",
                        backgroundColor: "#52C41A",
                        color: "white",
                        fontWeight: "600",
                        borderRadius: "0.75rem",
                        padding: "0.75rem 1rem",
                        textDecoration: "none",
                    }}
                >
                    ⬅ На главную
                </Link>

                <div style={{ fontSize: "0.75rem", color: "#475569", marginTop: "2rem" }}>
                    код ошибки: 404_NOT_FOUND
                </div>
            </div>
        </div>
    );
}
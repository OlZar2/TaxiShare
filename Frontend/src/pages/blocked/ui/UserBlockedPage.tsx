import { Link } from "react-router-dom";

export function UserBlockedPage() {
    const telegramLink = "https://t.me/your_support_username";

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
                    ⛔
                </div>

                <h1
                    style={{
                        fontSize: "1.25rem",
                        fontWeight: "600",
                        marginTop: "1rem",
                        color: "black",
                    }}
                >
                    Ваш аккаунт заблокирован
                </h1>

                <p style={{ fontSize: "1rem", color: "#94a3b8", marginTop: "0.75rem" }}>
                    Доступ к аккаунту временно ограничен. Если вы считаете, что это ошибка, напишите нам в
                    Telegram — мы поможем разобраться и при необходимости разблокировать аккаунт.
                </p>
                <p style={{ fontSize: "1rem", color: "#94a3b8", marginTop: "0.75rem" }}>
                    Причина блокировки: {sessionStorage.getItem("block_reason")}
                </p>

                <div
                    style={{
                        marginTop: "1.5rem",
                        display: "flex",
                        gap: "0.75rem",
                        justifyContent: "center",
                        alignItems: "center",
                        flexWrap: "wrap",
                    }}
                >
                    <a
                        href={telegramLink}
                        target="_blank"
                        rel="noreferrer"
                        style={{
                            display: "inline-flex",
                            alignItems: "center",
                            gap: "0.5rem",
                            backgroundColor: "#229ED9",
                            color: "white",
                            fontWeight: "600",
                            borderRadius: "0.75rem",
                            padding: "0.75rem 1rem",
                            border: "none",
                            cursor: "pointer",
                            textDecoration: "none",
                        }}
                        aria-label="Написать в Telegram"
                    >
                        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                            <path
                                d="M21.8 4.6c.2-.9-.7-1.6-1.5-1.2L2.8 11c-1 .4-.9 1.8.1 2.1l4.5 1.5 1.7 5.4c.3 1 1.7 1.1 2.1.2l2.5-4.4 4.9 3.6c.8.6 2 .1 2.2-.9L21.8 4.6Z"
                                fill="currentColor"
                            />
                        </svg>
                        Написать в Telegram
                    </a>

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
                    код: USER_BLOCKED
                </div>
            </div>
        </div>
    );
}

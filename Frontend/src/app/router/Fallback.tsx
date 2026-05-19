import React from "react";

export function LoadingFallback() {
    return (
        <div style={wrap}>
            <div style={card}>
                <svg
                    width="28"
                    height="28"
                    viewBox="0 0 24 24"
                    role="status"
                    aria-label="Загрузка"
                    style={spinner}
                >
                    <circle
                        cx="12"
                        cy="12"
                        r="10"
                        stroke="currentColor"
                        strokeWidth="4"
                        fill="none"
                        opacity="0.15"
                    />
                    <path
                        d="M22 12a10 10 0 0 1-10 10"
                        stroke="currentColor"
                        strokeWidth="4"
                        strokeLinecap="round"
                        fill="none"
                    >
                        <animateTransform
                            attributeName="transform"
                            type="rotate"
                            from="0 12 12"
                            to="360 12 12"
                            dur="0.9s"
                            repeatCount="indefinite"
                        />
                    </path>
                </svg>

                <div style={line} />
                <div style={{ ...line, width: "70%" }} />
            </div>
        </div>
    );
}

const wrap: React.CSSProperties = {
    display: "grid",
    placeItems: "center",
    minHeight: "40vh",
    background: "#F5F7FA",
};

const card: React.CSSProperties = {
    display: "grid",
    gap: 12,
    padding: 16,
    borderRadius: 12,
    background: "#FFFFFF",
    boxShadow:
        "0 1px 2px rgba(0,0,0,0.04), 0 8px 24px rgba(0,0,0,0.06)",
    color: "#6B7280",
};

const spinner: React.CSSProperties = {
    margin: "0 auto",
    display: "block",
};

const line: React.CSSProperties = {
    height: 10,
    width: "100%",
    borderRadius: 6,
    background:
        "linear-gradient(90deg, #E5E7EB 25%, #EEF1F5 50%, #E5E7EB 75%)",
    backgroundSize: "200% 100%",
    animation: "loading-shimmer 1.4s ease-in-out infinite",
} as React.CSSProperties;

if (typeof document !== "undefined") {
    const id = "loading-shimmer-keyframes";
    if (!document.getElementById(id)) {
        const style = document.createElement("style");
        style.id = id;
        style.innerHTML = `
      @keyframes loading-shimmer {
        0%   { background-position: 200% 0; }
        100% { background-position: -200% 0; }
      }
      @media (prefers-reduced-motion: reduce) {
        .reduce-motion { animation: none !important; }
      }
    `;
        document.head.appendChild(style);
    }
}

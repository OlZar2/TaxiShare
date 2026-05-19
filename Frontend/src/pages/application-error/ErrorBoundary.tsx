import {Component, type ReactNode} from "react";
import { Link } from "react-router-dom";

export function RouteErrorBoundary(){
    return <ErrorFallback />;
}

type AppErrorBoundaryState = { hasError: boolean };

export class AppErrorBoundary extends Component<{ children?: ReactNode }, AppErrorBoundaryState> {
    constructor(props: { children?: ReactNode }) {
        super(props);
        this.state = { hasError: false };
    }

    static getDerivedStateFromError(): AppErrorBoundaryState {
        return { hasError: true };
    }

    render(): ReactNode {
        if (this.state.hasError) {
            return <ErrorFallback />;
        }
        return this.props.children;
    }
}

function ErrorFallback() {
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
                <h1
                    style={{
                        fontSize: "1.5rem",
                        fontWeight: 600,
                        color: "black",
                    }}
                >
                    Непредвиденная ошибка
                </h1>

                <p style={{ fontSize: "1rem", color: "#475569", marginTop: "0.75rem" }}>
                    Произошла непредвиденная ошибка. Попробуйте ещё раз.
                </p>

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
        </div>
    );
}
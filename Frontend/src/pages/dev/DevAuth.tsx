import {oidc} from "@/shared/api";
import {useState} from "react";

export function DevLoginPage() {
    const [userId, setUserId] = useState<string>();

    async function loginAs() {
        await fetch(`${import.meta.env.VITE_AUTH_API}/debug/impersonate?userId=${userId}`, {
            method: "POST",
            credentials: "include",
        });

        await oidc.signinRedirect();
    }

    return (
        <div style={{ maxWidth: 560, padding: 16 }}>
            <h3>Dev login (impersonate)</h3>

            <form style={{ display: "flex", gap: 8 }}>
                <input

                    value={userId}
                    onChange={(e) => setUserId(e.target.value)}
                    placeholder="User ID (GUID)"
                    style={{ flex: 1, padding: 8 }}
                />
                <button type={"button"} onClick={loginAs}>
                    логин
                </button>
            </form>
        </div>
    );
}

import { Segmented, Grid } from "antd";
import { useLocation, useNavigate } from "react-router-dom";

const { useBreakpoint } = Grid;

export default function PageTabs() {
    const navigate = useNavigate();
    const { pathname } = useLocation();
    const screens = useBreakpoint();

    const isSmall = !screens.md;

    const tabs = [
        { label: isSmall ? "Все" : "Все заявки", value: "/" },
        { label: isSmall ? "Мои" : "Мои заявки", value: "/request/mine" },
    ];

    const current = tabs.find((t) => pathname === t.value)?.value ?? null;

    return (
        <Segmented
            size="large"
            options={tabs}
            value={current}
            onChange={(val) => {
                if (val !== current) {
                    navigate(String(val));
                }
            }}
            block
        />
    );
}

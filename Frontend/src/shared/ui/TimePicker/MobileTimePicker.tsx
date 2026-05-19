import styles from "./MobileTimePicker.module.scss";

interface MobileTimePickerProps {
    value: string | null
    onChange?: (s: number | null) => void
    className?: string
}
function timeStringToSeconds(timeStr: string | null): number | null {
    if (!timeStr) return null;
    const parts = timeStr.split(":").map((p) => Number(p));
    if (parts.length < 2) return null;
    const hh = parts[0] ?? 0;
    const mm = parts[1] ?? 0;
    if ([hh, mm].some(Number.isNaN)) return null;
    return hh * 3600 + mm * 60;
}

export function MobileTimePicker({value, onChange, className}: MobileTimePickerProps) {

    return <div className={`${styles.container} ${className}`}>
        <input
            className={styles.timeInput}
            type="time"
            aria-label="Время"
            value={value ?? undefined}
            onChange={(e) => {
                const v = e.target.value;
                const s = timeStringToSeconds(v);
                if(onChange) onChange(s);
            }}
        />
        <div className={styles.iconContainer}>
            <div className={styles.icon} aria-hidden="true">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none"
                     xmlns="http://www.w3.org/2000/svg">
                <path d="M12 7V12L15 14" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round"
                      strokeLinejoin="round"/>
                <circle cx="12" cy="12" r="8" stroke="currentColor" strokeWidth="1.5"/>
                </svg>
            </div>
        </div>
    </div>
}
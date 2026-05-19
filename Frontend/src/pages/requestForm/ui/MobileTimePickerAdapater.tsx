import {MobileTimePicker} from "@/shared/ui";

interface MobileTimePickerAdapterProps
{
    valueSeconds?: number | null | undefined;
    onChangeSeconds?: (s: number | null) => void;
    className?: string;
}

export function MobileTimePickerAdapter({valueSeconds, onChangeSeconds, className}: MobileTimePickerAdapterProps
) {
    const secondsToHHMM = (s: number | null | undefined) => {
        if (s == null) return null;
        const hh = String(Math.floor(s / 3600)).padStart(2, "0");
        const mm = String(Math.floor((s % 3600) / 60)).padStart(2, "0");
        return `${hh}:${mm}`;
    };

    return (
        <MobileTimePicker
            className={className}
            value={secondsToHHMM(valueSeconds)}
            onChange={(s) => {if(onChangeSeconds) onChangeSeconds(s)}}
        />
    );
}
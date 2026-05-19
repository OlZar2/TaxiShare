export type FiltersState = {
    startPlace: string | null;
    endPlace: string | null;
    startDateFromTs: number | null;
    startTimeFromTs: number | null;
    startDateToTs: number | null;
    startTimeToTs: number | null;

    setStartPlace: (v: string | null) => void;
    setEndPlace: (v: string | null) => void;
    setStartDateFromTs: (d: number | null) => void;
    setStartTimeFromTs: (t: number | null) => void;
    setStartDateToTs: (d: number | null) => void;
    setStartTimeToTs: (t: number | null) => void;

    reset: () => void;
};
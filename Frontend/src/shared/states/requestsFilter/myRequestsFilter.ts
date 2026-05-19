import { create } from 'zustand'
import type {FiltersState} from "@/shared/states/requestsFilter/types.ts";


export const useMyRequestsFiltersStore = create<FiltersState>((set) => ({
    startPlace: null,
    endPlace: null,
    startDateFromTs: null,
    startTimeFromTs: null,
    startDateToTs: null,
    startTimeToTs: null,

    setStartPlace: (v) => set({ startPlace: v }),
    setEndPlace: (v) => set({ endPlace: v }),
    setStartDateFromTs: (d) => set({ startDateFromTs: d }),
    setStartTimeFromTs: (t) => set({ startTimeFromTs: t }),
    setStartDateToTs: (d) => set({ startDateToTs: d }),
    setStartTimeToTs: (t) => set({ startTimeToTs: t }),

    reset: () => set({
        startPlace: null,
        endPlace: null,
        startDateFromTs: null,
        startTimeFromTs: null,
        startDateToTs: null,
        startTimeToTs: null,
    }),
}));
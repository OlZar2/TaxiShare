import {createContext, useContext} from "react";
import type {SimpleItem} from "@/shared/models";

interface ListsContextType {
    places: SimpleItem[];
}

export const ListsContext = createContext<ListsContextType>({
    places: []
});

export const useLists = () => useContext(ListsContext);
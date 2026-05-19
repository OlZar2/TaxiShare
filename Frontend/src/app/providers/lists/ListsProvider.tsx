import React from "react";
import type {SimpleItem} from "@/shared/models";
import { ListsContext } from "@/shared/lists";

interface ListsProviderProps{
    children: React.ReactNode,
    places: SimpleItem[],
}

export function ListsProvider({children, places}: ListsProviderProps){
    return (
    <ListsContext.Provider value={{places}}>
      {children}
    </ListsContext.Provider>
  );
}
import type {LngLat} from "@yandex/ymaps3-types";

export const loopLineString = (coordinates: LngLat[]): LngLat[] => {
    return [...coordinates, coordinates[0]];
};
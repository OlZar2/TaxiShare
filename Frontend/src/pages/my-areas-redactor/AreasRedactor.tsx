import {
    reactify,
    YMap,
    YMapDefaultFeaturesLayer,
    YMapDefaultSchemeLayer, YMapListener,
} from "../../../lib/ymaps.ts";
import * as turf from "@turf/turf";
import {
    GeometryEditor,
    type GeometryEditorGeometry,
} from "@/pages/my-areas-redactor/my-geometry-editor.tsx";
import {
    useCallback, useEffect,
    useState,
} from "react";
import type {
    BehaviorType,
    LngLat,
    YMapLocationRequest,
} from "@yandex/ymaps3-types";
import type { Polygon as GeoJSONPolygon, Position } from "geojson";
import {Button, Input, Select} from "antd";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {fetchAreas, fetchUpdateAreas} from "@/pages/my-areas-redactor/api/client.ts";
import styles from './AreasRedactor.module.scss'
import {useNotification} from "@/shared/notifications";

export const LOCATION: YMapLocationRequest = {
    center: [92.852581, 56.010543],
    zoom: 12,
};

export const BEHAVIORS: BehaviorType[] = ["drag", "scrollZoom", "pinchZoom"];

const PALETTE = [
    "#FF6B6B", "#4D96FF", "#6BCB77", "#F5B700", "#B980F0",
    "#FF8E72", "#00C2A8", "#D66EFF", "#FFCD29", "#2BB0ED"
];

function makeInitialPolygon(): GeometryEditorGeometry {
    return turf.polygon([
        [
            [92.760997, 56.006341],
            [92.766982, 56.009774],
            [92.775060, 56.007172],
            [92.766530, 56.002786],
            [92.762922, 56.002897],
            [92.760997, 56.006341],
        ],
    ]).geometry as GeometryEditorGeometry;
}

function mapAreaToPolygon(area: AreaData) {
    const ring: [number, number][] = area.coordinates.map(c => [
        c.longitude,
        c.latitude,
    ]);

    return turf.polygon([ring.reverse()]).geometry as GeometryEditorGeometry;
}

type AreaItem = {
    serverId?: string;
    mapId: string;
    title: string;
    geometry: GeometryEditorGeometry;
    color: string;
    isGeometryChanged?: boolean;
    isTitleChanged?: boolean;
    isNew?: boolean;
};

function nextColor(idx: number) {
    return PALETTE[idx % PALETTE.length];
}

function uid() {
    return Math.random().toString(36).slice(2, 9);
}

function mapAreaItemToUpdateDate(areaItem: AreaItem): UpdateAreaData{
    const cords = extractDisplayCoords(areaItem.geometry);
    return {
        id: areaItem.serverId,
        title: areaItem.title,
        coordinates: cords.map(([lng, lat]) => {
            return {
                latitude: lat,
                longitude: lng
            }}
        ).reverse()
    }
}

function toPosition(p: LngLat): Position {
    if (Array.isArray(p)) {
        const [lng, lat] = p;
        return [lng!, lat!];
    }
    const lng = (p as any).lng ?? (p as any).lon;
    const { lat } = p as any;
    return [lng as number, lat as number];
}

function closeRing(ring: Position[]): Position[] {
    if (ring.length === 0) return ring;
    const [fLng, fLat] = ring[0];
    const [lLng, lLat] = ring[ring.length - 1];
    if (fLng === lLng && fLat === lLat) return ring;
    return [...ring, ring[0]];
}

function yandexPolygonToGeoJSON(poly: { type: "Polygon"; coordinates: LngLat[][] }): GeoJSONPolygon {
    const rings = poly.coordinates.map((r) => closeRing(r.map(toPosition)));
    return { type: "Polygon", coordinates: rings };
}

function extractDisplayCoords(geom: GeometryEditorGeometry): LngLat[] {
    if (geom.type === "Polygon") {
        const ring = geom.coordinates[0] ?? [];
        if (ring.length > 1) {
            const [aLng, aLat] = ring[0];
            const [bLng, bLat] = ring[ring.length - 1];
            if (aLng === bLng && aLat === bLat) {
                return ring;
            }
        }
        return ring;
    }
    return geom.coordinates;
}

export function AreasRedactor() {
    const queryClient = useQueryClient();
    const { isPending, isError, data: areas } = useQuery({
        queryKey: ['areas'],
        queryFn: async () : Promise<AreaItem[]> => {
            const areas = await fetchAreas();
            return areas.map((area, index) => ({
                ...area,
                mapId: area.id,
                serverId: area.id,
                geometry: mapAreaToPolygon(area),
                color: nextColor(index)
            }));
        },
    });
    const updateAreasMutations = useMutation({
        mutationFn: (payload: UpdateAreaData[]) => fetchUpdateAreas(payload),
        onSuccess: onUpdateSuccess,
    });
    const { showSuccess } = useNotification();

    async function onUpdateSuccess(){
        await queryClient.invalidateQueries({
            queryKey: ['areas'],
        });
    }

    const [selectedId, setSelectedId] = useState<string | null>(null);

    useEffect(() => {
        if (areas == null) {
            if (selectedId !== null) {
                setSelectedId(null);
            }
            return;
        }

        const exists = areas.some(a => a.mapId === selectedId);
        if (!exists) {
            setSelectedId(areas[0].mapId);
        }
    }, [areas, selectedId]);

    const selected = areas?.find(a => a.mapId === selectedId) ?? null;

    const onChangeGeometry = useCallback(
        (id: string, geometry: GeometryEditorGeometry) => {
            queryClient.setQueryData<AreaItem[]>(['areas'], (prev = []) =>
                prev.map(a => (a.mapId === id ? { ...a, geometry } : a))
            );
        },
        [queryClient]
    );

    const onRenameSelected = useCallback(
        (name: string) => {
            if (!selectedId) return;

            queryClient.setQueryData<AreaItem[]>(['areas'], (prev = []) =>
                prev.map(a => (a.mapId === selectedId ? { ...a, title: name } : a))
            );
        },
        [queryClient, selectedId]
    );

    const addArea = useCallback(() => {
        const newId = uid();

        queryClient.setQueryData<AreaItem[]>(['areas'], (prev = []) => {
            const newArea: AreaItem = {
                mapId: newId,
                title: `Area ${prev.length + 1}`,
                geometry: makeInitialPolygon(),
                color: nextColor(prev.length),
            };

            return [...prev, newArea];
        });

        setSelectedId(newId);
    }, [queryClient, setSelectedId]);

    const deleteSelected = useCallback(() => {
        if (!selectedId) return;

        const newAreas =
            queryClient.setQueryData<AreaItem[]>(['areas'], (prev = []) =>
                prev.filter(a => a.mapId !== selectedId)
            ) ?? [];

        setSelectedId(newAreas[0]?.mapId ?? null);
    }, [queryClient, selectedId, setSelectedId]);

    const handleMapClick = useCallback(
        (_object: any, event: { coordinates?: LngLat } | undefined) => {
            if (!areas || !event?.coordinates) return;

            const point = turf.point(toPosition(event.coordinates));

            const hit = areas.find(a => {
                if (a.geometry.type !== "Polygon") return false;

                const gjPoly = yandexPolygonToGeoJSON({
                    type: "Polygon",
                    coordinates: a.geometry.coordinates as LngLat[][],
                });

                return turf.booleanPointInPolygon(point, gjPoly as any);
            });

            if (hit) {
                setSelectedId(hit.mapId);
            }
        },
        [areas, setSelectedId]
    );

    if (isPending) {
        return <div className={styles.skeletonCard}></div>
    }

    if (isError) {
        return <span>Error</span>
    }

    return (
        <>
            <div className={styles.mapControls}>
                Выберите область:<Select
                    options={areas?.map(a => {
                        return {
                            value: a.mapId,
                            label: a.title
                        }
                    })}
                    value={selectedId ?? ""}
                    onChange={(e) => setSelectedId(e || null)}
                    style={{ width: 180 }}
                />
                <Button
                    color="red"
                    variant="solid"
                    onClick={deleteSelected}
                    disabled={!selectedId}
                >Удалить</Button>
            </div>
            <div className={styles.mapControls}>
                Переименовать: <Input
                    placeholder="Название зоны…"
                    value={selected?.title ?? ""}
                    onChange={(e) => onRenameSelected(e.target.value)}
                    disabled={!selected}
                    style={{ width: 180 }}
                />
            </div>
            <div className={styles.mapControls}>
                <Button color="green" variant="solid" onClick={addArea}>Добавить область</Button>
                <Button
                    color="green"
                    variant="solid"
                    onClick={() => {
                        const currentAreas = areas ?? [];
                        const payload = currentAreas.map(a => mapAreaItemToUpdateDate(a));
                        showSuccess("Успех", "Изменения областей сохранены");
                        updateAreasMutations.mutate(payload);
                    }}
                >
                    Сохранить
                </Button>
            </div>
            <div className="map" style={{ height: 600, margin: '10px auto' }}>
                <YMap
                    behaviors={BEHAVIORS}
                    location={reactify.useDefault(LOCATION)}
                    showScaleInCopyrights
                >
                    <YMapListener onClick={handleMapClick} />
                    <YMapDefaultFeaturesLayer />
                    <YMapDefaultSchemeLayer />

                    {areas.map((a) => (
                        <GeometryEditor
                            key={a.mapId}
                            featureIdPrefix={`AREA_${a.mapId}`}
                            geometry={a.geometry}
                            editMode={a.mapId === selectedId}
                            onChange={(g) => onChangeGeometry(a.mapId, g)}
                            strokeColor={a.color}
                            fillColor={a.color}
                            zIndexBoost={a.mapId === selectedId ? 1000 : 0}
                        />
                    ))}
                </YMap>
            </div>
        </>
    );
}

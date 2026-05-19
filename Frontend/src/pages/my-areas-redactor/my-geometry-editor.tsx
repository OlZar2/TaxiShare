import {YMapFeature, YMapListener, YMapMarker} from "../../../lib/ymaps.ts";
import {
    type ComponentPropsWithoutRef,
    type ElementRef,
    forwardRef,
    useCallback,
    useMemo,
    useRef,
    useState,
} from "react";
import type {
    DomEventHandler,
    DrawingStyle,
    LineStringGeometry,
    LngLat,
    PolygonGeometry,
    YMapMarkerEventHandler,
    YMapMarkerProps,
} from "@yandex/ymaps3-types";
import * as turf from "@turf/turf";
import { loopLineString } from "@/pages/my-areas-redactor/common.ts";

type GeometryEditorPoint = {
    coordinates: LngLat;
    key: string;
};

type MarkerRef = ElementRef<typeof YMapMarker>;
type MarkerProps = ComponentPropsWithoutRef<typeof YMapMarker>;

const Z_INDEX_BASE = 2600;
const Z_INDEX_POLYGON = Z_INDEX_BASE;
const Z_INDEX_LINE = Z_INDEX_BASE + 0.1;
const Z_INDEX_PREVIEW_MARKERS = -1;
const Z_INDEX_MARKERS = Z_INDEX_BASE + 0.3;

export const DEFAULT_FEATURE_LINE_STYLE: DrawingStyle = {
    stroke: [{ width: 4, color: "#74ACFC", opacity: 0.8 }],
    simplificationRate: 0,
};

export const DEFAULT_FEATURE_POLYGON_STYLE: DrawingStyle = {
    fill: "#74ACFC",
    fillOpacity: 0.14,
    stroke: [{ width: 4, color: "#74ACFC", opacity: 0.8 }],
    simplificationRate: 0,
};

export type GeometryEditorGeometry = LineStringGeometry | PolygonGeometry;

export type GeometryEditorProps = {
    featureIdPrefix: string;
    geometry: GeometryEditorGeometry;
    editMode?: boolean;
    onChange?: (geometry: GeometryEditorGeometry) => void | false;
    strokeColor?: string; // <- цвет линий/контуров
    fillColor?: string;
    zIndexBoost?: number;
};

export function GeometryEditor({
    featureIdPrefix,
    geometry,
    editMode = false,
    onChange,
    fillColor,
    strokeColor,
    zIndexBoost
    }: GeometryEditorProps) {
    const id = useRef(0);
    const keyOrder = useRef<string[]>([]);
    const keyCoordinates = useRef<Record<string, LngLat | undefined>>({});
    const previewMarkerRef = useRef<MarkerRef | null>(null);

    const [previewCoordinates, setPreviewCoordinates] = useState<LngLat>();
    const [previewSegmentIndex, setPreviewSegmentIndex] = useState<number>();
    const [previewPointDrag, setPreviewPointDrag] = useState(false);

    const LINE_FEATURE_ID = `${featureIdPrefix}_LINE`;
    const PREVIEW_MARKER_FEATURE_ID = `${featureIdPrefix}_PREVIEW_MARKER`;

    const createNewKey = () => (id.current++).toString();
    const closed = useMemo(() => geometry.type === "Polygon", [geometry]);

    const points = useMemo<GeometryEditorPoint[]>(() => {
        const coordinates: LngLat[] =
            geometry.type === "LineString"
                ? geometry.coordinates
                : geometry.coordinates[0].slice(0, -1);

        keyOrder.current.length = coordinates.length;

        return coordinates.map((coordinates, index) => {
            let key: string;
            if (keyOrder.current[index] !== undefined) {
                key = keyOrder.current[index];
            } else {
                key = createNewKey();
                keyOrder.current[index] = key;
            }
            keyCoordinates.current[key] = coordinates;
            return { key, coordinates };
        });
    }, [geometry]);

    const lineGeometry = useMemo<LineStringGeometry>(() => {
        const coordinates = points.map((p) => p.coordinates);
        return {
            type: "LineString",
            coordinates: closed ? loopLineString(coordinates) : coordinates,
        };
    }, [points, closed]);

    const polygonGeometry = useMemo<PolygonGeometry>(
        () => ({ type: "Polygon", coordinates: [points.map((p) => p.coordinates)] }),
        [points]
    );

    const updatePoint = () => {
        const positions = keyOrder.current
            .map((k) => keyCoordinates.current[k])
            .filter((v): v is LngLat => Boolean(v))
            .map(([lng, lat]) => [lng, lat]);

        const nextGeometry: GeometryEditorGeometry = closed
            // @ts-expect-error Turf coordinate type mismatch
            ? (turf.polygon([loopLineString(positions)]).geometry as PolygonGeometry)
            : (turf.lineString(positions).geometry as LineStringGeometry);

        onChange?.(nextGeometry);
    };

    const onMapMouseMove = useCallback<DomEventHandler>(
        (object, event) => {
            if (object === undefined) return;

            if (object.type === 'feature' && object.entity.id === LINE_FEATURE_ID) {
                setPreviewCoordinates(event.coordinates);
            }
            if (object.type === 'marker' && object.entity === previewMarkerRef.current && !previewPointDrag) {
                // @ts-expect-error Turf coordinate type mismatch
                const pointOnLineCoordinates = turf.nearestPointOnLine(lineGeometry, event.coordinates);
                setPreviewCoordinates(pointOnLineCoordinates.geometry.coordinates as LngLat);
                setPreviewSegmentIndex(pointOnLineCoordinates.properties.index);
            }
        },
        [lineGeometry, previewPointDrag]
    );

    // @ts-expect-error Turf coordinate type mismatch
    const onClickPreviewPoint = useCallback<YMapMarkerProps['onClick']>(
        (_, {coordinates}) => {
            const newKey = createNewKey();
            // @ts-expect-error Turf coordinate type mismatch
            keyOrder.current.splice(previewSegmentIndex + 1, 0, newKey);
            keyCoordinates.current[newKey] = coordinates;
            updatePoint();
        },
        [previewSegmentIndex]
    );

    const onDragMovePreviewPoint = useCallback<YMapMarkerEventHandler>(
        (coordinates) => {
            // @ts-expect-error Turf coordinate type mismatch
            const key = keyOrder.current[previewSegmentIndex + 1];
            keyCoordinates.current[key] = coordinates;
            setPreviewCoordinates(coordinates);
            updatePoint();
        },
        [previewSegmentIndex]
    );

    const onDragStartPreviewPoint = useCallback<YMapMarkerEventHandler>(
        (coordinates) => {
            const newKey = createNewKey();
            // @ts-expect-error Turf coordinate type mismatch
            keyOrder.current.splice(previewSegmentIndex + 1, 0, newKey);
            keyCoordinates.current[newKey] = coordinates;

            setPreviewPointDrag(true);
            updatePoint();
        },
        [previewSegmentIndex]
    );

    const onDragEndPreviewPoint = useCallback<YMapMarkerEventHandler>(() => {
        setPreviewPointDrag(false);
    }, []);

    const onDragMovePolygonFeature = useCallback((geometryCoordinates: LngLat[][]) => {
        // @ts-expect-error Turf coordinate type mismatch
        const {geometry} = turf.polygon([loopLineString(geometryCoordinates[0])]);
        onChange?.(geometry as GeometryEditorGeometry);
    }, []);

    const renderPoints = useMemo(
        () =>
            points.map((point, index) => {
                const onDragMove = (coordinates: LngLat) => {
                    keyCoordinates.current[point.key] = coordinates;
                    updatePoint();
                };

                const onDoubleClick = () => {
                    if (!editMode) return;
                    keyCoordinates.current[point.key] = undefined;
                    keyOrder.current.splice(index, 1);
                    updatePoint();
                };

                return { onDragMove, onDoubleClick, ...point };
            }),
        [points, editMode]
    );

    return (
        <>
            {editMode && <YMapListener onMouseMove={onMapMouseMove} />}
            <YMapFeature
                id={LINE_FEATURE_ID}
                geometry={lineGeometry}
                style={{
                    ...DEFAULT_FEATURE_LINE_STYLE,
                    cursor: editMode ? "pointer" : "auto",
                    stroke: [{ width: 4, color: strokeColor ?? "#74ACFC", opacity: 0.8 }],
                    zIndex: Z_INDEX_LINE + (zIndexBoost ?? 0),
                }}
            />

            {closed && (
                <YMapFeature
                    geometry={polygonGeometry}
                    style={{
                        ...DEFAULT_FEATURE_POLYGON_STYLE,
                        cursor: editMode ? "grab" : "auto",
                        fill: fillColor ?? "#74ACFC",
                        stroke: [{ width: 4, color: strokeColor ?? "#74ACFC", opacity: 0.8 }],
                        zIndex: Z_INDEX_POLYGON + (zIndexBoost ?? 0),
                    }}
                    draggable={editMode}
                    // @ts-expect-error Turf coordinate type mismatch
                    onDragMove={onDragMovePolygonFeature}
                />
            )}

            {editMode &&
                renderPoints.map((point) => (
                    // @ts-expect-error Turf coordinate type mismatch
                    <GeometryEditorMarker key={point.key} draggable={editMode} {...point} />
                ))}

            {/* Превью-точка на сегменте */}
            {editMode && previewCoordinates && (
                <GeometryEditorPreviewMarker
                    coordinates={previewCoordinates}
                    draggable={editMode}
                    onClick={onClickPreviewPoint}
                    onDragMove={onDragMovePreviewPoint}
                    onDragStart={onDragStartPreviewPoint}
                    onDragEnd={onDragEndPreviewPoint}
                    ref={previewMarkerRef}
                    id={PREVIEW_MARKER_FEATURE_ID}
                />
            )}
        </>
    );
}

const GeometryEditorMarker = forwardRef<MarkerRef, MarkerProps>((props, ref) => {
    return (
        <YMapMarker {...props} zIndex={Z_INDEX_MARKERS} ref={ref}>
            <div className="geometry-editor-marker" />
        </YMapMarker>
    );
});

export const GeometryEditorPreviewMarker = forwardRef<MarkerRef, MarkerProps>(
    (props, ref) => {
        return (
            <YMapMarker
                {...props}
                zIndex={Z_INDEX_PREVIEW_MARKERS}
                ref={ref}
            >
                <div className="geometry-editor-marker preview" />
            </YMapMarker>
        );
    }
);

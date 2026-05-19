interface UpdateAreaData{
    id?: string;
    title?: string;
    coordinates?: CoordinateData[];
}

interface CoordinateData{
    latitude: number;
    longitude: number;
}

interface AreaData{
    id: string;
    title: string;
    coordinates: CoordinateData[];
}
export interface CreateRequestData{
    startPlaceId?: string;
    endPlaceId?: string;
    startCoordinates?: CoordinateData;
    endCoordinates?: CoordinateData;
    startDate: string;
    freeSeats: number;
    imageId: string | null;
    occupiedSeats?: number[] | null;
    requestType: number;
    driverPrice: number | null;
    isSeatsFeatureEnabled: boolean;
    isDriverSearchFeatureEnabled: boolean;
}

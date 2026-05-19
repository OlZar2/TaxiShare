export interface OrderMainListItem {
    id: string;
    startPlaceTitle?: string;
    endPlaceTitle?: string;
    startDate: string;
    freeSeats: number;
    leaderId: string;
    participantsId: string[];
    requestType: number;
    isDriverSearchFeatureEnabled: boolean;
    driverId?: string;
    candidatesIds: string[];
}

type RequestForRender = OrderMainListItem & {
    startPlaceTitle: string;
    endPlaceTitle: string;
    startDateTs: number;
    startTimeTs: number;
    startDateTimeTs: number;
    seatsLeft: number;
    formattedDate: string;
    isMineAsParticipant: boolean;
    isMineAsCandidate: boolean;
    isMineAsDriver: boolean;
    isActive?: boolean;
};
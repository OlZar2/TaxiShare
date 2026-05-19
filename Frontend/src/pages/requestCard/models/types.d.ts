import type {CarInfo} from "@/shared/auth/authContext.ts";

interface RequestCard{
    id: string;
    startPlaceTitle: string,
    endPlaceTitle: string,
    startDate: string,
    freeSeats: number,
    startCoordinate?: CoordinateData,
    endCoordinate?: CoordinateData,
    imagePath?: string
    isWithSeatsChose: boolean,
    occupiedSeatsByParticipants?: number[],
    occupiedSeatsByLeader?: number[],
    requestType: number,
    driverPrice?: number,
    driver?: Driver,
    isSeatsFeatureEnabled: boolean,
    isDriverSearchFeatureEnabled: boolean,
    driverCandidates?: RequestDriverCandidate[]
}

interface RequestDriverCandidate{
    id: string;
    car: CarInfo;
    firstName?: string;
    secondName?: string;
    price: number;
    rating?: number;
    isMe?: boolean,
}

interface CoordinateData{
    longitude: number;
    latitude: number;
}

export interface RequestCardWithParticipants extends RequestCard{
    leader: RequestParticipant,
    participants: RequestParticipant[],
}

interface RequestCardForRender extends RequestCardWithParticipants{
    isActive: boolean,
    participantsWithLeader: RequestParticipantForRender[]
}

export interface RequestParticipant {
    id: string;
    name: string,
    surname: string,
    vkLink?: string,
    tgLink?: string,
    avatarUrl?: string,
    carSeat?: number,
    rating?: number,
    rateByCurrentUser?: number,
}

export interface Driver extends RequestParticipant {
    carModel?: string,
    carBrand?: string,
}

interface RequestParticipantForRender extends RequestParticipant {
    isLeader: boolean,
}
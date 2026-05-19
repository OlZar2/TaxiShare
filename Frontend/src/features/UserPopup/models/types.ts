export interface UserCardInfo{
    id: string;
    name: string;
    surname?: string;
    avatarUrl: string
    car?: CarInfo;
    ratingAsDriver?: number;
    ridesAsDriver?: number;
    ratingAsPassenger?: number;
    ridesAsPassenger?: number;
}

interface CarInfo{
    id: string;
    model: string,
    brand: string
}
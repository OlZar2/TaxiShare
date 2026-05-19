export interface UpdateUserInfo{
    userId: string;
    name: string,
    surname?: string,
    carModelId?: string
}

export interface UpdateUserAvatar{
    userId: string;
    imageId: string | null;
}

export interface CarSuggestion{
    id: string;
    model: string;
    brand: string;
}

export interface CarOptionType{
    value: string;
    label: string;
}


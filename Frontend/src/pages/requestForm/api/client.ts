import {api} from "@/shared/api";
import type {CreateRequestData} from "@/pages/requestForm/models/types";
import axios from "axios";
import type {LngLat} from "@yandex/ymaps3-types";

export async function fetchCreateRequest(data: CreateRequestData){
    const response =  await api.post(`/request/`, data);
    return response.data;
}

export async function fetchUploadImage(file: File): Promise<string> {
    const formData = new FormData();
    formData.append('file', file);

    const response = await api.post('/image/upload', formData, {
        headers: {
            'Content-Type': 'multipart/form-data',
        },
        shouldRedirectWhen401: true,
    });

    return response.data;
}

const YANDEX_SUGGEST_API_KEY = import.meta.env.VITE_YANDEX_SUGGEST_API_KEY;
const YANDEX_GEOCODER_API_KEY = import.meta.env.VITE_YANDEX_GEOCODER_API_KEY;

const KRASNOYARSK_BBOX = "92.379749,55.867248~93.201982,56.304815";

export type YandexSuggestItem = {
    title: {
        text: string;
    };
    subtitle?: {
        text: string;
    };
    tags?: string[];
    distance?: {
        value: number;
        text: string;
    };
    uri?: string;
};

type YandexSuggestResponse = {
    results: YandexSuggestItem[];
};

type YandexGeocoderResponse = {
    response: {
        GeoObjectCollection: {
            featureMember: Array<{
                GeoObject: {
                    Point: {
                        pos: string;
                    };
                };
            }>;
        };
    };
};

export async function fetchAddressSuggestions(
    text: string,
    signal?: AbortSignal
): Promise<YandexSuggestItem[]> {
    const trimmed = text.trim();

    if (trimmed.length < 3) {
        return [];
    }

    const params = new URLSearchParams({
        apikey: YANDEX_SUGGEST_API_KEY,
        text: trimmed,
        format: "json",
        bbox: KRASNOYARSK_BBOX,
        strict_bounds: "1",
        attrs: "uri",
        results: "7"
    });

    const { data } = await axios.get<YandexSuggestResponse>(
        `https://suggest-maps.yandex.ru/v1/suggest?${params.toString()}`,
        { signal }
    );

    return data.results ?? [];
}

export async function fetchCoordsBySuggestionUri(
    uri: string,
    signal?: AbortSignal
): Promise<LngLat | null> {
    const params = new URLSearchParams({
        apikey: YANDEX_GEOCODER_API_KEY,
        uri,
        format: "json",
        rspn: "1",
        bbox: KRASNOYARSK_BBOX,
        results: "1"
    });

    const { data } = await axios.get<YandexGeocoderResponse>(
        `https://geocode-maps.yandex.ru/v1/?${params.toString()}`,
        { signal }
    );

    const first =
        data.response.GeoObjectCollection.featureMember[0]?.GeoObject;

    const pos = first?.Point?.pos;

    if (!pos) {
        return null;
    }

    const [longitude, latitude] = pos.split(" ").map(Number);

    if (!Number.isFinite(longitude) || !Number.isFinite(latitude)) {
        return null;
    }

    return [longitude, latitude];
}
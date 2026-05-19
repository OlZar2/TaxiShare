import {api} from "@/shared/api/client.ts";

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

export async function fetchRateParticipant(
    requestId: string,
    participantId: string,
    rate: number,
    comment?: string){
    const response = await api.post(`request/${requestId}/rate-participant/${participantId}`,
        {rate: rate, comment: comment});
    return response.data;
}
import {api} from "@/shared/api";
import type {RequestCard, RequestCardWithParticipants} from "@/pages/requestCard/models/types";

export async function fetchRequestCard(id: string): Promise<RequestCard>{
    const response = await api.get(`/request/${id}`, {
        shouldRedirectWhen404: true,
    });
    return response.data;
}

export async function fetchRequestCardWithParticipants(id: string): Promise<RequestCardWithParticipants>{
    const response = await api.get(`/request/${id}/with-participants/`, {
        shouldRedirectWhen404: true,
    });
    return response.data;
}

export async function fetchIsUserInRequest(requestId: string) : Promise<boolean>{
    const response = await api.get(`/request/${requestId}/is-in-request`, {
        shouldRedirectWhen404: true,
        shouldRedirectWhen401: false
    });
    return response.data;
}

export async function fetchJoinRequest(requestId: string, carSeat?: number){
    const response = await api.post(`/request/${requestId}/join`, {carSeat});
    return response.data;
}

export async function fetchJoinRequestAsCandidate(requestId: string, price: number){
    const response = await api.post(`/request/${requestId}/join-as-candidate`, {price});
    return response.data;
}

export async function fetchDeleteParticipant(requestId: string, participantId: string){
    const response = await api.post(`/request/${requestId}/remove/${participantId}`);
    return response.data;
}

export async function fetchIsInCandidatesAsync(requestId: string) : Promise<boolean>{
    const response = await api.get(`request/${requestId}/is-in-candidates`, {
        shouldRedirectWhen404: true,
        shouldRedirectWhen401: false
    });
    return response.data;
}

export async function fetchChoseParticipant(requestId: string, candidateId: string){
    const response = await api.post(`request/${requestId}/chose-candidate/${candidateId}`);
    return response.data;
}

export async function fetchDeleteCandidate(requestId: string, candidateId: string){
    const response = await api.delete(`request/${requestId}/candidate/${candidateId}`);
    return response.data;
}
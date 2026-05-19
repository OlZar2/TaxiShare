import {api} from "@/shared/api";
import type {PublicKeyResponse, WebPushSubscriptionData} from "@/features/WebPush/model/types.ts";
import type {UnsubscribeWebPushRequestModel} from "@/app/providers/requiredAuth/models/types.ts";

export async function fetchCreateWebPushSubscription(data: WebPushSubscriptionData){
   const response = await api.post(`/push/subscribe`, data);
   return response.data;
}

export async function fetchPublicKey() : Promise<PublicKeyResponse>{
    const response = await api.get(`/push/public-key`);
    return response.data;
}

export async function unsubscribeWebPush(data: UnsubscribeWebPushRequestModel){
    const response =  await api.post(`/push/unsubscribe`, data);
    return response.data;
}
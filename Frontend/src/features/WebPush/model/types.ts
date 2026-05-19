export interface WebPushSubscriptionData{
    endpoint: string;
    p256dh: string;
    auth: string;
}

export type PushStatus = 'unsupported' | 'denied' | 'notSubscribed' | 'subscribed' | 'loading';

export interface PushStatusWithSubscription{
    status: PushStatus;
    subscription?: PushSubscription;
}

export interface PublicKeyResponse{
    publicKey: string;
}
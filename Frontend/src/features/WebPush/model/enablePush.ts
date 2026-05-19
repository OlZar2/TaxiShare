import type { PushStatusWithSubscription } from "@/features/WebPush/model/types.ts";
import {fetchCreateWebPushSubscription} from "@/features/WebPush";
import {fetchPublicKey} from "@/features/WebPush/api/webPushApi.ts";

function toBase64(u8arr: ArrayBuffer | null | undefined) {
    if(u8arr == null) return null;
    return btoa(String.fromCharCode(...new Uint8Array(u8arr)));
}

export async function enablePush() {
  if (!("serviceWorker" in navigator)) throw new Error("No SW support");
  if (!("PushManager" in window)) throw new Error("No Push support");

  const perm = await Notification.requestPermission();
  if (perm !== "granted") return { ok: false, reason: "denied" };

  await navigator.serviceWorker.register("/push-sw.js");
  const reg = await navigator.serviceWorker.ready.then();

  const publicKeyResponse = await fetchPublicKey();

  console.log(window.isSecureContext)
  console.log(location.origin)
    const key = urlBase64ToUint8Array(publicKeyResponse.publicKey)
    console.log(key.byteLength);
  const subscription = await reg.pushManager.subscribe({
    userVisibleOnly: true,
    applicationServerKey: urlBase64ToUint8Array(publicKeyResponse.publicKey),
  });

    const p256dh = toBase64(subscription?.getKey("p256dh"));
    const auth = toBase64(subscription?.getKey("auth"));
    if(subscription && p256dh && auth) {
        await fetchCreateWebPushSubscription({
            endpoint: subscription.endpoint,
            p256dh: p256dh,
            auth: auth});
    }

  return { ok: true };
}

function urlBase64ToUint8Array(base64String: string) {
    const padding = "=".repeat((4 - (base64String.length % 4)) % 4);
    const base64 = (base64String + padding).replace(/-/g, "+").replace(/_/g, "/");
    const rawData = atob(base64);
    const output = new Uint8Array(rawData.length);
    for (let i = 0; i < rawData.length; i++) output[i] = rawData.charCodeAt(i);
    return output;
}

export async function getPushStatus() : Promise<PushStatusWithSubscription> {
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) {
        return { status: 'unsupported' };
    }

    if (Notification.permission === 'denied') {
        return { status: 'denied' };
    }

    const reg = await navigator.serviceWorker.getRegistration();
    if (!reg) return { status: 'notSubscribed' };

    const sub = await reg.pushManager.getSubscription();
    if (!sub) return { status: 'notSubscribed' };

    return { status: 'subscribed', subscription: sub };
}
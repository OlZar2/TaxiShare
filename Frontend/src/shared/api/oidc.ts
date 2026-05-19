import { UserManager } from "oidc-client-ts";

export const oidc = new UserManager({
  authority: import.meta.env.VITE_AUTH_API!,
  client_id: "spa",
  redirect_uri: import.meta.env.VITE_REDIRECT_URI,
  response_type: "code",
  scope: "openid ts-api offline_access",
 
  fetchRequestCredentials: "include",
});

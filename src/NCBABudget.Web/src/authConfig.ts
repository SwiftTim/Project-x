import { Configuration, PopupRequest } from '@azure/msal-browser'

/** MSAL configuration — replace placeholders with real Azure AD values */
export const msalConfig: Configuration = {
  auth: {
    clientId: import.meta.env.VITE_AZURE_CLIENT_ID ?? 'YOUR_CLIENT_ID',
    authority: `https://login.microsoftonline.com/${import.meta.env.VITE_AZURE_TENANT_ID ?? 'YOUR_TENANT_ID'}`,
    redirectUri: window.location.origin,
  },
  cache: {
    cacheLocation: 'sessionStorage',
    storeAuthStateInCookie: false,
  },
}

/** Scopes for the initial login request */
export const loginRequest: PopupRequest = {
  scopes: [
    'openid',
    'profile',
    'email',
    `api://${import.meta.env.VITE_AZURE_CLIENT_ID ?? 'YOUR_CLIENT_ID'}/Budget.Read`,
  ],
}

/** Scopes for silent token acquisition */
export const tokenRequest = {
  scopes: [
    `api://${import.meta.env.VITE_AZURE_CLIENT_ID ?? 'YOUR_CLIENT_ID'}/Budget.Read`,
  ],
}

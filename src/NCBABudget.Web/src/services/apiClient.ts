import axios, { AxiosError, InternalAxiosRequestConfig } from 'axios'
import { useAuthContext } from '@/context/AuthContext'

/** Standalone token getter — set by AuthProvider at boot */
let _getToken: (() => Promise<string>) | null = null

export function registerTokenGetter(fn: () => Promise<string>) {
  _getToken = fn
}

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api',
  headers: { 'Content-Type': 'application/json' },
})

// Request interceptor: attach Bearer token or controlled DevHeader identity
apiClient.interceptors.request.use(async (config: InternalAxiosRequestConfig) => {
  if (sessionStorage.getItem('ncba_demo_auth') === 'true') {
    const devEmail = sessionStorage.getItem('ncba_dev_email') ?? 'head.cs@ncbagroup.com'
    config.headers['X-Dev-User-Email'] = devEmail
    return config
  }
  if (_getToken) {
    try {
      const token = await _getToken()
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
    } catch {
      // token acquisition failed — request will likely 401
    }
  }
  return config
})

// Response interceptor: centralised error handling
apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response?.status === 401) {
      if (sessionStorage.getItem('ncba_demo_auth') !== 'true') {
        window.location.href = '/login'
      } else {
        console.warn('API returned 401 in Demo Mode — continuing with fallback data')
      }
    } else if (error.response?.status === 403) {
      console.error('Forbidden: insufficient permissions')
    } else if (error.response?.status && error.response.status >= 500) {
      console.error('Server error', error.response.data)
    }
    return Promise.reject(error)
  },
)

export default apiClient

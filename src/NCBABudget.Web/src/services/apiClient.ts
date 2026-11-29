import axios, { AxiosError, InternalAxiosRequestConfig } from 'axios'

/** Standalone token getter — set by AuthProvider at boot */
let _getToken: (() => Promise<string>) | null = null

export function registerTokenGetter(fn: () => Promise<string>) {
  _getToken = fn
}

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api',
  headers: { 'Content-Type': 'application/json' },
})

const isTestLoginAllowed =
  import.meta.env.DEV || import.meta.env.VITE_ENABLE_TEST_LOGIN === 'true'

// Request interceptor: attach Bearer token or controlled DevHeader identity
apiClient.interceptors.request.use(async (config: InternalAxiosRequestConfig) => {
  if (isTestLoginAllowed && sessionStorage.getItem('ncba_test_auth') === 'true') {
    const devEmail = sessionStorage.getItem('ncba_test_email')?.trim()
    if (devEmail) {
      config.headers['X-Dev-User-Email'] = devEmail
    }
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
      const inTestSession = isTestLoginAllowed && sessionStorage.getItem('ncba_test_auth') === 'true'
      if (!inTestSession && window.location.pathname !== '/login') {
        window.location.href = '/login'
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

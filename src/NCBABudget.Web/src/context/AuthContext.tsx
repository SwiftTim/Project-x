import { createContext, useContext, useState, useEffect, useCallback, ReactNode } from 'react'
import { useMsal, useIsAuthenticated } from '@azure/msal-react'
import { AccountInfo, InteractionRequiredAuthError } from '@azure/msal-browser'
import { loginRequest, tokenRequest } from '@/authConfig'

export interface AuthUser {
  objectId: string
  name: string
  email: string
  roles: string[]
}

interface AuthContextValue {
  user: AuthUser | null
  isAuthenticated: boolean
  isLoading: boolean
  login: () => Promise<void>
  logout: () => void
  getToken: () => Promise<string>
  hasRole: (role: string) => boolean
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const { instance, accounts } = useMsal()
  const isAuthenticated = useIsAuthenticated()
  const [user, setUser] = useState<AuthUser | null>(null)
  const [isLoading, setIsLoading] = useState(true)

  useEffect(() => {
    if (accounts.length > 0) {
      const account: AccountInfo = accounts[0]
      setUser({
        objectId: account.localAccountId,
        name: account.name ?? '',
        email: account.username,
        roles: (account.idTokenClaims as { roles?: string[] })?.roles ?? [],
      })
    } else {
      setUser(null)
    }
    setIsLoading(false)
  }, [accounts])

  const login = useCallback(async () => {
    setIsLoading(true)
    try {
      await instance.loginPopup(loginRequest)
    } finally {
      setIsLoading(false)
    }
  }, [instance])

  const logout = useCallback(() => {
    instance.logoutPopup({ postLogoutRedirectUri: window.location.origin })
  }, [instance])

  const getToken = useCallback(async (): Promise<string> => {
    if (accounts.length === 0) throw new Error('No authenticated account')
    try {
      const response = await instance.acquireTokenSilent({
        ...tokenRequest,
        account: accounts[0],
      })
      return response.accessToken
    } catch (error) {
      if (error instanceof InteractionRequiredAuthError) {
        const response = await instance.acquireTokenPopup(tokenRequest)
        return response.accessToken
      }
      throw error
    }
  }, [instance, accounts])

  const hasRole = useCallback(
    (role: string) => user?.roles.includes(role) ?? false,
    [user],
  )

  return (
    <AuthContext.Provider value={{ user, isAuthenticated, isLoading, login, logout, getToken, hasRole }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuthContext(): AuthContextValue {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuthContext must be used inside <AuthProvider>')
  return ctx
}

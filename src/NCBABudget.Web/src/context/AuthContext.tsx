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

const DEMO_AUTH_KEY = 'ncba_demo_auth'

const DEMO_USER: AuthUser = {
  objectId: 'demo-user-001',
  name: 'NCBA Demo User',
  email: 'demo.user@ncbagroup.com',
  roles: ['Admin', 'GroupDirector', 'HeadOfCS', 'FinanceReviewer', 'DepartmentHead', 'Preparer'],
}

interface AuthContextValue {
  user: AuthUser | null
  isAuthenticated: boolean
  isDemoMode: boolean
  isLoading: boolean
  login: () => Promise<void>
  enterDemoMode: () => void
  logout: () => void
  getToken: () => Promise<string>
  hasRole: (role: string) => boolean
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const { instance, accounts } = useMsal()
  const msalAuthenticated = useIsAuthenticated()
  const [isDemoMode, setIsDemoMode] = useState<boolean>(
    () => sessionStorage.getItem(DEMO_AUTH_KEY) === 'true',
  )
  const [user, setUser] = useState<AuthUser | null>(null)
  const [isLoading, setIsLoading] = useState(true)

  const isAuthenticated = msalAuthenticated || isDemoMode

  useEffect(() => {
    if (accounts.length > 0) {
      const account: AccountInfo = accounts[0]
      setUser({
        objectId: account.localAccountId,
        name: account.name ?? '',
        email: account.username,
        roles: (account.idTokenClaims as { roles?: string[] })?.roles ?? [],
      })
    } else if (isDemoMode) {
      setUser(DEMO_USER)
    } else {
      setUser(null)
    }
    setIsLoading(false)
  }, [accounts, isDemoMode])

  const login = useCallback(async () => {
    setIsLoading(true)
    try {
      await instance.loginPopup(loginRequest)
    } finally {
      setIsLoading(false)
    }
  }, [instance])

  const enterDemoMode = useCallback(() => {
    sessionStorage.setItem(DEMO_AUTH_KEY, 'true')
    setIsDemoMode(true)
    setUser(DEMO_USER)
  }, [])

  const logout = useCallback(() => {
    if (isDemoMode) {
      sessionStorage.removeItem(DEMO_AUTH_KEY)
      setIsDemoMode(false)
      setUser(null)
      return
    }
    instance.logoutPopup({ postLogoutRedirectUri: window.location.origin })
  }, [instance, isDemoMode])

  const getToken = useCallback(async (): Promise<string> => {
    if (isDemoMode) return ''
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
  }, [instance, accounts, isDemoMode])

  const hasRole = useCallback(
    (role: string) => user?.roles.includes(role) ?? false,
    [user],
  )

  return (
    <AuthContext.Provider
      value={{ user, isAuthenticated, isDemoMode, isLoading, login, enterDemoMode, logout, getToken, hasRole }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuthContext(): AuthContextValue {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuthContext must be used inside <AuthProvider>')
  return ctx
}

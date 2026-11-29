import { createContext, useContext, useState, useEffect, useCallback, ReactNode } from 'react'
import { useMsal, useIsAuthenticated } from '@azure/msal-react'
import { AccountInfo, InteractionRequiredAuthError } from '@azure/msal-browser'
import { loginRequest, tokenRequest } from '@/authConfig'

export type AppRoleName =
  | 'HeadOfCommercialServices'
  | 'CommercialServicesOfficer'
  | 'DepartmentHead'
  | 'DepartmentalRepresentative'
  | 'GroupDirector'
  | 'SystemAdministrator'

export interface AuthUser {
  objectId: string
  name: string
  email: string
  roles: string[]
  departmentId?: number
  departmentName?: string
}

const DEMO_AUTH_KEY = 'ncba_demo_auth'
const DEMO_EMAIL_KEY = 'ncba_dev_email'

export const DEMO_PERSONAS: AuthUser[] = [
  {
    objectId: 'oid-head-cs',
    name: 'Head of Commercial Services',
    email: 'head.cs@ncbagroup.com',
    roles: ['HeadOfCommercialServices'],
  },
  {
    objectId: 'oid-cs-1',
    name: 'Commercial Officer 1',
    email: 'cs.officer1@ncbagroup.com',
    roles: ['CommercialServicesOfficer'],
  },
  {
    objectId: 'oid-head-apps',
    name: 'Kevin Njuguna (Dept Head)',
    email: 'kevin.njuguna@ncbagroup.com',
    roles: ['DepartmentHead'],
    departmentId: 1,
    departmentName: 'Applications',
  },
  {
    objectId: 'oid-rep-apps-1',
    name: 'Applications Rep 1',
    email: 'apps.rep1@ncbagroup.com',
    roles: ['DepartmentalRepresentative'],
    departmentId: 1,
    departmentName: 'Applications',
  },
  {
    objectId: 'oid-group-dir',
    name: 'Group Director Technology',
    email: 'group.director@ncbagroup.com',
    roles: ['GroupDirector'],
  },
  {
    objectId: 'oid-sys-admin',
    name: 'System Administrator',
    email: 'sysadmin@ncbagroup.com',
    roles: ['SystemAdministrator'],
  },
]

function resolveStoredDemoUser(): AuthUser {
  const email = sessionStorage.getItem(DEMO_EMAIL_KEY)
  return DEMO_PERSONAS.find((p) => p.email === email) ?? DEMO_PERSONAS[0]
}

interface AuthContextValue {
  user: AuthUser | null
  isAuthenticated: boolean
  isDemoMode: boolean
  isLoading: boolean
  login: () => Promise<void>
  enterDemoMode: (email?: string) => void
  switchDemoPersona: (email: string) => void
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
      setUser(resolveStoredDemoUser())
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

  const enterDemoMode = useCallback((email?: string) => {
    const target = DEMO_PERSONAS.find((p) => p.email === email) ?? DEMO_PERSONAS[0]
    sessionStorage.setItem(DEMO_AUTH_KEY, 'true')
    sessionStorage.setItem(DEMO_EMAIL_KEY, target.email)
    setIsDemoMode(true)
    setUser(target)
  }, [])

  const switchDemoPersona = useCallback((email: string) => {
    const target = DEMO_PERSONAS.find((p) => p.email === email) ?? DEMO_PERSONAS[0]
    sessionStorage.setItem(DEMO_EMAIL_KEY, target.email)
    setUser(target)
  }, [])

  const logout = useCallback(() => {
    if (isDemoMode) {
      sessionStorage.removeItem(DEMO_AUTH_KEY)
      sessionStorage.removeItem(DEMO_EMAIL_KEY)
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
      value={{ user, isAuthenticated, isDemoMode, isLoading, login, enterDemoMode, switchDemoPersona, logout, getToken, hasRole }}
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

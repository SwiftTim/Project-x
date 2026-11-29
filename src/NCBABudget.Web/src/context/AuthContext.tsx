import { createContext, useContext, useState, useEffect, useCallback, ReactNode } from 'react'
import { useMsal, useIsAuthenticated } from '@azure/msal-react'
import { AccountInfo, InteractionRequiredAuthError } from '@azure/msal-browser'
import { loginRequest, tokenRequest } from '@/authConfig'
import apiClient from '@/services/apiClient'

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

export interface TestAccountDefinition {
  objectId: string
  name: string
  email: string
  role: AppRoleName
  roleLabel: string
  departmentId?: number
  departmentName?: string
}

export const TEST_AUTH_PASSWORD = 'Test@2028'
const TEST_AUTH_KEY = 'ncba_test_auth'
const TEST_EMAIL_KEY = 'ncba_test_email'

export const isTestLoginEnabled: boolean =
  import.meta.env.DEV || import.meta.env.VITE_ENABLE_TEST_LOGIN === 'true'

export const isEntraConfigured: boolean = Boolean(
  import.meta.env.VITE_AZURE_CLIENT_ID &&
  !import.meta.env.VITE_AZURE_CLIENT_ID.includes('your-client-id') &&
  !import.meta.env.VITE_AZURE_CLIENT_ID.includes('YOUR_CLIENT_ID') &&
  import.meta.env.VITE_AZURE_TENANT_ID &&
  !import.meta.env.VITE_AZURE_TENANT_ID.includes('your-tenant-id') &&
  !import.meta.env.VITE_AZURE_TENANT_ID.includes('YOUR_TENANT_ID')
)

export const TEST_ACCOUNTS: TestAccountDefinition[] = [
  {
    objectId: 'oid-test-head-cs',
    name: 'Head of Commercial Services',
    email: 'head.cs@ncba-test.local',
    role: 'HeadOfCommercialServices',
    roleLabel: 'Head of Commercial Services',
  },
  {
    objectId: 'oid-test-preparer-1',
    name: 'Commercial Services Officer 1',
    email: 'preparer1@ncba-test.local',
    role: 'CommercialServicesOfficer',
    roleLabel: 'Commercial Services Officer',
  },
  {
    objectId: 'oid-test-preparer-2',
    name: 'Commercial Services Officer 2',
    email: 'preparer2@ncba-test.local',
    role: 'CommercialServicesOfficer',
    roleLabel: 'Commercial Services Officer',
  },
  {
    objectId: 'oid-test-head-apps',
    name: 'Applications Department Head',
    email: 'head.apps@ncba-test.local',
    role: 'DepartmentHead',
    roleLabel: 'Department Head',
    departmentId: 1,
    departmentName: 'Applications',
  },
  {
    objectId: 'oid-test-delegate-apps',
    name: 'Applications Representative',
    email: 'delegate.apps@ncba-test.local',
    role: 'DepartmentalRepresentative',
    roleLabel: 'Departmental Representative',
    departmentId: 1,
    departmentName: 'Applications',
  },
  {
    objectId: 'oid-test-head-infra',
    name: 'Infrastructure Department Head',
    email: 'head.infra@ncba-test.local',
    role: 'DepartmentHead',
    roleLabel: 'Department Head',
    departmentId: 12,
    departmentName: 'Infrastructure',
  },
  {
    objectId: 'oid-test-group-dir',
    name: 'Group Director',
    email: 'group.director@ncba-test.local',
    role: 'GroupDirector',
    roleLabel: 'Group Director',
  },
  {
    objectId: 'oid-test-sysadmin',
    name: 'System Administrator',
    email: 'sysadmin@ncba-test.local',
    role: 'SystemAdministrator',
    roleLabel: 'System Administrator',
  },
]

function toAuthUser(account: TestAccountDefinition): AuthUser {
  return {
    objectId: account.objectId,
    name: account.name,
    email: account.email,
    roles: [account.role],
    departmentId: account.departmentId,
    departmentName: account.departmentName,
  }
}

function resolveStoredTestUser(): AuthUser | null {
  if (!isTestLoginEnabled) return null
  if (sessionStorage.getItem(TEST_AUTH_KEY) !== 'true') return null
  const email = sessionStorage.getItem(TEST_EMAIL_KEY)?.trim().toLowerCase()
  if (!email) return null
  const found = TEST_ACCOUNTS.find((a) => a.email.toLowerCase() === email)
  return found ? toAuthUser(found) : null
}

interface AuthContextValue {
  user: AuthUser | null
  isAuthenticated: boolean
  isTestSession: boolean
  isTestLoginEnabled: boolean
  isLoading: boolean
  login: () => Promise<void>
  loginWithPassword: (email: string, password: string) => Promise<{ ok: boolean; error?: string }>
  logout: () => void
  getToken: () => Promise<string>
  hasRole: (role: string) => boolean
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const { instance, accounts } = useMsal()
  const msalAuthenticated = useIsAuthenticated()
  const [isTestSession, setIsTestSession] = useState<boolean>(
    () => isTestLoginEnabled && sessionStorage.getItem(TEST_AUTH_KEY) === 'true' && Boolean(sessionStorage.getItem(TEST_EMAIL_KEY)),
  )
  const [user, setUser] = useState<AuthUser | null>(() => resolveStoredTestUser())
  const [isLoading, setIsLoading] = useState(true)

  const isAuthenticated = msalAuthenticated || (isTestLoginEnabled && isTestSession && user !== null)

  const hydrateFromBackend = useCallback(async (fallbackUser: AuthUser) => {
    try {
      const res = await apiClient.get<{
        userId: number
        email: string
        displayName: string
        roles: string[]
        departments: Array<{ departmentId: number; departmentName: string; role: string }>
      }>('/identity/me')
      const profile = res.data
      if (profile && profile.email) {
        const primaryDept = profile.departments?.[0]
        setUser({
          objectId: fallbackUser.objectId,
          name: profile.displayName || fallbackUser.name,
          email: profile.email,
          roles: profile.roles?.length ? profile.roles : fallbackUser.roles,
          departmentId: primaryDept?.departmentId ?? fallbackUser.departmentId,
          departmentName: primaryDept?.departmentName ?? fallbackUser.departmentName,
        })
      }
    } catch {
      // Backend offline or unauthenticated; retain verified test-account metadata
    }
  }, [])

  useEffect(() => {
    if (accounts.length > 0) {
      const account: AccountInfo = accounts[0]
      const msalUser: AuthUser = {
        objectId: account.localAccountId,
        name: account.name ?? '',
        email: account.username,
        roles: (account.idTokenClaims as { roles?: string[] })?.roles ?? [],
      }
      setUser(msalUser)
      void hydrateFromBackend(msalUser)
    } else if (isTestSession && isTestLoginEnabled) {
      const stored = resolveStoredTestUser()
      if (stored) {
        setUser(stored)
        void hydrateFromBackend(stored)
      } else {
        sessionStorage.removeItem(TEST_AUTH_KEY)
        sessionStorage.removeItem(TEST_EMAIL_KEY)
        setIsTestSession(false)
        setUser(null)
      }
    } else {
      setUser(null)
    }
    setIsLoading(false)
  }, [accounts, isTestSession, hydrateFromBackend])

  const login = useCallback(async () => {
    setIsLoading(true)
    try {
      await instance.loginPopup(loginRequest)
    } finally {
      setIsLoading(false)
    }
  }, [instance])

  const loginWithPassword = useCallback(
    async (emailInput: string, passwordInput: string): Promise<{ ok: boolean; error?: string }> => {
      if (!isTestLoginEnabled) {
        return { ok: false, error: 'Test login is disabled in this environment.' }
      }

      const normalizedEmail = emailInput.trim().toLowerCase()
      if (!normalizedEmail || !passwordInput) {
        return { ok: false, error: 'Email and password are required.' }
      }

      const matched = TEST_ACCOUNTS.find((a) => a.email.toLowerCase() === normalizedEmail)
      if (!matched || passwordInput !== TEST_AUTH_PASSWORD) {
        return { ok: false, error: 'Invalid test email or password.' }
      }

      const authUser = toAuthUser(matched)
      sessionStorage.setItem(TEST_AUTH_KEY, 'true')
      sessionStorage.setItem(TEST_EMAIL_KEY, matched.email)
      setIsTestSession(true)
      setUser(authUser)
      await hydrateFromBackend(authUser)
      return { ok: true }
    },
    [hydrateFromBackend],
  )

  const logout = useCallback(() => {
    sessionStorage.removeItem(TEST_AUTH_KEY)
    sessionStorage.removeItem(TEST_EMAIL_KEY)
    // Clear legacy demo keys if any lingered from prior sessions
    sessionStorage.removeItem('ncba_demo_auth')
    sessionStorage.removeItem('ncba_dev_email')

    if (isTestSession || accounts.length === 0) {
      setIsTestSession(false)
      setUser(null)
      return
    }

    setUser(null)
    void instance.logoutPopup({ postLogoutRedirectUri: `${window.location.origin}/login` })
  }, [instance, isTestSession, accounts.length])

  const getToken = useCallback(async (): Promise<string> => {
    if (isTestSession) return ''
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
  }, [instance, accounts, isTestSession])

  const hasRole = useCallback(
    (role: string) => user?.roles.includes(role) ?? false,
    [user],
  )

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated,
        isTestSession,
        isTestLoginEnabled,
        isLoading,
        login,
        loginWithPassword,
        logout,
        getToken,
        hasRole,
      }}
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

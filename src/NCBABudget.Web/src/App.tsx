import { lazy, Suspense, useState, FormEvent } from 'react'
import { Routes, Route, Navigate, useNavigate } from 'react-router-dom'
import { Button, Input, Spinner, Badge } from '@fluentui/react-components'
import { ChevronDown20Regular, ChevronRight20Regular, LockClosed20Regular } from '@fluentui/react-icons'
import AppShell from '@/components/AppShell'
import {
  AuthProvider,
  useAuthContext,
  TEST_ACCOUNTS,
  TEST_AUTH_PASSWORD,
  isEntraConfigured,
} from '@/context/AuthContext'
import { CycleProvider } from '@/context/CycleContext'

// Lazy page imports
const CyclesPage            = lazy(() => import('@/pages/CyclesPage'))
const CycleDetailPage       = lazy(() => import('@/pages/CycleDetailPage'))
const VendorRegisterPage    = lazy(() => import('@/pages/VendorRegisterPage'))
const CostLinesPage         = lazy(() => import('@/pages/CostLinesPage'))
const FinanceWorkbenchPage  = lazy(() => import('@/pages/FinanceWorkbenchPage'))
const DepartmentPage        = lazy(() => import('@/pages/DepartmentPage'))
const ProposalsPage         = lazy(() => import('@/pages/ProposalsPage'))
const ScenariosPage         = lazy(() => import('@/pages/ScenariosPage'))
const AuditPage             = lazy(() => import('@/pages/AuditPage'))
const TeamManagementPage    = lazy(() => import('@/pages/TeamManagementPage'))
const VendorEntryPage       = lazy(() => import('@/pages/VendorEntryPage'))

// Role Portal Pages
const HeadDashboard            = lazy(() => import('@/pages/portals/HeadDashboard'))
const PreparerWorkspace        = lazy(() => import('@/pages/portals/PreparerWorkspace'))
const CommercialServicesPortal = lazy(() => import('@/pages/portals/CommercialServicesPortal'))
const DepartmentPortal         = lazy(() => import('@/pages/portals/DepartmentPortal'))
const GroupDirectorPortal      = lazy(() => import('@/pages/portals/GroupDirectorPortal'))
const AdminPortal              = lazy(() => import('@/pages/portals/AdminPortal'))

function RequireAuth({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuthContext()
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />
  }
  return <>{children}</>
}

function RoleBasedDashboard() {
  const { user } = useAuthContext()
  const roles = user?.roles ?? []

  if (roles.includes('HeadOfCommercialServices')) {
    return <HeadDashboard />
  }
  if (roles.includes('CommercialServicesOfficer')) {
    return <PreparerWorkspace />
  }
  if (roles.includes('DepartmentHead') || roles.includes('DepartmentalRepresentative')) {
    return <DepartmentPortal />
  }
  if (roles.includes('GroupDirector')) {
    return <GroupDirectorPortal />
  }
  if (roles.includes('SystemAdministrator')) {
    return <AdminPortal />
  }
  return (
    <div style={{ padding: 32, background: '#FFFFFF', borderRadius: 12, border: '1px solid #EDEBE9', maxWidth: 560, margin: '40px auto', textAlign: 'center' }}>
      <h2 style={{ color: '#242424', marginBottom: 8 }}>Access Denied</h2>
      <p style={{ color: '#616161', fontSize: 14 }}>
        Your account does not have an assigned OPEX Budget role. Contact your System Administrator or Head of Commercial Services.
      </p>
    </div>
  )
}

function LoginPage() {
  const { isAuthenticated } = useAuthContext()
  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />
  }
  return (
    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', minHeight: '100vh', padding: 20, background: 'linear-gradient(135deg, #F5EEF8 0%, #EFE2F7 45%, #FDECF7 100%)' }}>
      <div style={{ background: '#FFFFFF', borderRadius: 16, padding: 36, maxWidth: 480, width: '100%', border: '1px solid #EDEBE9', boxShadow: '0 8px 32px rgba(116, 39, 116, 0.12)' }}>
        <div style={{ textAlign: 'center', marginBottom: 24 }}>
          <div style={{ width: 52, height: 52, borderRadius: 12, background: 'linear-gradient(135deg, #742774 0%, #A4267C 100%)', color: '#FFFFFF', display: 'inline-flex', alignItems: 'center', justifyContent: 'center', fontWeight: 700, fontSize: 22, marginBottom: 16, boxShadow: '0 4px 12px rgba(116, 39, 116, 0.25)' }}>
            P
          </div>
          <h2 style={{ color: '#242424', margin: '0 0 6px', fontWeight: 600 }}>NCBA OPEX Budget Management</h2>
          <p style={{ color: '#616161', margin: 0, fontSize: 13.5 }}>
            Sign in with your NCBA corporate account
          </p>
        </div>
        <SignInForm />
      </div>
    </div>
  )
}

function SignInForm() {
  const { login, loginWithPassword, isTestLoginEnabled } = useAuthContext()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errorMsg, setErrorMsg] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [showAccounts, setShowAccounts] = useState(false)

  const handleTestSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setErrorMsg(null)
    setSubmitting(true)
    try {
      const result = await loginWithPassword(email, password)
      if (!result.ok) {
        setErrorMsg(result.error ?? 'Invalid credentials.')
        return
      }
      navigate('/dashboard', { replace: true })
    } finally {
      setSubmitting(false)
    }
  }

  const handleSelectAccount = (accountEmail: string) => {
    setEmail(accountEmail)
    setPassword(TEST_AUTH_PASSWORD)
    setErrorMsg(null)
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
      <Button
        appearance={isEntraConfigured ? 'primary' : 'outline'}
        disabled={!isEntraConfigured}
        onClick={() => void login()}
        title={isEntraConfigured ? 'Sign in with Microsoft Entra ID' : 'Microsoft Entra ID SSO requires Azure AD configuration'}
        style={{ width: '100%', padding: '10px 16px' }}
      >
        {isEntraConfigured
          ? 'Sign in with Microsoft'
          : 'Sign in with Microsoft (Azure AD not configured)'}
      </Button>

      {isTestLoginEnabled && (
        <>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
            <div style={{ flex: 1, height: 1, backgroundColor: '#EDEBE9' }} />
            <Badge appearance="tint" color="warning">Test Environment Sign-In</Badge>
            <div style={{ flex: 1, height: 1, backgroundColor: '#EDEBE9' }} />
          </div>

          <form onSubmit={handleTestSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
              <label htmlFor="test-email" style={{ fontSize: 12, fontWeight: 600, color: '#424242' }}>
                Test Email
              </label>
              <Input
                id="test-email"
                type="email"
                placeholder="e.g. head.cs@ncba-test.local"
                value={email}
                onChange={(_, d) => setEmail(d.value)}
                required
              />
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
              <label htmlFor="test-password" style={{ fontSize: 12, fontWeight: 600, color: '#424242' }}>
                Password
              </label>
              <Input
                id="test-password"
                type="password"
                placeholder="Enter test password"
                value={password}
                onChange={(_, d) => setPassword(d.value)}
                contentBefore={<LockClosed20Regular style={{ color: '#616161' }} />}
                required
              />
            </div>

            {errorMsg && (
              <div
                role="alert"
                style={{
                  backgroundColor: '#FDE7E9',
                  color: '#A80000',
                  border: '1px solid #F1BBBC',
                  borderRadius: 6,
                  padding: '8px 12px',
                  fontSize: 12.5,
                  fontWeight: 500,
                }}
              >
                {errorMsg}
              </div>
            )}

            <Button
              type="submit"
              appearance="primary"
              disabled={submitting}
              style={{
                width: '100%',
                background: 'linear-gradient(90deg, #742774 0%, #A4267C 100%)',
                border: 'none',
                padding: '10px 16px',
              }}
            >
              {submitting ? 'Signing in…' : 'Sign In (Test Environment)'}
            </Button>
          </form>

          <div style={{ border: '1px solid #EDEBE9', borderRadius: 8, backgroundColor: '#FAF9F8' }}>
            <button
              type="button"
              onClick={() => setShowAccounts((v) => !v)}
              style={{
                width: '100%',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'space-between',
                padding: '10px 12px',
                background: 'transparent',
                border: 'none',
                cursor: 'pointer',
                fontSize: 12.5,
                fontWeight: 600,
                color: '#742774',
              }}
            >
              <span>Test Account Reference List ({TEST_ACCOUNTS.length})</span>
              {showAccounts ? <ChevronDown20Regular /> : <ChevronRight20Regular />}
            </button>

            {showAccounts && (
              <div style={{ borderTop: '1px solid #EDEBE9', padding: 8, display: 'flex', flexDirection: 'column', gap: 4, maxHeight: 220, overflowY: 'auto' }}>
                {TEST_ACCOUNTS.map((acc) => (
                  <button
                    key={acc.email}
                    type="button"
                    onClick={() => handleSelectAccount(acc.email)}
                    style={{
                      display: 'flex',
                      justifyContent: 'space-between',
                      alignItems: 'center',
                      padding: '6px 10px',
                      borderRadius: 6,
                      border: '1px solid #EDEBE9',
                      backgroundColor: email.trim().toLowerCase() === acc.email ? '#F4EBF7' : '#FFFFFF',
                      cursor: 'pointer',
                      textAlign: 'left',
                    }}
                  >
                    <div>
                      <div style={{ fontSize: 12, fontWeight: 600, color: '#242424' }}>{acc.name}</div>
                      <div style={{ fontSize: 11, color: '#616161' }}>{acc.email}</div>
                    </div>
                    <Badge size="small" appearance="tint" color="brand">{acc.roleLabel}</Badge>
                  </button>
                ))}
              </div>
            )}
          </div>
        </>
      )}
    </div>
  )
}

const SuspenseFallback = () => (
  <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '50vh' }}>
    <Spinner size="large" label="Loading portal…" />
  </div>
)

export default function App() {
  return (
    <AuthProvider>
      <CycleProvider>
        <Suspense fallback={<SuspenseFallback />}>
          <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route
              path="/"
              element={
                <RequireAuth>
                  <AppShell />
                </RequireAuth>
              }
            >
              <Route index element={<Navigate to="/dashboard" replace />} />
              <Route path="dashboard" element={<RoleBasedDashboard />} />
              <Route path="cycles" element={<CyclesPage />} />
              <Route path="cycles/:cycleId" element={<CycleDetailPage />} />
              <Route path="cycles/:cycleId/entry" element={<VendorEntryPage />} />
              <Route path="cycles/:cycleId/vendors" element={<VendorRegisterPage />} />
              <Route path="cycles/:cycleId/costlines" element={<CostLinesPage />} />
              <Route path="cycles/:cycleId/finance" element={<FinanceWorkbenchPage />} />
              <Route path="cycles/:cycleId/departments/:deptId" element={<DepartmentPage />} />
              <Route path="cycles/:cycleId/proposals" element={<ProposalsPage />} />
              <Route path="cycles/:cycleId/scenarios" element={<ScenariosPage />} />
              <Route path="cycles/:cycleId/audit" element={<AuditPage />} />
              <Route path="team" element={<TeamManagementPage />} />
              <Route path="admin" element={<AdminPortal />} />
            </Route>
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </Suspense>
      </CycleProvider>
    </AuthProvider>
  )
}

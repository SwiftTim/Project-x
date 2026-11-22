import { lazy, Suspense } from 'react'
import { Routes, Route, Navigate } from 'react-router-dom'
import { useIsAuthenticated } from '@azure/msal-react'
import { Spinner } from '@fluentui/react-components'
import AppShell from '@/components/AppShell'
import { AuthProvider } from '@/context/AuthContext'
import { CycleProvider } from '@/context/CycleContext'

// Lazy page imports
const DashboardPage      = lazy(() => import('@/pages/DashboardPage'))
const CyclesPage         = lazy(() => import('@/pages/CyclesPage'))
const CycleDetailPage    = lazy(() => import('@/pages/CycleDetailPage'))
const VendorRegisterPage = lazy(() => import('@/pages/VendorRegisterPage'))
const CostLinesPage      = lazy(() => import('@/pages/CostLinesPage'))
const FinanceWorkbenchPage = lazy(() => import('@/pages/FinanceWorkbenchPage'))
const DepartmentPage     = lazy(() => import('@/pages/DepartmentPage'))
const ProposalsPage      = lazy(() => import('@/pages/ProposalsPage'))
const ScenariosPage      = lazy(() => import('@/pages/ScenariosPage'))
const AuditPage          = lazy(() => import('@/pages/AuditPage'))
const AdminPage          = lazy(() => import('@/pages/AdminPage'))

function RequireAuth({ children }: { children: React.ReactNode }) {
  const isAuthenticated = useIsAuthenticated()
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />
  }
  return <>{children}</>
}

function LoginPage() {
  return (
    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', minHeight: '100vh', background: '#004C97' }}>
      <div style={{ background: 'white', borderRadius: 8, padding: 40, textAlign: 'center', maxWidth: 400 }}>
        <img src="/ncba-logo.svg" alt="NCBA" style={{ height: 60, marginBottom: 24 }} />
        <h2 style={{ color: '#004C97', marginBottom: 8 }}>NCBA Budget Planning Platform</h2>
        <p style={{ color: '#666', marginBottom: 24 }}>Sign in with your NCBA Microsoft account</p>
        <SignInButton />
      </div>
    </div>
  )
}

function SignInButton() {
  const { useAuthContext } = require('@/context/AuthContext')
  // eslint-disable-next-line react-hooks/rules-of-hooks
  const { login } = useAuthContext()
  return (
    <button
      onClick={login}
      style={{ background: '#004C97', color: 'white', border: 'none', borderRadius: 4, padding: '10px 24px', fontSize: 16, cursor: 'pointer' }}
    >
      Sign in with Microsoft
    </button>
  )
}

const SuspenseFallback = () => (
  <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '50vh' }}>
    <Spinner size="large" label="Loading…" />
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
              <Route path="dashboard" element={<DashboardPage />} />
              <Route path="cycles" element={<CyclesPage />} />
              <Route path="cycles/:cycleId" element={<CycleDetailPage />} />
              <Route path="cycles/:cycleId/vendors" element={<VendorRegisterPage />} />
              <Route path="cycles/:cycleId/costlines" element={<CostLinesPage />} />
              <Route path="cycles/:cycleId/finance" element={<FinanceWorkbenchPage />} />
              <Route path="cycles/:cycleId/departments/:deptId" element={<DepartmentPage />} />
              <Route path="cycles/:cycleId/proposals" element={<ProposalsPage />} />
              <Route path="cycles/:cycleId/scenarios" element={<ScenariosPage />} />
              <Route path="cycles/:cycleId/audit" element={<AuditPage />} />
              <Route path="admin" element={<AdminPage />} />
            </Route>
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </Suspense>
      </CycleProvider>
    </AuthProvider>
  )
}

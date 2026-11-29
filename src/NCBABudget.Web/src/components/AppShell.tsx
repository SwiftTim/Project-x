import React, { useState } from 'react'
import { Outlet, useNavigate, useLocation } from 'react-router-dom'
import {
  makeStyles,
  Avatar,
  Badge,
  Button,
  Caption1,
  Subtitle2,
  Tooltip
} from '@fluentui/react-components'
import {
  DataPie24Regular,
  Clock24Regular,
  BuildingBank24Regular,
  Money24Regular,
  DocumentCheckmark24Regular,
  PeopleTeam24Regular,
  Lightbulb24Regular,
  TargetArrow24Regular,
  History24Regular,
  Settings24Regular,
  SignOut24Regular,
  GridDots24Regular,
  Search20Regular,
  Globe20Regular,
  Navigation24Regular,
  PersonSwap24Regular
} from '@fluentui/react-icons'
import { useAuthContext, DEMO_PERSONAS } from '@/context/AuthContext'
import { useCycleContext } from '@/context/CycleContext'
import CountdownTimer from '@/components/shared/CountdownTimer'

const useStyles = makeStyles({
  shell: {
    display: 'flex',
    flexDirection: 'column',
    height: '100vh',
    width: '100vw',
    overflow: 'hidden',
    backgroundColor: '#FAF9F8'
  },
  topBar: {
    height: '48px',
    minHeight: '48px',
    backgroundColor: '#FFFFFF',
    borderBottom: '1px solid #EDEBE9',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    padding: '0 16px',
    zIndex: 20
  },
  topLeft: {
    display: 'flex',
    alignItems: 'center',
    gap: '12px'
  },
  appLogoBadge: {
    width: '26px',
    height: '26px',
    borderRadius: '6px',
    background: 'linear-gradient(135deg, #742774 0%, #A4267C 100%)',
    color: '#FFFFFF',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    fontWeight: 700,
    fontSize: '13px',
    boxShadow: '0 2px 4px rgba(116, 39, 116, 0.25)'
  },
  searchBox: {
    display: 'flex',
    alignItems: 'center',
    gap: '8px',
    backgroundColor: '#F5F5F5',
    border: '1px solid #E1DFDD',
    borderRadius: '6px',
    padding: '5px 12px',
    width: '280px',
    color: '#616161',
    fontSize: '13px'
  },
  topRight: {
    display: 'flex',
    alignItems: 'center',
    gap: '12px'
  },
  envPill: {
    display: 'flex',
    alignItems: 'center',
    gap: '8px',
    padding: '4px 10px',
    borderRadius: '6px',
    backgroundColor: '#FAF9F8',
    border: '1px solid #EDEBE9',
    fontSize: '12px',
    color: '#242424'
  },
  personaSelector: {
    display: 'flex',
    alignItems: 'center',
    gap: '6px',
    backgroundColor: '#F4EBF7',
    border: '1px solid #E5D1EC',
    borderRadius: '6px',
    padding: '2px 8px'
  },
  personaSelect: {
    background: 'transparent',
    border: 'none',
    color: '#742774',
    fontSize: '12px',
    fontWeight: 600,
    cursor: 'pointer',
    outline: 'none'
  },
  workspace: {
    display: 'flex',
    flex: 1,
    overflow: 'hidden'
  },
  sidebar: {
    width: '240px',
    backgroundColor: '#FAF9F8',
    borderRight: '1px solid #EDEBE9',
    color: '#242424',
    display: 'flex',
    flexDirection: 'column',
    zIndex: 10,
    transition: 'width 0.15s ease'
  },
  sidebarCollapsed: {
    width: '56px'
  },
  railHeader: {
    padding: '10px 12px 6px',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between'
  },
  cycleInfoCard: {
    margin: '6px 10px 10px',
    padding: '10px 12px',
    backgroundColor: '#FFFFFF',
    borderRadius: '8px',
    border: '1px solid #EDEBE9',
    borderLeft: '3px solid #742774',
    boxShadow: '0 1px 3px rgba(0, 0, 0, 0.04)'
  },
  navMenu: {
    flex: 1,
    overflowY: 'auto',
    padding: '4px 8px',
    display: 'flex',
    flexDirection: 'column',
    gap: '2px'
  },
  navItem: {
    position: 'relative',
    display: 'flex',
    alignItems: 'center',
    gap: '12px',
    padding: '9px 12px',
    borderRadius: '6px',
    color: '#424242',
    textDecoration: 'none',
    cursor: 'pointer',
    fontSize: '13.5px',
    fontWeight: 500,
    transition: 'background-color 0.15s ease, color 0.15s ease',
    ':hover': {
      backgroundColor: '#F3EDF7',
      color: '#242424'
    }
  },
  navItemActive: {
    backgroundColor: '#FFFFFF !important',
    color: '#742774 !important',
    fontWeight: 600,
    boxShadow: '0 1px 3px rgba(0, 0, 0, 0.06)',
    borderLeft: '3px solid #742774'
  },
  divider: {
    height: '1px',
    backgroundColor: '#EDEBE9',
    margin: '8px 10px'
  },
  userFooter: {
    padding: '12px 14px',
    borderTop: '1px solid #EDEBE9',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    backgroundColor: '#F5F4F3'
  },
  contentBody: {
    flex: 1,
    padding: '24px 28px',
    overflowY: 'auto',
    background: 'linear-gradient(135deg, #F5EEF8 0%, #FAF5FC 38%, #FDF4FA 72%, #F7F2FA 100%)'
  }
})

export default function AppShell() {
  const styles = useStyles()
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout, isDemoMode, switchDemoPersona } = useAuthContext()
  const { selectedCycleId, currentStage } = useCycleContext()
  const [collapsed, setCollapsed] = useState(false)

  const roles = user?.roles ?? []
  const isHeadCS = roles.includes('HeadOfCommercialServices')
  const isCSOfficer = roles.includes('CommercialServicesOfficer')
  const isDeptHead = roles.includes('DepartmentHead')
  const isDeptRep = roles.includes('DepartmentalRepresentative')
  const isGroupDirector = roles.includes('GroupDirector')
  const isSysAdmin = roles.includes('SystemAdministrator')

  const deptId = user?.departmentId ?? 1

  interface NavItem {
    label: string
    path: string
    icon: React.ReactNode
    badge?: string
  }

  // Filter navigation items based on assigned RBAC roles
  let primaryNav: NavItem[] = [
    { label: 'Overview Dashboard', path: '/dashboard', icon: <DataPie24Regular /> }
  ]

  if (isHeadCS || isCSOfficer) {
    primaryNav = [
      { label: 'Overview Dashboard', path: '/dashboard', icon: <DataPie24Regular /> },
      { label: 'Budget Cycles', path: '/cycles', icon: <Clock24Regular /> },
      { label: 'Vendor & Service Register', path: `/cycles/${selectedCycleId}/vendors`, icon: <BuildingBank24Regular /> },
      { label: 'Cost Planning & Tax', path: `/cycles/${selectedCycleId}/costlines`, icon: <Money24Regular /> },
      { label: 'Finance Workbench', path: `/cycles/${selectedCycleId}/finance`, icon: <DocumentCheckmark24Regular />, badge: 'Gate' },
      { label: 'Department Submissions', path: `/cycles/${selectedCycleId}/departments/${deptId}`, icon: <PeopleTeam24Regular /> },
      { label: 'New Proposals & ROI', path: `/cycles/${selectedCycleId}/proposals`, icon: <Lightbulb24Regular /> },
      { label: 'Challenge & Scenarios', path: `/cycles/${selectedCycleId}/scenarios`, icon: <TargetArrow24Regular /> }
    ]
  } else if (isDeptHead || isDeptRep) {
    primaryNav = [
      { label: 'Department Portal', path: '/dashboard', icon: <DataPie24Regular /> },
      { label: 'Department Submissions', path: `/cycles/${selectedCycleId}/departments/${deptId}`, icon: <PeopleTeam24Regular /> },
      { label: 'New Proposals & ROI', path: `/cycles/${selectedCycleId}/proposals`, icon: <Lightbulb24Regular /> },
      { label: 'Challenge & Scenarios', path: `/cycles/${selectedCycleId}/scenarios`, icon: <TargetArrow24Regular /> }
    ]
  } else if (isGroupDirector) {
    primaryNav = [
      { label: 'Executive Dashboard', path: '/dashboard', icon: <DataPie24Regular /> },
      { label: 'Budget Cycles', path: '/cycles', icon: <Clock24Regular /> },
      { label: 'Challenge & Scenarios', path: `/cycles/${selectedCycleId}/scenarios`, icon: <TargetArrow24Regular /> }
    ]
  } else if (isSysAdmin) {
    primaryNav = [
      { label: 'Governance & Admin', path: '/admin', icon: <Settings24Regular /> }
    ]
  }

  const governanceNav = []
  if (!isDeptRep) {
    governanceNav.push({ label: 'SIEM Audit Trail', path: `/cycles/${selectedCycleId}/audit`, icon: <History24Regular /> })
  }
  if (isSysAdmin || isHeadCS) {
    governanceNav.push({ label: 'Governance & Admin', path: '/admin', icon: <Settings24Regular /> })
  }

  const renderNavItem = (item: { label: string; path: string; icon: React.ReactNode; badge?: string }) => {
    const isActive = location.pathname === item.path || (item.path !== '/dashboard' && location.pathname.startsWith(item.path.split('?')[0]))
    return (
      <Tooltip key={item.path} content={item.label} relationship="label" positioning="after">
        <div
          className={`${styles.navItem} ${isActive ? styles.navItemActive : ''}`}
          onClick={() => navigate(item.path)}
        >
          <span style={{ display: 'flex', color: isActive ? '#742774' : '#616161' }}>{item.icon}</span>
          {!collapsed && (
            <>
              <span style={{ flex: 1, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                {item.label}
              </span>
              {item.badge && (
                <Badge size="small" appearance="tint" style={{ backgroundColor: '#F4EBF7', color: '#742774' }}>
                  {item.badge}
                </Badge>
              )}
            </>
          )}
        </div>
      </Tooltip>
    )
  }

  return (
    <div className={styles.shell}>
      {/* Power Apps Style Top Header Bar */}
      <header className={styles.topBar}>
        <div className={styles.topLeft}>
          <GridDots24Regular style={{ color: '#424242', cursor: 'pointer' }} />
          <div className={styles.appLogoBadge}>P</div>
          <Subtitle2 style={{ color: '#242424', fontWeight: 600 }}>NCBA Budget Platform</Subtitle2>

          {(isHeadCS || isCSOfficer) && (
            <div className={styles.searchBox} onClick={() => navigate(`/cycles/${selectedCycleId}/costlines`)} style={{ cursor: 'pointer', marginLeft: 16 }}>
              <Search20Regular style={{ color: '#742774' }} />
              <span>Search vendors, services, or cost lines...</span>
            </div>
          )}
        </div>

        <div className={styles.topRight}>
          {/* Persona Switcher for Development / Demo Mode */}
          {isDemoMode && (
            <div className={styles.personaSelector}>
              <PersonSwap24Regular style={{ color: '#742774', fontSize: 16 }} />
              <select
                className={styles.personaSelect}
                value={user?.email}
                onChange={e => {
                  switchDemoPersona(e.target.value)
                  navigate('/dashboard')
                }}
              >
                {DEMO_PERSONAS.map(p => (
                  <option key={p.email} value={p.email}>
                    {p.name} ({p.roles[0]})
                  </option>
                ))}
              </select>
            </div>
          )}

          <div className={styles.envPill}>
            <Globe20Regular style={{ color: '#616161' }} />
            <div style={{ display: 'flex', flexDirection: 'column', lineHeight: 1.15 }}>
              <span style={{ fontSize: 10, color: '#616161' }}>Environment</span>
              <span style={{ fontWeight: 600, fontSize: 12 }}>NCBA Group PLC (default)</span>
            </div>
          </div>

          <div style={{ display: 'flex', alignItems: 'center', gap: 6, backgroundColor: '#F4EBF7', padding: '4px 10px', borderRadius: '6px', border: '1px solid #E5D1EC' }}>
            <Clock24Regular style={{ color: '#742774', fontSize: 16 }} />
            <CountdownTimer />
          </div>

          {isDemoMode ? (
            <Badge appearance="tint" color="warning">Demo Preview</Badge>
          ) : (
            <Badge appearance="tint" color="success">Azure AD</Badge>
          )}

          {(isSysAdmin || isHeadCS) && (
            <Tooltip content="Governance & Admin" relationship="label">
              <Button appearance="subtle" size="small" icon={<Settings24Regular />} onClick={() => navigate('/admin')} />
            </Tooltip>
          )}

          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <span style={{ fontSize: 13, color: '#242424', fontWeight: 500 }}>{user?.name ?? 'NCBA User'}</span>
            <Avatar name={user?.name ?? 'NCBA User'} size={28} color="plum" />
          </div>
        </div>
      </header>

      {/* Main Body: Left Navigation Rail + Ambient Pastel Canvas */}
      <div className={styles.workspace}>
        <aside className={`${styles.sidebar} ${collapsed ? styles.sidebarCollapsed : ''}`}>
          <div className={styles.railHeader}>
            <Tooltip content={collapsed ? 'Expand navigation' : 'Collapse navigation'} relationship="label">
              <Button
                appearance="subtle"
                size="small"
                icon={<Navigation24Regular style={{ color: '#424242' }} />}
                onClick={() => setCollapsed(!collapsed)}
              />
            </Tooltip>
          </div>

          {!collapsed && (
            <div className={styles.cycleInfoCard}>
              <Caption1 style={{ color: '#616161', textTransform: 'uppercase', letterSpacing: '0.5px', fontSize: 10 }}>
                Active Planning Cycle
              </Caption1>
              <div style={{ fontWeight: 600, color: '#242424', fontSize: 13, marginTop: 2 }}>
                FY2027 OPEX Budget
              </div>
              <div style={{ marginTop: 6 }}>
                <Badge
                  appearance="tint"
                  size="small"
                  style={{ backgroundColor: '#F4EBF7', color: '#742774', fontWeight: 600 }}
                >
                  Stage {currentStage ?? 2}: Validation
                </Badge>
              </div>
            </div>
          )}

          <nav className={styles.navMenu}>
            {primaryNav.map(renderNavItem)}
            {governanceNav.length > 0 && (
              <>
                <div className={styles.divider} />
                {governanceNav.map(renderNavItem)}
              </>
            )}
          </nav>

          <div className={styles.userFooter}>
            {!collapsed && (
              <div style={{ display: 'flex', alignItems: 'center', gap: 8, overflow: 'hidden' }}>
                <Avatar name={user?.name ?? 'User'} size={28} color="plum" />
                <div style={{ display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
                  <span style={{ fontSize: 12.5, fontWeight: 600, color: '#242424', whiteSpace: 'nowrap', textOverflow: 'ellipsis', overflow: 'hidden' }}>
                    {user?.name ?? 'User'}
                  </span>
                  <span style={{ fontSize: 11, color: '#616161' }}>{user?.roles[0] ?? 'Role'}</span>
                </div>
              </div>
            )}
            <Tooltip content="Sign Out" relationship="label">
              <Button appearance="subtle" size="small" icon={<SignOut24Regular style={{ color: '#616161' }} />} onClick={logout} />
            </Tooltip>
          </div>
        </aside>

        <main className={styles.contentBody}>
          <Outlet />
        </main>
      </div>
    </div>
  )
}

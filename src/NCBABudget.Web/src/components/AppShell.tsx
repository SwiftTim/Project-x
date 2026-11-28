import React, { useState } from 'react'
import { Outlet, useNavigate, useLocation } from 'react-router-dom'
import {
  makeStyles,
  tokens,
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
  SignOut24Regular
} from '@fluentui/react-icons'
import { useAuthContext } from '@/context/AuthContext'
import { useCycleContext } from '@/context/CycleContext'
import CountdownTimer from '@/components/shared/CountdownTimer'

const useStyles = makeStyles({
  container: {
    display: 'flex',
    height: '100vh',
    width: '100vw',
    backgroundColor: '#F4F6F9',
    overflow: 'hidden'
  },
  sidebar: {
    width: '260px',
    backgroundColor: '#002B54', // Dark NCBA corporate navy
    color: '#ffffff',
    display: 'flex',
    flexDirection: 'column',
    boxShadow: '2px 0 8px rgba(0,0,0,0.15)',
    zIndex: 10
  },
  brandHeader: {
    padding: '20px 16px',
    borderBottom: '1px solid rgba(255,255,255,0.1)',
    display: 'flex',
    alignItems: 'center',
    gap: '12px'
  },
  logoIcon: {
    width: '36px',
    height: '36px',
    borderRadius: '6px',
    backgroundColor: '#E8B84B', // NCBA Gold
    color: '#002B54',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    fontWeight: 'bold',
    fontSize: '18px'
  },
  brandTitle: {
    display: 'flex',
    flexDirection: 'column'
  },
  cycleInfoCard: {
    margin: '12px 14px',
    padding: '10px 12px',
    backgroundColor: 'rgba(255,255,255,0.07)',
    borderRadius: '6px',
    borderLeft: '3px solid #E8B84B'
  },
  navMenu: {
    flex: 1,
    overflowY: 'auto',
    padding: '12px 8px',
    display: 'flex',
    flexDirection: 'column',
    gap: '4px'
  },
  navItem: {
    display: 'flex',
    alignItems: 'center',
    gap: '12px',
    padding: '10px 12px',
    borderRadius: '6px',
    color: '#DCE4EC',
    textDecoration: 'none',
    cursor: 'pointer',
    fontSize: '14px',
    fontWeight: 500,
    transition: 'all 0.2s ease',
    ':hover': {
      backgroundColor: 'rgba(255,255,255,0.1)',
      color: '#ffffff'
    }
  },
  navItemActive: {
    backgroundColor: '#004C97 !important',
    color: '#ffffff !important',
    fontWeight: '600'
  },
  userFooter: {
    padding: '14px 16px',
    borderTop: '1px solid rgba(255,255,255,0.1)',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    backgroundColor: 'rgba(0,0,0,0.15)'
  },
  mainContent: {
    flex: 1,
    display: 'flex',
    flexDirection: 'column',
    overflow: 'hidden'
  },
  topHeader: {
    height: '60px',
    backgroundColor: '#ffffff',
    borderBottom: '1px solid #E0E4E8',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    padding: '0 24px',
    boxShadow: '0 1px 3px rgba(0,0,0,0.05)'
  },
  contentBody: {
    flex: 1,
    padding: '24px',
    overflowY: 'auto'
  }
})

export default function AppShell() {
  const styles = useStyles()
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout, isDemoMode } = useAuthContext()
  const { selectedCycleId, currentStage } = useCycleContext()

  const navItems = [
    { label: 'Overview Dashboard', path: '/dashboard', icon: <DataPie24Regular /> },
    { label: 'Budget Cycles', path: '/cycles', icon: <Clock24Regular /> },
    { label: 'Vendor & Service Register', path: `/cycles/${selectedCycleId}/vendors`, icon: <BuildingBank24Regular /> },
    { label: 'Cost Planning & Tax', path: `/cycles/${selectedCycleId}/costlines`, icon: <Money24Regular /> },
    { label: 'Finance Workbench', path: `/cycles/${selectedCycleId}/finance`, icon: <DocumentCheckmark24Regular />, badge: 'Finance Gate' },
    { label: 'Department Submissions', path: `/cycles/${selectedCycleId}/departments/1`, icon: <PeopleTeam24Regular /> },
    { label: 'New Proposals & ROI', path: `/cycles/${selectedCycleId}/proposals`, icon: <Lightbulb24Regular /> },
    { label: 'Challenge & Scenarios', path: `/cycles/${selectedCycleId}/scenarios`, icon: <TargetArrow24Regular /> },
    { label: 'SIEM Audit Trail', path: `/cycles/${selectedCycleId}/audit`, icon: <History24Regular /> },
    { label: 'Governance & Admin', path: '/admin', icon: <Settings24Regular /> }
  ]

  return (
    <div className={styles.container}>
      {/* NCBA Branded Left Sidebar */}
      <aside className={styles.sidebar}>
        <div className={styles.brandHeader}>
          <div className={styles.logoIcon}>N</div>
          <div className={styles.brandTitle}>
            <Subtitle2 style={{ color: '#ffffff', fontWeight: 600 }}>NCBA Bank</Subtitle2>
            <Caption1 style={{ color: '#E8B84B' }}>OPEX Planning Platform</Caption1>
          </div>
        </div>

        {/* Active Cycle Status Card */}
        <div className={styles.cycleInfoCard}>
          <Caption1 style={{ color: '#A0B2C6', textTransform: 'uppercase', letterSpacing: '0.5px' }}>Active Planning Cycle</Caption1>
          <div style={{ fontWeight: 600, color: '#ffffff', marginTop: 2 }}>FY2027 OPEX Budget</div>
          <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginTop: 6 }}>
            <Badge appearance="filled" color="brand" style={{ backgroundColor: '#004C97' }}>
              Stage {currentStage ?? 2}: Validation
            </Badge>
          </div>
        </div>

        {/* Navigation Items */}
        <nav className={styles.navMenu}>
          {navItems.map((item) => {
            const isActive = location.pathname.startsWith(item.path.split('?')[0])
            return (
              <div
                key={item.path}
                className={`${styles.navItem} ${isActive ? styles.navItemActive : ''}`}
                onClick={() => navigate(item.path)}
              >
                {item.icon}
                <span style={{ flex: 1 }}>{item.label}</span>
                {item.badge && (
                  <Badge size="small" appearance="tint" color="warning">
                    {item.badge}
                  </Badge>
                )}
              </div>
            )
          })}
        </nav>

        {/* User Identity Footer */}
        <div className={styles.userFooter}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
            <Avatar name={user?.name ?? 'Admin User'} size={32} color="colorful" />
            <div style={{ display: 'flex', flexDirection: 'column' }}>
              <span style={{ fontSize: 13, fontWeight: 600, color: '#ffffff' }}>{user?.name ?? 'Head of CS'}</span>
              <span style={{ fontSize: 11, color: '#A0B2C6' }}>Commercial Services</span>
            </div>
          </div>
          <Tooltip content="Sign Out" relationship="label">
            <Button appearance="subtle" icon={<SignOut24Regular style={{ color: '#DCE4EC' }} />} onClick={logout} />
          </Tooltip>
        </div>
      </aside>

      {/* Main Workspace */}
      <div className={styles.mainContent}>
        {/* Top Header Bar */}
        <header className={styles.topHeader}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 16 }}>
            <Subtitle2 style={{ color: '#002B54' }}>Commercial Services • Technology & Operations Budget</Subtitle2>
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: 16 }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: 8, background: '#EFF6FC', padding: '6px 14px', borderRadius: '6px', border: '1px solid #C7E0F4' }}>
              <Clock24Regular style={{ color: '#004C97' }} />
              <CountdownTimer />
            </div>
            {isDemoMode ? (
              <Badge appearance="tint" color="warning">Demo Preview Mode (SSO Disabled)</Badge>
            ) : (
              <Badge appearance="tint" color="success">Azure AD Authenticated</Badge>
            )}
          </div>
        </header>

        {/* Page Content Body */}
        <main className={styles.contentBody}>
          <Outlet />
        </main>
      </div>
    </div>
  )
}

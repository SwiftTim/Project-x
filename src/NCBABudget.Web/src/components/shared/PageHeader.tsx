import { ReactNode } from 'react'
import { Text, tokens } from '@fluentui/react-components'

interface PageHeaderProps {
  title: string
  subtitle?: string
  actions?: ReactNode
  breadcrumb?: string
}

export function PageHeader({ title, subtitle, actions, breadcrumb }: PageHeaderProps) {
  return (
    <div style={{
      display: 'flex',
      alignItems: 'flex-start',
      justifyContent: 'space-between',
      paddingBottom: 16,
      marginBottom: 20,
      borderBottom: `2px solid ${tokens.colorBrandBackground}`,
    }}>
      <div>
        {breadcrumb && (
          <Text size={200} style={{ color: tokens.colorNeutralForeground3, display: 'block', marginBottom: 2 }}>
            {breadcrumb}
          </Text>
        )}
        <Text as="h1" size={700} weight="semibold" style={{ color: '#004C97', margin: 0 }}>
          {title}
        </Text>
        {subtitle && (
          <Text size={300} style={{ color: tokens.colorNeutralForeground2, marginTop: 4, display: 'block' }}>
            {subtitle}
          </Text>
        )}
      </div>
      {actions && <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>{actions}</div>}
    </div>
  )
}

export default PageHeader

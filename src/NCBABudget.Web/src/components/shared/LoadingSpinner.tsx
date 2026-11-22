import { Spinner } from '@fluentui/react-components'

interface LoadingSpinnerProps {
  label?: string
  size?: 'tiny' | 'extra-small' | 'small' | 'medium' | 'large' | 'extra-large' | 'huge'
  fullPage?: boolean
}

export function LoadingSpinner({ label = 'Loading…', size = 'large', fullPage = false }: LoadingSpinnerProps) {
  if (fullPage) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '60vh' }}>
        <Spinner size={size} label={label} />
      </div>
    )
  }
  return <Spinner size={size} label={label} />
}

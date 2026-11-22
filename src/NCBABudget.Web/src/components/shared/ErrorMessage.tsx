import { MessageBar, MessageBarBody, MessageBarTitle, Button } from '@fluentui/react-components'

interface ErrorMessageProps {
  title?: string
  message: string
  onRetry?: () => void
}

export function ErrorMessage({ title = 'Something went wrong', message, onRetry }: ErrorMessageProps) {
  return (
    <MessageBar intent="error" style={{ margin: '16px 0' }}>
      <MessageBarBody>
        <MessageBarTitle>{title}</MessageBarTitle>
        {message}
      </MessageBarBody>
      {onRetry && (
        <Button size="small" onClick={onRetry} style={{ marginLeft: 8 }}>
          Retry
        </Button>
      )}
    </MessageBar>
  )
}

import { useState, useEffect } from 'react'
import { Text, tokens } from '@fluentui/react-components'
import { ClockRegular } from '@fluentui/react-icons'
import dayjs from 'dayjs'
import duration from 'dayjs/plugin/duration'

dayjs.extend(duration)

interface CountdownTimerProps {
  deadline?: string | null
  label?: string
}

export function CountdownTimer({ deadline = '2026-11-30T17:00:00Z', label = 'Stage closes in' }: CountdownTimerProps) {
  const [remaining, setRemaining] = useState('')
  const [isUrgent, setIsUrgent] = useState(false)

  useEffect(() => {
    if (!deadline) return
    const tick = () => {
      const diff = dayjs(deadline).diff(dayjs())
      if (diff <= 0) {
        setRemaining('Closed')
        return
      }
      const d = dayjs.duration(diff)
      const days = Math.floor(d.asDays())
      const hrs  = d.hours()
      const mins = d.minutes()
      setIsUrgent(days < 1)
      setRemaining(days > 0 ? `${days}d ${hrs}h ${mins}m` : `${hrs}h ${mins}m ${d.seconds()}s`)
    }
    tick()
    const id = setInterval(tick, 1000)
    return () => clearInterval(id)
  }, [deadline])

  if (!deadline) return null

  return (
    <span style={{ display: 'inline-flex', alignItems: 'center', gap: 4, color: isUrgent ? tokens.colorPaletteRedForeground1 : tokens.colorNeutralForeground2 }}>
      <ClockRegular />
      <Text size={200} weight={isUrgent ? 'semibold' : 'regular'}>
        {label}: {remaining}
      </Text>
    </span>
  )
}

export default CountdownTimer

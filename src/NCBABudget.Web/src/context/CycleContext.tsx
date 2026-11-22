import { createContext, useContext, useState, useCallback, ReactNode } from 'react'

export interface CycleStub {
  id: string
  name: string
  year: number
  status: string
  currentStage: number
}

interface CycleContextValue {
  selectedCycleId: string | null
  setSelectedCycleId: (id: string | null) => void
  activeCycle: CycleStub | null
  setActiveCycle: (cycle: CycleStub | null) => void
  currentStage: number
  setCurrentStage: (stage: number) => void
}

const CycleContext = createContext<CycleContextValue | null>(null)

export function CycleProvider({ children }: { children: ReactNode }) {
  const [selectedCycleId, setSelectedCycleId] = useState<string | null>(null)
  const [activeCycle, setActiveCycle] = useState<CycleStub | null>(null)
  const [currentStage, setCurrentStage] = useState(0)

  const handleSetActiveCycle = useCallback((cycle: CycleStub | null) => {
    setActiveCycle(cycle)
    if (cycle) {
      setSelectedCycleId(cycle.id)
      setCurrentStage(cycle.currentStage)
    }
  }, [])

  return (
    <CycleContext.Provider
      value={{
        selectedCycleId,
        setSelectedCycleId,
        activeCycle,
        setActiveCycle: handleSetActiveCycle,
        currentStage,
        setCurrentStage,
      }}
    >
      {children}
    </CycleContext.Provider>
  )
}

export function useCycleContext(): CycleContextValue {
  const ctx = useContext(CycleContext)
  if (!ctx) throw new Error('useCycleContext must be used inside <CycleProvider>')
  return ctx
}

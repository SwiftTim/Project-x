import { useEffect, useState, useCallback } from 'react'
import { useParams, useSearchParams } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Badge,
  Button,
  Input,
  Textarea,
  Spinner,
  TabList,
  Tab,
  ProgressBar,
  Dialog,
  DialogSurface,
  DialogTitle,
  DialogBody,
  DialogActions,
  DialogContent,
} from '@fluentui/react-components'
import {
  BuildingBank24Regular,
  CheckmarkCircle24Regular,
  Lightbulb24Regular,
  LockClosed20Regular,
  Search20Regular,
  ArrowRight24Regular,
  Warning24Regular,
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useAuthContext } from '@/context/AuthContext'
import {
  entryService,
  EntryProgressDto,
  VendorQueueDto,
  VendorEntryDto,
  CostLineEntryDto,
  ProposalEntryDto,
} from '@/services/entryService'

interface LineDraft {
  useCustom: boolean
  customAmount: string
  justification: string
}

export default function VendorEntryPage() {
  const { cycleId = '1' } = useParams()
  const [searchParams, setSearchParams] = useSearchParams()
  const { user } = useAuthContext()
  const roles = user?.roles ?? []
  const isCommercialServices =
    roles.includes('HeadOfCommercialServices') || roles.includes('CommercialServicesOfficer')

  const initialTab = searchParams.get('tab') === 'proposals' ? 'proposals' : 'vendors'
  const [activeTab, setActiveTab] = useState<'vendors' | 'proposals'>(initialTab)

  const [progress, setProgress] = useState<EntryProgressDto | null>(null)
  const [vendorQueue, setVendorQueue] = useState<VendorQueueDto[]>([])
  const [search, setSearch] = useState('')
  const [selectedVendorId, setSelectedVendorId] = useState<number | null>(null)
  const [vendorEntry, setVendorEntry] = useState<VendorEntryDto | null>(null)
  const [proposals, setProposals] = useState<ProposalEntryDto[]>([])

  const [drafts, setDrafts] = useState<Record<number, LineDraft>>({})
  const [savingLineId, setSavingLineId] = useState<number | null>(null)
  const [loading, setLoading] = useState(true)
  const [errorMsg, setErrorMsg] = useState<string | null>(null)

  // Proposal resolution modal state
  const [activeProposal, setActiveProposal] = useState<ProposalEntryDto | null>(null)
  const [decision, setDecision] = useState<'Merged' | 'NewService' | 'NewVendor' | 'Returned'>('Merged')
  const [targetVendorId, setTargetVendorId] = useState('')
  const [targetVendorServiceId, setTargetVendorServiceId] = useState('')
  const [newVendorName, setNewVendorName] = useState('')
  const [newVendorCountry, setNewVendorCountry] = useState('KE')
  const [newServiceName, setNewServiceName] = useState('')
  const [resolutionNote, setResolutionNote] = useState('')
  const [resolvingProposal, setResolvingProposal] = useState(false)

  const loadOverview = useCallback(async () => {
    setLoading(true)
    setErrorMsg(null)
    try {
      const [prog, queue, openProps] = await Promise.all([
        entryService.getProgress(cycleId),
        entryService.getVendorQueue(cycleId, search || undefined),
        entryService.getOpenProposals(cycleId),
      ])
      setProgress(prog)
      setVendorQueue(queue)
      setProposals(openProps)

      if (queue.length > 0 && (selectedVendorId === null || !queue.some((v) => v.vendorId === selectedVendorId))) {
        const firstPending = queue.find((v) => v.confirmedLines < v.totalLines) ?? queue[0]
        setSelectedVendorId(firstPending.vendorId)
      }
    } catch (err: any) {
      setErrorMsg(err?.response?.data?.message ?? err?.message ?? 'Failed to load vendor entry workspace.')
    } finally {
      setLoading(false)
    }
  }, [cycleId, search, selectedVendorId])

  const loadVendorDetails = useCallback(async () => {
    if (!selectedVendorId) {
      setVendorEntry(null)
      return
    }
    try {
      const data = await entryService.getVendorLines(cycleId, selectedVendorId)
      setVendorEntry(data)
      setDrafts((prev) => {
        const next = { ...prev }
        for (const l of data.lines) {
          if (!next[l.id]) {
            next[l.id] = {
              useCustom: l.isCustom,
              customAmount: l.isCustom ? String(l.baseCost) : '',
              justification: l.lastAdjustmentJustification ?? '',
            }
          }
        }
        return next
      })
    } catch (err: any) {
      setErrorMsg(err?.response?.data?.message ?? 'Failed to load vendor cost lines.')
    }
  }, [cycleId, selectedVendorId])

  useEffect(() => {
    void loadOverview()
  }, [loadOverview])

  useEffect(() => {
    void loadVendorDetails()
  }, [loadVendorDetails])

  const handleTabSelect = (tab: 'vendors' | 'proposals') => {
    setActiveTab(tab)
    setSearchParams(tab === 'proposals' ? { tab: 'proposals' } : {})
  }

  const updateDraft = (lineId: number, patch: Partial<LineDraft>) => {
    setDrafts((prev) => ({
      ...prev,
      [lineId]: {
        ...(prev[lineId] ?? { useCustom: false, customAmount: '', justification: '' }),
        ...patch,
      },
    }))
  }

  const handleConfirmLine = async (line: CostLineEntryDto) => {
    const draft = drafts[line.id] ?? { useCustom: false, customAmount: '', justification: '' }
    if (savingLineId !== null) return

    setErrorMsg(null)
    setSavingLineId(line.id)
    try {
      const payload =
        draft.useCustom && !line.isProtected
          ? {
              customBaseNative: parseFloat(draft.customAmount),
              justification: draft.justification.trim(),
            }
          : {}
      await entryService.confirmLine(cycleId, line.id, payload)
      await Promise.all([loadVendorDetails(), loadOverview()])
    } catch (err: any) {
      setErrorMsg(err?.response?.data?.message ?? 'Failed to confirm cost line.')
    } finally {
      setSavingLineId(null)
    }
  }

  const openResolveModal = (p: ProposalEntryDto) => {
    setActiveProposal(p)
    setDecision('Merged')
    setNewServiceName(p.serviceName)
    setNewVendorName(p.suggestedVendor ?? '')
    setNewVendorCountry('KE')
    setTargetVendorId(vendorQueue[0] ? String(vendorQueue[0].vendorId) : '')
    setTargetVendorServiceId('')
    setResolutionNote('')
  }

  const handleResolveSubmit = async () => {
    if (!activeProposal || resolvingProposal) return
    setResolvingProposal(true)
    setErrorMsg(null)
    try {
      await entryService.resolveProposal(cycleId, activeProposal.id, {
        decision,
        targetVendorServiceId: decision === 'Merged' && targetVendorServiceId ? parseInt(targetVendorServiceId, 10) : undefined,
        targetVendorId: decision === 'NewService' && targetVendorId ? parseInt(targetVendorId, 10) : undefined,
        newVendorName: decision === 'NewVendor' ? newVendorName.trim() : undefined,
        newVendorCountry: decision === 'NewVendor' ? newVendorCountry.trim() : undefined,
        newServiceName: decision === 'NewService' || decision === 'NewVendor' ? newServiceName.trim() : undefined,
        note: decision !== 'Returned' ? resolutionNote.trim() : undefined,
        returnedReason: decision === 'Returned' ? resolutionNote.trim() : undefined,
      })
      setActiveProposal(null)
      await loadOverview()
    } catch (err: any) {
      setErrorMsg(err?.response?.data?.message ?? 'Failed to resolve proposal.')
    } finally {
      setResolvingProposal(false)
    }
  }

  if (!isCommercialServices) {
    return (
      <div style={{ padding: 32, background: '#FFFFFF', borderRadius: 12, border: '1px solid #EDEBE9', maxWidth: 560, margin: '40px auto', textAlign: 'center' }}>
        <h2 style={{ color: '#242424', marginBottom: 8 }}>Access Restricted</h2>
        <p style={{ color: '#616161', fontSize: 14 }}>
          Vendor Data Entry is restricted to authorised Commercial Services personnel.
        </p>
      </div>
    )
  }

  const allVendorLinesConfirmed =
    vendorEntry && vendorEntry.lines.length > 0 && vendorEntry.lines.every((l) => l.entryStatus === 'Confirmed')
  const nextPendingVendor = vendorQueue.find(
    (v) => v.vendorId !== selectedVendorId && v.confirmedLines < v.totalLines
  )

  const progressRatio = progress && progress.totalLines > 0 ? progress.confirmedLines / progress.totalLines : 0

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <PageHeader
        title="Vendor Cost Data Entry & Proposal Matching"
        subtitle={`${progress?.cycleName ?? `Cycle #${cycleId}`} • Confirm vendor lines, record justified overrides, and match department proposals`}
      />

      {progress && (
        <Card style={{ backgroundColor: '#FFFFFF', padding: 16, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 8 }}>
            <Subtitle2 style={{ color: '#242424' }}>
              Cycle Entry Progress: {progress.confirmedLines} / {progress.totalLines} lines confirmed ({progress.confirmedVendors} / {progress.totalVendors} vendors)
            </Subtitle2>
            <Badge appearance="tint" color={progress.openProposals > 0 ? 'warning' : 'success'}>
              {progress.openProposals} Open Proposals
            </Badge>
          </div>
          <ProgressBar value={progressRatio} thickness="large" color="brand" />
        </Card>
      )}

      {errorMsg && (
        <Card style={{ backgroundColor: '#FDE7E9', border: '1px solid #F1BBBC', padding: 12, borderRadius: 8 }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, color: '#A80000', fontSize: 13 }}>
            <Warning24Regular />
            <span>{errorMsg}</span>
          </div>
        </Card>
      )}

      <TabList selectedValue={activeTab} onTabSelect={(_, d) => handleTabSelect(d.value as 'vendors' | 'proposals')}>
        <Tab value="vendors" icon={<BuildingBank24Regular />}>
          Vendor Queue ({vendorQueue.length})
        </Tab>
        <Tab value="proposals" icon={<Lightbulb24Regular />}>
          Department Proposals ({proposals.length})
        </Tab>
      </TabList>

      {loading ? (
        <div style={{ display: 'flex', alignItems: 'center', gap: 10, padding: 24 }}>
          <Spinner size="medium" />
          <Caption1>Loading workspace…</Caption1>
        </div>
      ) : activeTab === 'vendors' ? (
        <div style={{ display: 'grid', gridTemplateColumns: '320px 1fr', gap: 20, alignItems: 'start' }}>
          {/* Left Queue */}
          <Card style={{ backgroundColor: '#FFFFFF', padding: 14, borderRadius: 10, border: '1px solid #EDEBE9' }}>
            <Input
              placeholder="Search vendor or country..."
              contentBefore={<Search20Regular />}
              value={search}
              onChange={(_, d) => setSearch(d.value)}
              style={{ marginBottom: 12 }}
            />
            <div style={{ display: 'flex', flexDirection: 'column', gap: 6, maxHeight: 560, overflowY: 'auto' }}>
              {vendorQueue.length === 0 ? (
                <Caption1 style={{ color: '#616161', padding: 12 }}>No vendors found for this cycle.</Caption1>
              ) : (
                vendorQueue.map((v) => {
                  const isSelected = v.vendorId === selectedVendorId
                  const isDone = v.confirmedLines === v.totalLines && v.totalLines > 0
                  return (
                    <button
                      key={v.vendorId}
                      type="button"
                      onClick={() => setSelectedVendorId(v.vendorId)}
                      style={{
                        textAlign: 'left',
                        padding: '10px 12px',
                        borderRadius: 8,
                        border: isSelected ? '1px solid #742774' : '1px solid #EDEBE9',
                        backgroundColor: isSelected ? '#F4EBF7' : '#FAF9F8',
                        cursor: 'pointer',
                        display: 'flex',
                        justifyContent: 'space-between',
                        alignItems: 'center',
                      }}
                    >
                      <div style={{ overflow: 'hidden' }}>
                        <div style={{ fontWeight: 600, fontSize: 13, color: '#242424', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                          {v.vendorName}
                        </div>
                        <div style={{ fontSize: 11, color: '#616161' }}>
                          {v.country} • KES {v.totalKes.toLocaleString()}
                        </div>
                      </div>
                      <Badge size="small" appearance="tint" color={isDone ? 'success' : 'warning'}>
                        {v.confirmedLines}/{v.totalLines}
                      </Badge>
                    </button>
                  )
                })
              )}
            </div>
          </Card>

          {/* Right Vendor Lines */}
          <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
            {allVendorLinesConfirmed && nextPendingVendor && (
              <Card style={{ backgroundColor: '#DFF6DD', border: '1px solid #107C41', padding: 12, borderRadius: 8 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 8, color: '#107C41', fontWeight: 600, fontSize: 13 }}>
                    <CheckmarkCircle24Regular />
                    <span>All lines for {vendorEntry?.vendorName} are confirmed!</span>
                  </div>
                  <Button
                    size="small"
                    appearance="primary"
                    icon={<ArrowRight24Regular />}
                    onClick={() => setSelectedVendorId(nextPendingVendor.vendorId)}
                  >
                    Next Vendor: {nextPendingVendor.vendorName}
                  </Button>
                </div>
              </Card>
            )}

            {!vendorEntry ? (
              <Card style={{ backgroundColor: '#FFFFFF', padding: 24, borderRadius: 10 }}>
                <Caption1 style={{ color: '#616161' }}>Select a vendor from the queue to inspect and confirm cost lines.</Caption1>
              </Card>
            ) : (
              vendorEntry.lines.map((line) => {
                const draft = drafts[line.id] ?? { useCustom: false, customAmount: '', justification: '' }
                const customNum = parseFloat(draft.customAmount)
                const customInvalid =
                  draft.useCustom &&
                  !line.isProtected &&
                  (Number.isNaN(customNum) || customNum < 0 || draft.justification.trim().length === 0)

                return (
                  <Card key={line.id} style={{ backgroundColor: '#FFFFFF', padding: 16, borderRadius: 10, border: '1px solid #EDEBE9' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 10 }}>
                      <div>
                        <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>{line.serviceName}</Subtitle1>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>
                          {line.vendorName} • Dept: {line.departmentName} • Pricing: {line.pricingBasis}
                          {line.pricingBasis === 'CPI' && line.cpiPct !== undefined ? ` (${line.cpiPct}%)` : ''}
                        </Caption1>
                      </div>
                      <div style={{ display: 'flex', gap: 6, alignItems: 'center' }}>
                        {line.isProtected && (
                          <Badge appearance="tint" color="informative" icon={<LockClosed20Regular />}>
                            Locked Price
                          </Badge>
                        )}
                        {line.isAddition && (
                          <Badge appearance="tint" color="brand">Proposal Addition</Badge>
                        )}
                        <Badge appearance="tint" color={line.entryStatus === 'Confirmed' ? 'success' : 'warning'}>
                          {line.entryStatus}
                        </Badge>
                      </div>
                    </div>

                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(140px, 1fr))', gap: 10, padding: 10, backgroundColor: '#FAF9F8', borderRadius: 8, marginBottom: 12, fontSize: 12 }}>
                      <div>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>Prior Year Base</Caption1>
                        <strong>{line.priorYearBaseNative !== undefined ? `${line.currency} ${line.priorYearBaseNative.toLocaleString()}` : '—'}</strong>
                      </div>
                      <div>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>Computed Base</Caption1>
                        <strong>{line.currency} {line.computedBaseNative.toLocaleString()}</strong>
                      </div>
                      <div>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>Tax ({line.taxTreatmentCode ?? 'None'})</Caption1>
                        <strong>{line.currency} {line.taxAmount.toLocaleString()}</strong>
                      </div>
                      <div>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>FX Rate ({line.currency}→KES)</Caption1>
                        <strong>{line.fxRate}</strong>
                      </div>
                      <div>
                        <Caption1 style={{ color: '#616161', display: 'block' }}>Final KES (Incl. Tax)</Caption1>
                        <strong style={{ color: '#742774' }}>KES {line.costInKes.toLocaleString()}</strong>
                      </div>
                    </div>

                    {!line.isProtected && (
                      <div style={{ display: 'flex', flexDirection: 'column', gap: 8, marginBottom: 12 }}>
                        <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 12.5, fontWeight: 600, cursor: 'pointer' }}>
                          <input
                            type="checkbox"
                            checked={draft.useCustom}
                            onChange={(e) => updateDraft(line.id, { useCustom: e.target.checked })}
                          />
                          Override with custom base amount ({line.currency})
                        </label>

                        {draft.useCustom && (
                          <div style={{ display: 'grid', gridTemplateColumns: '180px 1fr', gap: 10 }}>
                            <Input
                              type="number"
                              placeholder={`Amount (${line.currency})`}
                              value={draft.customAmount}
                              onChange={(_, d) => updateDraft(line.id, { customAmount: d.value })}
                            />
                            <Textarea
                              placeholder="Mandatory written justification for custom pricing..."
                              value={draft.justification}
                              onChange={(_, d) => updateDraft(line.id, { justification: d.value })}
                            />
                          </div>
                        )}
                      </div>
                    )}

                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                      <Caption1 style={{ color: '#616161' }}>
                        Finance Status: <strong>{line.financeStatus}</strong>
                      </Caption1>
                      <Button
                        appearance="primary"
                        disabled={savingLineId === line.id || customInvalid}
                        onClick={() => void handleConfirmLine(line)}
                      >
                        {savingLineId === line.id ? 'Confirming…' : line.entryStatus === 'Confirmed' ? 'Re-confirm Line' : 'Confirm Line'}
                      </Button>
                    </div>
                  </Card>
                )
              })
            )}
          </div>
        </div>
      ) : (
        /* Proposals Tab */
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {proposals.length === 0 ? (
            <Card style={{ backgroundColor: '#FFFFFF', padding: 24, borderRadius: 10 }}>
              <Caption1 style={{ color: '#616161' }}>No open submitted proposals awaiting matching.</Caption1>
            </Card>
          ) : (
            proposals.map((p) => (
              <Card key={p.id} style={{ backgroundColor: '#FFFFFF', padding: 16, borderRadius: 10, border: '1px solid #EDEBE9' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <div>
                    <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>{p.serviceName}</Subtitle1>
                    <Caption1 style={{ color: '#616161', display: 'block' }}>
                      {p.departmentName} • Suggested Vendor: {p.suggestedVendor ?? 'Not specified'} • Est: {p.currency} {p.costEstimate.toLocaleString()}
                    </Caption1>
                    {p.rationale && <div style={{ fontSize: 12.5, color: '#424242', marginTop: 6 }}>{p.rationale}</div>}
                  </div>
                  <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
                    <Badge appearance="tint" color="brand">{p.priority}</Badge>
                    <Button appearance="primary" onClick={() => openResolveModal(p)}>
                      Match / Resolve
                    </Button>
                  </div>
                </div>
              </Card>
            ))
          )}
        </div>
      )}

      {/* Proposal Resolution Dialog */}
      <Dialog open={activeProposal !== null} onOpenChange={(_, d) => !d.open && setActiveProposal(null)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>Resolve Proposal: {activeProposal?.serviceName}</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                <label style={{ fontSize: 12, fontWeight: 600 }}>Resolution Decision</label>
                <select
                  value={decision}
                  onChange={(e) => setDecision(e.target.value as any)}
                  style={{ padding: '8px 10px', borderRadius: 6, border: '1px solid #EDEBE9', fontSize: 13 }}
                >
                  <option value="Merged">Merged — Link to existing Vendor Service</option>
                  <option value="NewService">NewService — Add service under existing Vendor</option>
                  <option value="NewVendor">NewVendor — Onboard new Vendor + Service</option>
                  <option value="Returned">Returned — Return to Department for clarification</option>
                </select>
              </div>

              {decision === 'Merged' && (
                <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                  <label style={{ fontSize: 12, fontWeight: 600 }}>Target Vendor Service ID</label>
                  <Input
                    type="number"
                    placeholder="Enter existing VendorService ID"
                    value={targetVendorServiceId}
                    onChange={(_, d) => setTargetVendorServiceId(d.value)}
                  />
                </div>
              )}

              {decision === 'NewService' && (
                <>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>Existing Vendor</label>
                    <select
                      value={targetVendorId}
                      onChange={(e) => setTargetVendorId(e.target.value)}
                      style={{ padding: '8px 10px', borderRadius: 6, border: '1px solid #EDEBE9', fontSize: 13 }}
                    >
                      {vendorQueue.map((v) => (
                        <option key={v.vendorId} value={v.vendorId}>
                          {v.vendorName} ({v.country})
                        </option>
                      ))}
                    </select>
                  </div>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>New Service Name</label>
                    <Input value={newServiceName} onChange={(_, d) => setNewServiceName(d.value)} />
                  </div>
                </>
              )}

              {decision === 'NewVendor' && (
                <>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>New Vendor Name</label>
                    <Input value={newVendorName} onChange={(_, d) => setNewVendorName(d.value)} />
                  </div>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>Country Code</label>
                    <Input value={newVendorCountry} onChange={(_, d) => setNewVendorCountry(d.value)} />
                  </div>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>Service Name</label>
                    <Input value={newServiceName} onChange={(_, d) => setNewServiceName(d.value)} />
                  </div>
                </>
              )}

              <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                <label style={{ fontSize: 12, fontWeight: 600 }}>
                  {decision === 'Returned' ? 'Return Reason (Required)' : 'Resolution Note'}
                </label>
                <Textarea
                  value={resolutionNote}
                  onChange={(_, d) => setResolutionNote(d.value)}
                  placeholder={decision === 'Returned' ? 'Explain what the department needs to clarify...' : 'Optional commercial note...'}
                />
              </div>
            </DialogContent>
            <DialogActions>
              <Button appearance="subtle" onClick={() => setActiveProposal(null)}>Cancel</Button>
              <Button
                appearance="primary"
                disabled={resolvingProposal || (decision === 'Returned' && !resolutionNote.trim())}
                onClick={() => void handleResolveSubmit()}
              >
                {resolvingProposal ? 'Submitting…' : 'Confirm Decision'}
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}

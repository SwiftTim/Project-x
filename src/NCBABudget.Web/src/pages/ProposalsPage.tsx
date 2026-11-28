import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Field,
  Input,
  Textarea,
  Button,
  Badge,
  Select
} from '@fluentui/react-components'
import {
  Lightbulb24Regular,
  Save24Regular,
  Attach24Regular,
  Sparkle24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'

export default function ProposalsPage() {
  const [serviceName, setServiceName] = useState('')
  const [vendor, setVendor] = useState('')
  const [cost, setCost] = useState('')
  const [currency, setCurrency] = useState('KES')
  const [priority, setPriority] = useState('Should')
  const [architectureFit, setArchitectureFit] = useState('')
  const [roi, setRoi] = useState('')
  const [risk, setRisk] = useState('')
  const [copilotAdvice, setCopilotAdvice] = useState<string | null>(null)

  const handleCopilotCheck = () => {
    setCopilotAdvice(
      "Copilot Review (Advisory Only): The proposed investment cites KES 120M fraud loss reduction. Ensure baseline 2026 fraud actuals are attached to evidence before Stage 2 Commercial review to avoid cutability scoring reduction in Challenge Engine."
    )
  }

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    alert('Proposal saved as draft. Assigned to department submission.')
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24, maxWidth: 900 }}>
      <PageHeader
        title="Departmental OPEX Proposal Formulation"
        subtitle="Submit new or materially expanded technology services for FY2027 OPEX cycle • Mandatory ROI and Architecture Fit."
      />

      <form onSubmit={handleSubmit}>
        <Card style={{ padding: 24, display: 'flex', flexDirection: 'column', gap: 18 }}>
          <Subtitle1 style={{ color: '#242424' }}>1. Service Identity & Commercial Estimate</Subtitle1>

          <Field label="Service Name" required>
            <Input
              value={serviceName}
              onChange={(e) => setServiceName(e.target.value)}
              placeholder="e.g. Next-Generation Cloud Security Operations Center (SOC) Co-Management"
            />
          </Field>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 16 }}>
            <Field label="Candidate Vendor" required>
              <Input
                value={vendor}
                onChange={(e) => setVendor(e.target.value)}
                placeholder="e.g. Microsoft / Mandiant"
              />
            </Field>

            <Field label="Annual Cost Estimate" required>
              <Input
                type="number"
                value={cost}
                onChange={(e) => setCost(e.target.value)}
                placeholder="e.g. 35000000"
              />
            </Field>

            <Field label="Contract Currency" required>
              <select
                value={currency}
                onChange={(e) => setCurrency(e.target.value)}
                style={{ height: 32, borderRadius: 4, border: '1px solid #ccc', padding: '0 8px' }}
              >
                <option value="KES">KES (Kenya Shilling)</option>
                <option value="USD">USD (US Dollar)</option>
                <option value="EUR">EUR (Euro)</option>
                <option value="GBP">GBP (British Pound)</option>
              </select>
            </Field>
          </div>

          <Field label="Departmental Priority Ranking" required>
            <div style={{ display: 'flex', gap: 12 }}>
              {['Must', 'Should', 'Could'].map((p) => (
                <Button
                  key={p}
                  type="button"
                  appearance={priority === p ? 'primary' : 'outline'}
                  style={{ backgroundColor: priority === p ? '#742774' : undefined }}
                  onClick={() => setPriority(p)}
                >
                  {p} Have
                </Button>
              ))}
            </div>
          </Field>

          <div style={{ borderTop: '1px solid #E0E4E8', paddingTop: 16 }}>
            <Subtitle1 style={{ color: '#242424', marginBottom: 12 }}>2. Strategic Justification & Architecture Placement</Subtitle1>

            <Field label="Enterprise Architecture Domain & System Integrations" required>
              <Textarea
                value={architectureFit}
                onChange={(e) => setArchitectureFit(e.target.value)}
                placeholder="Where does this system sit in NCBA architecture? Which core banking or channel APIs does it connect to? Attach link to UML/ArchiMate diagram..."
                rows={3}
              />
            </Field>
          </div>

          <div>
            <Field label="Measurable Business Benefits & Quantified ROI" required>
              <Textarea
                value={roi}
                onChange={(e) => setRoi(e.target.value)}
                placeholder="Specific return on investment metrics: cost reductions, new fee generation, manual FTE hours saved, operational uptime SLA improvement..."
                rows={3}
              />
            </Field>
          </div>

          <div>
            <Field label="Risk of Not Proceeding (Crucial for Challenge Scenarios)" required>
              <Textarea
                value={risk}
                onChange={(e) => setRisk(e.target.value)}
                placeholder="What breaks if this proposal is deferred or rejected in Stage 6? Cite regulatory impact, security vulnerabilities, or SLA breach..."
                rows={3}
              />
            </Field>
          </div>

          {/* Copilot Advisory Box */}
          <div style={{ backgroundColor: '#F3F0FC', padding: 16, borderRadius: 6, border: '1px solid #D6CCF7' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                <Sparkle24Regular style={{ color: '#8B5CF6' }} />
                <Subtitle2 style={{ color: '#5B21B6' }}>Microsoft Copilot Advisory Review</Subtitle2>
                <Badge appearance="tint" color="informative">Advisory Only</Badge>
              </div>
              <Button size="small" appearance="outline" onClick={handleCopilotCheck}>
                Analyze Proposal Quality
              </Button>
            </div>
            {copilotAdvice && (
              <p style={{ margin: '10px 0 0 0', fontSize: 13, color: '#37187B', lineHeight: '1.4' }}>
                {copilotAdvice}
              </p>
            )}
          </div>

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 12, marginTop: 8 }}>
            <Button appearance="secondary">Cancel</Button>
            <Button type="submit" appearance="primary" icon={<Save24Regular />} style={{ backgroundColor: '#742774' }}>
              Save Draft Proposal
            </Button>
          </div>
        </Card>
      </form>
    </div>
  )
}

import { useOrderEventsSignalR } from '../hooks/useOrderEventsSignalR'
import { useEffect, useState } from 'react'
import { useOrderEventsSse } from '../hooks/useOrderEventsSse'
import { useServerInfo } from '../hooks/useServerInfo'
import type { Sample } from '../hooks/useEventBuffer'
import type { OrderEvent, ServerInfo } from '../types'

const STATUS_LABEL = { idle: 'Disconnected', connecting: 'Connecting…', live: 'Live' } as const

const BURST_RATES = [0, 100, 500, 1000]

const FEATURES: [string, string, string][] = [
  ['Direction', 'Server → client only', 'Bidirectional (client can invoke hub methods)'],
  ['Transport', 'Plain HTTP (text/event-stream)', 'WebSocket, falls back to SSE / long polling'],
  ['Reconnect', 'Built into EventSource', 'withAutomaticReconnect()'],
  ['Missed events replay', 'Yes, via Last-Event-ID', 'No, needs custom logic'],
  ['Message format', 'Text frames: event / id / data', 'JSON (or MessagePack) with 0x1E framing'],
  ['Native AOT', 'Supported (minimal API)', 'Not supported (JIT)'],
  ['Client library', 'None, browser built-in', '@microsoft/signalr'],
]

function latencies(samples: Sample[]) {
  return samples.map((s) => s.latencyMs).sort((a, b) => a - b)
}

function formatMs(value: number | undefined) {
  return value === undefined ? '—' : `${Math.round(value)} ms`
}

function ServerFootprint({ sse, signalR }: { sse: ServerInfo | null; signalR: ServerInfo | null }) {
  const rows: [string, (i: ServerInfo) => string][] = [
    ['Native AOT', (i) => (i.nativeAot ? 'Yes' : 'No (JIT)')],
    ['Runtime', (i) => i.runtime],
    ['Startup time', (i) => `${i.startupMs} ms`],
    ['Memory (working set)', (i) => `${i.memoryMb} MB`],
    ['Threads', (i) => String(i.threadCount)],
    ['Connections', (i) => String(i.connections)],
    ['CPU (1 core = 100%)', (i) => `${i.cpuPercent}%`],
  ]
  const cell = (i: ServerInfo | null, row: (i: ServerInfo) => string) => (i ? row(i) : 'offline')

  return (
    <section className="panel">
      <h2>Server footprint</h2>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Metric</th>
              <th>Server Side Events</th>
              <th>SignalR</th>
            </tr>
          </thead>
          <tbody>
            {rows.map(([label, value]) => (
              <tr key={label}>
                <td>{label}</td>
                <td>{cell(sse, value)}</td>
                <td>{cell(signalR, value)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <p className="muted">Memory and threads are refreshed every 5 seconds.</p>
    </section>
  )
}

interface CardProps {
  title: string
  status: keyof typeof STATUS_LABEL
  total: number
  events: OrderEvent[]
  samples: Sample[]
}

function TransportCard({ title, status, total, events, samples }: CardProps) {
  const sorted = latencies(samples)
  const avg = sorted.length ? sorted.reduce((a, b) => a + b, 0) / sorted.length : undefined
  const p95 = sorted.length ? sorted[Math.min(sorted.length - 1, Math.floor(sorted.length * 0.95))] : undefined
  const max = sorted.length ? sorted[sorted.length - 1] : undefined
  const last = events[0]
  const avgBytes = samples.length ? samples.reduce((a, s) => a + s.bytes, 0) / samples.length : undefined

  return (
    <section className="panel">
      <h2>
        {title} <span className={status === 'live' ? 'status live' : 'status'}>{STATUS_LABEL[status]}</span>
      </h2>
      <div className="stat-grid">
        <div className="stat small">
          <span className="stat-label">Events received</span>
          <span className="stat-value">{total}</span>
        </div>
        <div className="stat small">
          <span className="stat-label">Last event</span>
          <span className="stat-value">
            {last ? new Date(last.receivedAt).toLocaleTimeString() : '—'}
          </span>
        </div>
        <div className="stat small">
          <span className="stat-label">Latency avg</span>
          <span className="stat-value">{formatMs(avg)}</span>
        </div>
        <div className="stat small">
          <span className="stat-label">Latency p95</span>
          <span className="stat-value">{formatMs(p95)}</span>
        </div>
        <div className="stat small">
          <span className="stat-label">Latency max</span>
          <span className="stat-value">{formatMs(max)}</span>
        </div>
        <div className="stat small">
          <span className="stat-label">Avg message size</span>
          <span className="stat-value">{avgBytes === undefined ? '—' : `${Math.round(avgBytes)} B`}</span>
        </div>
      </div>
      <p className="muted">Latency = browser receive time − server occurredAt, over the last {samples.length} events. Message size is the full wire frame (SignalR is estimated from the parsed payload).</p>
    </section>
  )
}

export function ComparisonTab() {
  const sse = useOrderEventsSse()
  const signalR = useOrderEventsSignalR()
  const sseInfo = useServerInfo('/sse/info')
  const signalRInfo = useServerInfo('/hubs/info')
  const anyLive = sse.status === 'live' || signalR.status === 'live'
  const busy = sse.status === 'connecting' || signalR.status === 'connecting'

  const [burstRate, setBurstRate] = useState(0)

  useEffect(() => {
    const send = (rate: number) =>
      ['/sse/burst', '/hubs/burst'].forEach((url) =>
        fetch(`${url}?rate=${rate}`, { method: 'POST' }).catch(() => undefined),
      )
    send(burstRate)
    return () => send(0)
  }, [burstRate])

  const toggle = () => {
    if (anyLive) {
      sse.stop()
      void signalR.stop()
    } else {
      sse.start()
      void signalR.start()
    }
  }

  return (
    <>
      <div className="toolbar">
        <button type="button" className={anyLive ? 'btn danger' : 'btn'} disabled={busy} onClick={toggle}>
          {anyLive ? 'Stop both' : 'Start both'}
        </button>
        <label className="burst">
          Burst
          <select value={burstRate} onChange={(e) => setBurstRate(Number(e.target.value))}>
            {BURST_RATES.map((rate) => (
              <option key={rate} value={rate}>
                {rate === 0 ? 'Off' : `${rate} events/s`}
              </option>
            ))}
          </select>
        </label>
      </div>
      <div className="compare-grid">
        <TransportCard title="Server Side Events" status={sse.status} total={sse.total} events={sse.events} samples={sse.samples} />
        <TransportCard title="SignalR" status={signalR.status} total={signalR.total} events={signalR.events} samples={signalR.samples} />
      </div>
      <ServerFootprint sse={sseInfo} signalR={signalRInfo} />
      <section className="panel">
        <h2>Feature comparison</h2>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Feature</th>
                <th>Server Side Events</th>
                <th>SignalR</th>
              </tr>
            </thead>
            <tbody>
              {FEATURES.map(([feature, a, b]) => (
                <tr key={feature}>
                  <td>{feature}</td>
                  <td>{a}</td>
                  <td>{b}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </>
  )
}




import { useCallback, useEffect, useRef, useState } from 'react'
import { useEventBuffer } from './useEventBuffer'
import type { Order, OrderStatistics, OrderStatus } from '../types'

export type SseStatus = 'idle' | 'connecting' | 'live'

interface CreatedPayload {
  order: Order
  occurredAt: string
}

interface StatusChangedPayload extends CreatedPayload {
  previousStatus: OrderStatus
  currentStatus: OrderStatus
}

interface StatisticsPayload {
  statisticsModel: OrderStatistics
}

const encoder = new TextEncoder()

// Size of the SSE frame: id, event and data lines plus the blank-line terminator.
const frameBytes = (name: string, e: MessageEvent) =>
  encoder.encode(`id: ${e.lastEventId}\nevent: ${name}\ndata: ${e.data}\n\n`).length

export function useOrderEventsSse(url = '/sse/events') {
  const [status, setStatus] = useState<SseStatus>('idle')
  const { events, samples, total, push } = useEventBuffer()
  const [statistics, setStatistics] = useState<OrderStatistics | null>(null)
  const sourceRef = useRef<EventSource | null>(null)

  const stop = useCallback(() => {
    sourceRef.current?.close()
    sourceRef.current = null
    setStatus('idle')
  }, [])

  const start = useCallback(() => {
    if (sourceRef.current) return

    const source = new EventSource(url)
    sourceRef.current = source
    setStatus('connecting')

    let opened = false
    source.onopen = () => {
      opened = true
      setStatus('live')
    }
    source.onerror = () => {
      // Never connected: give up so the button is usable again. Later drops auto-reconnect.
      if (!opened) stop()
    }

    source.addEventListener('order-created', (e) => {
      const data: CreatedPayload = JSON.parse(e.data)
      push({ kind: 'created', eventId: e.lastEventId, receivedAt: Date.now(), bytes: frameBytes('order-created', e), ...data })
    })

    source.addEventListener('order-status-changed', (e) => {
      const data: StatusChangedPayload = JSON.parse(e.data)
      push({ kind: 'status-changed', eventId: e.lastEventId, receivedAt: Date.now(), bytes: frameBytes('order-status-changed', e), ...data })
    })

    source.addEventListener('statistics-updated', (e) => {
      const data: StatisticsPayload = JSON.parse(e.data)
      setStatistics(data.statisticsModel)
    })
  }, [url, stop, push])

  useEffect(() => stop, [stop])

  return { status, events, samples, total, statistics, start, stop }
}




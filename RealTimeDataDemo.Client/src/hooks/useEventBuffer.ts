import { useCallback, useEffect, useRef, useState } from 'react'
import type { OrderEvent } from '../types'

const MAX_EVENTS = 50
const MAX_SAMPLES = 1000
const FLUSH_MS = 250

export interface Sample {
  latencyMs: number
  bytes: number
}

// Buffers incoming events and flushes them to state in batches so bursts don't re-render per event.
export function useEventBuffer() {
  const [events, setEvents] = useState<OrderEvent[]>([])
  const [samples, setSamples] = useState<Sample[]>([])
  const [total, setTotal] = useState(0)
  const bufferRef = useRef<OrderEvent[]>([])

  useEffect(() => {
    const timer = setInterval(() => {
      if (bufferRef.current.length === 0) return
      const batch = bufferRef.current.reverse()
      bufferRef.current = []

      setEvents((prev) => [...batch, ...prev].slice(0, MAX_EVENTS))
      setSamples((prev) =>
        [
          ...batch.map((e) => ({
            latencyMs: e.receivedAt - Date.parse(e.occurredAt),
            bytes: e.bytes,
          })),
          ...prev,
        ].slice(0, MAX_SAMPLES),
      )
      setTotal((n) => n + batch.length)
    }, FLUSH_MS)

    return () => clearInterval(timer)
  }, [])

  const push = useCallback((event: OrderEvent) => {
    bufferRef.current.push(event)
  }, [])

  return { events, samples, total, push }
}

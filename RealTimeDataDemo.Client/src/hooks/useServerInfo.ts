import { useEffect, useState } from 'react'
import type { ServerInfo } from '../types'

// Polls a backend /info endpoint; null while the server is unreachable.
export function useServerInfo(url: string, intervalMs = 5000) {
  const [info, setInfo] = useState<ServerInfo | null>(null)

  useEffect(() => {
    let cancelled = false
    const load = () =>
      fetch(url)
        .then((r) => (r.ok ? (r.json() as Promise<ServerInfo>) : null))
        .catch(() => null)
        .then((data) => {
          if (!cancelled) setInfo(data)
        })

    void load()
    const timer = setInterval(load, intervalMs)
    return () => {
      cancelled = true
      clearInterval(timer)
    }
  }, [url, intervalMs])

  return info
}

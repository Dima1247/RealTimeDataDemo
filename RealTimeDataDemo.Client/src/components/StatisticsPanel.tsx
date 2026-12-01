import { ORDER_STATUSES, type OrderStatistics } from '../types'

export function StatisticsPanel({ statistics }: { statistics: OrderStatistics | null }) {
  return (
    <section className="panel">
      <h2>Statistics</h2>
      {statistics ? (
        <>
          <div className="stat-main">
            <div className="stat">
              <span className="stat-label">Total orders</span>
              <span className="stat-value">{statistics.totalOrders}</span>
            </div>
            <div className="stat">
              <span className="stat-label">Total amount</span>
              <span className="stat-value">${statistics.totalAmount.toFixed(2)}</span>
            </div>
          </div>
          <div className="stat-grid">
            {ORDER_STATUSES.map((status) => (
              <div key={status} className="stat small">
                <span className={`badge ${status}`}>{status}</span>
                <span className="stat-value">{statistics.countByStatus[status] ?? 0}</span>
              </div>
            ))}
          </div>
        </>
      ) : (
        <p className="muted">Waiting for the first update (sent every 5 seconds)…</p>
      )}
    </section>
  )
}

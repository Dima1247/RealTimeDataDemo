import type { OrderEvent } from '../types'

export function OrderEventsTable({ events }: { events: OrderEvent[] }) {
  return (
    <section className="panel">
      <h2>Order events</h2>
      {events.length === 0 ? (
        <p className="muted">No events yet. Start streaming to see orders.</p>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Time</th>
                <th>Order</th>
                <th>City</th>
                <th className="num">Amount</th>
                <th>Event</th>
              </tr>
            </thead>
            <tbody>
              {events.map((event) => (
                <tr key={event.eventId}>
                  <td>{new Date(event.occurredAt).toLocaleTimeString()}</td>
                  <td className="mono">{event.order.id.slice(-8)}</td>
                  <td>{event.order.city}</td>
                  <td className="num">${event.order.amount.toFixed(2)}</td>
                  <td>
                    {event.kind === 'created' ? (
                      <span className="badge Accepted">Created</span>
                    ) : (
                      <>
                        <span className={`badge ${event.previousStatus}`}>{event.previousStatus}</span>
                        <span className="arrow">→</span>
                        <span className={`badge ${event.currentStatus}`}>{event.currentStatus}</span>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}

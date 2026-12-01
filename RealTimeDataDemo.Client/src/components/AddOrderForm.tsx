import { useState, type FormEvent } from 'react'

interface Props {
  disabled: boolean
  onAdd: (city: string, amount: number) => Promise<void>
}

export function AddOrderForm({ disabled, onAdd }: Props) {
  const [city, setCity] = useState('Lviv')
  const [amount, setAmount] = useState('50')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setBusy(true)
    setError(null)
    try {
      await onAdd(city.trim(), Number(amount))
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to add order')
    } finally {
      setBusy(false)
    }
  }

  return (
    <form className="panel add-order" onSubmit={submit}>
      <h2>Add order</h2>
      <div className="form-row">
        <label>
          City
          <input value={city} onChange={(e) => setCity(e.target.value)} required />
        </label>
        <label>
          Amount
          <input
            type="number"
            min="0.01"
            step="0.01"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            required
          />
        </label>
        <button type="submit" className="btn" disabled={disabled || busy}>
          Add order
        </button>
      </div>
      {error && <p className="form-error">{error}</p>}
    </form>
  )
}

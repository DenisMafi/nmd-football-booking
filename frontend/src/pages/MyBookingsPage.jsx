// SCRUM-197: rezervările mele (vizualizare și anulare)
import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api.js'
import { formatDate, formatPrice } from '../format.js'

export default function MyBookingsPage() {
  const [bookings, setBookings] = useState(null)
  const [error, setError] = useState('')

  const load = () => api.getMyBookings().then(setBookings).catch((e) => setError(e.message))
  useEffect(() => { load() }, [])

  async function cancel(b) {
    if (!window.confirm(`Anulezi rezervarea de ${formatDate(b.date)}, ${b.start}?`)) return
    setError('')
    try {
      await api.cancelBooking(b.id)
      await load()
    } catch (e) {
      setError(e.message)
    }
  }

  const now = Date.now()
  const upcoming = (bookings ?? []).filter((b) => b.status === 'confirmed' && new Date(b.startUtc) > now)
  const other = (bookings ?? []).filter((b) => !upcoming.includes(b)).reverse()

  return (
    <section>
      <div className="page-head">
        <h1>Rezervările mele</h1>
        <p className="muted small">Cont de test: Jucător Demo</p>
      </div>

      {error && <p className="alert alert-error">{error}</p>}
      {!bookings && !error && <p className="muted">Se încarcă…</p>}

      {bookings && upcoming.length === 0 && (
        <p className="muted">Nu ai rezervări viitoare. <Link to="/">Caută un teren</Link></p>
      )}

      <div className="booking-list">
        {upcoming.map((b) => <BookingCard key={b.id} b={b} onCancel={() => cancel(b)} />)}
      </div>

      {other.length > 0 && (
        <>
          <h2 className="section-title">Anulate sau trecute</h2>
          <div className="booking-list faded">
            {other.map((b) => <BookingCard key={b.id} b={b} />)}
          </div>
        </>
      )}
    </section>
  )
}

function BookingCard({ b, onCancel }) {
  const [, , day] = b.date.split('-')
  return (
    <div className="booking-card">
      <div className="date-box">
        <span className="small">{formatDate(b.date).split(' ')[0]}</span>
        <strong>{Number(day)}</strong>
      </div>
      <div className="booking-info">
        <strong>{b.venueName} · {b.fieldName}</strong>
        <span className="muted small">{b.start}–{b.end} · {b.durationMinutes === 60 ? '1 oră' : '1,5 ore'}</span>
        <span className="muted small">
          {formatPrice(b.totalPrice)} · plată la teren
          {b.status === 'cancelled' && ' · anulată'}
        </span>
      </div>
      {onCancel && <button type="button" className="btn-danger" onClick={onCancel}>Anulează</button>}
    </div>
  )
}

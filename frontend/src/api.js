// Toate apelurile către backend, într-un singur loc.
const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5080'

async function request(path, options = {}) {
  let res
  try {
    res = await fetch(API_URL + path, {
      headers: { 'Content-Type': 'application/json' },
      ...options,
    })
  } catch {
    throw new Error('Nu mă pot conecta la server. Pornește backend-ul (dotnet run).')
  }
  if (res.status === 204) return null
  const data = await res.json().catch(() => null)
  if (!res.ok) {
    const err = new Error(data?.message ?? `Eroare ${res.status}`)
    err.status = res.status
    throw err
  }
  return data
}

export const api = {
  getFields: () => request('/api/fields'),
  getField: (id) => request(`/api/fields/${id}`),
  getSlots: (id, date, duration) =>
    request(`/api/fields/${id}/slots?date=${date}&duration=${duration}`),
  createBooking: (body) =>
    request('/api/bookings', { method: 'POST', body: JSON.stringify(body) }),
  getMyBookings: () => request('/api/bookings/my'),
  cancelBooking: (id) => request(`/api/bookings/${id}/cancel`, { method: 'POST' }),
}

import { NavLink, Route, Routes } from 'react-router-dom'
import FieldsPage from './pages/FieldsPage.jsx'
import FieldPage from './pages/FieldPage.jsx'
import MyBookingsPage from './pages/MyBookingsPage.jsx'
import { BallIcon } from './components/Icons.jsx'

export default function App() {
  return (
    <>
      <header className="topbar">
        <div className="container topbar-inner">
          <NavLink to="/" className="brand">
            <span className="brand-mark"><BallIcon /></span>
            <span>NMD Terenuri</span>
          </NavLink>
          <nav className="nav">
            <NavLink to="/" end>Terenuri</NavLink>
            <NavLink to="/rezervari">Rezervările mele</NavLink>
          </nav>
        </div>
      </header>

      <main className="container">
        <Routes>
          <Route path="/" element={<FieldsPage />} />
          <Route path="/teren/:id" element={<FieldPage />} />
          <Route path="/rezervari" element={<MyBookingsPage />} />
          <Route path="*" element={<p className="muted">Pagina nu există.</p>} />
        </Routes>
      </main>
    </>
  )
}

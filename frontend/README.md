# Frontend – NMD Football Booking

Responsabil: **Daniel Niculcea** · React 18 + Vite

## Pornire

Ai nevoie de **Node.js 20+** (https://nodejs.org).

```bash
cd frontend
npm install      # doar prima dată
npm run dev
```

Deschide **http://localhost:5173**. Backend-ul trebuie să ruleze pe http://localhost:5080
(dacă e pe alt port, copiază `.env.example` ca `.env` și schimbă adresa).

## Pagini

| Adresă | Pagină | Tichet |
|---|---|---|
| `/` | Lista terenurilor, cu căutare | SCRUM-192 |
| `/teren/:id` | Detalii teren, alegerea zilei, a duratei și a orei, rezervare | SCRUM-194, 195, 196 |
| `/rezervari` | Rezervările mele, cu anulare | SCRUM-197 |

## Structura

```
src/
├── main.jsx              pornirea aplicației React
├── App.jsx               bara de sus și rutele
├── api.js                toate apelurile către backend
├── format.js             prețuri, date, denumiri afișate
├── styles.css            stilurile (culorile din mockup-uri)
├── components/Icons.jsx  iconițe SVG
└── pages/
    ├── FieldsPage.jsx
    ├── FieldPage.jsx
    └── MyBookingsPage.jsx
```

Design-ul urmează mockup-urile din Figma (SCRUM-186).

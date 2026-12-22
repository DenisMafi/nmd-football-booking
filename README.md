# NMD Football Booking ⚽

Aplicație de rezervare a terenurilor de fotbal din Oradea — „un fel de Mero, dar pentru terenuri”.
Proiect pentru **Inginerie Software II – Proiect**, echipa **NMD**:

| Membru | Parte | Folder |
|---|---|---|
| Denis Todoran | Backend (ASP.NET Core) | `backend/` |
| Daniel Niculcea | Frontend (React) | `frontend/` |
| Alexia Molnar | Baza de date (PostgreSQL) | `database/` |

## Ce face versiunea de demo

1. **Lista terenurilor** din Oradea, cu căutare și numărul de ore libere azi.
2. **Pagina terenului**: alegi ziua (7 zile înainte), durata (1 oră / 1,5 ore) și ora de început.
3. **Rezervarea**: ora devine imediat ocupată.
4. **Fără rezervări duble**: dacă doi jucători încearcă aceeași oră, al doilea e refuzat —
   regula e pusă direct în baza de date (constrângerea `no_double_booking`).
5. **Rezervările mele**: lista rezervărilor, cu anulare.

Ce **nu** e încă în demo (e planificat în Jira): conturi și login, partea de proprietar,
filtre avansate, emailuri, recenzii.

## Tehnologii

- **Backend:** C# / ASP.NET Core 8 Web API, Npgsql
- **Frontend:** React 18 + Vite
- **Baza de date:** PostgreSQL 16

```
Browser (React, port 5173)  →  API ASP.NET Core (port 5080)  →  PostgreSQL (port 5432)
```

## Cum pornești aplicația

Ai nevoie de: **PostgreSQL 16**, **.NET 8 SDK** (vine cu Visual Studio 2022) și **Node.js 20+**.

1. **Baza de date** — urmează pașii din [`database/README.md`](database/README.md).
2. **Backend** — vezi [`backend/README.md`](backend/README.md):
   ```bash
   cd backend/NmdBooking.Api
   dotnet run
   ```
   Pornește pe http://localhost:5080 (pagina Swagger cu toate endpoint-urile: http://localhost:5080/swagger).
3. **Frontend** — vezi [`frontend/README.md`](frontend/README.md):
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   Deschide http://localhost:5173.

Scenariul de prezentare e în [`DEMO.md`](DEMO.md).

## Workflow

- Tichetele sunt în Jira (proiectul „Inginerie Software II – Proiect”, label NMD)
- O ramură per tichet, ex. `feature/SCRUM-195-free-slots`
- Pull request în `main`, cu cel puțin un review de la un coleg

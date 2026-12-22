-- =====================================================================
--  NMD Football Booking - DATE DE TEST pentru demo
--  Rulează DUPĂ schema.sql.
--  Toate numele, adresele și prețurile sunt inventate (date de test).
--  Rezervările existente sunt puse relativ la ziua curentă, ca demo-ul
--  să arate mereu câteva ore ocupate, indiferent când îl rulați.
-- =====================================================================

-- Utilizatori (parolele sunt doar placeholder; login-ul nu e în demo)
INSERT INTO users (id, email, password_hash, full_name, phone, role) VALUES
  (1, 'jucator.demo@nmd.test',  'demo-not-a-real-hash', 'Jucător Demo',   '0700000001', 'player'),
  (2, 'andrei.test@nmd.test',   'demo-not-a-real-hash', 'Andrei Test',    '0700000002', 'player'),
  (3, 'proprietar1@nmd.test',   'demo-not-a-real-hash', 'Proprietar Unu', '0700000003', 'owner'),
  (4, 'proprietar2@nmd.test',   'demo-not-a-real-hash', 'Proprietar Doi', '0700000004', 'owner');

-- Baze sportive
INSERT INTO venues (id, owner_id, name, address, area, description) VALUES
  (1, 3, 'Arena Rogerius',       'Str. Exemplu 1',  'Rogerius', 'Bază cu două terenuri sintetice, vestiare și parcare.'),
  (2, 3, 'Baza Sportivă Nord',   'Str. Exemplu 2',  'Nufărul',  'Teren în aer liber, nocturnă.'),
  (3, 4, 'Sala Polivalentă Test','Str. Exemplu 3',  'Ioșia',    'Sală acoperită, parchet.'),
  (4, 4, 'Complex Velența Test', 'Str. Exemplu 4',  'Velența',  'Complex cu teren mare și teren mic.');

-- Terenuri
INSERT INTO fields (id, venue_id, name, size, surface, is_indoor, base_price_per_hour, description) VALUES
  (1, 1, 'Teren 1', '5v5', 'indoor_synthetic', TRUE,  150, 'Acoperit, ideal iarna.'),
  (2, 1, 'Teren 2', '5v5', 'synthetic',        FALSE, 120, 'Exterior, nocturnă.'),
  (3, 2, 'Teren A', '6v6', 'synthetic',        FALSE, 130, NULL),
  (4, 3, 'Sala 1',  '5v5', 'indoor_parquet',   TRUE,  160, NULL),
  (5, 4, 'Teren Mare', '7v7', 'synthetic',     FALSE, 220, NULL);

-- Program: toate terenurile, în fiecare zi, 08:00–23:00
INSERT INTO opening_hours (field_id, day_of_week, open_time, close_time)
SELECT f.id, d, TIME '08:00', TIME '23:00'
FROM fields f CROSS JOIN generate_series(0, 6) AS d;

-- Câteva rezervări existente (ale altui jucător), azi și mâine, ora României
INSERT INTO bookings (field_id, player_id, start_at, end_at, total_price) VALUES
  (1, 2, (CURRENT_DATE + TIME '17:00') AT TIME ZONE 'Europe/Bucharest', (CURRENT_DATE + TIME '18:00') AT TIME ZONE 'Europe/Bucharest', 150),
  (1, 2, (CURRENT_DATE + TIME '20:00') AT TIME ZONE 'Europe/Bucharest', (CURRENT_DATE + TIME '21:30') AT TIME ZONE 'Europe/Bucharest', 225),
  (1, 2, (CURRENT_DATE + 1 + TIME '18:00') AT TIME ZONE 'Europe/Bucharest', (CURRENT_DATE + 1 + TIME '19:00') AT TIME ZONE 'Europe/Bucharest', 150),
  (2, 2, (CURRENT_DATE + TIME '19:00') AT TIME ZONE 'Europe/Bucharest', (CURRENT_DATE + TIME '20:00') AT TIME ZONE 'Europe/Bucharest', 120),
  (4, 2, (CURRENT_DATE + 1 + TIME '10:00') AT TIME ZONE 'Europe/Bucharest', (CURRENT_DATE + 1 + TIME '11:30') AT TIME ZONE 'Europe/Bucharest', 240);

-- Sincronizează contoarele de ID după inserările cu id explicit
SELECT setval('users_id_seq',  (SELECT MAX(id) FROM users));
SELECT setval('venues_id_seq', (SELECT MAX(id) FROM venues));
SELECT setval('fields_id_seq', (SELECT MAX(id) FROM fields));

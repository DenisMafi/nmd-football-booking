-- =====================================================================
--  NMD Football Booking (Oradea) - PostgreSQL schema
--  Team NMD - Inginerie Software II - Proiect
--  Target: PostgreSQL 14+
-- =====================================================================

-- Needed for the "no double booking" exclusion constraint
CREATE EXTENSION IF NOT EXISTS btree_gist;

-- ---------------------------------------------------------------------
--  Enum types
-- ---------------------------------------------------------------------
CREATE TYPE user_role       AS ENUM ('player', 'owner', 'admin');
CREATE TYPE field_size      AS ENUM ('5v5', '6v6', '7v7', '11v11');
CREATE TYPE field_surface   AS ENUM ('synthetic', 'natural_grass', 'indoor_parquet', 'indoor_synthetic');
CREATE TYPE booking_status  AS ENUM ('confirmed', 'cancelled', 'completed');
CREATE TYPE email_type      AS ENUM ('booking_confirmed', 'booking_cancelled', 'new_booking_owner', 'password_reset');
CREATE TYPE email_status    AS ENUM ('pending', 'sent', 'failed');

-- ---------------------------------------------------------------------
--  Users (players, owners, admin)              -> SCRUM-189, 190, 191
-- ---------------------------------------------------------------------
CREATE TABLE users (
    id              BIGSERIAL    PRIMARY KEY,
    email           VARCHAR(255) NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    full_name       VARCHAR(120) NOT NULL,
    phone           VARCHAR(20),
    role            user_role    NOT NULL DEFAULT 'player',
    is_active       BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT now(),
    updated_at      TIMESTAMPTZ  NOT NULL DEFAULT now()
);

-- Password reset links                         -> SCRUM-190
CREATE TABLE password_reset_tokens (
    id              BIGSERIAL    PRIMARY KEY,
    user_id         BIGINT       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_hash      VARCHAR(255) NOT NULL UNIQUE,
    expires_at      TIMESTAMPTZ  NOT NULL,
    used_at         TIMESTAMPTZ,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
--  Venues ("baza sportivă") - one owner can have one or more venues
-- ---------------------------------------------------------------------
CREATE TABLE venues (
    id              BIGSERIAL    PRIMARY KEY,
    owner_id        BIGINT       NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    name            VARCHAR(120) NOT NULL,
    address         VARCHAR(255) NOT NULL,
    area            VARCHAR(80)  NOT NULL,          -- neighborhood, e.g. Rogerius, Nufărul
    city            VARCHAR(80)  NOT NULL DEFAULT 'Oradea',
    latitude        NUMERIC(9,6),
    longitude       NUMERIC(9,6),
    phone           VARCHAR(20),
    description     TEXT,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
--  Fields (terenuri) belonging to a venue      -> SCRUM-192, 193, 194, 199
-- ---------------------------------------------------------------------
CREATE TABLE fields (
    id                   BIGSERIAL     PRIMARY KEY,
    venue_id             BIGINT        NOT NULL REFERENCES venues(id) ON DELETE CASCADE,
    name                 VARCHAR(80)   NOT NULL,     -- e.g. "Teren 1"
    size                 field_size    NOT NULL,
    surface              field_surface NOT NULL,
    is_indoor            BOOLEAN       NOT NULL DEFAULT FALSE,
    base_price_per_hour  NUMERIC(8,2)  NOT NULL CHECK (base_price_per_hour >= 0),
    is_active            BOOLEAN       NOT NULL DEFAULT TRUE,   -- owner can hide a field
    description          TEXT,
    created_at           TIMESTAMPTZ   NOT NULL DEFAULT now(),
    UNIQUE (venue_id, name)
);

CREATE TABLE field_photos (
    id              BIGSERIAL    PRIMARY KEY,
    field_id        BIGINT       NOT NULL REFERENCES fields(id) ON DELETE CASCADE,
    url             VARCHAR(500) NOT NULL,
    sort_order      SMALLINT     NOT NULL DEFAULT 0
);

-- ---------------------------------------------------------------------
--  Schedule and prices                         -> SCRUM-200
-- ---------------------------------------------------------------------
-- Opening hours per day of week (0 = Monday ... 6 = Sunday)
CREATE TABLE opening_hours (
    id              BIGSERIAL    PRIMARY KEY,
    field_id        BIGINT       NOT NULL REFERENCES fields(id) ON DELETE CASCADE,
    day_of_week     SMALLINT     NOT NULL CHECK (day_of_week BETWEEN 0 AND 6),
    open_time       TIME         NOT NULL,
    close_time      TIME         NOT NULL,
    CHECK (close_time > open_time),
    UNIQUE (field_id, day_of_week)
);

-- Optional special prices (evenings, weekends). If no rule matches,
-- fields.base_price_per_hour is used.
CREATE TABLE price_rules (
    id              BIGSERIAL    PRIMARY KEY,
    field_id        BIGINT       NOT NULL REFERENCES fields(id) ON DELETE CASCADE,
    day_of_week     SMALLINT     CHECK (day_of_week BETWEEN 0 AND 6),  -- NULL = every day
    start_time      TIME         NOT NULL,
    end_time        TIME         NOT NULL,
    price_per_hour  NUMERIC(8,2) NOT NULL CHECK (price_per_hour >= 0),
    CHECK (end_time > start_time)
);

-- ---------------------------------------------------------------------
--  Bookings                                    -> SCRUM-195, 196, 197, 198
-- ---------------------------------------------------------------------
CREATE TABLE bookings (
    id              BIGSERIAL      PRIMARY KEY,
    field_id        BIGINT         NOT NULL REFERENCES fields(id) ON DELETE RESTRICT,
    player_id       BIGINT         NOT NULL REFERENCES users(id)  ON DELETE RESTRICT,
    start_at        TIMESTAMPTZ    NOT NULL,
    end_at          TIMESTAMPTZ    NOT NULL,
    total_price     NUMERIC(8,2)   NOT NULL CHECK (total_price >= 0),
    status          booking_status NOT NULL DEFAULT 'confirmed',
    cancelled_by    BIGINT         REFERENCES users(id),
    cancelled_at    TIMESTAMPTZ,
    created_at      TIMESTAMPTZ    NOT NULL DEFAULT now(),

    -- only 1h or 1.5h slots
    CONSTRAINT chk_booking_duration
        CHECK (end_at - start_at IN (INTERVAL '60 minutes', INTERVAL '90 minutes')),

    -- cancelled bookings must say who/when
    CONSTRAINT chk_cancel_info
        CHECK ((status = 'cancelled') = (cancelled_at IS NOT NULL)),

    -- SCRUM-198: two active bookings on the same field can never overlap,
    -- even if two players press "Book" at the same moment
    CONSTRAINT no_double_booking
        EXCLUDE USING gist (
            field_id WITH =,
            tstzrange(start_at, end_at, '[)') WITH &&
        ) WHERE (status <> 'cancelled')
);

CREATE INDEX idx_bookings_player  ON bookings (player_id, start_at);
CREATE INDEX idx_bookings_field   ON bookings (field_id, start_at);

-- ---------------------------------------------------------------------
--  Reviews (only after a real booking)         -> SCRUM-203
-- ---------------------------------------------------------------------
CREATE TABLE reviews (
    id              BIGSERIAL    PRIMARY KEY,
    booking_id      BIGINT       NOT NULL UNIQUE REFERENCES bookings(id) ON DELETE CASCADE,
    field_id        BIGINT       NOT NULL REFERENCES fields(id) ON DELETE CASCADE,
    player_id       BIGINT       NOT NULL REFERENCES users(id)  ON DELETE CASCADE,
    rating          SMALLINT     NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment         TEXT,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT now()
);

CREATE INDEX idx_reviews_field ON reviews (field_id);

-- ---------------------------------------------------------------------
--  Email notifications log                     -> SCRUM-202
-- ---------------------------------------------------------------------
CREATE TABLE email_notifications (
    id              BIGSERIAL    PRIMARY KEY,
    recipient_id    BIGINT       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    booking_id      BIGINT       REFERENCES bookings(id) ON DELETE SET NULL,
    type            email_type   NOT NULL,
    status          email_status NOT NULL DEFAULT 'pending',
    sent_at         TIMESTAMPTZ,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
--  Helpful view: field list with average rating (for SCRUM-192/193)
-- ---------------------------------------------------------------------
CREATE VIEW v_field_list AS
SELECT  f.id,
        f.name           AS field_name,
        v.name           AS venue_name,
        v.area,
        v.address,
        f.size,
        f.surface,
        f.is_indoor,
        f.base_price_per_hour,
        ROUND(AVG(r.rating)::numeric, 1) AS avg_rating,
        COUNT(r.id)                      AS review_count
FROM    fields f
JOIN    venues v      ON v.id = f.venue_id
LEFT JOIN reviews r   ON r.field_id = f.id
WHERE   f.is_active
GROUP BY f.id, v.id;

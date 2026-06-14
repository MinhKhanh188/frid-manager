-- ============================================================
-- RFID Card Management — Production Schema
-- PostgreSQL
-- Convention: snake_case, soft relations (no FK constraints, per MVP convention)
-- IDs: bigint, app-generated unless noted
-- Timestamps: timestamptz, store UTC
-- ============================================================

CREATE SCHEMA IF NOT EXISTS rfid_owner;
SET search_path TO rfid_owner;

-- ============================================================
-- 1. domain_value — generic enum/lookup table
-- ============================================================
CREATE TABLE domain_value (
    domain_id    bigserial PRIMARY KEY,
    domain_type  varchar(50)  NOT NULL,   -- e.g. 'STOCK_STATUS', 'TXN_TYPE'
    code         varchar(50)  NOT NULL,   -- e.g. 'IN_STOCK', 'DISTRIBUTE'
    name         varchar(200) NOT NULL,   -- display label
    value        varchar(100),            -- numeric/string value used by app (e.g. '1')
    parent_id    bigint,
    sort_order   int     DEFAULT 0 NOT NULL,
    status       smallint DEFAULT 1 NOT NULL,
    description  varchar(500),
    created_at   timestamptz DEFAULT now() NOT NULL,
    updated_at   timestamptz DEFAULT now() NOT NULL,
    CONSTRAINT uk_domain_value_type_code UNIQUE (domain_type, code)
);
CREATE INDEX idx_domain_type   ON domain_value (domain_type);
CREATE INDEX idx_domain_status ON domain_value (status);


-- ============================================================
-- 2. organization — providers & agencies, hierarchical
-- ============================================================
CREATE TABLE organization (
    org_id        bigserial PRIMARY KEY,
    org_code      varchar(50)  NOT NULL UNIQUE,
    org_name      varchar(200) NOT NULL,
    org_type      smallint NOT NULL,        -- 1:provider 2:agency 3:manager center 
    parent_org_id bigint,                    -- self-ref, null for root
    code_path     varchar(500),
    contract_no   varchar(100),
    contract_date date,
    contact_name  varchar(100),
    contact_phone varchar(30),
    contact_email varchar(100),
    province      varchar(100),
    district      varchar(100),
    address_line  varchar(500),
    status        smallint DEFAULT 1 NOT NULL,  -- 1:active 0:inactive
    created_at    timestamptz DEFAULT now() NOT NULL,
    updated_at    timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_org_parent ON organization (parent_org_id);
CREATE INDEX idx_org_status ON organization (status);
CREATE INDEX idx_org_type   ON organization (org_type);


-- ============================================================
-- 3. staff — internal users (audit actor)
-- ============================================================
CREATE TABLE staff (
    staff_id    bigserial PRIMARY KEY,
    staff_code  varchar(50)  NOT NULL UNIQUE,
    staff_name  varchar(100) NOT NULL,
    username    varchar(50),
    org_id      bigint,            -- soft ref → organization (nullable)
    staff_type  smallint DEFAULT 1 NOT NULL,
    phone       varchar(20),
    email       varchar(100),
    status      smallint DEFAULT 1 NOT NULL,
    created_at  timestamptz DEFAULT now() NOT NULL,
    updated_at  timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_staff_org_id ON staff (org_id);
CREATE INDEX idx_staff_status ON staff (status);
CREATE INDEX idx_staff_type   ON staff (staff_type);


-- ============================================================
-- 4. goods_group — top-level card product category
-- ============================================================
CREATE TABLE goods_group (
    goods_group_id   bigserial PRIMARY KEY,
    goods_group_code varchar(50)  NOT NULL UNIQUE,
    goods_group_name varchar(200) NOT NULL,
    description      varchar(500),
    status           smallint DEFAULT 1 NOT NULL,
    created_at       timestamptz DEFAULT now() NOT NULL,
    updated_at       timestamptz DEFAULT now() NOT NULL
);


-- ============================================================
-- 5. goods — specific card product/type
-- ============================================================
CREATE TABLE goods (
    goods_id       bigserial PRIMARY KEY,
    goods_code     varchar(100) NOT NULL UNIQUE,
    goods_name     varchar(200) NOT NULL,
    goods_group_id bigint NOT NULL,           -- soft ref → goods_group
    expiry_months  int DEFAULT 36 NOT NULL,
    description    varchar(500),
    status         smallint DEFAULT 1 NOT NULL,
    created_at     timestamptz DEFAULT now() NOT NULL,
    updated_at     timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_goods_group  ON goods (goods_group_id);
CREATE INDEX idx_goods_status ON goods (status);


-- ============================================================
-- 6. provider_serial — serial-range batch from a provider
-- ============================================================
CREATE TABLE provider_serial (
    provider_serial_id bigserial PRIMARY KEY,
    batch_code     varchar(100) NOT NULL UNIQUE,
    provider_org_id bigint NOT NULL,          -- soft ref → organization
    goods_id       bigint NOT NULL,           -- soft ref → goods
    serial_from    varchar(100) NOT NULL,
    serial_to      varchar(100) NOT NULL,
    status         smallint DEFAULT 0 NOT NULL, -- 0: deactive; 1 active
    note           varchar(1000),
    created_by     bigint,                    -- soft ref → staff
    cancelled_by   bigint,
    cancelled_at   timestamptz,
    created_at     timestamptz DEFAULT now() NOT NULL,
    updated_at     timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_pserial_created_at ON provider_serial (created_at DESC);
CREATE INDEX idx_pserial_goods      ON provider_serial (goods_id);
CREATE INDEX idx_pserial_provider   ON provider_serial (provider_org_id);
CREATE INDEX idx_pserial_status     ON provider_serial (status);
CREATE INDEX idx_pserial_range      ON provider_serial (provider_org_id, serial_from, serial_to);


-- ============================================================
-- 7. rfid_card — every physical card (partitioned by created_at, yearly)
-- ============================================================
CREATE TABLE rfid_card (
    card_id          bigint NOT NULL,          -- app-generated (sequence below)
    serial           varchar(100) NOT NULL,
    serial_search    varchar(20),
    etag_number      varchar(100),             -- captured at import, immutable afterward
    itc              varchar(100),
    pid              varchar(100),
    provider_serial_id bigint,                 -- soft ref → provider_serial (range)
    import_batch_id  bigint,                   -- soft ref → stock_import_batch (specific import event)
    goods_id         bigint NOT NULL,          -- soft ref → goods
    provider_org_id  bigint NOT NULL,          -- soft ref → organization (origin)
    goods_status     smallint DEFAULT 1 NOT NULL,  -- 1:normal 2:defective
    stock_status     smallint DEFAULT 0 NOT NULL,  -- see domain_value STOCK_STATUS
    current_org_id   bigint,                   -- soft ref → organization, null = central warehouse
    instock_at       timestamptz,
    outstock_at      timestamptz,
    expiry_date      date,                     -- copied from stock_import_batch.expiry_date at import time, immutable
    created_at       timestamptz DEFAULT now() NOT NULL,
    updated_at       timestamptz DEFAULT now() NOT NULL,
    CONSTRAINT pk_rfid_card PRIMARY KEY (card_id, created_at),
    CONSTRAINT uk_rfid_card_serial UNIQUE (serial, created_at)
) PARTITION BY RANGE (created_at);

CREATE SEQUENCE rfid_card_id_seq;

-- Partitions (extend as years pass)
CREATE TABLE rfid_card_2025 PARTITION OF rfid_card
    FOR VALUES FROM ('2025-01-01') TO ('2026-01-01');
CREATE TABLE rfid_card_2026 PARTITION OF rfid_card
    FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
CREATE TABLE rfid_card_2027 PARTITION OF rfid_card
    FOR VALUES FROM ('2027-01-01') TO ('2028-01-01');

CREATE INDEX idx_card_serial          ON rfid_card (serial);
CREATE INDEX idx_card_serial_search   ON rfid_card (serial_search);
CREATE INDEX idx_card_etag            ON rfid_card (etag_number);
CREATE INDEX idx_card_provider_serial ON rfid_card (provider_serial_id);
CREATE INDEX idx_card_import_batch    ON rfid_card (import_batch_id);
CREATE INDEX idx_card_goods           ON rfid_card (goods_id);
CREATE INDEX idx_card_provider        ON rfid_card (provider_org_id);
CREATE INDEX idx_card_current_org     ON rfid_card (current_org_id);
CREATE INDEX idx_card_stock_status    ON rfid_card (stock_status);
CREATE INDEX idx_card_stock_org       ON rfid_card (stock_status, current_org_id);
CREATE INDEX idx_card_stock_org_goods ON rfid_card (stock_status, current_org_id, goods_id);
CREATE INDEX idx_card_expiry          ON rfid_card (expiry_date);

-- NOTE: a global UNIQUE on `serial` alone is not possible across partitions
-- without including the partition key. uk_rfid_card_serial above includes
-- created_at to satisfy Postgres partitioning rules; true global uniqueness
-- on serial must be enforced at the application/import layer (check across
-- all partitions before insert), since cards are only ever inserted once
-- at import time and serial never changes afterward.


-- ============================================================
-- 12. stock_import_batch — tracks each excel-upload import event
--     against a provider_serial range. One provider_serial range
--     may have many import batches over time (partial shipments).
-- ============================================================
CREATE TABLE stock_import_batch (
    import_batch_id   bigserial PRIMARY KEY,
    import_batch_code varchar(100) NOT NULL UNIQUE,
    transaction_id    bigint NOT NULL,            -- soft ref → stock_transaction (1:1, transaction_type=1)
    provider_serial_id bigint NOT NULL,           -- soft ref → provider_serial (range this batch draws from)
    goods_id          bigint NOT NULL,            -- soft ref → goods (denorm from provider_serial, for listing/filter)
    provider_org_id   bigint NOT NULL,            -- soft ref → organization (denorm from provider_serial)
    quantity          int DEFAULT 0 NOT NULL,
    expiry_date       date NOT NULL,              -- from excel/form, applied to every card in this batch
    imported_at       timestamptz DEFAULT now() NOT NULL,
    status            smallint DEFAULT 1 NOT NULL, -- 1:active 2:cancelled (mirrors stock_transaction.status)
    created_by        bigint,                     -- soft ref → staff
    note              varchar(1000),
    created_at        timestamptz DEFAULT now() NOT NULL,
    updated_at        timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_simport_provider_serial ON stock_import_batch (provider_serial_id);
CREATE INDEX idx_simport_transaction     ON stock_import_batch (transaction_id);
CREATE INDEX idx_simport_goods           ON stock_import_batch (goods_id);
CREATE INDEX idx_simport_provider        ON stock_import_batch (provider_org_id);
CREATE INDEX idx_simport_created_at      ON stock_import_batch (created_at DESC);
CREATE INDEX idx_simport_expiry          ON stock_import_batch (expiry_date);
CREATE INDEX idx_simport_status          ON stock_import_batch (status);

-- ============================================================
-- 8. card_history — audit trail of status/location changes (partitioned by changed_at, yearly)
-- ============================================================
CREATE TABLE card_history (
    log_id            bigint NOT NULL,
    card_id           bigint NOT NULL,          -- soft ref → rfid_card
    serial            varchar(100) NOT NULL,    -- denorm
    etag_number       varchar(100),             -- denorm
    old_org_id        bigint,
    new_org_id        bigint,
    old_goods_status  smallint,
    new_goods_status  smallint,
    old_stock_status  smallint,
    new_stock_status  smallint,
    ref_transaction_id bigint,                  -- soft ref → stock_transaction
    changed_by        bigint,                   -- soft ref → staff
    note              varchar(1000),
    changed_at        timestamptz DEFAULT now() NOT NULL,
    CONSTRAINT pk_card_history PRIMARY KEY (log_id, changed_at)
) PARTITION BY RANGE (changed_at);

CREATE SEQUENCE card_history_id_seq;

CREATE TABLE card_history_2025 PARTITION OF card_history
    FOR VALUES FROM ('2025-01-01') TO ('2026-01-01');
CREATE TABLE card_history_2026 PARTITION OF card_history
    FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
CREATE TABLE card_history_2027 PARTITION OF card_history
    FOR VALUES FROM ('2027-01-01') TO ('2028-01-01');

CREATE INDEX idx_history_card_time ON card_history (card_id, changed_at DESC);
CREATE INDEX idx_history_serial    ON card_history (serial);
CREATE INDEX idx_history_etag      ON card_history (etag_number);
CREATE INDEX idx_history_txn       ON card_history (ref_transaction_id);
CREATE INDEX idx_history_changed_at ON card_history (changed_at DESC);


-- ============================================================
-- 9. stock_transaction — header for import/distribute/recall
-- ============================================================
CREATE TABLE stock_transaction (
    transaction_id   bigserial PRIMARY KEY,
    transaction_code varchar(100) NOT NULL UNIQUE,
    transaction_type smallint NOT NULL,         -- 1:import 2:distribute 3:recall
    from_org_id      bigint,                    -- null = central warehouse / provider
    to_org_id        bigint,
    total_quantity   int DEFAULT 0 NOT NULL,
    status           smallint DEFAULT 1 NOT NULL, -- 1:active 2:cancelled
    created_by       bigint,                    -- soft ref → staff (actor trace)
    completed_by     bigint,
    note             varchar(1000),
    created_at       timestamptz DEFAULT now() NOT NULL,
    completed_at     timestamptz,
    updated_at       timestamptz DEFAULT now() NOT NULL
);
CREATE INDEX idx_txn_created_at  ON stock_transaction (created_at DESC);
CREATE INDEX idx_txn_created_by  ON stock_transaction (created_by);
CREATE INDEX idx_txn_from_org    ON stock_transaction (from_org_id);
CREATE INDEX idx_txn_to_org      ON stock_transaction (to_org_id);
CREATE INDEX idx_txn_type_status ON stock_transaction (transaction_type, status);


-- ============================================================
-- 10. stock_movement_item — per-card line detail (partitioned by created_at, yearly)
-- ============================================================
CREATE TABLE stock_movement_item (
    item_id          bigint NOT NULL,
    transaction_id   bigint NOT NULL,           -- soft ref → stock_transaction
    card_id          bigint NOT NULL,           -- soft ref → rfid_card
    serial           varchar(100) NOT NULL,
    etag_number      varchar(100),
    old_org_id       bigint,
    new_org_id       bigint,
    old_goods_status smallint,
    new_goods_status smallint,
    old_stock_status smallint,
    new_stock_status smallint,
    created_at       timestamptz DEFAULT now() NOT NULL,
    CONSTRAINT pk_stock_movement_item PRIMARY KEY (item_id, created_at)
) PARTITION BY RANGE (created_at);

CREATE SEQUENCE stock_movement_item_id_seq;

CREATE TABLE stock_movement_item_2025 PARTITION OF stock_movement_item
    FOR VALUES FROM ('2025-01-01') TO ('2026-01-01');
CREATE TABLE stock_movement_item_2026 PARTITION OF stock_movement_item
    FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
CREATE TABLE stock_movement_item_2027 PARTITION OF stock_movement_item
    FOR VALUES FROM ('2027-01-01') TO ('2028-01-01');

CREATE INDEX idx_smi_transaction ON stock_movement_item (transaction_id);
CREATE INDEX idx_smi_card        ON stock_movement_item (card_id);
CREATE INDEX idx_smi_serial      ON stock_movement_item (serial);


-- ============================================================
-- 11. stock_balance — aggregated current quantities (cache)
-- ============================================================
CREATE TABLE stock_balance (
    balance_id     bigserial PRIMARY KEY,
    org_id         bigint,             -- null = central warehouse
    goods_id       bigint NOT NULL,
    provider_org_id bigint,
    goods_status   smallint DEFAULT 1 NOT NULL,
    stock_status   smallint NOT NULL,
    quantity       int DEFAULT 0 NOT NULL,
    updated_at     timestamptz DEFAULT now() NOT NULL,
    CONSTRAINT uk_stock_balance UNIQUE (org_id, goods_id, provider_org_id, goods_status, stock_status)
);
CREATE INDEX idx_balance_org     ON stock_balance (org_id);
CREATE INDEX idx_balance_goods   ON stock_balance (goods_id);
CREATE INDEX idx_balance_status  ON stock_balance (stock_status);
CREATE INDEX idx_balance_dashboard ON stock_balance (org_id, goods_id, stock_status);



-- ============================================================
-- End of DDL
-- ============================================================





-- ============================================================
-- fn_apply_stock_movement
--
-- Single choke point for ALL changes to rfid_card.stock_status /
-- current_org_id after initial import. Called by import, distribute,
-- and recall flows after the stock_transaction header row exists.
--
-- Responsibilities (atomic, single transaction):
--   1. Validate every card's CURRENT stock_status matches p_expected_old_status
--      (if provided) — reject the whole call if any card fails.
--   2. Update rfid_card (stock_status, current_org_id, instock_at/outstock_at)
--   3. Insert card_history rows (old -> new snapshot)
--   4. Insert stock_movement_item rows (old -> new snapshot)
--   5. Decrement stock_balance for old (org, goods, provider, status) groups
--   6. Upsert/increment stock_balance for new (org, goods, provider, status) groups
--   7. Update stock_transaction.total_quantity and completed fields
--
-- Returns: TABLE(card_id bigint, ok boolean, error_msg text)
--   - one row per input card_id, so callers can see exactly which
--     cards succeeded/failed without the whole call necessarily aborting,
--     UNLESS p_strict = true, in which case ANY failure rolls back everything.
-- ============================================================

CREATE OR REPLACE FUNCTION rfid_owner.fn_apply_stock_movement(
    p_transaction_id      bigint,
    p_card_ids            bigint[],
    p_new_stock_status    smallint,
    p_new_org_id          bigint,            -- NULL = central warehouse
    p_actor_staff_id      bigint,
    p_expected_old_status smallint DEFAULT NULL,  -- NULL = no validation
    p_strict              boolean DEFAULT true,
    p_note                varchar DEFAULT NULL
)
RETURNS TABLE(card_id bigint, ok boolean, error_msg text)
LANGUAGE plpgsql
AS $$
DECLARE
    v_now           timestamptz := now();
    v_bad_count     int;
    v_history_id    bigint;
    v_item_id       bigint;
BEGIN
    -- ------------------------------------------------------------
    -- 0. Build a working set of the cards with their CURRENT state
    -- ------------------------------------------------------------
    CREATE TEMP TABLE _cards_before ON COMMIT DROP AS
    SELECT
        c.card_id,
        c.serial,
        c.etag_number,
        c.goods_id,
        c.provider_org_id,
        c.goods_status      AS old_goods_status,
        c.stock_status      AS old_stock_status,
        c.current_org_id    AS old_org_id
    FROM rfid_card c
    WHERE c.card_id = ANY(p_card_ids);

    -- ------------------------------------------------------------
    -- 1. Validation: every requested card must exist
    -- ------------------------------------------------------------
    SELECT count(*) INTO v_bad_count
    FROM unnest(p_card_ids) AS req(card_id)
    LEFT JOIN _cards_before b ON b.card_id = req.card_id
    WHERE b.card_id IS NULL;

    IF v_bad_count > 0 THEN
        IF p_strict THEN
            RAISE EXCEPTION 'fn_apply_stock_movement: % card_id(s) not found', v_bad_count;
        END IF;
    END IF;

    -- ------------------------------------------------------------
    -- 2. Validation: expected old status (if requested)
    -- ------------------------------------------------------------
    IF p_expected_old_status IS NOT NULL THEN
        SELECT count(*) INTO v_bad_count
        FROM _cards_before
        WHERE old_stock_status IS DISTINCT FROM p_expected_old_status;

        IF v_bad_count > 0 THEN
            IF p_strict THEN
                RAISE EXCEPTION
                    'fn_apply_stock_movement: % card(s) not in expected stock_status %',
                    v_bad_count, p_expected_old_status;
            END IF;
        END IF;
    END IF;

    -- ------------------------------------------------------------
    -- 3. Update rfid_card for valid cards only
    --    (instock_at set on import-like transitions where new status = in-stock;
    --     outstock_at set when leaving central warehouse / being issued)
    -- ------------------------------------------------------------
    UPDATE rfid_card c
    SET stock_status   = p_new_stock_status,
        current_org_id = p_new_org_id,
        instock_at     = CASE
                            WHEN p_new_stock_status = 1 AND c.instock_at IS NULL
                            THEN v_now ELSE c.instock_at
                          END,
        outstock_at    = CASE
                            WHEN p_new_org_id IS NOT NULL AND c.current_org_id IS NULL
                            THEN v_now ELSE c.outstock_at
                          END,
        updated_at     = v_now
    FROM _cards_before b
    WHERE c.card_id = b.card_id
      AND (p_expected_old_status IS NULL OR b.old_stock_status = p_expected_old_status);

    -- ------------------------------------------------------------
    -- 4. Insert card_history (only for cards actually updated)
    -- ------------------------------------------------------------
    SELECT nextval('rfid_owner.card_history_id_seq') INTO v_history_id; -- reserve starting id

    INSERT INTO card_history (
        log_id, card_id, serial, etag_number,
        old_org_id, new_org_id,
        old_goods_status, new_goods_status,
        old_stock_status, new_stock_status,
        ref_transaction_id, changed_by, note, changed_at
    )
    SELECT
        v_history_id + (row_number() OVER () - 1),
        b.card_id, b.serial, b.etag_number,
        b.old_org_id, p_new_org_id,
        b.old_goods_status, b.old_goods_status,   -- goods_status unchanged by movement
        b.old_stock_status, p_new_stock_status,
        p_transaction_id, p_actor_staff_id, p_note, v_now
    FROM _cards_before b
    WHERE p_expected_old_status IS NULL OR b.old_stock_status = p_expected_old_status;

    -- advance the sequence past the ids we just used
    PERFORM setval('rfid_owner.card_history_id_seq',
                    v_history_id + (SELECT count(*) FROM _cards_before
                                     WHERE p_expected_old_status IS NULL
                                        OR old_stock_status = p_expected_old_status) - 1,
                    true);

    -- ------------------------------------------------------------
    -- 5. Insert stock_movement_item
    -- ------------------------------------------------------------
    SELECT nextval('rfid_owner.stock_movement_item_id_seq') INTO v_item_id;

    INSERT INTO stock_movement_item (
        item_id, transaction_id, card_id, serial, etag_number,
        old_org_id, new_org_id,
        old_goods_status, new_goods_status,
        old_stock_status, new_stock_status,
        created_at
    )
    SELECT
        v_item_id + (row_number() OVER () - 1),
        p_transaction_id, b.card_id, b.serial, b.etag_number,
        b.old_org_id, p_new_org_id,
        b.old_goods_status, b.old_goods_status,
        b.old_stock_status, p_new_stock_status,
        v_now
    FROM _cards_before b
    WHERE p_expected_old_status IS NULL OR b.old_stock_status = p_expected_old_status;

    PERFORM setval('rfid_owner.stock_movement_item_id_seq',
                    v_item_id + (SELECT count(*) FROM _cards_before
                                  WHERE p_expected_old_status IS NULL
                                     OR old_stock_status = p_expected_old_status) - 1,
                    true);

    -- ------------------------------------------------------------
    -- 6. Decrement stock_balance for OLD (org, goods, provider, status) groups
    -- ------------------------------------------------------------
    UPDATE stock_balance sb
    SET quantity = sb.quantity - g.cnt,
        updated_at = v_now
    FROM (
        SELECT old_org_id AS org_id, goods_id, provider_org_id,
               old_goods_status AS goods_status, old_stock_status AS stock_status,
               count(*) AS cnt
        FROM _cards_before
        WHERE p_expected_old_status IS NULL OR old_stock_status = p_expected_old_status
        GROUP BY old_org_id, goods_id, provider_org_id, old_goods_status, old_stock_status
    ) g
    WHERE sb.org_id IS NOT DISTINCT FROM g.org_id
      AND sb.goods_id = g.goods_id
      AND sb.provider_org_id IS NOT DISTINCT FROM g.provider_org_id
      AND sb.goods_status = g.goods_status
      AND sb.stock_status = g.stock_status;

    -- ------------------------------------------------------------
    -- 7. Upsert/increment stock_balance for NEW (org, goods, provider, status) groups
    -- ------------------------------------------------------------
    INSERT INTO stock_balance (org_id, goods_id, provider_org_id, goods_status, stock_status, quantity, updated_at)
    SELECT
        p_new_org_id, goods_id, provider_org_id,
        old_goods_status, p_new_stock_status, count(*), v_now
    FROM _cards_before
    WHERE p_expected_old_status IS NULL OR old_stock_status = p_expected_old_status
    GROUP BY goods_id, provider_org_id, old_goods_status
    ON CONFLICT (org_id, goods_id, provider_org_id, goods_status, stock_status)
    DO UPDATE SET quantity = stock_balance.quantity + EXCLUDED.quantity,
                  updated_at = v_now;

    -- ------------------------------------------------------------
    -- 8. Update stock_transaction
    -- ------------------------------------------------------------
    UPDATE stock_transaction
    SET total_quantity = (SELECT count(*) FROM _cards_before
                           WHERE p_expected_old_status IS NULL
                              OR old_stock_status = p_expected_old_status),
        completed_by    = p_actor_staff_id,
        completed_at    = v_now,
        updated_at      = v_now
    WHERE transaction_id = p_transaction_id;

    -- ------------------------------------------------------------
    -- 9. Return per-card result
    -- ------------------------------------------------------------
    RETURN QUERY
    SELECT
        req.card_id,
        (b.card_id IS NOT NULL
            AND (p_expected_old_status IS NULL OR b.old_stock_status = p_expected_old_status)
        ) AS ok,
        CASE
            WHEN b.card_id IS NULL THEN 'card_id not found'
            WHEN p_expected_old_status IS NOT NULL AND b.old_stock_status IS DISTINCT FROM p_expected_old_status
                THEN format('expected stock_status=%s but card has stock_status=%s',
                             p_expected_old_status, b.old_stock_status)
            ELSE NULL
        END AS error_msg
    FROM unnest(p_card_ids) AS req(card_id)
    LEFT JOIN _cards_before b ON b.card_id = req.card_id;

END;
$$;

-- ============================================================
-- Usage examples
-- ============================================================

-- IMPORT: cards move from "under review" (0) to "in-stock" (1), org stays NULL
-- SELECT * FROM fn_apply_stock_movement(
--   p_transaction_id := 1001,
--   p_card_ids := ARRAY[1,2,3],
--   p_new_stock_status := 1,
--   p_new_org_id := NULL,
--   p_actor_staff_id := 5,
--   p_expected_old_status := 0,
--   p_strict := true
-- );

-- DISTRIBUTE: cards move from in-stock (1) at central to issued (3) at agency 200
-- SELECT * FROM fn_apply_stock_movement(
--   p_transaction_id := 1002,
--   p_card_ids := ARRAY[1,2,3],
--   p_new_stock_status := 3,
--   p_new_org_id := 200,
--   p_actor_staff_id := 5,
--   p_expected_old_status := 1,
--   p_strict := true
-- );

-- RECALL: cards move from issued (3) at agency back to in-stock (1) at central
-- SELECT * FROM fn_apply_stock_movement(
--   p_transaction_id := 1003,
--   p_card_ids := ARRAY[1,2,3],
--   p_new_stock_status := 1,
--   p_new_org_id := NULL,
--   p_actor_staff_id := 5,
--   p_expected_old_status := 3,
--   p_strict := true
-- );



======================

erDiagram
  ORGANIZATION ||--o{ ORGANIZATION : "parent of"
  ORGANIZATION ||--o{ STAFF : employs
  ORGANIZATION ||--o{ PROVIDER_SERIAL : provides
  ORGANIZATION ||--o{ RFID_CARD : originates
  ORGANIZATION ||--o{ RFID_CARD : "currently holds"
  ORGANIZATION ||--o{ STOCK_TRANSACTION : "from/to"
  ORGANIZATION ||--o{ STOCK_BALANCE : has

  STAFF ||--o{ PROVIDER_SERIAL : creates
  STAFF ||--o{ STOCK_TRANSACTION : "creates/completes"
  STAFF ||--o{ CARD_HISTORY : "changes (actor)"

  GOODS_GROUP ||--o{ GOODS : groups

  GOODS ||--o{ PROVIDER_SERIAL : "is type of"
  GOODS ||--o{ RFID_CARD : "is type of"
  GOODS ||--o{ STOCK_BALANCE : aggregates

  PROVIDER_SERIAL ||--o{ RFID_CARD : produces

  RFID_CARD ||--o{ CARD_HISTORY : "has history"
  RFID_CARD ||--o{ STOCK_MOVEMENT_ITEM : "moved in"

  STOCK_TRANSACTION ||--o{ STOCK_MOVEMENT_ITEM : contains
  STOCK_TRANSACTION ||--o{ CARD_HISTORY : references

  DOMAIN_VALUE ||--o{ RFID_CARD : "defines status of"
  DOMAIN_VALUE ||--o{ STOCK_TRANSACTION : "defines type of"
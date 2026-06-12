# RFID Card Management System — Screen Planning
## All Features
1. Quản lý nhập kho thẻ RFID theo lô  (có)
2. Quản lý xuất kho thẻ RFID (có)
3. Quản lý tồn kho thẻ RFID  (có)
4. Quản lý phân phối thẻ RFID cho đại lý (có)
5. Quản lý thu hồi thẻ RFID  (có)
6. Quản lý lô sản xuất thẻ RFID  (có)
7. Tra cứu thẻ RFID trong kho   (có)
8. Tra cứu thẻ RFID tại đại lý (có)
9. Giám sát trạng thái vòng đời thẻ    (có)
10. Báo cáo tồn kho thẻ RFID   (có)
11. Báo cáo phân phối thẻ RFID  (có)
12. Thống kê vòng đời thẻ RFID  (có)
13. Quản lý đại lý phân phối thẻ RFID  (có)
14. Cảnh báo thẻ RFID sắp hết hạn  (có)
15. Cảnh báo kho thẻ RFID sắp hết  (có)
16. Quản lý thông tin nhân viên cấp phát thẻ   (chưa đủ thông tin nghiệp vụ để làm) 
17. Kết xuất báo cáo vòng đời thẻ RFID  (có)
---
## Screen Planning
### Phân hệ 1 — Batch Management (`Quản lý lô`)
**Features covered:** 6. Quản lý lô sản xuất thẻ RFID, 1. Quản lý nhập kho thẻ RFID theo lô
**Screens:**
- **Batch List** — list all production batches; columns: batch code, provider, goods type, serial range, quantity, status, created date
- **Batch Detail / Import Receipt** — view batch info and serials; trigger warehouse import; link responsible staff
> Batch and Import are in the same module because an import is always born from a batch.
---
### Phân hệ 2 — Inventory Management (`Quản lý kho`)
**Features covered:** 3. Quản lý tồn kho thẻ RFID, 7. Tra cứu thẻ RFID trong kho, 15. Cảnh báo kho thẻ RFID sắp hết
**Screens:**
- **Inventory Dashboard** — aggregated stock by organization, goods group, goods type; low-stock alert section inline
- **Card Lookup — Warehouse** — search individual RFID cards in central warehouse; filter by serial, etag number, stock status, date range
> Low-stock alert is a collapsible panel on the dashboard, not a separate screen.
---
### Phân hệ 3 — Distribution Management (`Quản lý phân phối & thu hồi`)
**Features covered:** 4. Quản lý phân phối thẻ RFID cho đại lý, 5. Quản lý thu hồi thẻ RFID, 2. Quản lý xuất kho thẻ RFID, 8. Tra cứu thẻ RFID tại đại lý
 
**Screens:**
- **Distribution Order List** — list all distribution orders; filter by from/to organization, status, date
- **Distribution Order Detail / Create** — create or view a distribution order; pick serials from stock; track approval workflow (draft → submitted → approved → completed)
- **Recall Order List** — list all recall orders (cards returned from agencies)
- **Recall Order Detail / Create** — record a recall; select serials being returned; link to original distribution order
- **Card Lookup — Agency** — read-only view of cards currently at a specific agency; filter by serial, etag number, status
> Distribution and recall are separate list+detail pairs because their direction and business rules differ enough to warrant separate flows.
---
### Phân hệ 4 — Lifecycle Monitor (`Giám sát vòng đời thẻ`)
**Features covered:** 9. Giám sát trạng thái vòng đời thẻ, 14. Cảnh báo thẻ RFID sắp hết hạn, 12. Thống kê vòng đời thẻ RFID, 17. Kết xuất báo cáo vòng đời thẻ RFID
 
**Screens:**
- **Lifecycle Monitor** — search by serial or etag; display full status transition history (old status → new status, timestamp, triggered by); expiry warning surfaced inline for cards nearing expiry date
- **Lifecycle Statistics & Export** — aggregated stats by status, organization, time period; export to Excel
> Export is a button within the Statistics screen, not a standalone screen.
---
### Phân hệ 5 — Reports (`Báo cáo`)
**Features covered:** 10. Báo cáo tồn kho thẻ RFID, 11. Báo cáo phân phối thẻ RFID
 
**Screens:**
- **Inventory Report** — stock snapshot by date, organization, goods type; export to Excel
- **Distribution Report** — distribution summary by agency, date range, order type; export to Excel
---
 
### Phân hệ 6 — Master Data (`Danh mục`)
**Features covered:** 13. Quản lý đại lý phân phối thẻ RFID, 16. Quản lý thông tin nhân viên cấp phát thẻ
 
**Screens:**
- **Organization Management** — CRUD for providers and agencies; tree view for agency hierarchy via parent_org_id / code_path
- **Staff Management** — CRUD for internal staff; filter by status
---
## Data desgin 
1. Card Identity Model
An RFID card has two identifiers in the SM_OWNER reference:
- SERIAL — the physical/manufacturer serial (theo lô)  
- ETAG_NUMBER — the logical RFID tag number (theo thẻ) 
2. Etag state
0 - Đang kiểm duyệt (under review)
1 - In-stock (available)
2 - Blocked
3 - Sold / Issued to customer
4 - Đang xuất trả NCC (pending return to provider)
5 - Đã xuất trả NCC (returned to provider)
6 - Hủy (destroyed/cancelled)
7 - Hàng thiếu mất (lost/missing)
8 - Het han su dung (expired)



erDiagram

    organization {
        bigint org_id
        varchar org_code
        varchar org_name
        smallint org_type "1:provider 2:agency 3:both"
        bigint parent_org_id "self-ref, null for root"
        varchar code_path
        varchar contract_no
        date contract_date
        varchar contact_name
        varchar contact_phone
        varchar contact_email
        varchar province
        varchar district
        varchar address_line
        smallint status "1:active 0:inactive"
        timestamptz created_at
        timestamptz updated_at
    }

    staff {
        bigint staff_id
        varchar staff_code
        varchar staff_name
        varchar username
        varchar phone
        varchar email
        smallint status "1:active 0:inactive"
        timestamptz created_at
        timestamptz updated_at
    }

    rfid_card_type {
        bigint card_type_id
        varchar type_code
        varchar type_name
        int expiry_months "default 36"
        smallint status
        timestamptz created_at
        timestamptz updated_at
    }

    batch {
        bigint batch_id
        varchar batch_code
        bigint provider_org_id "soft ref → organization"
        bigint card_type_id "soft ref → rfid_card_type"
        varchar serial_from
        varchar serial_to
        int total_quantity
        smallint status "0:draft 1:confirmed 2:imported 3:cancelled"
        bigint created_by "soft ref → staff"
        varchar note
        timestamptz created_at
        timestamptz updated_at
    }

    rfid_card {
        bigint card_id
        varchar serial
        bigint batch_id "soft ref → batch"
        bigint card_type_id "soft ref → rfid_card_type"
        bigint provider_org_id "soft ref → organization"
        smallint card_status "0:review 1:in-stock 2:blocked 3:issued 4:pending-return 5:returned 6:destroyed 7:lost 8:expired"
        bigint current_org_id "soft ref → organization, null=central warehouse"
        date import_date
        date expiry_date "import_date + expiry_months"
        timestamptz created_at
        timestamptz updated_at
    }

    card_etag_binding {
        bigint binding_id
        bigint card_id "soft ref → rfid_card"
        varchar serial "denorm"
        varchar etag_number
        varchar itc
        varchar pid
        boolean is_active "only 1 active per card"
        bigint bound_by "soft ref → staff"
        timestamptz bound_at
        timestamptz unbound_at "null if still active"
    }

    card_status_log {
        bigint log_id
        bigint card_id "soft ref → rfid_card"
        varchar serial "denorm"
        smallint old_status
        smallint new_status
        bigint changed_by "soft ref → staff"
        bigint ref_order_id "soft ref → transfer_order, nullable"
        bigint ref_receipt_id "soft ref → import_receipt, nullable"
        varchar note
        timestamptz changed_at
    }

    import_receipt {
        bigint receipt_id
        varchar receipt_code
        bigint batch_id "soft ref → batch"
        bigint created_by "soft ref → staff"
        date import_date
        int total_quantity
        int good_quantity
        int defect_quantity
        smallint status "0:draft 1:confirmed 2:cancelled"
        varchar note
        timestamptz created_at
        timestamptz updated_at
    }

    import_receipt_line {
        bigint line_id
        bigint receipt_id "soft ref → import_receipt"
        bigint card_id "soft ref → rfid_card"
        varchar serial "denorm"
        smallint goods_condition "1:normal 2:defective"
        varchar note
    }

    transfer_order {
        bigint transfer_id
        varchar transfer_code
        smallint transfer_type "1:distribute 2:recall 3:inter-agency"
        bigint from_org_id "soft ref → organization"
        bigint to_org_id "soft ref → organization"
        int total_quantity
        smallint status "0:draft 1:approved 2:in-transit 3:completed 4:cancelled"
        bigint created_by "soft ref → staff"
        bigint approved_by "soft ref → staff"
        timestamptz created_at
        timestamptz approved_at
        timestamptz completed_at
        varchar note
        timestamptz updated_at
    }

    transfer_order_line {
        bigint line_id
        bigint transfer_id "soft ref → transfer_order"
        bigint card_id "soft ref → rfid_card"
        varchar serial "denorm"
        smallint goods_condition "1:normal 2:defective"
        varchar note
    }

    organization        ||--o{ organization         : "parent hierarchy"
    organization        ||--o{ batch                : "provides cards"
    organization        ||--o{ rfid_card            : "current location"
    organization        ||--o{ transfer_order       : "from org"
    organization        ||--o{ transfer_order       : "to org"

    staff               ||--o{ batch                : "created_by"
    staff               ||--o{ import_receipt       : "created_by"
    staff               ||--o{ transfer_order       : "created_by / approved_by"
    staff               ||--o{ card_etag_binding    : "bound_by"
    staff               ||--o{ card_status_log      : "changed_by"

    rfid_card_type      ||--o{ batch                : "card type"
    rfid_card_type      ||--o{ rfid_card            : "card type"

    batch               ||--o{ rfid_card            : "produces"
    batch               ||--o{ import_receipt       : "imported via"

    rfid_card           ||--o{ card_etag_binding    : "etag history"
    rfid_card           ||--o{ card_status_log      : "lifecycle events"
    rfid_card           ||--o{ import_receipt_line  : "import detail"
    rfid_card           ||--o{ transfer_order_line  : "transfer detail"

    import_receipt      ||--o{ import_receipt_line  : "line items"
    transfer_order      ||--o{ transfer_order_line  : "line items"

-- ============================================================
-- SCHEMA  : rfid_owner
-- DATABASE: PostgreSQL
-- CONVENTION: snake_case, no FK constraints, soft relations
-- IDs     : BIGINT, application-generated
-- TIMESTAMPS: TIMESTAMPTZ (store UTC, display UTC+7)
-- TABLES  : 13
-- ============================================================

CREATE SCHEMA IF NOT EXISTS rfid_owner;
SET search_path TO rfid_owner;


-- rfid_owner.card_etag_binding definition

-- Drop table

-- DROP TABLE card_etag_binding;

CREATE TABLE card_etag_binding ( binding_id int8 DEFAULT nextval('rfid_owner.card_etag_binding_id_seq'::regclass) NOT NULL, card_id int8 NOT NULL, serial varchar(100) NOT NULL, etag_number varchar(100) NOT NULL, itc varchar(100) NULL, pid varchar(100) NULL, is_active bool DEFAULT true NOT NULL, bound_by int8 NULL, bound_at timestamptz DEFAULT now() NOT NULL, unbound_at timestamptz NULL, CONSTRAINT pk_card_etag_binding PRIMARY KEY (binding_id));
CREATE INDEX idx_etag_card ON rfid_owner.card_etag_binding USING btree (card_id);
CREATE INDEX idx_etag_number ON rfid_owner.card_etag_binding USING btree (etag_number);
CREATE INDEX idx_etag_serial ON rfid_owner.card_etag_binding USING btree (serial);
CREATE UNIQUE INDEX uk_etag_active_card ON rfid_owner.card_etag_binding USING btree (card_id) WHERE (is_active = true);
CREATE UNIQUE INDEX uk_etag_active_number ON rfid_owner.card_etag_binding USING btree (etag_number) WHERE (is_active = true);


-- rfid_owner.card_lifecycle_log definition

-- Drop table

-- DROP TABLE card_lifecycle_log;

CREATE TABLE card_lifecycle_log ( log_id int8 DEFAULT nextval('rfid_owner.card_lifecycle_log_id_seq'::regclass) NOT NULL, card_id int8 NOT NULL, serial varchar(100) NOT NULL, etag_number varchar(100) NULL, old_org_id int8 NULL, new_org_id int8 NULL, old_goods_status int2 NULL, new_goods_status int2 NULL, old_stock_status int2 NULL, new_stock_status int2 NULL, ref_order_id int8 NULL, ref_movement_id int8 NULL, changed_by int8 NULL, reason_id int8 NULL, note varchar(1000) NULL, changed_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_card_lifecycle_log PRIMARY KEY (log_id));
CREATE INDEX idx_lifecycle_card_time ON rfid_owner.card_lifecycle_log USING btree (card_id, changed_at DESC);
CREATE INDEX idx_lifecycle_changed_at ON rfid_owner.card_lifecycle_log USING btree (changed_at DESC);
CREATE INDEX idx_lifecycle_etag ON rfid_owner.card_lifecycle_log USING btree (etag_number);
CREATE INDEX idx_lifecycle_movement ON rfid_owner.card_lifecycle_log USING btree (ref_movement_id);
CREATE INDEX idx_lifecycle_order ON rfid_owner.card_lifecycle_log USING btree (ref_order_id);
CREATE INDEX idx_lifecycle_serial ON rfid_owner.card_lifecycle_log USING btree (serial);


-- rfid_owner.domain_value definition

-- Drop table

-- DROP TABLE domain_value;

CREATE TABLE domain_value ( domain_id int8 NOT NULL, domain_type varchar(50) NOT NULL, code varchar(50) NOT NULL, "name" varchar(200) NOT NULL, value varchar(100) NULL, parent_id int8 NULL, sort_order int4 DEFAULT 0 NOT NULL, status int2 DEFAULT 1 NOT NULL, description varchar(500) NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_domain_value PRIMARY KEY (domain_id), CONSTRAINT uk_domain_value_type_code UNIQUE (domain_type, code));
CREATE INDEX idx_domain_status ON rfid_owner.domain_value USING btree (status);
CREATE INDEX idx_domain_type ON rfid_owner.domain_value USING btree (domain_type);


-- rfid_owner.goods definition

-- Drop table

-- DROP TABLE goods;

CREATE TABLE goods ( goods_id int8 NOT NULL, goods_code varchar(100) NOT NULL, goods_name varchar(200) NOT NULL, goods_group_id int8 NOT NULL, management_type int2 DEFAULT 3 NOT NULL, expiry_months int4 DEFAULT 36 NOT NULL, description varchar(500) NULL, status int2 DEFAULT 1 NOT NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_goods PRIMARY KEY (goods_id), CONSTRAINT uk_goods_code UNIQUE (goods_code));
CREATE INDEX idx_goods_group ON rfid_owner.goods USING btree (goods_group_id);
CREATE INDEX idx_goods_status ON rfid_owner.goods USING btree (status);


-- rfid_owner.goods_group definition

-- Drop table

-- DROP TABLE goods_group;

CREATE TABLE goods_group ( goods_group_id int8 NOT NULL, goods_group_code varchar(50) NOT NULL, goods_group_name varchar(200) NOT NULL, description varchar(500) NULL, status int2 DEFAULT 1 NOT NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_goods_group PRIMARY KEY (goods_group_id), CONSTRAINT uk_goods_group_code UNIQUE (goods_group_code));


-- rfid_owner.inventory_balance definition

-- Drop table

-- DROP TABLE inventory_balance;

CREATE TABLE inventory_balance ( balance_id int8 DEFAULT nextval('rfid_owner.inventory_balance_id_seq'::regclass) NOT NULL, org_id int8 NULL, goods_id int8 NOT NULL, provider_org_id int8 NULL, goods_status int2 DEFAULT 1 NOT NULL, stock_status int2 NOT NULL, quantity int4 DEFAULT 0 NOT NULL, available_quantity int4 DEFAULT 0 NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_inventory_balance PRIMARY KEY (balance_id), CONSTRAINT uk_inventory_balance UNIQUE (org_id, goods_id, provider_org_id, goods_status, stock_status));
CREATE INDEX idx_balance_dashboard ON rfid_owner.inventory_balance USING btree (org_id, goods_id, stock_status);
CREATE INDEX idx_balance_goods ON rfid_owner.inventory_balance USING btree (goods_id);
CREATE INDEX idx_balance_org ON rfid_owner.inventory_balance USING btree (org_id);
CREATE INDEX idx_balance_stock_status ON rfid_owner.inventory_balance USING btree (stock_status);


-- rfid_owner.inventory_movement definition

-- Drop table

-- DROP TABLE inventory_movement;

CREATE TABLE inventory_movement ( movement_id int8 DEFAULT nextval('rfid_owner.inventory_movement_id_seq'::regclass) NOT NULL, movement_code varchar(100) NOT NULL, order_id int8 NULL, movement_type int2 NOT NULL, status int2 DEFAULT 0 NOT NULL, from_org_id int8 NULL, to_org_id int8 NULL, export_staff_id int8 NULL, import_staff_id int8 NULL, note varchar(1000) NULL, started_at timestamptz NULL, completed_at timestamptz NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_inventory_movement PRIMARY KEY (movement_id), CONSTRAINT uk_inventory_movement_code UNIQUE (movement_code));
CREATE INDEX idx_movement_completed_at ON rfid_owner.inventory_movement USING btree (completed_at DESC);
CREATE INDEX idx_movement_from_org ON rfid_owner.inventory_movement USING btree (from_org_id);
CREATE INDEX idx_movement_order ON rfid_owner.inventory_movement USING btree (order_id);
CREATE INDEX idx_movement_to_org ON rfid_owner.inventory_movement USING btree (to_org_id);
CREATE INDEX idx_movement_type_status ON rfid_owner.inventory_movement USING btree (movement_type, status);


-- rfid_owner.inventory_movement_serial definition

-- Drop table

-- DROP TABLE inventory_movement_serial;

CREATE TABLE inventory_movement_serial ( movement_serial_id int8 DEFAULT nextval('rfid_owner.inventory_movement_serial_id_seq'::regclass) NOT NULL, movement_id int8 NOT NULL, card_id int8 NOT NULL, serial varchar(100) NOT NULL, etag_number varchar(100) NULL, old_org_id int8 NULL, new_org_id int8 NULL, old_goods_status int2 NULL, new_goods_status int2 NULL, old_stock_status int2 NULL, new_stock_status int2 NULL, created_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_inventory_movement_serial PRIMARY KEY (movement_serial_id));
CREATE INDEX idx_mvserial_card ON rfid_owner.inventory_movement_serial USING btree (card_id);
CREATE INDEX idx_mvserial_movement ON rfid_owner.inventory_movement_serial USING btree (movement_id);
CREATE INDEX idx_mvserial_serial ON rfid_owner.inventory_movement_serial USING btree (serial);


-- rfid_owner.inventory_order definition

-- Drop table

-- DROP TABLE inventory_order;

CREATE TABLE inventory_order ( order_id int8 DEFAULT nextval('rfid_owner.inventory_order_id_seq'::regclass) NOT NULL, order_code varchar(100) NOT NULL, order_type int2 NOT NULL, status int2 DEFAULT 0 NOT NULL, from_org_id int8 NULL, to_org_id int8 NULL, total_quantity int4 DEFAULT 0 NOT NULL, created_by int8 NULL, approved_by int8 NULL, completed_by int8 NULL, reason_id int8 NULL, note varchar(1000) NULL, created_at timestamptz DEFAULT now() NOT NULL, submitted_at timestamptz NULL, approved_at timestamptz NULL, completed_at timestamptz NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_inventory_order PRIMARY KEY (order_id), CONSTRAINT uk_inventory_order_code UNIQUE (order_code));
CREATE INDEX idx_order_created_at ON rfid_owner.inventory_order USING btree (created_at DESC);
CREATE INDEX idx_order_created_by ON rfid_owner.inventory_order USING btree (created_by);
CREATE INDEX idx_order_from_org ON rfid_owner.inventory_order USING btree (from_org_id);
CREATE INDEX idx_order_to_org ON rfid_owner.inventory_order USING btree (to_org_id);
CREATE INDEX idx_order_type_status ON rfid_owner.inventory_order USING btree (order_type, status);


-- rfid_owner.organization definition

-- Drop table

-- DROP TABLE organization;

CREATE TABLE organization ( org_id int8 NOT NULL, org_code varchar(50) NOT NULL, org_name varchar(200) NOT NULL, org_type int2 NOT NULL, parent_org_id int8 NULL, code_path varchar(500) NULL, contract_no varchar(100) NULL, contract_date date NULL, contact_name varchar(100) NULL, contact_phone varchar(30) NULL, contact_email varchar(100) NULL, province varchar(100) NULL, district varchar(100) NULL, address_line varchar(500) NULL, status int2 DEFAULT 1 NOT NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_organization PRIMARY KEY (org_id), CONSTRAINT uk_organization_code UNIQUE (org_code));
CREATE INDEX idx_org_parent ON rfid_owner.organization USING btree (parent_org_id);
CREATE INDEX idx_org_status ON rfid_owner.organization USING btree (status);
CREATE INDEX idx_org_type ON rfid_owner.organization USING btree (org_type);


-- rfid_owner.provider_serial_batch definition

-- Drop table

-- DROP TABLE provider_serial_batch;

CREATE TABLE provider_serial_batch ( batch_id int8 DEFAULT nextval('rfid_owner.provider_serial_batch_id_seq'::regclass) NOT NULL, batch_code varchar(100) NOT NULL, provider_org_id int8 NOT NULL, goods_id int8 NOT NULL, serial_from varchar(100) NOT NULL, serial_to varchar(100) NOT NULL, total_quantity int4 NOT NULL, status int2 DEFAULT 0 NOT NULL, note varchar(1000) NULL, created_by int8 NULL, cancelled_by int8 NULL, cancelled_at timestamptz NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_provider_serial_batch PRIMARY KEY (batch_id), CONSTRAINT uk_provider_serial_batch_code UNIQUE (batch_code));
CREATE INDEX idx_batch_created_at ON rfid_owner.provider_serial_batch USING btree (created_at DESC);
CREATE INDEX idx_batch_goods ON rfid_owner.provider_serial_batch USING btree (goods_id);
CREATE INDEX idx_batch_provider ON rfid_owner.provider_serial_batch USING btree (provider_org_id);
CREATE INDEX idx_batch_provider_range ON rfid_owner.provider_serial_batch USING btree (provider_org_id, serial_from, serial_to);
CREATE INDEX idx_batch_status ON rfid_owner.provider_serial_batch USING btree (status);


-- rfid_owner.provider_serial_config definition

-- Drop table

-- DROP TABLE provider_serial_config;

CREATE TABLE provider_serial_config ( id bigserial NOT NULL, provider_org_id int8 NOT NULL, goods_id int8 NULL, serial_from varchar(50) NOT NULL, serial_to varchar(50) NOT NULL, note varchar(500) NULL, status int2 DEFAULT 1 NOT NULL, created_at timestamp DEFAULT now() NOT NULL, updated_at timestamp DEFAULT now() NOT NULL, CONSTRAINT provider_serial_config_pkey PRIMARY KEY (id));


-- rfid_owner.rfid_card definition

-- Drop table

-- DROP TABLE rfid_card;

CREATE TABLE rfid_card ( card_id int8 DEFAULT nextval('rfid_owner.rfid_card_id_seq'::regclass) NOT NULL, serial varchar(100) NOT NULL, serial_search varchar(20) NULL, etag_number varchar(100) NULL, itc varchar(100) NULL, pid varchar(100) NULL, batch_id int8 NULL, goods_id int8 NOT NULL, provider_org_id int8 NOT NULL, goods_status int2 DEFAULT 1 NOT NULL, stock_status int2 DEFAULT 0 NOT NULL, current_org_id int8 NULL, instock_at timestamptz NULL, outstock_at timestamptz NULL, expiry_date date NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_rfid_card PRIMARY KEY (card_id), CONSTRAINT uk_rfid_card_serial_provider UNIQUE (serial, provider_org_id));
CREATE INDEX idx_card_batch ON rfid_owner.rfid_card USING btree (batch_id);
CREATE INDEX idx_card_current_org ON rfid_owner.rfid_card USING btree (current_org_id);
CREATE INDEX idx_card_etag ON rfid_owner.rfid_card USING btree (etag_number);
CREATE INDEX idx_card_expiry ON rfid_owner.rfid_card USING btree (expiry_date);
CREATE INDEX idx_card_goods ON rfid_owner.rfid_card USING btree (goods_id);
CREATE INDEX idx_card_provider ON rfid_owner.rfid_card USING btree (provider_org_id);
CREATE INDEX idx_card_serial ON rfid_owner.rfid_card USING btree (serial);
CREATE INDEX idx_card_serial_search ON rfid_owner.rfid_card USING btree (serial_search);
CREATE INDEX idx_card_stock_org ON rfid_owner.rfid_card USING btree (stock_status, current_org_id);
CREATE INDEX idx_card_stock_org_goods ON rfid_owner.rfid_card USING btree (stock_status, current_org_id, goods_id);
CREATE INDEX idx_card_stock_status ON rfid_owner.rfid_card USING btree (stock_status);


-- rfid_owner.staff definition

-- Drop table

-- DROP TABLE staff;

CREATE TABLE staff ( staff_id int8 NOT NULL, staff_code varchar(50) NOT NULL, staff_name varchar(100) NOT NULL, username varchar(50) NULL, org_id int8 NULL, staff_type int2 DEFAULT 1 NOT NULL, phone varchar(20) NULL, email varchar(100) NULL, status int2 DEFAULT 1 NOT NULL, created_at timestamptz DEFAULT now() NOT NULL, updated_at timestamptz DEFAULT now() NOT NULL, CONSTRAINT pk_staff PRIMARY KEY (staff_id), CONSTRAINT uk_staff_code UNIQUE (staff_code));
CREATE INDEX idx_staff_org_id ON rfid_owner.staff USING btree (org_id);
CREATE INDEX idx_staff_status ON rfid_owner.staff USING btree (status);
CREATE INDEX idx_staff_type ON rfid_owner.staff USING btree (staff_type);

## Note for later work
- Tables missing sequence
- Some table might need adding index
- Some table might need adding trigger

---

## MVP (Phase 1) Progress

* **Scope:** Single-actor management app for Internal Staff.
* **Infrastructure:**
  * Initialized 13 core database tables and seed data.
  * Connected `IRfidRepositoryBase` to secondary `RfidDbContext` (`CSDL_RFID`).
  * Configured custom global `snake_case` and primary key mappings (`batch_id`, `org_id`, etc.) in EF Core.
  * Integrated **Dapper** into `RfidRepositoryBase` to bypass EF Core entity tracking restrictions and safely handle lightweight raw SQL parameter mappings for custom DTO responses.

* **Phân hệ 1 — Batch Management (`Quản lý lô`):**
  * **Screen 1: Batch List (`Quản lý nhập kho thẻ RFID theo lô`)** → **100% DONE**.
    * Backend: Implemented paginated LINQ join API using `GetPagedBatches`.
    * Frontend: Integrated with enterprise `<common-table>` widget, fixed parameter ordering, resolved routing catch-all, and added to the sidebar menu.

* **Phân hệ 2 — Inventory Management (`Quản lý tồn kho`):**
  * **Common Lookup Service** → **100% DONE**.
    * Backend: Created `RfidCommonLookupAppService` using fast raw queries to fetch `organization` (all and providers via `GetAllProvidersAsync`), `goods_group`, `goods`, and `domain_value` parameters.
  * **Screen 1: Inventory Dashboard (`Bảng kiểm tồn kho`)** → **100% DONE**.
    * Backend: Implemented fast Dapper-driven `GetPagedInventoryBalancesAsync` targeting the aggregated read-model cache (`inventory_balance`), using string filters (`OrgCode`/`GoodsCode`) instead of technical IDs.
    * Frontend: Configured the view wrapper with the `<sub-header>` layout and wired up `<common-table>`. Applied defensive row validation (`row ? ... : 'fieldName'`) inside the column definition matrices to permanently avoid PrimeNG sort-header crash traps.
  * **Screen 2: Card Lookup — Warehouse (`Tra cứu thẻ trong kho`)** → **100% DONE**.
    * Backend: Developed `GetPagedCardLookupAsync` to execute detailed filters directly on the `rfid_card` table, safely casting nullable runtime filters (`@FromDate::timestamptz`) to fit native PostgreSQL compilation requirements.
    * Frontend: Scaffolded the template layer using advanced filter grids. Fixed an NSwag client proxy positioning bug where pagination fields (`skipCount` and `maxResultCount`) were swapped out of sequence.

* **Phân hệ 3 — Distribution Management (`Quản lý phân phối & thu hồi`):**
  * **Core Distribution & Recall APIs** → **100% DONE (Backend API)**.
    * Backend: Developed `InboundDistributionAppService` to handle bulk state changes entirely via raw Dapper SQL executions, bypassing EF Core change-tracking overhead.
    * Data Logic: Implemented explicit status validations (`stock_status = 1` for distribution, `3` for recall) and introduced multi-table atomic loops updating individual card positions, appending historical trail inputs to `card_lifecycle_log`, and offsetting read-model summary totals inside `inventory_balance`.
  * **Screen 1 & 2: Distribution Panel & Recall Panel** → **100% DONE**.
    * Frontend: Implemented `distribution-order-list/` and `recall-order-list/` using the shared `<common-table>` multi-selection widget for rapid bulk actions.
    * Architecture: Applied structural `valueRef` defensive mapping matrices to prevent PrimeNG rendering faults and mapped HTML date bindings securely via Luxon pipelines.
    * Sidebar Integration: Resolved local visibility issues by bypassing unregistered permission guards and fully isolated Phân hệ 3 into its own dedicated menu branch sector (`DistributionRecallSector`) within the navigation layout.

* **Phân hệ 4 — Lifecycle Monitor (`Giám sát vòng đời thẻ`):**
  * **Screen 1: Lifecycle Monitor (`Giám sát vòng đời thẻ`)** → **100% DONE**.
    * Backend: Implemented `GetCardLifecycleTraceAsync` in `LifecycleMonitorAppService` — joins `rfid_card`, `card_etag_binding`, `card_lifecycle_log`, `staff`, `goods`, `organization`. Near-expiry threshold driven by `domain_value` (`RFID_CONFIG / NEAR_EXPIRY_DAYS`, default 30 days).
    * Frontend: Search by serial or etag; master info panel with stock status badge; inline near-expiry warning banner; chronological history table via `<common-table>`.
  * **Screen 2: Lifecycle Statistics & Export (`Thống kê & Xuất báo cáo`)** → **100% DONE**.
    * Backend: Implemented `GetLifecycleStatisticsAsync` — four parallel Dapper queries for status distribution, org distribution, trend over time (`DATE_TRUNC` with Daily/Weekly/Monthly granularity), and paginated near-expiry card list. Implemented `ExportLifecycleReportAsync` returning `byte[]` with one row per card (latest state via `DISTINCT ON`).
    * Frontend: Multi-select org/goods dropdowns, date range filters, granularity selector. Three `ngx-charts` visualizations (bar-horizontal, pie-chart, line-chart). Paginated near-expiry table. Excel export bypasses NSwag proxy — raw `HttpClient` POST with `responseType: 'blob'` and `abp.auth.getToken()` auth header, triggers browser download directly.
    * Infrastructure: Seeded `domain_value` config entry (`NEAR_EXPIRY_DAYS = 30`). Created `rfid-stock-status.ts` label map (status 0–8). Added `NgxChartsModule` to `main.module.ts`.

* **Phân hệ 5 — Reports (`Báo cáo & Thống kê`):** → **100% DONE**.
  * **Backend API Layer (`MEFOBASE.Application`):**
    * Created `IReportAppService` interface and `ReportAppService` implementation using Dapper raw SQL queries.
    * Implemented three report queries: Inventory Balance (`GetInventoryBalanceReportAsync`), Inventory Snapshot (`GetInventorySnapshotReportAsync`), and Distribution Summary/Detail (`GetDistributionReportAsync` / `GetDistributionDetailAsync`).
    * Implemented Excel export methods (`ExportInventoryBalanceReportAsync`, `ExportInventorySnapshotReportAsync`, `ExportDistributionReportAsync`) returning `byte[]` using **MiniExcel** for lightweight streaming generation.
    * Created `ReportController.cs` in `MEFOBASE.Web.Host` with direct MVC `FileResult` endpoints to bypass ABP's JSON wrapping — enabling clean browser blob downloads.
    * Created DTOs under `RfidOwner/Reports/Dto/`: `GetInventoryBalanceReportInput`, `GetInventorySnapshotReportInput`, `GetDistributionReportInput`, `GetDistributionDetailInput`, and corresponding output row DTOs.
  * **Frontend Reports Implementation:**
    * **Screen 1: Inventory Report (`Báo cáo tồn kho`)** (`inventory-report/`):
      * Dual-tabbed component handling **Current Balance** and **Snapshot-by-Date** views in a single component.
      * Filter controls: org code, goods code, stock status dropdown, date range (native HTML `<input type="date">`).
      * Grid via `<common-table>` with defensive `valueRef` column mappings; Excel export via raw `HttpClient` blob POST.
    * **Screen 2: Distribution Report (`Báo cáo phân phối`)** (`distribution-report/`):
      * Summary grid listing distribution orders; drill-down modal via `<common-table>` for serial-level detail per order.
      * Date-range filters, org/goods dropdowns, action-type selector.
      * Excel export triggers a direct controller POST returning a `.xlsx` blob download.
  * **Integration:**
    * Registered both report routes in `main-routing.module.ts`.
    * Added a dedicated `ReportSector` sidebar branch in `app-navigation.service.ts`.
    * Added all Vietnamese UI localization keys to `MEFOBASE-vi.xml`.
    * Verified clean Angular build (`npx ng build` — 0 errors, 0 warnings).

* **Phân hệ 6 — Master Data (`Danh mục`):** → **100% DONE**.
  * **Backend API Layer (`MEFOBASE.Application.Shared` & `MEFOBASE.Application`):**
    * Created DTO files under `RfidOwner/MasterData/Dto/` for Organization, Staff, and DomainValue CRUD input and output schemas.
    * Created Service Interfaces (`IOrganizationAppService.cs`, `IStaffAppService.cs`, `IDomainValueAppService.cs`) in `MEFOBASE.Application.Shared/RfidOwner/MasterData/`.
    * Implemented Services (`OrganizationAppService.cs`, `StaffAppService.cs`, `DomainValueAppService.cs`) in `MEFOBASE.Application/RfidOwner/MasterData/` using `IRfidRepositoryBase` and database sequence generation.
    * Verified successful backend compilation of the full solution (`dotnet build` — 0 errors).
  * **Frontend UI Layer (`angular`):**
    * **Screen 1: Organization Management (`Quản lý tổ chức`)**: Main search view wired to `OrganizationServiceProxy` and a Bootstrap modal form for edit/create actions.
    * **Screen 2: Staff Management (`Quản lý nhân viên`)**: Main search view wired to `StaffServiceProxy` and an edit/create modal form.
    * **Screen 3: Domain Value Management (`Quản lý tham số hệ thống`)**: Main view filterable by domain group and a details modal form.
    * **Integration**: Registered routes in `main-routing.module.ts`, registered components in `main.module.ts`, added sidebar branch `MasterDataSector` in `app-navigation.service.ts`, and added all Vietnamese localization translations in `MEFOBASE-vi.xml`.
    * Verified successful Angular compilation build (`npx ng build` — 0 errors).

---
## MVP (Phase 2) Progress

### Task 1 : Batch List
**Description:**
In /app/main/batch-list screen, added a feature to import batch from Excel file.

**What was built:**

**Database**
- New table `provider_serial_config` — stores serial ranges per provider (free-form, `goods_id` nullable)
- Seed data for provider 2001 (SmartTech Asia) with 2 active serial ranges + 1 inactive range
- Added sequences manually for all tables missing auto-increment PKs:
  `provider_serial_batch` (`batch_id`), `rfid_card` (`card_id`),
  `card_etag_binding` (`binding_id`), `inventory_balance` (`balance_id`),
  `inventory_movement` (`movement_id`), `inventory_movement_serial` (`movement_serial_id`)

**Backend**
- New entity `ProviderSerialConfig` registered in `RfidDbContext` with explicit column mapping
- EF Core explicit column mappings added for `ProviderSerialBatch`, `InventoryBalance`,
  `InventoryMovement`, `InventoryMovementSerial` to fix snake_case PK mismatch
- `GetProviderSerialRangesAsync` — returns active serial ranges for a given provider
- `ImportBatchFromExcelAsync` — full import pipeline:
  - Parses Excel via `BatchImportExcelReader` (extends `MiniExcelExcelImporterBase`)
  - Skips header, info bar, and 2 example rows automatically
  - Validates all rows, collects errors per row
  - On any error: returns annotated error Excel file via `InvalidBatchRowExporter`
  - On all rows clean: atomic Dapper transaction inserts:
    - `provider_serial_batch` (status=2, Đã nhập kho)
    - `rfid_card` (stock_status=1, goods_status=1 per card)
    - `card_etag_binding` (is_active=true per card)
    - `inventory_movement` (movement_type=1, status=2, from provider to central)
    - `inventory_movement_serial` (1 row per card)
    - `inventory_balance` upsert (increment quantity + available_quantity)
- `BatchImportController` — POST multipart endpoint `/api/batch/import-excel`

**Frontend**
- "Import từ Excel" button added to batch-list toolbar
- 2-step import modal:
  - Step 1: provider selector → serial range picker (radio card style, loads from API)
    → goods selector → download template → file upload
  - Step 2: client-side preview before confirm — shows total rows, serial min/max,
    quick error count, first 5 rows table with inline error hints
- Template download (SheetJS/xlsx-js-style): dark blue header row, merged yellow info bar
  showing selected serial range, 2 gray italic example rows with realistic placeholders,
  3rd column repurposed as error feedback column "Kết quả kiểm tra file (không nhập)"
- On error file returned: auto-downloads annotated error Excel to client
- On success: toast notification with total cards + batch code, closes modal, refreshes table
- Manual NSwag proxy method `getProviderSerialRanges` added to `ProviderSerialBatchesServiceProxy`
- Localization keys added to `MEFOBASE-vi.xml`

**Validation rules enforced per row (server-side):**
- Serial empty or non-numeric
- EtagNumber empty
- Serial outside the chosen provider serial range
- Duplicate serial within the uploaded file
- Duplicate EtagNumber within the uploaded file
- Serial already exists in `rfid_card`
- EtagNumber already exists in `rfid_card` or active `card_etag_binding`

**Client-side pre-validation (step 2 preview):**
- Serial empty or non-numeric
- EtagNumber empty
- Serial outside selected range

**Status:** ✅ Done

### Task 2: Distribution-management
**Description:**
In app/main/distribution-management screen, distribute RFID cards to agencies.

Flow:
- Set filters (serial range, batch, goods type) → Search available cards → Manual select rows OR Quick-select N cards → Preview → Confirm → Export receipt Excel

**What was built:**

**Database**
- Created sequence `rfid_owner.card_lifecycle_log_id_seq` and attached to `card_lifecycle_log.log_id` (column had no default)
- Note: each table uses its own sequence — no shared sequence exists in this schema

**Backend**
- `GetAvailableCardsForDistribution` — paginated Dapper query; filters by serial range (from/to), goods_id, batch_id; cards with stock_status=1 and current_org_id IS NULL
- `GetAvailableCardIdsAsync` — returns up to N card_ids matching current filters ordered by serial ASC; used by quick-select feature
- `PreviewDistributionAsync` — generates preview Excel (serial + etag + goods + expiry) with NO DB writes; used for user review before commit
- `DistributeCardsAsync` — commits distribution: updates rfid_card (stock_status=3, current_org_id), inserts card_lifecycle_log, updates/upserts inventory_balance for both central warehouse and target agency; returns receipt Excel
- `DistributionController.cs` — direct MVC controller (not ABP app service endpoint) exposing `POST /Distribution/PreviewDistribution` and `POST /Distribution/DistributeCards` returning `FileResult`

**Frontend**
- Filter panel: serial from/to range inputs, batch dropdown, goods dropdown, search button
- Action row: target agency selector (required), note input, quick-select quantity input + button, distribute button showing selected count
- Quick-select: calls `getAvailableCardIds` backend → auto-marks returned card IDs as selected in table via `preselectedIds`; preserves cross-page selections
- Preview → Confirm flow:
  - Click "Phân phối" → POST to `/Distribution/PreviewDistribution` → downloads preview Excel
  - Custom Bootstrap modal opens with 10-second countdown on confirm button (prevents accidental confirmation)
  - After countdown expires → user clicks confirm → POST to `/Distribution/DistributeCards` → downloads receipt Excel → grid refreshes
- Localization keys added to `MEFOBASE-vi.xml`

**Issues encountered:**
1. **Nested transaction error** — ABP wraps every app service call in a unit of work transaction; calling `ExecuteInTransactionAsync` inside a service method caused `InvalidOperationException: A transaction is already in progress`. Fix: removed `ExecuteInTransactionAsync`, used `ExecuteSqlCommandAsync` directly relying on ABP-managed transaction.
2. **Missing sequence** — `card_lifecycle_log.log_id` had no sequence attached; SQL used non-existent `shared_identity_seq`. Fix: created `card_lifecycle_log_id_seq` in DB and set as column default.
3. **Corrupt Excel download (ABP envelope)** — ABP app service endpoints wrap `byte[]` responses in a JSON envelope `{"result":"base64...","success":true}`. Downloading via `responseType: 'blob'` produces a JSON file disguised as `.xlsx`. Fix: moved Excel endpoints to a direct MVC controller (`DistributionController`) returning `FileResult`, bypassing ABP envelope entirely — same pattern as `LifecycleMonitorController`.
4. **Bootstrap modal not showing** — jQuery-based `$('#modal').modal('show')` did not work in this Angular setup. Fix: manually manipulate DOM (`classList.add('show')`, `style.display = 'block'`, inject backdrop element).

**Status:** ✅ Done

### Task 3: Recall-management

**Description:**
In app/main/recall-management (RecallOrderListComponent) screen, recall distributed RFID cards from agencies back to central warehouse.

**Flow:**
Select agency → View distribution orders for that agency → Select an order → Select cards to recall (all or partial) → Confirm recall → Cards return to central warehouse with status "Đã thu hồi" → Export receipt Excel

**Database changes**
- Add `stock_status=9` ("Đã thu hồi") to `rfid_owner.domain_value`
- `inventory_order` reuses same table for recall via `order_type=3` — no new table needed
- Create sequence `rfid_owner.inventory_order_id_seq` already done in Task 2

**Database business logic**
- `inventory_order.status` has no `ORDER_STATUS` domain_value backing — raw int convention: `2` = in-progress, `5` = completed. Distribution orders must be inserted with `status=5` (completed immediately); recall orders likewise use `status=5`.
- `inventory_order.status = 5` is the filter used by `GetDistributionOrdersByAgency` — any order inserted with a different status will not appear in the recall screen.
- `DistributeCardsAsync` had a bug where it inserted `status=2` instead of `status=5` — fixed. Existing bad rows patched via `UPDATE inventory_order SET status=5 WHERE order_type=2 AND status=2`.
- `GetAssignedCardsForRecall` has a fallback: if no `inventory_movement_serial` records match the selected order, it returns all cards at the agency. This prevents an empty Table 2 for legacy/seed data but can show more cards than belong to the order — acceptable trade-off for now.
- `inventory_balance` rows are keyed on `(org_id, goods_id, provider_org_id, goods_status, stock_status)` with a unique conflict target. Central warehouse uses `org_id=NULL`.

**Backend**
- New interface `IRecallAppService` (separate from distribution)
- `GetDistributionOrdersByAgency(agencyId, skipCount, maxResultCount)` — lists `inventory_order` where `to_org_id=agencyId`, `order_type=2`, `status=5`, paginated; columns: order_code, total_quantity, completed_at, note
- `GetAssignedCardsForRecall(orderId, targetAgencyId, skipCount, maxResultCount)` — lists cards at agency (`stock_status=3`, `current_org_id=agencyId`); filtered by order via `inventory_movement_serial` join when `orderId` provided; falls back to all agency cards if join yields 0
- `RecallCardsAsync(RecallCardsInput)` — input: `orderId`, `cardIds[]`, `note`:
  - Verify cards still at agency (`stock_status=3`, `current_org_id IS NOT NULL`)
  - Insert `inventory_order` (`order_type=3`, `from_org_id=agency`, `to_org_id=NULL`, `status=5`)
  - Insert `inventory_movement` (`movement_type=3`)
  - Insert `inventory_movement_serial` per card
  - Update `rfid_card`: `stock_status=9`, `current_org_id=NULL`, `updated_at=NOW()`
  - Insert `card_lifecycle_log` (`old_stock_status=3`, `new_stock_status=9`)
  - Decrement `inventory_balance` for agency (`stock_status=3`)
  - Upsert `inventory_balance` for central warehouse (`org_id=NULL`, `stock_status=9`)
  - Returns receipt Excel via `RecallController` (direct MVC, same pattern as `DistributionController`)

**Frontend (RecallOrderListComponent)**
- Top filter: agency selector → search button
- Table 1: distribution orders for selected agency (paginated via `common-table`)
- On order row click: loads Table 2 below
- Table 2: cards for selected order still at agency (paginated via `common-table`); checkboxes for partial selection + "Chọn tất cả" button
- Action row: note input + "Thu hồi đã chọn (N)" button
- On click: same preview → countdown modal → confirm flow as Task 2
  - Preview Excel: list of cards being recalled (serial + etag + goods + agency)
  - Confirm → `RecallCardsAsync` → receipt Excel downloads → both tables refresh

**Issues encountered**
- `inventory_order.status` mismatch: `DistributeCardsAsync` inserted `status=2`; recall screen filters `status=5` → no orders appeared. Fixed by correcting the insert and patching existing rows.

**Issues to watch**
- ABP nested transaction — use `ExecuteSqlCommandAsync` directly
- Excel download — use direct MVC `RecallController` returning `FileResult`, not ABP app service endpoint (same fix as Task 2)
- Bootstrap modal — use manual DOM manipulation, not jQuery `$().modal('show')` (same fix as Task 2)
- `stock_status=9` must be seeded in `domain_value` before backend work

**Status:** ✅ Done

### Task 4: In distribution-report

**Description:**
Redesign the distribution-report screen by splitting it into two tabs — one for distribution orders, one for recall orders — each with its own Excel export.

screen url: /app/main/distribution-report
screen:
- angular\src\app\main\distribution-report\distribution-report.component.ts
- angular\src\app\main\distribution-report\distribution-report.component.html
reference api:
- ProviderSerialBatches/GetCardsByBatch

**Backend changes**
- Added `GetRecallOrderSummaryAsync` to `IReportAppService` + `ReportAppService` — filters `order_type=3`, no hardcoded `from_org_id`
- Added `ExportRecallReportAsync` to `IReportAppService` + `ReportAppService` — same column set as distribution export
- Added `POST /Report/ExportRecallReport` action to `ReportController.cs`
- Ran `yarn run nswag` to regenerate service proxies

**Frontend changes**
- Split screen into two Bootstrap nav-tabs: **Phân phối** (distribution) and **Thu hồi** (recall)
- Each tab has its own `common-table` with separate `@ViewChild` and `TableOption`
- Shared filter panel: `fromOrgCode`, `toOrgCode`, `dateFrom`, `dateTo` — removed `orderType` dropdown (now implicit per tab)
- `search()` reloads only the active tab's table
- `exportReport()` branches on `activeTab` — calls `/Report/ExportDistributionReport` or `/Report/ExportRecallReport` accordingly
- Fixed bug: old frontend mapped recall `orderType` to `value: 5`; correct DB value is `3` (domain_value `ORDER_TYPE`)
- Detail modal stays shared across both tabs

**Issues encountered**
- Frontend `orderTypeOptions` had recall mapped to `value: 5` — actual `order_type` for recall in `inventory_order` is `3` per `domain_value` table. Fixed by removing the filter entirely (tabs make it implicit) and correcting the detail modal label condition.

**Status:** 🟡 70% done 

### Task 5: inventory-dashboard

**Description:**
The screen need redesign
warning the RFID will expire in three days
warning low stock when stock < 10 cards

**Status:** 🟡 70% done 

### Task 6: lifecycle-monitor

**Description:**
The screen need redesign


**Status:** 🔲 Not started



## 🛠️ Guardrails & Coding Patterns for AI Agent

### 1. Frontend Architecture & UI Layout

* **Layout Elements Hierarchy:** Always wrapper features using standard page containers bounded by `<sub-header [title]="'Key' | localize"></sub-header>` templates for seamless localization mapping.
* **Component Reusability:** Prioritize utilizing shared structural modules—such as `<common-table>` for handling all paginated grids—over rendering custom grid layouts from scratch.
* **Styling & CSS Conventions:** For layout adjustments, unique DOM elements must strictly use `id` selectors, while `className` is reserved exclusively for reusable enterprise utility styles. Do not write independent component style rules unless strictly necessary to modify specific custom rendering edge cases.
* **Strict Date Formatting Rules:** Do not implement `moment` for managing date filters or manipulation scopes. The enterprise API client layer expects Luxon `DateTime` targets. For filter elements, capture native HTML format inputs (`YYYY-MM-DD`), then map them explicitly inside the pipeline closure using `DateTime.fromISO()`.
* **Defensive Grid Structuring:** All sortable table data columns must wrap their `valueRef` callbacks using a strict fallback expression (`valueRef: (row) => row ? row.property : 'property'`). This protects the execution context against throwing unhandled `TypeError` faults when PrimeNG parses the component headers without a row item context.

### 2. Backend Architecture & Data Access

* **Repository Isolation Patterns:** Execute domain actions through `IRfidRepositoryBase` connected directly to the `CSDL_RFID` secondary datasource context rather than utilizing default framework proxies.
* **Query Implementation Rules:** For data aggregations and grid lookups, implement lightweight raw SQL syntax routed via the integrated Dapper executor to drop overhead from EF Core query tracking pipelines. Keep left-joins properly targeted to project clean string identifiers (`org_code`, `goods_code`) back to the client interface layout.
* **Maintain Source Integrity:** Keep the structural coherence of existing core modules intact. Introduce modifications only where explicitly needed to isolate bug fixes or implement optimization rules, avoiding unnecessary boilerplate code structures.

---

**⚠️ ARCHITECTURAL NOTICE**:

1. Do not use moment for date parameters in this project. The auto-generated NSwag API client proxies (service-proxies.ts) are strictly typed to Luxon DateTime instances. For grid filters, bind standard native HTML date strings (YYYY-MM-DD) to inputs, then use DateTime.fromISO() inside the API closure to safely handle date conversions.
2. The `IRfidCommonLookupAppService` has `GetAllOrganizationsAsync`, `GetAllGoodsGroupsAsync`, `GetAllGoodsAsync`, `GetDomainValuesByTypeAsync`.
3. It's important to run `yarn run nswag` after changes in backend to update service proxies.
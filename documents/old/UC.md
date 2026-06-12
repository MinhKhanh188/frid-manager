# RFID Card Management System — Use Case Specifications
### Actor Context & System Constraints
* **Sole Actor:** Internal Staff (Internal system user mapped via username).
* **Format:** Main Flow + Alternative Flow (Numbered steps).
* **Target Tables:** `provider_serial_batch`, `rfid_card`, `card_etag_binding`, `inventory_order`, `inventory_movement`, `card_lifecycle_log`, `inventory_balance`.
---
## Module 1 — Batch & Inbound Management (`Quản lý Lô & Nhập Kho`)
### UC-01: View Production Batch List
* **Main Flow:**
1. Staff accesses the **Batch List** screen.
2. System displays the batch list, sorted by `created_at` descending by default.
3. Staff filters by provider (`provider_org_id`), card type (`goods_id`), status, or date range.
4. System updates the grid view based on the active filters.

### UC-02: Create New Production Batch

* **Main Flow:**
1. Staff clicks the "Create New Batch" button on the **Batch List** screen.
2. Staff inputs batch details: provider (`provider_org_id`), card type (`goods_id`), `serial_from`, `serial_to`, and additional notes.
3. System auto-calculates the `total_quantity` from the serial range bounds and displays it for confirmation.
4. Staff confirms the batch creation.
5. System saves the record to `provider_serial_batch` with `status = 0` (Draft).

* **Alternative Flows:**
* **2a. Duplicate Range:** Serial range overlaps with an existing batch from the same provider $\rightarrow$ System throws an error message and requests re-input.
* **2b. Invalid Bounds:** `serial_to` is logically less than `serial_from` $\rightarrow$ System displays a validation error.
### UC-03: Confirm Production Batch
* **Main Flow:**
1. Staff opens the details of a batch currently in Draft status.
2. Staff reviews the batch data fields.
3. Staff clicks "Confirm Batch".
4. System updates the batch `status = 1` (Confirmed) and eagerly provisions the collection of individual `rfid_card` records for the entire serial range (`stock_status = 0` - Under Review).
* **Alternative Flows:**
* **4a. High-Volume Processing:** Serial quantity exceeds the synchronous threshold $\rightarrow$ System handles block initialization in background batches and displays a progress bar.
### UC-04: Cancel Production Batch

* **Main Flow:**
1. Staff opens a batch in Draft or Confirmed status.
2. Staff clicks "Cancel Batch" and enters a mandatory cancellation reason (`reason_id`).
3. System validates that no inventory orders/receipts have been confirmed against this batch.
4. System updates batch `status = 3` (Cancelled).

* **Alternative Flows:**
* **3a. Inbound Dependency Exists:** Batch already has a confirmed inbound inventory order $\rightarrow$ System rejects the cancellation request and displays a structural conflict error.
### UC-05: Create Inbound Warehouse Order from Batch

* **Main Flow:**
1. Staff opens a batch with `status = 1` (Confirmed).
2. Staff clicks "Create Warehouse Inbound Order".
3. Staff selects the list of physical serials to import, logs individual card conditions (`goods_status`: Normal or Defective), import date, and designates the assigned staff.
4. Staff confirms the order generation.
5. System saves an `inventory_order` with `order_type = 1` (Import from Provider) and `status = 0` (Draft).

### UC-06: Confirm Inbound Warehouse Order

* **Main Flow:**
1. Staff opens the Inbound Order details screen (`status = 0`).
2. Staff inspects the serial item rows and physical conditions (`goods_status`).
3. Staff clicks "Confirm Inbound".
4. System updates `stock_status` of each card to `1` (In-Stock).
5. System logs `instock_at` and computes `expiry_date` ($instock\_at + expiry\_months$).
6. System appends transaction traces into `card_lifecycle_log`.
7. System recalculates and increments aggregates in `inventory_balance`.
8. System checks if all serials tied to the source batch have been successfully imported $\rightarrow$ updates batch status to `2` (Fully Imported).

* **Alternative Flows:**
* **4a. Pre-existing Active State:** Certain serials already exist in a status other than Draft/Under Review $\rightarrow$ System bypasses those records and returns a defective serial collection warning.
---
## Module 2 — Inventory Management (`Quản lý Tồn Kho`)
### UC-07: View Inventory Dashboard Summary
* **Main Flow:**
1. Staff accesses the **Inventory Dashboard** screen.
2. System displays consolidated stock counts aggregated by organization unit, goods group, card type, and status from `inventory_balance`.
3. System renders a warning panel identifying items falling below low-stock config thresholds.
4. Staff can filter layout metrics dynamically by organization unit and card type.
5. 
### UC-08: Card Lookup — Central Warehouse
* **Main Flow:**
1. Staff navigates to **Card Lookup — Warehouse** screen.
2. Staff inputs criteria fields: `serial`, `etag_number`, `stock_status`, or inbound date range.
3. System returns matching data arrays displaying: serial, ETag, card type, current stock status, import date, and expiration date.
4. Staff can click an item row to drill down into structural card metrics.

* **Alternative Flows:**
* **3a. Empty Dataset Result:** No cards match filters $\rightarrow$ System returns a clear "No records found" info banner.
---

## Module 3 — Distribution & Recall Management (`Quản lý Phân Phối & Thu Hồi`)
### UC-09: View Distribution Orders List

* **Main Flow:**
1. Staff navigates to the **Distribution Order List** screen.
2. System pulls order cards sorted by `created_at` descending by default.
3. Staff filters rows by target agency, order state, or creation date range.

### UC-10: Create Distribution Order
* **Main Flow:**
1. Staff clicks "Create Distribution Order".
2. Staff selects the receiving agency (`to_org_id`), inputs requested quantity, and optional notes.
3. Staff assigns explicit physical serials from stock (System only permits selections where `stock_status = 1`).
4. System validates if the selected count matches the requested total.
5. Staff clicks save.
6. System creates an `inventory_order` with `order_type = 2` (Distribute to Agency) and `status = 0` (Draft).

* **Alternative Flows:**
* **3a. Deficient Inventory:** Available stock is less than requested quantity $\rightarrow$ System fires a warning showing current max available balance.
* **4a. Quantity Mismatch:** Selected serial array size does not equal input request field $\rightarrow$ System halts processing with an explicit validation error.
### UC-11: Approve Distribution Order

* **Main Flow:**
1. Staff opens a distribution order currently sitting in Draft status.
2. Staff validates order parameters and items.
3. Staff clicks "Approve Order".
4. System advances order `status = 1` (Approved).

* **Alternative Flows:**
* **3a. Reject Workflow:** Staff clicks "Reject Order" and records rejection details $\rightarrow$ System flags order `status = 3` (Rejected).

### UC-12: Complete Distribution Order (Outbound Dispatch)

* **Main Flow:**
1. Staff opens an Approved distribution order.
2. Staff clicks "Confirm Dispatch", recording dispatching warehouse staff and the receiving staff identity at the destination agency.
3. System generates an executing record in `inventory_movement`.
4. System changes each item's `stock_status = 3` (Issued/Sold to customer / Dispatched to agency).
5. System shifts `current_org_id` value from `null` (Central Warehouse) to the target agency id.
6. System logs state mutations to `card_lifecycle_log`.
7. System updates matching `inventory_balance` metrics across units.
8. System sets the order `status = 5` (Completed).

### UC-13: Cancel Distribution Order

* **Main Flow:**
1. Staff loads an order in Draft or Approved status.
2. Staff clicks "Cancel Order" and writes a mandatory cancellation text.
3. System sets the order state to `status = 4` (Cancelled).
4. If the physical serials were temporarily reserved/locked, system restores their `stock_status = 1` (In-Stock).

### UC-14: Create Recall Order

* **Main Flow:**
1. Staff clicks "Create Recall Order" on the **Recall Order List** screen.
2. Staff selects the target agency source (`from_org_id`) and writes notes.
3. Staff selects specific serials to recall from that agency's active footprint.
4. Staff confirms the inputs.
5. System registers an `inventory_order` with `order_type = 3` (Recall from Agency) and `status = 0` (Draft).
* **Alternative Flows:**
* **3a. Org Mismatch Validation:** Selected serial does not belong to the target agency $\rightarrow$ System strips the invalid row out and yields a context alert.
### UC-15: Complete Recall Order (Re-Inbound)

* **Main Flow:**
1. Staff opens an Approved recall order.
2. Staff confirms physical safe receipt, tagging returning quality status (`goods_status`: Normal / Defective).
3. System records an active processing row in `inventory_movement`.
4. System resets card `stock_status = 1` (In-Stock).
5. System clears location context by setting `current_org_id = null` (returning to central warehouse).
6. System drops tracking events into `card_lifecycle_log`.
7. System modifies balances inside `inventory_balance`.
8. System sets order `status = 5` (Completed).

### UC-16: Card Lookup — Agency

* **Main Flow:**
1. Staff loads the **Card Lookup — Agency** screen.
2. Staff targets a specific agency organization filter dropdown.
3. Staff inputs search filters: `serial`, `etag_number`, or stock state.
4. System maps matching rows currently stationed at that agency footprint.
5. Staff can select an item row to drill down into structural card metrics.

---

## Module 4 — Lifecycle Monitoring (`Giám sát Vòng đời Thẻ`)

### UC-17: Trace Card Lifecycle Events

* **Main Flow:**
1. Staff accesses the **Lifecycle Monitor** screen.
2. Staff types the specific target identifier (`serial` or `etag_number`).
3. System details current master properties and stacks a chronological audit history of status alterations.
4. Each history line details: $Old\ Status \rightarrow New\ Status$, timestamp, actor name, and related business orders.

* **Alternative Flows:**
* **2a. Search Miss:** Target ID missing from system database $\rightarrow$ System throws an entry missing prompt.
* **3a. Near Expiry Warning Inline:** Target card's computed expiration date sits within 30 days of the current system timestamp $\rightarrow$ System renders a highlighted warning panel inline.

### UC-18: View Lifecycle Dashboard Statistics

* **Main Flow:**
1. Staff goes to the **Lifecycle Statistics & Export** screen.
2. Staff submits target filters: date ranges, organization nodes, or card models.
3. System computes summary distributions: counts grouped by active state types, counts by organization hubs, and transaction trends over time.
4. System renders a table containing individual card serials matching near-expiry rules.

### UC-19: Export Lifecycle Reports

* **Main Flow:**
1. Staff stands on the **Lifecycle Statistics & Export** screen with their target search configurations applied.
2. Staff clicks the "Export to Excel" trigger.
3. System aggregates data slices reflecting active screen states.
4. System builds an structured `.xlsx` workbook binary stream and prompts client download browser behavior.

* **Alternative Flows:**
* **3a. Large-Scale Background Build:** Dataset target line limits cross standard memory limits $\rightarrow$ System hands compilation over to background queues and pushes notification signals once file download anchors are ready.

---

## Module 5 — Reports (`Báo Cáo`)

### UC-20: View Inventory Balance Snapshot Report

* **Main Flow:**
1. Staff opens the **Inventory Report** screen.
2. Staff chooses evaluation metrics: Target Date snapshot, Organization Unit, and Card Type.
3. System evaluates historic balances and yields aggregated quantities.
4. Staff can optional click "Export to Excel" to download data.

### UC-21: View Distribution Summary Report

* **Main Flow:**
1. Staff navigates to the **Distribution Report** screen.
2. Staff sets tracking filters: target agency hubs, date windows, and specific transaction order types.
3. System outputs transaction metrics summaries.
4. Staff can optional click "Export to Excel" to download details.

---

## Module 6 — Master Reference Data (`Danh Mục`)

### UC-22: Manage Organizations (Providers & Agencies)

* **Main Flow — Create Node:**
1. Staff clicks "Add Organization" inside the **Organization Management** screen.
2. Staff populates entity fields: code, full name, type designation, parent organization reference (if setting up hierarchy), contact methods, address fields, and contract attachment info.
3. System persists row with `status = 1` (Active).

* **Main Flow — Edit Node:**
1. Staff chooses a target organization node.
2. Staff overrides editable metadata attributes.
3. System writes amendments back to the database.

* **Main Flow — Deactivate Node:**
1. Staff targets a node to take down.
2. Staff clicks "Deactivate".
3. System checks that the node does not have active, incomplete orders or shipments in play.
4. System marks `status = 0` (Inactive).

* **Alternative Flows:**
* **3a (Deactivation Lockout):** Node possesses open distribution orders currently marked Approved or In-Transit $\rightarrow$ System halts deactivation and outputs the conflicting active document codes.

### UC-23: Manage Staff Directory

* **Main Flow — Create User:**
1. Staff clicks "Add Staff" in the **Staff Management** screen.
2. Staff inputs properties: employee code, name, staff type classification, target organization context (if third-party provider/agency agent), phone number, email, and internal username login string (if internal role mapping).
3. System stores employee parameters setting `status = 1` (Active).

* **Main Flow — Edit User:**
1. Staff selects an active staff profile card.
2. Staff adjusts metadata parameters.
3. System commits updates.

* **Main Flow — Deactivate User:**
1. Staff targets an active staff record.
2. Staff clicks "Deactivate".
3. System shifts record field to `status = 0` (Inactive).


---

## Use Case Mapping Summary Matrix

| Use Case ID | Functional Module | Translated Technical Label | Target Table Focus |
| --- | --- | --- | --- |
| **UC-01** | Production Batch | View Production Batch List | `provider_serial_batch` |
| **UC-02** | Production Batch | Create New Production Batch | `provider_serial_batch` |
| **UC-03** | Production Batch | Confirm Production Batch | `provider_serial_batch`, `rfid_card` |
| **UC-04** | Production Batch | Cancel Production Batch | `provider_serial_batch` |
| **UC-05** | Production Batch | Create Inbound Order from Batch | `inventory_order` |
| **UC-06** | Production Batch | Confirm Inbound Warehouse Order | `inventory_order`, `rfid_card`, `inventory_balance` |
| **UC-07** | Inventory Management | View Inventory Dashboard Summary | `inventory_balance` |
| **UC-08** | Inventory Management | Card Lookup — Central Warehouse | `rfid_card`, `card_etag_binding` |
| **UC-09** | Distribution & Recall | View Distribution Orders List | `inventory_order` |
| **UC-10** | Distribution & Recall | Create Distribution Order | `inventory_order`, `rfid_card` |
| **UC-11** | Distribution & Recall | Approve Distribution Order | `inventory_order` |
| **UC-12** | Distribution & Recall | Complete Distribution Order (Dispatch) | `inventory_movement`, `rfid_card`, `inventory_balance` |
| **UC-13** | Distribution & Recall | Cancel Distribution Order | `inventory_order`, `rfid_card` |
| **UC-14** | Distribution & Recall | Create Recall Order | `inventory_order` |
| **UC-15** | Distribution & Recall | Complete Recall Order (Re-Inbound) | `inventory_movement`, `rfid_card`, `inventory_balance` |
| **UC-16** | Distribution & Recall | Card Lookup — Agency | `rfid_card` |
| **UC-17** | Lifecycle Monitor | Trace Card Lifecycle Events | `card_lifecycle_log`, `rfid_card` |
| **UC-18** | Lifecycle Monitor | View Lifecycle Dashboard Statistics | `card_lifecycle_log` |
| **UC-19** | Lifecycle Monitor | Export Lifecycle Reports | `card_lifecycle_log` |
| **UC-20** | Reports | View Inventory Balance Snapshot Report | `inventory_balance`, `rfid_card` |
| **UC-21** | Reports | View Distribution Summary Report | `inventory_order`, `inventory_movement_serial` |
| **UC-22** | Master Reference Data | Manage Organizations | `organization` |
| **UC-23** | Master Reference Data | Manage Staff Directory | `staff` |
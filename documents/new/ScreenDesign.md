## All Features
1. Quản lý nhập kho thẻ RFID theo lô 
2. Quản lý xuất kho thẻ RFID 
3. Quản lý tồn kho thẻ RFID  
4. Quản lý phân phối thẻ RFID cho đại lý 
5. Quản lý thu hồi thẻ RFID  
6. Quản lý lô sản xuất thẻ RFID  
7. Tra cứu thẻ RFID trong kho   
8. Tra cứu thẻ RFID tại đại lý 
9. Giám sát trạng thái vòng đời thẻ   
10. Báo cáo tồn kho thẻ RFID   
11. Báo cáo phân phối thẻ RFID  
12. Thống kê vòng đời thẻ RFID 
13. Quản lý đại lý phân phối thẻ RFID  
14. Cảnh báo thẻ RFID sắp hết hạn  
15. Cảnh báo kho thẻ RFID sắp hết  
16. Quản lý thông tin nhân viên cấp phát thẻ   
17. Kết xuất báo cáo vòng đời thẻ RFID 

## Screen Planning
1.Import batch (nhập kho) — covers 1, 6: create provider_serial batch, upload excel of serials/etags, confirm import.
2.Distribute to agency — covers 2, 4: select cards/goods, select agency, create distribute transaction.
3.Recall from agency — covers 5: select agency, select cards, create recall transaction.
4.Inventory lookup (warehouse) — covers 3, 7: search/filter cards currently at central warehouse, view stock_balance.
5.Agency inventory lookup — covers 8: search/filter cards currently at a given agency.
6.Card detail / lifecycle — covers 9, 12: single card view showing full card_history timeline.
7.Stock reports — covers 10, 11, 17: stock_balance reports, distribution reports, exportable.
8.Expiry alerts — covers 14, 15: dashboard/list of cards nearing expiry_date, and low-stock alerts on stock_balance.
9.Organization management — covers 13: CRUD on organization (agencies).
10.Staff management — covers 16: CRUD on staff.

## Screen 1: Import batch (nhập kho)

Basically copy frontend from batch-list, next backend need modify. 
- The import excel will need a field for add batch expiry date.
-Every etag will have instock time when import.





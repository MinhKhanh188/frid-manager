import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AppComponentBase } from '@shared/common/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppConsts } from '@shared/AppConsts';
import { DateTime } from 'luxon';
import { TableOption, TableColumnType, BaseSearchRequest } from '@app/shared/common/common-table/table.model';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { ReportServiceProxy, RfidCommonLookupServiceProxy } from '@shared/service-proxies/service-proxies';
import { map } from 'rxjs/operators';
import { forkJoin, of } from 'rxjs';
import { RFID_STOCK_STATUS_LABELS } from '@app/shared/common/contants/rfid-stock-status';

@Component({
    templateUrl: './inventory-report.component.html',
    styleUrls: ['./inventory-report.component.css'],
    animations: [appModuleAnimation()]
})
export class InventoryReportComponent extends AppComponentBase implements OnInit {
    activeTab: 'balance' | 'snapshot' = 'balance';

    // Tab 1 filters
    balanceOrgCode: string = null;
    balanceGoodsCode: string = null;
    balanceStockStatus: number = null;
    balanceUpdatedAtFrom: string = null;  // YYYY-MM-DD native HTML input
    balanceUpdatedAtTo: string = null;

    // Tab 2 filters
    snapshotDate: string = null;  // required
    snapshotOrgCode: string = null;
    snapshotGoodsCode: string = null;

    // Dropdown data
    organizations: { label: string; value: string }[] = [];
    goodsList: { label: string; value: string }[] = [];
    stockStatusOptions: { label: string; value: number }[] = [];

    // Table refs
    @ViewChild('balanceTable') balanceTable: CommonTableComponent;
    @ViewChild('snapshotTable') snapshotTable: CommonTableComponent;

    balanceTableOptions: TableOption;
    snapshotTableOptions: TableOption;

    statusLabels: { [key: number]: string } = { ...RFID_STOCK_STATUS_LABELS };

    constructor(
        injector: Injector,
        private _reportService: ReportServiceProxy,
        private _lookupService: RfidCommonLookupServiceProxy,
        private http: HttpClient
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadLookups();
    }

    loadLookups(): void {
        forkJoin([
            this._lookupService.getAllOrganizations(),
            this._lookupService.getAllGoods(),
            this._lookupService.getDomainValuesByType('STOCK_STATUS')
        ]).subscribe(([orgs, goods, statuses]) => {
            this.organizations = (orgs || []).map(org => ({
                label: org.orgName,
                value: org.orgCode
            }));

            this.goodsList = (goods || []).map(g => ({
                label: g.goodsName,
                value: g.goodsCode
            }));

            this.stockStatusOptions = (statuses || []).map(item => ({
                label: item.name,
                value: +item.code
            }));

            // Dynamically update status label mappings from domain values
            this.stockStatusOptions.forEach(opt => {
                this.statusLabels[opt.value] = opt.label;
            });

            this.initBalanceTable();
            this.initSnapshotTable();
        });
    }

    initBalanceTable(): void {
        this.balanceTableOptions = {
            dataKey: 'orgName', // Or any key unique or fallback
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    const fromDateLuxon = this.balanceUpdatedAtFrom ? DateTime.fromISO(this.balanceUpdatedAtFrom) : undefined;
                    const toDateLuxon = this.balanceUpdatedAtTo ? DateTime.fromISO(this.balanceUpdatedAtTo) : undefined;

                    return this._reportService.getInventoryBalanceReport(
                        this.balanceOrgCode || undefined,
                        this.balanceGoodsCode || undefined,
                        this.balanceStockStatus !== null ? this.balanceStockStatus : undefined,
                        fromDateLuxon ? fromDateLuxon.toISO() : undefined,
                        toDateLuxon ? toDateLuxon.toISO() : undefined,
                        req.sorting || undefined,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(
                        map((res: any) => {
                            const dataContainer = res.result ? res.result : res;
                            return {
                                totalCount: dataContainer.totalCount || 0,
                                pageSize: req.maxResultCount,
                                pageIndex: req.skipCount / req.maxResultCount,
                                items: dataContainer.items || []
                            };
                        })
                    );
                }
            },
            mainColumns: [
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tổ chức'),
                    valueRef: (row: any) => row ? row.orgName : 'orgName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Loại thẻ'),
                    valueRef: (row: any) => row ? row.goodsName : 'goodsName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Nhà cung cấp'),
                    valueRef: (row: any) => row ? row.providerName : 'providerName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tình trạng thẻ'),
                    valueRef: (row: any) => row ? row.goodsStatus : 'goodsStatus',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Trạng thái kho'),
                    valueRef: (row: any) => row ? (this.statusLabels[row.stockStatus] || row.stockStatus) : 'stockStatus',
                    allowSort: true
                },
                {
                    type: TableColumnType.NumberFormatted,
                    title: () => this.l('Số lượng'),
                    valueRef: (row: any) => row ? row.quantity : 'quantity',
                    allowSort: true
                },
                {
                    type: TableColumnType.NumberFormatted,
                    title: () => this.l('Khả dụng'),
                    valueRef: (row: any) => row ? row.availableQuantity : 'availableQuantity',
                    allowSort: true
                },
                {
                    type: TableColumnType.DateTime,
                    title: () => this.l('Cập nhật'),
                    valueRef: (row: any) => row ? row.updatedAt : 'updatedAt',
                    allowSort: true
                }
            ]
        };
    }

    initSnapshotTable(): void {
        this.snapshotTableOptions = {
            dataKey: 'orgName',
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    if (!this.snapshotDate) {
                        return of({
                            totalCount: 0,
                            pageSize: req.maxResultCount,
                            pageIndex: 0,
                            items: []
                        });
                    }

                    const snapshotDateLuxon = DateTime.fromISO(this.snapshotDate);

                    return this._reportService.getInventorySnapshotReport(
                        snapshotDateLuxon.toISO(),
                        this.snapshotOrgCode || undefined,
                        this.snapshotGoodsCode || undefined,
                        req.sorting || undefined,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(
                        map((res: any) => {
                            const dataContainer = res.result ? res.result : res;
                            return {
                                totalCount: dataContainer.totalCount || 0,
                                pageSize: req.maxResultCount,
                                pageIndex: req.skipCount / req.maxResultCount,
                                items: dataContainer.items || []
                            };
                        })
                    );
                }
            },
            mainColumns: [
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tổ chức'),
                    valueRef: (row: any) => row ? row.orgName : 'orgName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Loại thẻ'),
                    valueRef: (row: any) => row ? row.goodsName : 'goodsName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Trạng thái kho'),
                    valueRef: (row: any) => row ? (this.statusLabels[row.stockStatus] || row.stockStatus) : 'stockStatus',
                    allowSort: true
                },
                {
                    type: TableColumnType.NumberFormatted,
                    title: () => this.l('Số lượng'),
                    valueRef: (row: any) => row ? row.quantity : 'quantity',
                    allowSort: true
                },
                {
                    type: TableColumnType.Date,
                    title: () => this.l('Thời điểm'),
                    valueRef: (row: any) => row ? row.snapshotDate : 'snapshotDate',
                    allowSort: true
                }
            ]
        };
    }

    search(): void {
        if (this.activeTab === 'balance') {
            if (this.balanceTable) {
                this.balanceTable.goToFirstPageAndReload();
            }
        } else {
            if (!this.snapshotDate) {
                this.message.warn(this.l('SnapshotDateRequired', 'Vui lòng chọn thời điểm tra cứu'));
                return;
            }
            if (this.snapshotTable) {
                this.snapshotTable.goToFirstPageAndReload();
            }
        }
    }

    exportBalanceReport(): void {
        const fromDateLuxon = this.balanceUpdatedAtFrom ? DateTime.fromISO(this.balanceUpdatedAtFrom) : undefined;
        const toDateLuxon = this.balanceUpdatedAtTo ? DateTime.fromISO(this.balanceUpdatedAtTo) : undefined;

        const input = {
            orgCode: this.balanceOrgCode || undefined,
            goodsCode: this.balanceGoodsCode || undefined,
            stockStatus: this.balanceStockStatus !== null ? this.balanceStockStatus : undefined,
            updatedAtFrom: fromDateLuxon ? fromDateLuxon.toISO() : undefined,
            updatedAtTo: toDateLuxon ? toDateLuxon.toISO() : undefined
        };

        this.http.post(
            AppConsts.remoteServiceBaseUrl + '/Report/ExportInventoryBalanceReport',
            input,
            {
                responseType: 'blob',
                headers: new HttpHeaders({
                    'Content-Type': 'application/json',
                    'Authorization': 'Bearer ' + abp.auth.getToken()
                })
            }
        ).subscribe({
            next: (blob: Blob) => {
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = 'inventory_balance_report.xlsx';
                a.click();
                window.URL.revokeObjectURL(url);
            },
            error: () => {
                this.notify.error(this.l('ErrorExportingReport', 'Lỗi khi xuất báo cáo Excel.'));
            }
        });
    }

    exportSnapshotReport(): void {
        if (!this.snapshotDate) {
            return;
        }

        const snapshotDateLuxon = DateTime.fromISO(this.snapshotDate);

        const input = {
            snapshotDate: snapshotDateLuxon.toISO(),
            orgCode: this.snapshotOrgCode || undefined,
            goodsCode: this.snapshotGoodsCode || undefined
        };

        this.http.post(
            AppConsts.remoteServiceBaseUrl + '/Report/ExportInventorySnapshotReport',
            input,
            {
                responseType: 'blob',
                headers: new HttpHeaders({
                    'Content-Type': 'application/json',
                    'Authorization': 'Bearer ' + abp.auth.getToken()
                })
            }
        ).subscribe({
            next: (blob: Blob) => {
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = 'inventory_snapshot_report.xlsx';
                a.click();
                window.URL.revokeObjectURL(url);
            },
            error: () => {
                this.notify.error(this.l('ErrorExportingReport', 'Lỗi khi xuất báo cáo Excel.'));
            }
        });
    }
}

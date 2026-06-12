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
    templateUrl: './distribution-report.component.html',
    styleUrls: ['./distribution-report.component.css'],
    animations: [appModuleAnimation()]
})
export class DistributionReportComponent extends AppComponentBase implements OnInit {

    activeTab: 'distribution' | 'recall' = 'distribution';

    // Shared filters
    fromOrgCode: string = null;
    toOrgCode: string = null;
    dateFrom: string = null;
    dateTo: string = null;

    // Dropdowns
    organizations: { label: string; value: string }[] = [];
    statusOptions: { label: string; value: number }[] = [];
    orderStatusLabels: { [key: number]: string } = {};
    stockStatusLabels: { [key: number]: string } = { ...RFID_STOCK_STATUS_LABELS };

    // Distribution tab
    @ViewChild('distributionTable') distributionTable: CommonTableComponent;
    distributionTableOptions: TableOption;

    // Recall tab
    @ViewChild('recallTable') recallTable: CommonTableComponent;
    recallTableOptions: TableOption;

    // Detail modal
    showDetailModal = false;
    detailLoading = false;
    selectedOrderDetail: any = null;
    detailSerialTableOptions: TableOption;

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
            this._lookupService.getAllMainWareHouseAndAgency(),
            this._lookupService.getDomainValuesByType('ORDER_STATUS')
        ]).subscribe(([orgs, orderStatuses]) => {
            this.organizations = (orgs || []).map(org => ({
                label: org.orgName,
                value: org.orgCode
            }));
            this.statusOptions = (orderStatuses || []).map(item => ({
                label: item.name,
                value: +item.code
            }));
            this.statusOptions.forEach(opt => {
                this.orderStatusLabels[opt.value] = opt.label;
            });

            this.initDistributionTable();
            this.initRecallTable();
            this.initDetailSerialTable();
        });
    }

    private buildSummaryColumns(): any[] {
        return [
            {
                type: TableColumnType.Description,
                title: () => this.l('Mã lệnh'),
                valueRef: (row: any) => row ? row.orderCode : 'orderCode',
                allowSort: true
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('Từ tổ chức'),
                valueRef: (row: any) => row ? row.fromOrgName : 'fromOrgName',
                allowSort: true
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('Đến tổ chức'),
                valueRef: (row: any) => row ? row.toOrgName : 'toOrgName',
                allowSort: true
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('Trạng thái'),
                valueRef: (row: any) => row ? (this.orderStatusLabels[row.status] || row.status) : 'status',
                allowSort: true
            },
            {
                type: TableColumnType.NumberFormatted,
                title: () => this.l('Số lượng thẻ'),
                valueRef: (row: any) => row ? row.totalSerials : 'totalSerials',
                allowSort: true
            },
            {
                type: TableColumnType.DateTime,
                title: () => this.l('Ngày tạo'),
                valueRef: (row: any) => row ? row.createdAt : 'createdAt',
                allowSort: true
            },
            {
                type: TableColumnType.DateTime,
                title: () => this.l('Ngày hoàn thành'),
                valueRef: (row: any) => row ? row.completedAt : 'completedAt',
                allowSort: true
            }
        ];
    }

    initDistributionTable(): void {
        this.distributionTableOptions = {
            dataKey: 'orderId',
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    const dateFromLuxon = this.dateFrom ? DateTime.fromISO(this.dateFrom) : undefined;
                    const dateToLuxon = this.dateTo ? DateTime.fromISO(this.dateTo).endOf('day') : undefined;
                    return this._reportService.getDistributionToAgencyOrderSummary(
                        this.fromOrgCode || undefined,
                        this.toOrgCode || undefined,
                        undefined,
                        undefined,
                        dateFromLuxon ? dateFromLuxon.toISO() : undefined,
                        dateToLuxon ? dateToLuxon.toISO() : undefined,
                        req.sorting || undefined,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(map((res: any) => {
                        const d = res.result ?? res;
                        return { totalCount: d.totalCount || 0, pageSize: req.maxResultCount, pageIndex: req.skipCount / req.maxResultCount, items: d.items || [] };
                    }));
                }
            },
            mainColumns: this.buildSummaryColumns(),
            actions: [{ icon: 'fa-solid fa-eye', title: 'Xem', executeAsync: (row: any) => this.openDetail(row.orderId) }]
        };
    }

    initRecallTable(): void {
        this.recallTableOptions = {
            dataKey: 'orderId',
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    const dateFromLuxon = this.dateFrom ? DateTime.fromISO(this.dateFrom) : undefined;
                    const dateToLuxon = this.dateTo ? DateTime.fromISO(this.dateTo).endOf('day') : undefined;
                    return this._reportService.getRecallOrderSummary(
                        this.fromOrgCode || undefined,
                        this.toOrgCode || undefined,
                        undefined,
                        undefined,
                        dateFromLuxon ? dateFromLuxon.toISO() : undefined,
                        dateToLuxon ? dateToLuxon.toISO() : undefined,
                        req.sorting || undefined,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(map((res: any) => {
                        const d = res.result ?? res;
                        return { totalCount: d.totalCount || 0, pageSize: req.maxResultCount, pageIndex: req.skipCount / req.maxResultCount, items: d.items || [] };
                    }));
                }
            },
            mainColumns: this.buildSummaryColumns(),
            actions: [{ icon: 'fa-solid fa-eye', title: 'Xem', executeAsync: (row: any) => this.openDetail(row.orderId) }]
        };
    }

    initDetailSerialTable(serials: any[] = []): void {
        this.detailSerialTableOptions = {
            enablePaging: false,
            serviceProvider: {
                searchAsync: (_req: BaseSearchRequest) => of({
                    totalCount: serials.length,
                    pageSize: serials.length,
                    pageIndex: 0,
                    items: serials
                })
            },
            mainColumns: [
                { type: TableColumnType.Description, title: () => this.l('Serial'), valueRef: (row: any) => row ? row.serial : 'serial', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('ETag'), valueRef: (row: any) => row ? row.etagNumber : 'etagNumber', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('Loại thẻ'), valueRef: (row: any) => row ? row.goodsName : 'goodsName', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('Trạng thái cũ'), valueRef: (row: any) => row ? (this.stockStatusLabels[row.oldStockStatus] || row.oldStockStatus) : 'oldStockStatus', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('Trạng thái mới'), valueRef: (row: any) => row ? (this.stockStatusLabels[row.newStockStatus] || row.newStockStatus) : 'newStockStatus', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('Từ tổ chức'), valueRef: (row: any) => row ? row.oldOrgName : 'oldOrgName', allowSort: false },
                { type: TableColumnType.Description, title: () => this.l('Đến tổ chức'), valueRef: (row: any) => row ? row.newOrgName : 'newOrgName', allowSort: false },
                { type: TableColumnType.DateTime, title: () => this.l('Thời gian'), valueRef: (row: any) => row ? row.createdAt : 'createdAt', allowSort: false }
            ]
        };
    }

    switchTab(tab: 'distribution' | 'recall'): void {
        this.activeTab = tab;
    }

    search(): void {
        if (this.activeTab === 'distribution' && this.distributionTable) {
            this.distributionTable.goToFirstPageAndReload();
        } else if (this.activeTab === 'recall' && this.recallTable) {
            this.recallTable.goToFirstPageAndReload();
        }
    }

    resetFilters(): void {
        this.fromOrgCode = null;
        this.toOrgCode = null;
        this.dateFrom = null;
        this.dateTo = null;
        this.search();
    }

    exportReport(): void {
        const dateFromLuxon = this.dateFrom ? DateTime.fromISO(this.dateFrom) : undefined;
        const dateToLuxon = this.dateTo ? DateTime.fromISO(this.dateTo).endOf('day') : undefined;
        const input = {
            fromOrgCode: this.fromOrgCode || undefined,
            toOrgCode: this.toOrgCode || undefined,
            dateFrom: dateFromLuxon ? dateFromLuxon.toISO() : undefined,
            dateTo: dateToLuxon ? dateToLuxon.toISO() : undefined
        };

        const endpoint = this.activeTab === 'distribution'
            ? '/Report/ExportDistributionReport'
            : '/Report/ExportRecallReport';

        const fileName = this.activeTab === 'distribution'
            ? 'distribution_report.xlsx'
            : 'recall_report.xlsx';

        this.http.post(
            AppConsts.remoteServiceBaseUrl + endpoint,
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
                a.download = fileName;
                a.click();
                window.URL.revokeObjectURL(url);
            },
            error: () => this.notify.error(this.l('ErrorExportingReport'))
        });
    }

    openDetail(orderId: number): void {
        this.showDetailModal = true;
        this.detailLoading = true;
        this.selectedOrderDetail = null;
        this._reportService.getDistributionOrderDetail(orderId).pipe(
            map((res: any) => res.result ?? res)
        ).subscribe({
            next: (detail) => {
                this.selectedOrderDetail = detail;
                this.initDetailSerialTable(detail.serials ?? []);
                this.detailLoading = false;
            },
            error: () => { this.detailLoading = false; }
        });
    }

    toJsDate(dateTime: any): Date | null {
        if (!dateTime) return null;
        if (typeof dateTime.toJSDate === 'function') return dateTime.toJSDate();
        return new Date(dateTime);
    }
}

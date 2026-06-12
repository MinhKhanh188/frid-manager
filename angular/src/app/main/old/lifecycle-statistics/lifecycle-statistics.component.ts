import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { 
    LifecycleMonitorServiceProxy, 
    RfidCommonLookupServiceProxy
} from '@shared/service-proxies/service-proxies';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AppConsts } from '@shared/AppConsts';
import { RFID_STOCK_STATUS_LABELS } from '@app/shared/common/contants/rfid-stock-status';
import { TableOption, TableColumnType, BaseSearchRequest } from '@app/shared/common/common-table/table.model';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { DateTime } from 'luxon';
import { map } from 'rxjs/operators';

@Component({
    templateUrl: './lifecycle-statistics.component.html',
    styleUrls: ['./lifecycle-statistics.component.css'],
    animations: [appModuleAnimation()]
})
export class LifecycleStatisticsComponent extends AppComponentBase implements OnInit {
    @ViewChild('nearExpiryTable') nearExpiryTable: CommonTableComponent;

    // Filters
    selectedOrgIds: number[] = [];
    selectedGoodsIds: number[] = [];
    fromDate: string = '';
    toDate: string = '';
    granularity: string = 'Monthly';

    orgOptions: { label: string, value: number }[] = [];
    goodsOptions: { label: string, value: number }[] = [];
    granularityOptions = [
        { label: 'Ngày', value: 'Daily' },
        { label: 'Tuần', value: 'Weekly' },
        { label: 'Tháng', value: 'Monthly' }
    ];

    // Chart datasets
    statusChartData: any[] = [];
    orgChartData: any[] = [];
    trendChartData: any[] = [];
    hasResult: boolean = false;
    statusLabels = RFID_STOCK_STATUS_LABELS;

    nearExpiryTableOptions: TableOption;

    constructor(
        injector: Injector,
        private _lifecycleService: LifecycleMonitorServiceProxy,
        private _lookupService: RfidCommonLookupServiceProxy,
        private http: HttpClient
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadLookups();
        this.initTableOptions();
    }

    loadLookups(): void {
        this._lookupService.getAllOrganizations().subscribe(res => {
            const agencies = res.filter(o => o.orgType === 2 || o.orgType === 3);
            this.orgOptions = agencies.map(o => ({
                label: `${o.orgCode} - ${o.orgName}`,
                value: o.id
            }));
        });
        this._lookupService.getAllGoods().subscribe(res => {
            this.goodsOptions = res.map(g => ({
                label: `${g.goodsCode} - ${g.goodsName}`,
                value: g.id
            }));
        });
    }

    initTableOptions(): void {
        this.nearExpiryTableOptions = {
            dataKey: 'serial',
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    const fromDateLuxon = this.fromDate ? DateTime.fromISO(this.fromDate) : undefined;
                    const toDateLuxon = this.toDate ? DateTime.fromISO(this.toDate) : undefined;

                    return this._lifecycleService.getLifecycleStatistics(
                        this.selectedOrgIds.length > 0 ? this.selectedOrgIds : undefined,
                        this.selectedGoodsIds.length > 0 ? this.selectedGoodsIds : undefined,
                        fromDateLuxon,
                        toDateLuxon,
                        this.granularity,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(
                        map((res: any) => {
                            const dataContainer = res.result ? res.result : res;

                            this.statusChartData = (dataContainer.statusDistribution || []).map((s: any) => ({
                                name: this.statusLabels[s.stockStatus] || `Status ${s.stockStatus}`,
                                value: s.count
                            }));

                            this.orgChartData = (dataContainer.orgDistribution || []).map((o: any) => ({
                                name: o.orgName || 'N/A',
                                value: o.count
                            }));

                            this.trendChartData = [{
                                name: this.l('Xu hướng'),
                                series: (dataContainer.trend || []).map((t: any) => ({
                                    name: t.periodLabel,
                                    value: t.count
                                }))
                            }];

                            this.hasResult = true;

                            return {
                                totalCount: dataContainer.nearExpiryCards?.totalCount || 0,
                                pageSize: req.maxResultCount,
                                pageIndex: req.skipCount / req.maxResultCount,
                                items: dataContainer.nearExpiryCards?.items || []
                            };
                        })
                    );
                }
            },
            mainColumns: [
                { type: TableColumnType.Description, title: () => this.l('Serial'), valueRef: (row: any) => row ? row.serial : 'serial', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('Số ETag'), valueRef: (row: any) => row ? row.etagNumber : 'etagNumber', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('Loại thẻ'), valueRef: (row: any) => row ? row.goodsName : 'goodsName', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('Đơn vị'), valueRef: (row: any) => row ? row.orgName : 'orgName', allowSort: true },
                { type: TableColumnType.Date, title: () => this.l('Ngày hết hạn'), valueRef: (row: any) => row ? row.expiryDate : 'expiryDate', allowSort: true }
            ]
        };
    }

    search(): void {
        if (this.nearExpiryTable) {
            this.nearExpiryTable.goToFirstPageAndReload();
        }
    }

    exportReport(): void {
        const fromDateLuxon = this.fromDate ? DateTime.fromISO(this.fromDate) : undefined;
        const toDateLuxon = this.toDate ? DateTime.fromISO(this.toDate) : undefined;

        const input = {
            orgIds: this.selectedOrgIds.length > 0 ? this.selectedOrgIds : undefined,
            goodsIds: this.selectedGoodsIds.length > 0 ? this.selectedGoodsIds : undefined,
            fromDate: fromDateLuxon,
            toDate: toDateLuxon
        };

        this.http.post(
            AppConsts.remoteServiceBaseUrl + '/LifecycleMonitor/ExportLifecycleReport',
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
                a.download = `lifecycle_report_${new Date().toISOString().slice(0, 10)}.xlsx`;
                a.click();
                window.URL.revokeObjectURL(url);
            },
            error: () => {
                this.notify.error(this.l('Lỗi khi xuất báo cáo Excel.'));
            }
        });
    }
}

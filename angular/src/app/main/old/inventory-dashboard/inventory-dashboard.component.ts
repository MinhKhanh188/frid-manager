import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
    InventoryServiceProxy,
    RfidCommonLookupServiceProxy,
    OrganizationLookupDto,
    GoodsLookupDto
} from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType } from '@app/shared/common/common-table/table.model';
import { map } from 'rxjs/operators';
import { forkJoin } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { AppConsts } from '@shared/AppConsts';

@Component({
    templateUrl: './inventory-dashboard.component.html',
    styleUrls: ['./inventory-dashboard.component.css'],
    animations: [appModuleAnimation()]
})
export class InventoryDashboardComponent extends AppComponentBase implements OnInit {
    @ViewChild('inventoryDashboardTable') inventoryDashboardTable: CommonTableComponent;

    tableOptions: TableOption;

    // Filters
    selectedOrgCode: string | undefined = undefined;
    selectedGoodsCode: string | undefined = undefined;

    // Lookups
    organizations: OrganizationLookupDto[] = [];
    goodsList: GoodsLookupDto[] = [];

    // KPI
    totalInStock = 0;
    totalLowStockGoods = 0;
    totalExpiringCards = 0;
    totalGoodsTypes = 0;

    // Warnings
    showLowStockPanel = false;
    showExpiringPanel = false;
    lowStockGoods: any[] = [];
    expiringCards: any[] = [];

    // Charts — ngx-charts format: { name: string, value: number }[]
    barChartData: any[] = [];      // stock by goods
    donutChartData: any[] = [];    // stock by provider
    colorScheme = { domain: ['#5AA454', '#E44D25', '#CFC0BB', '#7aa3e5', '#a8385d', '#aae3f5'] };

    constructor(
        injector: Injector,
        private _inventoryService: InventoryServiceProxy,
        private _lookupService: RfidCommonLookupServiceProxy,
        private _http: HttpClient
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadLookups();
        this.loadDashboardData();
        this.initTableOptions();
    }

    loadLookups(): void {
        this._lookupService.getAllOrganizations().subscribe(result => {
            this.organizations = result;
        });
        this._lookupService.getAllGoods().subscribe(result => {
            this.goodsList = result;
        });
    }

    loadDashboardData(): void {
        forkJoin({
            summary: this._inventoryService.getDashboardSummary(),
            lowStock: this._inventoryService.getLowStockGoods(),
            expiring: this._inventoryService.getExpiringCards(),
            byGoods: this._inventoryService.getStockByGoods(),
            byProvider: this._inventoryService.getStockByProvider()
        }).subscribe(({ summary, lowStock, expiring, byGoods, byProvider }) => {
            // KPI
            this.totalInStock = summary.totalInStock;
            this.totalLowStockGoods = summary.totalLowStockGoods;
            this.totalExpiringCards = summary.totalExpiringCards;
            this.totalGoodsTypes = summary.totalGoodsTypes;

            // Warnings
            this.lowStockGoods = lowStock;
            this.expiringCards = expiring;
            this.showLowStockPanel = lowStock.length > 0;
            this.showExpiringPanel = expiring.length > 0;

            // Charts
            this.barChartData = byGoods.map(x => ({ name: x.goodsCode + ' - ' + x.goodsName, value: x.quantity }));
            this.donutChartData = byProvider.map(x => ({ name: x.providerName, value: x.quantity }));
        });
    }

    initTableOptions(): void {
        this.tableOptions = {
            serviceProvider: {
                searchAsync: (request) => {
                    return this._inventoryService.getPagedInventoryBalances(
                        this.selectedOrgCode,
                        this.selectedGoodsCode,
                        request.sorting,
                        request.skipCount,
                        request.maxResultCount
                    ).pipe(
                        map((response: any) => {
                            const dataContainer = response.result ? response.result : response;
                            return {
                                totalCount: dataContainer.totalCount,
                                pageSize: request.maxResultCount,
                                pageIndex: request.skipCount / request.maxResultCount,
                                items: dataContainer.items
                            };
                        })
                    );
                }
            },
            mainColumns: [
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mã tổ chức'),
                    valueRef: (row) => row ? (row.orgCode ? row.orgCode : 'Kho trung tâm') : 'orgCode',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên tổ chức'),
                    valueRef: (row) => row ? (row.orgName ? row.orgName : 'Kho trung tâm') : 'orgName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mã loại hàng'),
                    valueRef: (row) => row ? row.goodsCode : 'goodsCode',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên loại hàng'),
                    valueRef: (row) => row ? row.goodsName : 'goodsName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Nhà cung cấp'),
                    valueRef: (row) => row ? row.providerName : 'providerName',
                    allowSort: false
                },
                {
                    type: TableColumnType.NumberFormatted,
                    title: () => this.l('Số lượng'),
                    valueRef: (row) => row ? row.quantity : 'quantity',
                    allowSort: true
                },
                {
                    type: TableColumnType.NumberFormatted,
                    title: () => this.l('Sẵn sàng dùng'),
                    valueRef: (row) => row ? row.availableQuantity : 'availableQuantity',
                    allowSort: true
                }
            ]
        };
    }

    onSearch(): void {
        this.inventoryDashboardTable.goToFirstPageAndReload();
    }

    resetFilters(): void {
        this.selectedOrgCode = undefined;
        this.selectedGoodsCode = undefined;
        this.onSearch();
    }

    exportExcel(): void {
        const url = AppConsts.remoteServiceBaseUrl + '/Inventory/ExportInventoryBalance';
        this._http.post(url, {
            orgCode: this.selectedOrgCode ?? null,
            goodsCode: this.selectedGoodsCode ?? null,
            skipCount: 0,
            maxResultCount: 2147483647
        }, { responseType: 'blob' }).subscribe(blob => {
            const a = document.createElement('a');
            const objectUrl = URL.createObjectURL(blob);
            a.href = objectUrl;
            a.download = `TonKho_${new Date().toISOString().slice(0, 10)}.xlsx`;
            a.click();
            URL.revokeObjectURL(objectUrl);
        });
    }
}
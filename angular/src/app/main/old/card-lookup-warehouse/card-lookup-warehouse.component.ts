import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { 
    InventoryServiceProxy, 
    RfidCommonLookupServiceProxy,
    OrganizationLookupDto
} from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, STATUS_BADGE_CLASSES } from '@app/shared/common/common-table/table.model';
import { DateTime } from 'luxon';
import { map } from 'rxjs/operators';

@Component({
    templateUrl: './card-lookup-warehouse.component.html',
    styleUrls: ['./card-lookup-warehouse.component.css'],
    animations: [appModuleAnimation()]
})
export class CardLookupWarehouseComponent extends AppComponentBase implements OnInit {
    @ViewChild('cardLookupTable') cardLookupTable: CommonTableComponent;

    tableOptions: TableOption;

    serialFilter: string | undefined = undefined;
    etagFilter: string | undefined = undefined;
    stockStatusFilter: number | undefined = undefined;
    orgCodeFilter: string | undefined = undefined;

    fromDateStr: string | undefined = undefined;
    toDateStr: string | undefined = undefined;

    organizations: OrganizationLookupDto[] = [];
    advancedFiltersCollapsed = true;

    constructor(
        injector: Injector,
        private _inventoryService: InventoryServiceProxy,
        private _lookupService: RfidCommonLookupServiceProxy
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadOrganizations();
        this.initTableOptions();
    }

    loadOrganizations(): void {
        this._lookupService.getAllOrganizations().subscribe(result => {
            this.organizations = result;
        });
    }

    initTableOptions(): void {
        this.tableOptions = {
            serviceProvider: {
                searchAsync: (request) => {
                    const fromDateParam = this.fromDateStr ? DateTime.fromISO(this.fromDateStr) : undefined;
                    const toDateParam = this.toDateStr ? DateTime.fromISO(this.toDateStr) : undefined;

                    return this._inventoryService.getPagedCardLookup(
                        this.serialFilter,
                        this.etagFilter,
                        this.stockStatusFilter,
                        this.orgCodeFilter,
                        fromDateParam,
                        toDateParam,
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
                    title: () => this.l('Số Serial'),
                    valueRef: () => 'serial',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mã ETag'),
                    valueRef: () => 'etagNumber',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mã loại hàng'),
                    valueRef: () => 'goodsCode',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên loại hàng'),
                    valueRef: () => 'goodsName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Nhà cung cấp'),
                    valueRef: () => 'providerName',
                    allowSort: false
                },
                { 
                    type: TableColumnType.Status,
                    title: () => this.l('Trạng thái'), 
                    valueRef: () => 'stockStatus',
                    statusMapping: [
                        { key: 0, class: STATUS_BADGE_CLASSES.SECONDARY, text: 'Kiểm duyệt' },
                        { key: 1, class: STATUS_BADGE_CLASSES.SUCCESS, text: 'Tồn kho' },
                        { key: 2, class: STATUS_BADGE_CLASSES.DANGER, text: 'Khóa' },
                        { key: 3, class: STATUS_BADGE_CLASSES.INFO, text: 'Đã cấp' }
                    ]
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Vị trí hiện tại'),
                    valueRef: (row) => row ? (row.currentOrgName ? row.currentOrgName : 'Kho trung tâm') : 'currentOrgName',
                    allowSort: false
                },
                {
                    type: TableColumnType.DateTime,
                    title: () => this.l('Ngày nhập'),
                    valueRef: () => 'instockAt',
                    allowSort: true
                }
            ]
        };
    }

    onSearch(): void {
        this.cardLookupTable.goToFirstPageAndReload();
    }

    onReset(): void {
        this.serialFilter = undefined;
        this.etagFilter = undefined;
        this.stockStatusFilter = undefined;
        this.orgCodeFilter = undefined;
        this.fromDateStr = undefined;
        this.toDateStr = undefined;
        this.cardLookupTable.goToFirstPageAndReload();
    }
}

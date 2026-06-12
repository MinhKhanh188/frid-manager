import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AppConsts } from '@shared/AppConsts';
import { DateTime } from 'luxon';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
    InboundDistributionServiceProxy,
    RfidCommonLookupServiceProxy,
    CardDistributionListDto,
    DistributeCardsInput,
    OrganizationLookupDto,
    GoodsLookupDto,
    ProviderSerialBatchesServiceProxy,
    ProviderSerialBatchListDto
} from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, BaseSearchRequest } from '@app/shared/common/common-table/table.model';
import { map } from 'rxjs/operators';

declare var $: any;

@Component({
    templateUrl: './distribution-order-list.component.html',
    styleUrls: ['./distribution-order-list.component.css'],
    animations: [appModuleAnimation()]
})
export class DistributionOrderListComponent extends AppComponentBase implements OnInit {
    @ViewChild('distributionTable') distributionTable: CommonTableComponent;

    filter: any = {
        serialFrom: undefined,
        serialTo: undefined,
        goodsId: undefined,
        batchId: undefined
    };

    actionPayload: any = { targetAgencyId: undefined, note: undefined };

    goodsLookups: GoodsLookupDto[] = [];
    agencyLookups: OrganizationLookupDto[] = [];
    batchLookups: ProviderSerialBatchListDto[] = [];
    selectedCardIds: number[] = [];
    quickSelectQuantity: number = undefined;
    isDistributing = false;
    isQuickSelecting = false;
    confirmCountdown = 0;
    private _countdownInterval: any;

    tableOptions: TableOption;

    constructor(
        injector: Injector,
        private _distributionService: InboundDistributionServiceProxy,
        private _lookupService: RfidCommonLookupServiceProxy,
        private _batchService: ProviderSerialBatchesServiceProxy,
        private _http: HttpClient
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadMetadataLookups();
        this.initTableOptions();
    }

    loadMetadataLookups(): void {
        this._lookupService.getAllGoods().subscribe(res => this.goodsLookups = res);
        this._lookupService.getAllOrganizations().subscribe(res => {
            this.agencyLookups = res.filter(o => o.orgType === 2 );
        });
        this._batchService.getPagedBatches(undefined, undefined, undefined, undefined, undefined, undefined, undefined, 0, 1000)
            .subscribe(res => this.batchLookups = res.items);
    }

    initTableOptions(): void {
        this.tableOptions = {
            enableSelection: true,
            selectionMode: 'multiple',
            dataKey: 'cardId',
            preselectedIds: [],
            serviceProvider: {
                searchAsync: (req: BaseSearchRequest) => {
                    return this._distributionService.getAvailableCardsForDistribution(
                        this.filter.serialFrom,
                        this.filter.serialTo,
                        undefined,
                        this.filter.goodsId,
                        this.filter.batchId,
                        req.sorting,
                        req.skipCount,
                        req.maxResultCount
                    ).pipe(
                        map((response: any) => {
                            const dataContainer = response.result ? response.result : response;
                            return {
                                totalCount: dataContainer.totalCount,
                                pageSize: req.maxResultCount,
                                pageIndex: req.skipCount / req.maxResultCount,
                                items: dataContainer.items
                            };
                        })
                    );
                }
            },
            mainColumns: [
                { type: TableColumnType.Description, title: () => this.l('Serial'), valueRef: (row: any) => row ? row.serial : 'serial', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('EtagNumber'), valueRef: (row: any) => row ? row.etagNumber : 'etagNumber', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('GoodsCode'), valueRef: (row: any) => row ? row.goodsCode : 'goodsCode', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('GoodsName'), valueRef: (row: any) => row ? row.goodsName : 'goodsName', allowSort: true },
                { type: TableColumnType.Description, title: () => this.l('BatchCode'), valueRef: (row: any) => row ? row.batchCode : 'batchCode', allowSort: true },
                { type: TableColumnType.DateTime, title: () => this.l('ImportDate'), valueRef: (row: any) => row && row.importDate ? row.importDate : 'importDate', allowSort: true }
            ]
        };
    }

    onCardSelectionChanged(event: any[]): void {
        const pageItems = this.distributionTable ? this.distributionTable.getData() : [];
        const pageIds = pageItems.map(item => item.cardId);
        const selectedPageIds = (event || []).map(c => c.cardId);
        
        const nonPageIds = this.selectedCardIds.filter(id => !pageIds.includes(id));
        this.selectedCardIds = [...nonPageIds, ...selectedPageIds];
        this.tableOptions.preselectedIds = this.selectedCardIds;
    }

    refreshGrid(): void {
        if (this.distributionTable) {
            this.distributionTable.goToFirstPageAndReload();
        }
    }

    executeQuickSelect(): void {
        if (!this.quickSelectQuantity || this.quickSelectQuantity <= 0) return;

        this.isQuickSelecting = true;
        this._distributionService.getAvailableCardIds(
            this.filter.serialFrom,
            this.filter.serialTo,
            this.filter.goodsId,
            this.filter.batchId,
            this.quickSelectQuantity
        ).subscribe({
            next: (ids: number[]) => {
                this.isQuickSelecting = false;
                this.tableOptions = { ...this.tableOptions, preselectedIds: ids };
                this.selectedCardIds = ids;
            },
            error: () => { this.isQuickSelecting = false; }
        });
    }

    executePreview(): void {
        if (this.selectedCardIds.length === 0 || !this.actionPayload.targetAgencyId) return;

        const input = { cardIds: this.selectedCardIds };
        const url = `${AppConsts.remoteServiceBaseUrl}/Distribution/PreviewDistribution`;

        this._http.post(url, input, { responseType: 'blob' }).subscribe({
            next: (blob: Blob) => {
                const fileName = `XemTruocPhanPhoi_${DateTime.now().toFormat('yyyyMMdd_HHmmss')}.xlsx`;
                const dlUrl = window.URL.createObjectURL(blob);
                const anchor = document.createElement('a');
                anchor.href = dlUrl;
                anchor.download = fileName;
                anchor.click();
                window.URL.revokeObjectURL(dlUrl);

                this.openConfirmModal();
            },
            error: () => {}
        });
    }

    openConfirmModal(): void {
        this.confirmCountdown = 10;
        const modalEl = document.getElementById('distributionConfirmModal');
        if (modalEl) {
            modalEl.style.display = 'block';
            modalEl.classList.add('show');
            document.body.classList.add('modal-open');
            const backdrop = document.createElement('div');
            backdrop.className = 'modal-backdrop fade show';
            backdrop.id = 'distributionModalBackdrop';
            document.body.appendChild(backdrop);
        }
        this._countdownInterval = setInterval(() => {
            this.confirmCountdown--;
            if (this.confirmCountdown <= 0) {
                clearInterval(this._countdownInterval);
            }
        }, 1000);
    }

    closeConfirmModal(): void {
        clearInterval(this._countdownInterval);
        this.confirmCountdown = 0;
        const modalEl = document.getElementById('distributionConfirmModal');
        if (modalEl) {
            modalEl.style.display = 'none';
            modalEl.classList.remove('show');
            document.body.classList.remove('modal-open');
        }
        const backdrop = document.getElementById('distributionModalBackdrop');
        if (backdrop) backdrop.remove();
    }

    confirmDistribution(): void {
        this.closeConfirmModal();
        this.executeDistribution();
    }

    executeDistribution(): void {
        this.isDistributing = true;
        const input = new DistributeCardsInput({
            cardIds: this.selectedCardIds,
            targetAgencyId: this.actionPayload.targetAgencyId,
            note: this.actionPayload.note
        });

        const url = `${AppConsts.remoteServiceBaseUrl}/Distribution/DistributeCards`;

        this._http.post(url, input, { responseType: 'blob' }).subscribe({
            next: (blob: Blob) => {
                this.isDistributing = false;
                const fileName = `BienBanPhanPhoi_${DateTime.now().toFormat('yyyyMMdd_HHmmss')}.xlsx`;
                const dlUrl = window.URL.createObjectURL(blob);
                const anchor = document.createElement('a');
                anchor.href = dlUrl;
                anchor.download = fileName;
                anchor.click();
                window.URL.revokeObjectURL(dlUrl);
                this.notify.success(this.l('SuccessfullyDistributed'));
                this.selectedCardIds = [];
                this.tableOptions = { ...this.tableOptions, preselectedIds: [] };
                this.actionPayload.note = undefined;
                this.refreshGrid();
            },
            error: () => { this.isDistributing = false; }
        });
    }
}
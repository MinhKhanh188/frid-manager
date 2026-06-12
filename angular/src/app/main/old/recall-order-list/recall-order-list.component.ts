import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
  InboundDistributionServiceProxy,
  RfidCommonLookupServiceProxy,
  DistributionOrderForRecallDto,
  CardRecallListDto,
} from '@shared/service-proxies/service-proxies';
import { HttpClient } from '@angular/common/http';
import { AppConsts } from '@shared/AppConsts';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, BaseSearchRequest } from '@app/shared/common/common-table/table.model';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-recall-order-list',
  templateUrl: './recall-order-list.component.html',
  styleUrls: ['./recall-order-list.component.css'],
  animations: [appModuleAnimation()],
})
export class RecallOrderListComponent extends AppComponentBase implements OnInit {
  @ViewChild('ordersTable') ordersTable: CommonTableComponent;
  private _cardsTable: CommonTableComponent;
  @ViewChild('cardsTable') set cardsTable(ref: CommonTableComponent) {
    this._cardsTable = ref;
    if (ref && this.selectedOrderId) {
      setTimeout(() => ref.goToFirstPageAndReload(), 0);
    }
  }
  get cardsTable(): CommonTableComponent {
    return this._cardsTable;
  }

  // --- Agency filter ---
  agencies: { value: number; label: string }[] = [];
  selectedAgencyId: number | undefined = undefined;

  // --- Table Options ---
  ordersTableOptions: TableOption;
  cardsTableOptions: TableOption;

  // --- Detail Selection ---
  selectedOrderId: number | undefined = undefined;
  selectedOrderCode = '';

  filterSerial = '';
  filterEtag = '';

  // --- Selection ---
  selectedCardIds: number[] = [];

  // --- Action ---
  recallNote = '';
  confirmCountdown = 10;
  private _countdownInterval: any;

  constructor(
    injector: Injector,
    private _distributionService: InboundDistributionServiceProxy,
    private _lookupService: RfidCommonLookupServiceProxy,
    private _http: HttpClient,
  ) {
    super(injector);
  }

  ngOnInit(): void {
    this._lookupService.getAllOrganizations().subscribe((result) => {
      this.agencies = (result || [])
        .filter((o) => o.orgType === 2) // agency type
        .map((o) => ({ value: Number(o.id), label: o.orgName }));
    });
    this.initTableOptions();
  }

  initTableOptions(): void {
    this.ordersTableOptions = {
      enableSelection: true,
      selectionMode: 'single',
      dataKey: 'orderId',
      disableInitialSearch: true,
      selectionChange: (order: any) => {
        if (order) {
          this.selectOrder(order);
        }
      },
      mainColumns: [
        {
          type: TableColumnType.Description,
          title: () => this.l('Mã phiếu phân phối'),
          valueRef: (row) => (row ? row.orderCode : 'orderCode'),
          allowSort: true,
        },
        // {
        //   type: TableColumnType.Number,
        //   title: () => this.l('Số lượng'),
        //   valueRef: (row) => (row ? row.totalQuantity : 'totalQuantity'),
        //   allowSort: true,
        // },
        {
          type: TableColumnType.DateTime,
          title: () => this.l('Ngày tạo'),
          valueRef: (row) => (row && row.createdAt ? row.createdAt : 'createdAt'),
          allowSort: true,
        },
        {
          type: TableColumnType.Description,
          title: () => this.l('Ghi chú'),
          valueRef: (row) => (row ? row.note : 'note'),
          allowSort: true,
        },
      ],
      serviceProvider: {
        searchAsync: (req: BaseSearchRequest) => {
          return this._distributionService
            .getDistributionOrdersByAgency(this.selectedAgencyId, req.sorting, req.skipCount, req.maxResultCount)
            .pipe(
              map((response: any) => {
                const dataContainer = response.result ? response.result : response;
                return {
                  totalCount: dataContainer.totalCount,
                  pageSize: req.maxResultCount,
                  pageIndex: req.skipCount / req.maxResultCount,
                  items: dataContainer.items,
                };
              }),
            );
        },
      },
    };

    this.cardsTableOptions = {
      enableSelection: true,
      selectionMode: 'multiple',
      dataKey: 'cardId',
      disableInitialSearch: true,
      preselectedIds: [],
      selectionChange: (event: any[]) => {
        this.onCardSelectionChanged(event);
      },
      mainColumns: [
        {
          type: TableColumnType.Description,
          title: () => this.l('Serial'),
          valueRef: (row) => (row ? row.serial : 'serial'),
          allowSort: true,
        },
        {
          type: TableColumnType.Description,
          title: () => this.l('EtagNumber'),
          valueRef: (row) => (row ? row.etagNumber : 'etagNumber'),
          allowSort: true,
        },
        {
          type: TableColumnType.Description,
          title: () => this.l('GoodsCode'),
          valueRef: (row) => (row ? row.goodsCode : 'goodsCode'),
          allowSort: true,
        },
        {
          type: TableColumnType.Description,
          title: () => this.l('AgencyCode'),
          valueRef: (row) => (row ? row.agencyCode : 'agencyCode'),
          allowSort: true,
        },
        {
          type: TableColumnType.DateTime,
          title: () => this.l('LastUpdate'),
          valueRef: (row) => (row && row.updatedAt ? row.updatedAt : 'updatedAt'),
          allowSort: true,
        },
      ],
      serviceProvider: {
        searchAsync: (req: BaseSearchRequest) => {
          return this._distributionService
            .getAssignedCardsForRecall(
              this.selectedAgencyId,
              this.selectedOrderId,
              this.filterSerial || undefined,
              this.filterEtag || undefined,
              req.sorting,
              req.skipCount,
              req.maxResultCount,
            )
            .pipe(
              map((response: any) => {
                const dataContainer = response.result ? response.result : response;
                return {
                  totalCount: dataContainer.totalCount,
                  pageSize: req.maxResultCount,
                  pageIndex: req.skipCount / req.maxResultCount,
                  items: dataContainer.items,
                };
              }),
            );
        },
      },
    };
  }

  // --- Zone 1 ---
  searchOrders(): void {
    if (!this.selectedAgencyId) return;
    this.selectedOrderId = undefined;
    this.selectedCardIds = [];
    this.cardsTableOptions.preselectedIds = [];
    if (this.ordersTable) {
      this.ordersTable.goToFirstPageAndReload();
    }
  }

  // --- Zone 2 ---
  selectOrder(order: DistributionOrderForRecallDto): void {
    this.selectedOrderId = order.orderId;
    this.selectedOrderCode = order.orderCode;
    this.filterSerial = '';
    this.filterEtag = '';
    this.selectedCardIds = [];
    this.cardsTableOptions.preselectedIds = [];
    // cardsTable setter will trigger reload once *ngIf renders the element
  }

  searchCards(): void {
    if (this.cardsTable) {
      this.cardsTable.goToFirstPageAndReload();
    }
  }

  // --- Selection ---
  onCardSelectionChanged(event: any[]): void {
    const pageItems = this.cardsTable ? this.cardsTable.getData() : [];
    const pageIds = pageItems.map((item) => item.cardId);
    const selectedPageIds = (event || []).map((c) => c.cardId);

    const nonPageIds = this.selectedCardIds.filter((id) => !pageIds.includes(id));
    this.selectedCardIds = [...nonPageIds, ...selectedPageIds];
    this.cardsTableOptions.preselectedIds = this.selectedCardIds;
  }

  get allCardsOnPageSelected(): boolean {
    const pageItems = this.cardsTable ? this.cardsTable.getData() : [];
    if (pageItems.length === 0) return false;
    return pageItems.every((c) => this.selectedCardIds.includes(c.cardId));
  }

  selectAllCards(): void {
    const pageItems = this.cardsTable ? this.cardsTable.getData() : [];
    if (this.allCardsOnPageSelected) {
      // Deselect all on current page
      const pageIds = pageItems.map((c) => c.cardId);
      this.selectedCardIds = this.selectedCardIds.filter((id) => !pageIds.includes(id));
    } else {
      // Select all on current page
      const pageIds = pageItems.map((c) => c.cardId);
      this.selectedCardIds = Array.from(new Set([...this.selectedCardIds, ...pageIds]));
    }
    this.cardsTableOptions.preselectedIds = this.selectedCardIds;
    if (this.cardsTable) {
      this.cardsTable.setSelection(pageItems.filter((item) => this.selectedCardIds.includes(item.cardId)));
    }
  }

  get selectedCount(): number {
    return this.selectedCardIds.length;
  }

  // --- Recall flow ---
  openRecallModal(): void {
    if (this.selectedCardIds.length === 0) return;
    const cardIds = this.selectedCardIds;

    // Step 1: download preview Excel
    this._http.post(`${AppConsts.remoteServiceBaseUrl}/Recall/PreviewRecall`, { cardIds }, { responseType: 'blob' }).subscribe((blob) => {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `XemTruocThuHoi_${Date.now()}.xlsx`;
      a.click();
      window.URL.revokeObjectURL(url);
    });

    // Step 2: open confirm modal
    this.confirmCountdown = 10;
    const modal = document.getElementById('recallConfirmModal');
    if (modal) {
      modal.style.display = 'block';
      modal.classList.add('show');
      document.body.classList.add('modal-open');
      const backdrop = document.createElement('div');
      backdrop.className = 'modal-backdrop fade show';
      backdrop.id = 'recallModalBackdrop';
      document.body.appendChild(backdrop);
    }

    this._countdownInterval = setInterval(() => {
      this.confirmCountdown--;
      if (this.confirmCountdown <= 0) {
        clearInterval(this._countdownInterval);
      }
    }, 1000);
  }

  closeRecallModal(): void {
    clearInterval(this._countdownInterval);
    const modal = document.getElementById('recallConfirmModal');
    if (modal) {
      modal.style.display = 'none';
      modal.classList.remove('show');
      document.body.classList.remove('modal-open');
    }
    const backdrop = document.getElementById('recallModalBackdrop');
    if (backdrop) backdrop.remove();
  }

  confirmRecall(): void {
    if (this.confirmCountdown > 0) return;
    const cardIds = this.selectedCardIds;

    this._http
      .post(
        `${AppConsts.remoteServiceBaseUrl}/Recall/RecallCards`,
        { cardIds, orderId: this.selectedOrderId, note: this.recallNote },
        { responseType: 'blob' },
      )
      .subscribe({
       next: blob => {
    this.closeRecallModal();
    this.selectedCardIds = [];
    this.cardsTableOptions.preselectedIds = [];
    this.recallNote = '';

    if (this.cardsTable) {
        this.cardsTable.clearSelection();
        this.cardsTable.goToFirstPageAndReload();
    }
    if (this.ordersTable) {
        this.ordersTable.goToFirstPageAndReload();
    }
    this.notify.success(this.l('RecallSuccessfully'));

    // Download receipt
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.style.display = 'none';
    a.href = url;
    a.download = `BienBanThuHoi_${Date.now()}.xlsx`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(() => window.URL.revokeObjectURL(url), 10000);
},
        error: () => {
          this.closeRecallModal();
          this.notify.error(this.l('RecallFailed'));
        },
      });
  }
}

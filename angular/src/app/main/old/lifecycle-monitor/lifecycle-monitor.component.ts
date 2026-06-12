import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { LifecycleMonitorServiceProxy, CardLifecycleMasterDto, CardLifecycleHistoryItemDto } from '@shared/service-proxies/service-proxies';
import { RFID_STOCK_STATUS_LABELS } from '@app/shared/common/contants/rfid-stock-status';
import { TableOption, TableColumnType } from '@app/shared/common/common-table/table.model';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { of } from 'rxjs';

@Component({
  templateUrl: './lifecycle-monitor.component.html',
  styleUrls: ['./lifecycle-monitor.component.css'],
  animations: [appModuleAnimation()],
})
export class LifecycleMonitorComponent extends AppComponentBase implements OnInit {
  @ViewChild('historyTable') historyTable: CommonTableComponent;

  serial: string = '';
  etagNumber: string = '';
  isLoading: boolean = false;
  hasResult: boolean = false;
  master: CardLifecycleMasterDto | null = null;
  historyRows: CardLifecycleHistoryItemDto[] = [];
  statusLabels = RFID_STOCK_STATUS_LABELS;

  historyColumns = [
    {
      type: TableColumnType.DateTime,
      title: () => this.l('Thời gian'),
      valueRef: (row: any) => (row ? row.changedAt : 'changedAt'),
      allowSort: true,
      align: 'center' as const,
    },
    // { type: TableColumnType.Description, title: () => this.l('Trạng thái cũ'), valueRef: (row: any) => row && row.oldStatus != null ? this.statusLabels[row.oldStatus] : '', allowSort: true },
    {
        type: TableColumnType.Description,
        title: () => this.l('Trạng thái'),
        valueRef: (row: any) => row ? row.newStatus : 'newStatus',
        dataMapping: Object.entries(RFID_STOCK_STATUS_LABELS).map(([value, label]) => ({
            value: Number(value),
            label
        })),
        allowSort: true,
        align: 'center' as const
    }
    // { type: TableColumnType.Description, title: () => this.l('Thực hiện bởi'), valueRef: (row: any) => row ? row.changedByName : 'changedByName', allowSort: true },
    // { type: TableColumnType.Description, title: () => this.l('Mã lệnh'), valueRef: (row: any) => row ? row.refOrderId : 'refOrderId', allowSort: true }
  ];

  tableOptions: TableOption;

  constructor(injector: Injector, private _lifecycleService: LifecycleMonitorServiceProxy) {
    super(injector);
  }

  ngOnInit(): void {
    this.initTableOptions();
  }

  initTableOptions(): void {
    this.tableOptions = {
      enablePaging: false,
      serviceProvider: {
        searchAsync: () => {
          return of({
            totalCount: this.historyRows.length,
            items: this.historyRows,
          });
        },
      },
      mainColumns: this.historyColumns,
    };
  }

  search(): void {
    if (!this.serial && !this.etagNumber) {
      this.notify.warn(this.l('Vui lòng nhập Serial hoặc số ETag.'));
      return;
    }

    this.isLoading = true;
    this._lifecycleService.getCardLifecycleTrace(this.serial || undefined, this.etagNumber || undefined).subscribe({
      next: (res) => {
        this.isLoading = false;
        this.master = res.master;
        this.historyRows = res.history || [];
        this.hasResult = true;

        if (this.historyTable) {
          this.historyTable.goToFirstPageAndReload();
        }
      },
      error: (err) => {
        this.isLoading = false;
        this.hasResult = false;
        this.master = null;
        this.historyRows = [];
        this.notify.error(this.l('Không tìm thấy thẻ.'));
      },
    });
  }

  getStatusClass(status: number): string {
    switch (status) {
      case 0:
        return 'badge-light-secondary';
      case 1:
        return 'badge-light-success';
      case 2:
        return 'badge-light-warning';
      case 3:
        return 'badge-light-primary';
      case 6:
      case 7:
      case 8:
        return 'badge-light-danger';
      default:
        return 'badge-light-secondary';
    }
  }

  toJsDate(dateTime: any): Date | null {
    if (!dateTime) {
      return null;
    }
    if (typeof dateTime.toJSDate === 'function') {
      return dateTime.toJSDate();
    }
    return dateTime;
  }
}

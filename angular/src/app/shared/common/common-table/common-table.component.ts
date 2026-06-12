import {
  AfterContentInit,
  ChangeDetectorRef,
  Component,
  ContentChildren,
  EventEmitter,
  HostListener,
  Injector,
  Input,
  OnInit,
  Output,
  QueryList,
  TemplateRef,
  ViewChild,
} from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { LazyLoadEvent } from 'primeng/api';
import { Paginator } from 'primeng/paginator';
import { Table } from 'primeng/table';
import { firstValueFrom } from 'rxjs';
import { BaseSearchRequest, BaseSearchResponse, TableColumnOption, TableColumnType, TableOption } from './table.model';

@Component({
  selector: 'common-table',
  templateUrl: './common-table.component.html',
  styleUrls: ['./common-table.component.scss'],
})
export class CommonTableComponent extends AppComponentBase implements AfterContentInit, OnInit {
  tableHeight: string = '';

  @HostListener('window:resize')
  onResize() {
    this.updateTableHeight();
  }

  updateTableHeight(): void {
    this.tableHeight = `calc(100vh - ${this.options.offset ?? 300}px)`;
  }
  private _options!: TableOption;
  @Input()
  get options(): TableOption {
    return this._options;
  }
  set options(value: TableOption) {
    this._options = value;
    this.updateTableHeight();
    this.refreshSelection();
  }
  @Output() selectionChanged = new EventEmitter<any[]>();
  @Output() onLoadFinished = new EventEmitter<any[]>();
  @ViewChild('dataTable', { static: true }) dataTable: Table;
  @ViewChild(Paginator, { static: true }) paginator: Paginator;

  tableColumnType = TableColumnType;
  request: BaseSearchRequest = new BaseSearchRequest();
  totalRecords = 0; // set lại từ kết quả API
  rows = 10;
  selectedItems: any[] | any = []; // Array cho multiple selection, object cho single selection

  isFirstLoad: boolean = true; // Biến flag đánh dấu lần đầu tiên vào màn

  ngOnInit(): void {
    this.updateTableHeight();
    if (this.options?.selectionMode === 'single') {
      this.selectedItems = null;
    } else {
      this.selectedItems = [];
    }
  }
  @ContentChildren(TemplateRef) templatesQuery!: QueryList<TemplateRef<any>>;
  templates: { [key: string]: TemplateRef<any> } = {};

  constructor(private cdr: ChangeDetectorRef, private injector: Injector) {
    super(injector);
  }
  ngAfterContentInit(): void {
    this.templatesQuery.forEach((template) => {
      const name = (template as any)._declarationTContainer.localNames[0];
      if (name) {
        this.templates[name] = template;
      }
    });
  }
  onActionClick(action: any, item: any): void {
    if (action.executeAsync) {
      action.executeAsync(item);
    }
  }
  async loadData(event?: LazyLoadEvent) {
    if (this.isFirstLoad && this.options?.disableInitialSearch) {
      this.isFirstLoad = false; // Đánh dấu đã qua lần đầu tiên
      return; // Không gọi API lần đầu
    }

    if (!this.options || !this.options.serviceProvider) return;

    if (this.primengTableHelper.shouldResetPaging(event) && !this.options?.enablePaging && this.paginator) {
      this.paginator.changePage(0);
      if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
        return;
      }
    }

    // 👉 Set sort UI nếu có defaultSort (không gọi sortSingle)
    if (!this.dataTable.sortField && this.options?.defaultSort?.field) {
      this.dataTable.sortField = this.options.defaultSort.field;
      this.dataTable.sortOrder = this.options.defaultSort.order ?? 1;
    }

    this.primengTableHelper.showLoadingIndicator();

    // 👉 Lấy sort string từ PrimeNG; nếu rỗng, fallback từ defaultSort để request đầu có Sorting
    const sortingFromUI = this.primengTableHelper.getSorting(this.dataTable);
    if (sortingFromUI && sortingFromUI.trim() !== '') {
      this.request.sorting = sortingFromUI;
    } else if (this.options?.defaultSort?.field) {
      this.request.sorting = `${this.options.defaultSort.field} ${(this.options.defaultSort.order ?? 1) === -1 ? 'DESC' : 'ASC'}`;
    } else {
      this.request.sorting = undefined;
    }

    this.request.maxResultCount = this.primengTableHelper.getMaxResultCount(this.paginator, event);
    this.request.skipCount = this.primengTableHelper.getSkipCount(this.paginator, event);

    try {
      const response = await firstValueFrom<BaseSearchResponse<any>>(this.options.serviceProvider?.searchAsync(this.request));
      this.primengTableHelper.totalRecordsCount = response.totalCount;
      this.primengTableHelper.records = response.items;

      // Refresh selection: re-match selected items with loaded data based on dataKey
      this.refreshSelection();
    } catch (error) {
      console.error('Search error: ', error);
    } finally {
      this.primengTableHelper.hideLoadingIndicator();
      this.onLoadFinished.emit(this.primengTableHelper.records);
      this.cdr.detectChanges();
    }
  }

  /**
   * Refresh selection after data load to ensure selected items are still valid
   * This helps maintain selection when row data changes
   */
  private refreshSelection(): void {
    if (!this.primengTableHelper.records || this.primengTableHelper.records.length === 0) {
      return;
    }

    const dataKey = this.options?.dataKey || 'id';

    if (this.options?.selectionMode === 'single') {
      // For single selection
      if (this.selectedItems) {
        const selectedId = this.getNestedValue(this.selectedItems, dataKey);
        const found = this.primengTableHelper.records.find((item) => this.getNestedValue(item, dataKey) === selectedId);
        if (found) {
          this.selectedItems = found; // Update reference to the new object
        } else {
          this.selectedItems = null; // Clear if not found
        }
      }
    } else {
      // For multiple selection
      let selectedIds: any[] = [];
      if (Array.isArray(this.selectedItems) && this.selectedItems.length > 0) {
        selectedIds = this.selectedItems.map((item) => this.getNestedValue(item, dataKey));
      }
      if (this.options?.preselectedIds && Array.isArray(this.options.preselectedIds)) {
        selectedIds = Array.from(new Set([...selectedIds, ...this.options.preselectedIds]));
      }
      // Create new array reference to trigger change detection
      this.selectedItems = [
        ...this.primengTableHelper.records.filter((item) => selectedIds.includes(this.getNestedValue(item, dataKey))),
      ];
    }

    // Force change detection and emit event
    this.cdr.detectChanges();
    this.selectionChanged.emit(this.selectedItems);
  }

  getNestedValue(obj: TableColumnOption, path: string) {
    return path?.split('.').reduce((acc, part) => acc?.[part], obj);
  }

  onSelectionChange(event: any): void {
    // Emit the current selection state
    this.selectionChanged.emit(this.selectedItems);

    // Call the custom selectionChange callback if provided
    if (this.options?.selectionChange) {
      this.options.selectionChange(this.selectedItems);
    }
  }

  onRowSelect(event: any): void {
    // When a row is selected, emit and notify
    if (this.options?.selectionChange) {
      this.options.selectionChange(event.data);
    }
    this.selectionChanged.emit(this.selectedItems);
  }

  onRowUnselect(event: any): void {
    // When a row is unselected, emit and notify
    if (this.options?.selectionChange) {
      this.options.selectionChange(null);
    }
    this.selectionChanged.emit(this.selectedItems);
  }

  onHeaderCheckboxToggle(event: any): void {
    // When header checkbox is toggled (select all/deselect all)
    if (this.options?.selectionMode !== 'single' && this.options?.selectionChange) {
      this.options.selectionChange(event.checked ? this.primengTableHelper.records : []);
    }
    this.selectionChanged.emit(this.selectedItems);
  }

  hasAnyVisibleAction(): boolean {
    const actions = this.options?.actions || [];

    return actions.some((action) => {
      if (!action.hide) {
        return true;
      }

      try {
        return !action.hide(undefined);
      } catch {
        return true;
      }
    });
  }

  hasVisibleActions(row: any): boolean {
    const actions = this.options?.actions || [];

    return actions.some((action) => {
      if (!action.hide) {
        return true;
      }

      try {
        return !action.hide(row);
      } catch {
        return true;
      }
    });
  }

  getStatusClass(row: any, col: TableColumnOption): string {
    if (!row) return '';

    if (col.statusMapping) {
      const statusValue = this.getNestedValue(row, col.valueRef().replace('Text', ''));
      const mapping = col.statusMapping.find((m) => m.key === statusValue);
      return mapping ? mapping.class : '';
    }
    if (col.dataMapping) {
      const value = this.getNestedValue(row, col.valueRef());
      if (value === null || value === undefined) return '';
      const mapping = col.dataMapping.find((m) => m.value === value);
      return mapping?.colorClass || '';
    }
    return col.customClass?.(row) || '';
  }

  getStatusText(row: any, col: TableColumnOption): string {
    if (!row) return '-';

    if (col.statusMapping) {
      const statusValue = this.getNestedValue(row, col.valueRef().replace('Text', ''));
      const mapping = col.statusMapping.find((m) => m.key === statusValue);
      return mapping?.text || this.getNestedValue(row, col.valueRef()) || '-';
    }
    if (col.dataMapping) {
      const value = this.getNestedValue(row, col.valueRef());
      if (value === null || value === undefined) return '';
      const mapping = col.dataMapping.find((m) => m.value === value);
      return mapping?.label || String(value) || '';
    }
    return this.getNestedValue(row, col.valueRef()) || '';
  }

  getMappedLabel(row: any, col: TableColumnOption): string {
    if (!row) return '-';

    if (col.dataMapping) {
      const value = this.getNestedValue(row, col.valueRef());
      if (value === null || value === undefined) return '';
      const mapping = col.dataMapping.find((m) => m.value === value);
      return mapping?.label || String(value) || '';
    }
    return this.getNestedValue(row, col.valueRef()) || '';
  }

  getDisplayValueMapping(row: any, col: TableColumnOption): string {
    return col.dataMapping ? this.getMappedLabel(row, col) : this.getNestedValue(row, col.valueRef());
  }

  getColumnAlignmentClass(col: TableColumnOption): string {
    if (col.align) return 'text-' + col.align;

    switch (col.type) {
      case TableColumnType.Dynamic:
        return '';
      case TableColumnType.Money:
      case TableColumnType.Number:
      case TableColumnType.NumberFormatted:
        return 'text-end'; // Căn lề phải cho số
      case TableColumnType.Date:
      case TableColumnType.Status:
      case TableColumnType.DateTime:
        return 'text-center'; // Căn giữa cho ngày tháng
      case TableColumnType.Description:
      default:
        return 'text-start'; // Căn lề trái cho text và các loại khác
    }
  }

  getColumnWidthClass(col: TableColumnOption, row: any): string {
    if (col.width) return ' ' + col.width;

    if (col.type === TableColumnType.DateTime || col.type === TableColumnType.Template) {
      return ' min-w-200px';
    }

    if (col.type === TableColumnType.Description) {
      const value = this.getDisplayValueMapping(row, col);
      if (value && value.length > 40) {
        return ' min-w-250px';
      }
    }

    return ' min-w-150px';
  }

  getTruncatedText(text: string, maxLength: number): string {
    if (!text || !maxLength) return text || '';
    return text.length > maxLength ? text.substring(0, maxLength) + '...' : text;
  }

  shouldShowTooltip(text: string, maxLength: number): boolean {
    if (!text || !maxLength) return false;
    return text.length > maxLength;
  }

  reset(): void {
    this.primengTableHelper.records = [];
    this.primengTableHelper.totalRecordsCount = 0;

    // Don't call dataTable.reset() because it clears sort state
    // Instead manually reset only what's needed
    if (this.dataTable) {
      this.dataTable.first = 0;
      this.dataTable.filters = {};
      this.dataTable._filter();

      // Keep the default sort from template binding
      if (this.options?.defaultSort) {
        this.dataTable.sortField = this.options.defaultSort.field;
        this.dataTable.sortOrder = this.options.defaultSort.order ?? 1;
      }
    }

    if (this.paginator) {
      this.paginator.changePage(0);
    }
    this.cdr.detectChanges();
  }

  private getCurrentPage(): number {
    try {
      return this.paginator?.getPage?.() ?? 0;
    } catch {
      // fallback nếu phiên bản PrimeNG không có getPage()
      const first = (this as any).first ?? 0;
      const rows = (this as any).rows ?? this.rows ?? 10;
      return Math.floor(first / rows) || 0;
    }
  }

  /** Reload về đúng trang hiện tại */
  reloadCurrentPage(): void {
    if (this.paginator?.changePage) {
      const p = this.getCurrentPage();
      this.paginator.changePage(p);
    } else {
      this.loadData(); // fallback khi chưa có paginator
    }
  }

  /** Về trang 1 (index 0) và reload để thấy bản ghi mới nhất */
  goToFirstPageAndReload(): void {
    if (this.paginator?.changePage) {
      this.paginator.changePage(0);
    }
    this.loadData();
  }

  /**
   * Sau khi xóa: nếu trang hiện tại rỗng -> lùi 1 trang (hoặc về trang 1 nếu hết dữ liệu)
   * @param deletedCount số bản ghi đã xóa (mặc định 1)
   */
  afterDelete(deletedCount = 1): void {
    const page = this.getCurrentPage();
    const rows = this.paginator?.rows ?? this.rows ?? 10;
    const newTotal = Math.max(0, (this.totalRecords ?? 0) - deletedCount);
    const firstIndexOnPage = page * rows;

    // Nếu trang hiện tại không còn item nào sau khi xóa -> lùi về trang trước (nếu có)
    if (newTotal > 0 && firstIndexOnPage >= newTotal && page > 0) {
      this.paginator.changePage(page - 1);
    } else {
      this.reloadCurrentPage();
    }
  }

  /** Sau khi sửa: giữ nguyên trang hiện tại, reload trang đó (không load toàn danh sách) */
  afterUpdate(): void {
    this.reloadCurrentPage();
  }

  /** Sau khi tạo mới: về trang 1 để thấy bản ghi mới nhất */
  afterCreate(): void {
    this.goToFirstPageAndReload();
  }

  /**
   * API gộp cho VehiclesComponent gọi 1 dòng là xong.
   * kind: 'create' | 'update' | 'delete'
   */
  handleCrudOutcome(kind: 'create' | 'update' | 'delete', deletedCount = 1): void {
    switch (kind) {
      case 'create':
        this.afterCreate();
        break;
      case 'update':
        this.afterUpdate();
        break;
      case 'delete':
        this.afterDelete(deletedCount);
        break;
    }
  }

  getDisplayValue(value: any): any {
    if (value == null) return '';
    return Number(value).toLocaleString('en-US');
  }

  /**
   * Clear all selections
   */
  clearSelection(): void {
    if (this.options?.selectionMode === 'single') {
      this.selectedItems = null;
    } else {
      this.selectedItems = [];
    }
    this.selectionChanged.emit(this.selectedItems);
  }

  /**
   * Get current selection
   */
  getSelection(): any[] | any {
    return this.selectedItems;
  }

  /**
   * Set selection programmatically
   * @param items - Single item for single mode, array for multiple mode
   */
  setSelection(items: any[] | any): void {
    this.selectedItems = items;
    this.cdr.detectChanges();
    this.selectionChanged.emit(this.selectedItems);
  }

  getIndex(i: number): number {
    if (this.options?.enablePaging && this.paginator) {
      return this.paginator.getPage() * this.paginator.rows + i + 1;
    }
    return i + 1;
  }

  getData(): any[] {
    return this.primengTableHelper.records || [];
  }
}

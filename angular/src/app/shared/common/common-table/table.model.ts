export enum TableColumnType {
  Description = 'description',
  Number = 'number',
  Money = 'money',
  Date = 'date',
  DateTime = 'datetime',
  Template = 'template',
  Status = 'status',
  Image = 'image',
  Dynamic = 'dynamic',
  NumberFormatted = 'numberFormatted',
}
export enum STATUS_BADGE_CLASSES {
  SUCCESS = 'badge-light-success',
  WARNING = 'badge-light-warning',
  DANGER = 'badge-light-danger',
  INFO = 'badge-light-info',
  SECONDARY = 'badge-light-secondary',
  PRIMARY = 'badge-light-primary',
  LIGHT = 'badge-light',
  DARK = 'badge-light-dark',
  PENDING = 'badge-light-pending',
  PROCESSING = 'badge-light-processing',
  PROCESSED = 'badge-light-processed',
  VERIFIED = 'badge-light-verified',
  REJECTED = 'badge-light-rejected',
  CANCELLED = 'badge-light-cancelled',
  UNASSIGNED = 'badge-light-unassigned',
  DISTRIBUTED = 'badge-light-distributed',

  WaitingReconciliationRequest = 'badge-light-waiting-reconciliation-request',
  WaitingAdjustment = 'badge-light-waiting-adjustment',
  NormalTransaction = 'badge-light-normal-transaction',
  ValidTransaction = 'badge-light-valid-transaction',
  AutomatedPostaudit = 'badge-light-automated-postaudit',
  ReconciliationRequest = 'badge-light-reconciliation-request',
  Postaudited = 'badge-light-postaudited',
  Process = 'badge-light-process',
  Adjusted = 'badge-light-adjusted',
}

export enum STATUS_TEXT_CLASSES {
  SUCCESS = 'text-success',
  DANGER = 'text-danger',
}

export interface TableColumnOption {
  type: TableColumnType;
  title: () => string;
  valueRef: (row?: any) => string;
  template?: any;
  allowSort?: boolean;
  customClassHeader?: (item?: any) => string;
  sortField?: string;
  customClass?: (item?: any) => string;
  statusMapping?: Array<{
    key: any;
    class: STATUS_BADGE_CLASSES;
    text?: string;
  }>;
  dataMapping?: Array<{
    value: any;
    label?: string;
    colorClass?: STATUS_BADGE_CLASSES;
  }>;
  hide?: (item: any) => boolean;
  maxLength?: number;
  width?: string;
  align?: 'start' | 'center' | 'end';
  showTooltip?: boolean;
  bold?: boolean;
  action?: (item?: any) => void;
}

export interface TableActionOption {
  icon?: string;
  customClass?: string;
  title?: string;
  hide?: (item: any) => boolean;
  executeAsync: (item?: any) => void;
}

export interface TableOption {
  enableSelection?: boolean;
  selectionMode?: 'single' | 'multiple'; // single: chỉ chọn 1 hàng, multiple: chọn nhiều hàng (default)
  disableTickyMode?: boolean;
  dataKey?: string; // Field name để identify unique rows (e.g., 'id', 'accountHolder.id')
  selectionChange?: (item?: any) => void;
  customSelectionFilter?: (row: any) => boolean; // Filter to show/hide checkbox for specific rows
  isDropdownAction?: boolean;
  customSttClass?: (row?: any, rowIndex?: number) => string; // Custom class for STT column
  actions?: TableActionOption[];
  mainColumns: TableColumnOption[];
  serviceProvider: {
    searchAsync: (request: any) => any;
  };
  defaultSort?: {
    field: string; // ví dụ: 'plateNumber'
    order?: 1 | -1; // 1 = ASC, -1 = DESC (mặc định 1)
  };
  offset?: number;
  hideSttColumn?: boolean;
  hideActionColumn?: boolean;
  disableInitialSearch?: boolean;
  enablePaging?: boolean;
  preselectedIds?: any[];
}

export class BaseSearchResponse<T> {
  totalCount: number;
  pageSize: number;
  pageIndex: number;
  items: T[];

  constructor(totalCount: number, pageSize: number, pageIndex: number, items: T[]) {
    this.totalCount = totalCount;
    this.pageSize = pageSize;
    this.pageIndex = pageIndex;
    this.items = [...items]; // Copy array to avoid reference issues
  }
}

export class BaseSearchRequest {
  maxResultCount: number;
  skipCount: number;
  sorting: string;
  constructor(init?: Partial<BaseSearchRequest>) {
    // Set default values
    this.maxResultCount = 25;
    this.skipCount = 0;
    this.sorting = '';
    // Override with provided values
    Object.assign(this, init);
  }
}

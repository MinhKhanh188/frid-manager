import { Observable } from 'rxjs';

export interface FilterOption {
  key: string; // key filter dùng cho backend hoặc data
  label?: string; // tiêu đề filter hiển thị
  type:
    | 'text'
    | 'select'
    | 'date'
    | 'dateRange'
    | 'numberRange'
    | 'multiSelect'
    | 'number'
    | 'checkbox'
    | 'dateRangeRow'
    | 'template'
    | 'time'; // loại filter
  dropdownConfig?: {
    options?: Observable<any[]> | any[]; // Static options (optional if using lazy load)
    optionValue?: string;
    optionLabel?: string;
    allowSearch?: boolean;
    lazyLoad?: boolean;
    onLazyLoad?: (event: { first: number; last: number; filter?: string }) => Observable<any[]>;
    onFilter?: (event: { filter: string; first: number; last: number }) => Observable<any[]>;
  };
  placeholder?: any;
  formatter?: (value: any) => string;
  customComponent?: any;
  onValueChange?: (value: any) => void; // Callback when filter value changes
  validation?: {
    minLength?: number;
    maxLength?: number;
    min?: number;
    max?: number;
    pattern?: string;
    maxDate?: Date; // Maximum allowed date for date fields
    minDate?: Date; // Minimum allowed date for date fields
    errorMessage?: string;
  };
  class?: string; // responsive col class, e.g. 'col-12 col-md-6'
  disabled?: boolean; // Disable the filter field
  defaultValue?: any; // Default value for the filter
  required?: boolean; // Whether the filter is required
  hidden?: boolean;
  min?: number;
  max?: number;
  step?: number; // Step for number inputs
  readonlyInput?: boolean;
  halfDateRange?: boolean;
  template?: any;
  formatDate?: string;
  view?: string;
  showTime?: boolean;
  showSeconds?: boolean;
  hourFormat?: string;
  isOnChange?: boolean;
  isAdvanced?: boolean; // Đánh dấu filter là advanced (ẩn/hiện)
}

export interface FilterControlOption {
  type: 'reset' | 'search' | 'export' | 'custom' | 'start' | 'compare' | 'advance' | 'runSimulator';
  option?: {
    label?: string; // Button label (text displayed on the button)
    icon?: string; // Icon for the button (usually a font-awesome or similar icon class)
    tooltip?: string; // Tooltip for the button (optional, shown when hovering over the button)
    class?: string; // Custom CSS classes for styling the button (optional)
    disabled?: boolean; // Whether the button is disabled or not (optional, defaults to false)
  };
  action?: (filterParams?: any) => void;
  hide?: (item: any) => boolean;
  disable?: () => boolean;
}
export interface FilterAndControlConfig {
  filters: FilterOption[];
  controls: FilterControlOption[]; // Nút ở toolbar filter hoặc vùng control
  search?: (filterParams?: any) => void;
  class?: string;
  isCheckRequired?: boolean;
  enableAdvancedFilters?: boolean; // Bật tính năng advanced filters
  advancedFiltersLabel?: { show: string; hide: string }; // Custom labels cho nút toggle
}

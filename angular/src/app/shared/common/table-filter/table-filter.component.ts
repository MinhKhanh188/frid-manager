import { Component, EventEmitter, Injector, Input, OnDestroy, OnInit, Output, Renderer2 } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { DateTime } from 'luxon';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { DateTimeService } from '../timing/date-time.service';
import { FilterAndControlConfig, FilterOption } from './table-filter.model';

@Component({
  selector: 'app-table-filter',
  templateUrl: './table-filter.component.html',
  styleUrls: ['./table-filter.component.css'],
})
export class TableFilterComponent extends AppComponentBase implements OnInit, OnDestroy {
  @Input() filterAndControlConfig!: FilterAndControlConfig;
  @Output() filterValuesChange?: EventEmitter<any> = new EventEmitter<any>();

  filterValues: { [key: string]: any } = {};
  showAdvancedFilters = false;

  submitted = false;

  // Lazy load state management
  lazyLoadState: { [key: string]: any } = {};
  dropdownOptions: { [key: string]: any[] } = {};
  filterSearchTerms: { [key: string]: Subject<string> } = {};
  dropdownScrollListeners: { [key: string]: () => void } = {};
  minDate = DateTime.now().minus({ years: 100 }).startOf('day').toJSDate();
  maxDate = DateTime.now().plus({ years: 100 }).endOf('day').toJSDate();
  constructor(injector: Injector, private renderer: Renderer2, private _dateTimeService: DateTimeService) {
    super(injector);
  }

  ngOnInit(): void {
    this.initializeLazyLoadFilters();
  }

  ngOnDestroy(): void {
    Object.values(this.dropdownScrollListeners).forEach((removeListener) => {
      if (removeListener) {
        removeListener();
      }
    });
  }

  initializeLazyLoadFilters(): void {
    if (!this.filterAndControlConfig?.filters) {
      return;
    }

    this.filterAndControlConfig.filters.forEach((filter: FilterOption) => {
      if (filter.type === 'select' && filter.dropdownConfig?.lazyLoad) {
        const key = filter.key;

        // Initialize state
        this.lazyLoadState[key] = {
          first: 0,
          rows: 20,
          totalRecords: 0,
          loading: false,
          filterValue: '',
          hasMore: true,
          initialized: false,
        };

        this.dropdownOptions[key] = [];

        // Setup search subject with debounce
        this.filterSearchTerms[key] = new Subject<string>();
        this.filterSearchTerms[key].pipe(debounceTime(300), distinctUntilChanged()).subscribe((searchTerm) => {
          this.onDropdownFilter(key, searchTerm);
        });
      }

      // Handle defaultValue for all filter types
      if (filter.defaultValue) {
        if ((filter.type === 'dateRange' || filter.type === 'dateRangeRow') && Array.isArray(filter.defaultValue)) {
          // For dateRange and dateRangeRow, set min and max separately
          this.filterValues['min' + filter.key] = filter.defaultValue[0];
          this.filterValues['max' + filter.key] = filter.defaultValue[1];
        } else {
          // For other types, set directly
          this.setFilterValue(filter.key, filter.defaultValue);
        }
      }
    });
  }

  reset(): void {
    this.filterValues = {};
    this.submitted = false;

    // Reset lazy load states
    Object.keys(this.lazyLoadState).forEach((key) => {
      this.lazyLoadState[key] = {
        first: 0,
        rows: 20,
        totalRecords: 0,
        loading: false,
        filterValue: '',
        hasMore: true,
        initialized: false,
      };
      this.dropdownOptions[key] = [];
    });
  }

  validateRequiredFilters(showErrors: boolean = false): boolean {
    if (!this.filterAndControlConfig?.isCheckRequired) {
      return true;
    }

    const isMissingAny = this.filterAndControlConfig.filters.some((filter) => this.isFieldMissing(filter));

    if (showErrors && isMissingAny) {
      this.submitted = true;
    }

    return !isMissingAny;
  }

  isFieldMissing(filter: FilterOption): boolean {
    if (!filter.required || filter.hidden) {
      return false;
    }

    if (filter.type === 'dateRange' || filter.type === 'numberRange' || filter.type === 'dateRangeRow') {
      const minVal = this.filterValues['min' + filter.key];
      const maxVal = this.filterValues['max' + filter.key];
      return minVal == null || maxVal == null;
    }

    const value = this.filterValues[filter.key];
    return value == null || value === '' || (Array.isArray(value) && value.length === 0);
  }

  isPartInvalid(filter: FilterOption, part: 'min' | 'max'): boolean {
    if (!this.submitted || !filter.required || filter.hidden) {
      return false;
    }
    const val = this.filterValues[part + filter.key];
    return val == null || val === '';
  }

  isFieldInvalid(filter: FilterOption): boolean {
    return this.submitted && this.isFieldMissing(filter);
  }

  toggleAdvancedFilters(): void {
    this.showAdvancedFilters = !this.showAdvancedFilters;
  }

  get hasAdvancedFilters(): boolean {
    return this.filterAndControlConfig?.enableAdvancedFilters && this.filterAndControlConfig?.filters?.some((f) => f.isAdvanced);
  }

  get basicFilters(): FilterOption[] {
    return this.filterAndControlConfig?.filters?.filter((f) => !f.isAdvanced) || [];
  }

  get advancedFilters(): FilterOption[] {
    return this.filterAndControlConfig?.filters?.filter((f) => f.isAdvanced) || [];
  }

  onSearch(action?: (values: any) => void, showErrors: boolean = false): void {
    if (!this.validateRequiredFilters(showErrors)) {
      return;
    }

    this.onAction(action || this.filterAndControlConfig?.search);
  }

  /**
   * Set a single filter value and optionally load the selected item for lazy load dropdowns
   * @param filterKey The key of the filter to update
   * @param value The value to set
   * @param displayData Optional display data for the selected item (for lazy load dropdowns in edit mode)
   */
  setFilterValue(filterKey: string, value: any, displayData?: any): void {
    if (!filterKey) return;

    // Ensure filterValues exists
    if (!this.filterValues) this.filterValues = {};

    // Set the value
    this.filterValues[filterKey] = value;

    // If it's a lazy load dropdown and has a value
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (filter?.type === 'select' && filter.dropdownConfig?.lazyLoad && value != null) {
      // If displayData is provided (edit mode), use it directly
      if (displayData) {
        this.setDropdownOption(filterKey, displayData);
      } else {
        // Otherwise, try to load the selected item from API
        this.loadSelectedItem(filterKey, value);
      }
    }
  }

  /**
   * Set dropdown option directly (useful for edit mode when we have both ID and display name)
   * @param filterKey The key of the filter
   * @param optionData The option data object (should have id and displayName properties)
   */
  setDropdownOption(filterKey: string, optionData: any): void {
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (!filter?.dropdownConfig) return;

    const optionValue = filter.dropdownConfig.optionValue || 'id';
    const optionLabel = filter.dropdownConfig.optionLabel || 'displayName';

    // Create option object with the correct structure
    const option = {
      [optionValue]: optionData[optionValue] || optionData.id,
      [optionLabel]: optionData[optionLabel] || optionData.displayName || optionData.name,
    };

    // Initialize dropdown options if not exists
    if (!this.dropdownOptions[filterKey]) {
      this.dropdownOptions[filterKey] = [];
    }

    // Check if option already exists
    const exists = this.dropdownOptions[filterKey].some((item) => item[optionValue] === option[optionValue]);

    if (!exists) {
      // Add the option to the beginning of the array
      this.dropdownOptions[filterKey] = [option, ...this.dropdownOptions[filterKey]];
    }

    // Mark as initialized
    if (this.lazyLoadState[filterKey]) {
      this.lazyLoadState[filterKey].initialized = true;
    }
  }

  /**
   * Public: Reset lazy load state for a dropdown (full reset: first=0, ...)
   */
  public ResetLazyLoadState(fieldKey: string): void {
    if (this.lazyLoadState[fieldKey]) {
      this.lazyLoadState[fieldKey] = {
        first: 0,
        rows: 20,
        totalRecords: 0,
        loading: false,
        filterValue: '',
        hasMore: true,
        initialized: false,
      };
      this.dropdownOptions[fieldKey] = [];
    }
  }

  /**
   * Load selected item for lazy load dropdown to display in edit mode
   * @param filterKey The key of the filter
   * @param selectedValue The selected value to load
   */
  loadSelectedItem(filterKey: string, selectedValue: any): void {
    const filter = this.filterAndControlConfig.filters.find((f) => f.key === filterKey);
    if (!filter?.dropdownConfig?.onFilter) {
      return;
    }

    const state = this.lazyLoadState[filterKey];
    if (!state) return;

    state.loading = true;

    // Use onFilter with the selected value to fetch the specific item
    filter.dropdownConfig
      .onFilter({
        filter: String(selectedValue),
        first: 0,
        last: 1,
      })
      .subscribe({
        next: (data: any) => {
          if (data && data.length > 0) {
            // Check if item already exists
            const optionValue = filter.dropdownConfig.optionValue || 'id';
            const exists = this.dropdownOptions[filterKey]?.some((item) => item[optionValue] === selectedValue);

            if (!exists) {
              // Add the selected item to the beginning of the options array
              this.dropdownOptions[filterKey] = [data[0], ...(this.dropdownOptions[filterKey] || [])];
            }
          }
          state.loading = false;
          state.initialized = true;
        },
        error: () => {
          state.loading = false;
        },
      });
  }

  /**
   * Update disabled state for a filter
   * @param filterKey The key of the filter to update
   * @param disabled Whether the filter should be disabled
   */
  setFilterDisabled(filterKey: string, disabled: boolean): void {
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (filter) {
      filter.disabled = disabled;
    }
  }

  setFilterRequired(filterKey: string, required: boolean): void {
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (filter) {
      filter.required = required;
    }
  }

  private trimAllValues<T>(obj: T): T {
    if (obj === null || obj === undefined) {
      return obj;
    }

    if (typeof obj === 'string') {
      return (obj as unknown as string).trim() as unknown as T;
    }

    if (obj instanceof Date || obj instanceof File || obj instanceof Blob) {
      return obj;
    }

    if (Array.isArray(obj)) {
      return obj.map((item) => this.trimAllValues(item)) as unknown as T;
    }

    if (typeof obj === 'object') {
      const result: any = {};
      for (const key of Object.keys(obj as any)) {
        const value = (obj as any)[key];
        result[key] = this.trimAllValues(value);
      }
      return result as T;
    }

    return obj;
  }

  onAction(action: (values: any) => void): void {
    const trimmedValues = this.trimAllValues(this.filterValues);
    this.filterValues = trimmedValues;
    if (action) {
      action(trimmedValues);
    }
  }

  onFilterChange(col: any, value: any): void {
    // Always sync latest changed value first (important for select/dropdown change events).
    this.filterValues[col.key] = value;

    if (col.type === 'number') {
      if (value > col.max) {
        this.filterValues[col.key] = col.max;
      } else if (value < col.min) {
        this.filterValues[col.key] = col.min;
      }
    }
    if (col.onValueChange) {
      col.onValueChange(value);
    }

    // Always emit filter values change for parent components to react
    this.filterValuesChange.emit(this.filterValues);

    // Only call search if it's defined in the config
    if (this.filterAndControlConfig.search) {
      this.onSearch(undefined, false);
    }
  }

  // Lazy load dropdown data
  loadDropdownData(filterKey: string, append: boolean = false): void {
    const filter = this.filterAndControlConfig.filters.find((f) => f.key === filterKey);
    if (!filter?.dropdownConfig?.onLazyLoad) {
      return;
    }

    const state = this.lazyLoadState[filterKey];

    if (state.loading || (!append && state.initialized)) {
      return;
    }
    if (append && !state.hasMore) {
      return;
    }

    state.loading = true;

    filter.dropdownConfig
      .onLazyLoad({
        first: state.first,
        last: state.first + state.rows,
        filter: state.filterValue,
      })
      .subscribe({
        next: (data: any) => {
          if (append) {
            this.dropdownOptions[filterKey] = [...this.dropdownOptions[filterKey], ...data];
          } else {
            this.dropdownOptions[filterKey] = data;
            state.initialized = true;
          }

          state.hasMore = data && data.length >= state.rows;
          state.loading = false;
        },
        error: () => {
          state.loading = false;
          state.hasMore = false;
        },
      });
  }

  // Handle dropdown filter (search)
  onDropdownFilter(filterKey: string, searchTerm: string): void {
    const filter = this.filterAndControlConfig.filters.find((f) => f.key === filterKey);
    if (!filter?.dropdownConfig?.onFilter) {
      return;
    }

    const state = this.lazyLoadState[filterKey];
    state.filterValue = searchTerm;
    state.first = 0;
    state.loading = true;
    state.hasMore = true;

    filter.dropdownConfig
      .onFilter({
        filter: searchTerm,
        first: 0,
        last: state.rows,
      })
      .subscribe({
        next: (data: any) => {
          this.dropdownOptions[filterKey] = data;
          state.hasMore = data && data.length >= state.rows;
          state.loading = false;
        },
        error: () => {
          state.loading = false;
          state.hasMore = false;
        },
      });
  }

  // Handle dropdown show - load initial data
  onDropdownShow(filterKey: string): void {
    const state = this.lazyLoadState[filterKey];

    if (!state.initialized) {
      this.loadDropdownData(filterKey, false);
    }

    setTimeout(() => this.attachScrollListener(filterKey), 100);
  }

  // Handle dropdown hide - remove scroll listener
  onDropdownHide(filterKey: string): void {
    this.removeScrollListener(filterKey);
  }

  // Attach scroll listener to dropdown panel
  attachScrollListener(filterKey: string): void {
    this.removeScrollListener(filterKey);

    const attemptAttach = (attempt: number = 0) => {
      if (attempt > 5) {
        return;
      }

      const panel = document.querySelector('.p-dropdown-panel:not(.p-hidden)');
      if (!panel) {
        setTimeout(() => attemptAttach(attempt + 1), 200);
        return;
      }

      const itemsWrapper =
        panel.querySelector('.p-dropdown-items-wrapper') ||
        panel.querySelector('.p-virtualscroller') ||
        panel.querySelector('.cdk-virtual-scroll-viewport');

      const scrollElement = itemsWrapper || panel;
      this.attachScrollToElement(scrollElement, filterKey);
    };

    attemptAttach(0);
  }

  // Attach scroll event to specific element
  attachScrollToElement(element: Element, filterKey: string): void {
    const scrollHandler = (event: Event) => {
      const target = event.target as HTMLElement;
      const scrollPercentage = (target.scrollTop + target.clientHeight) / target.scrollHeight;

      if (scrollPercentage > 0.8) {
        this.loadMoreData(filterKey);
      }
    };

    this.dropdownScrollListeners[filterKey] = this.renderer.listen(element, 'scroll', scrollHandler);
  }

  // Remove scroll listener
  removeScrollListener(filterKey: string): void {
    if (this.dropdownScrollListeners[filterKey]) {
      this.dropdownScrollListeners[filterKey]();
      delete this.dropdownScrollListeners[filterKey];
    }
  }

  // Load more data when user scrolls near bottom
  loadMoreData(filterKey: string): void {
    const state = this.lazyLoadState[filterKey];

    if (state.loading || !state.hasMore) {
      return;
    }

    state.first += state.rows;
    this.loadDropdownData(filterKey, true);
  }

  // Handle filter input change
  onFilterInputChange(filterKey: string, event: any): void {
    const searchTerm = event.filter || '';
    this.filterSearchTerms[filterKey].next(searchTerm);
  }

  // Handle virtual scroll lazy load event from PrimeNG
  onVirtualScrollLazyLoad(filterKey: string, event: any): void {
    const state = this.lazyLoadState[filterKey];

    if (!event || state.loading || !state.hasMore) {
      return;
    }

    const requestedLast = event.last || 20;
    const currentLoaded = this.dropdownOptions[filterKey]?.length || 0;

    if (currentLoaded > 0 && requestedLast >= currentLoaded - 5) {
      this.loadMoreData(filterKey);
    }
  }

  // Get dropdown options for a filter
  getDropdownOptions(filterKey: string): any[] {
    return this.dropdownOptions[filterKey] || [];
  }

  get hasCustomClassFilters(): boolean {
    return this.filterAndControlConfig?.filters?.some((x) => !!x.class);
  }

  /**
   * Handle clear event for lazy load dropdown: reset lazyLoad state, options, and value
   */
  onDropdownClear(filterKey: string): void {
    // Reset filter value
    this.filterValues[filterKey] = null;

    // Reset lazy load state and options
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    const hasOnLazyLoad = filter?.dropdownConfig?.onLazyLoad;

    if (hasOnLazyLoad && this.lazyLoadState[filterKey]) {
      this.lazyLoadState[filterKey] = {
        first: 0,
        rows: 20,
        totalRecords: 0,
        loading: false,
        filterValue: '',
        hasMore: true,
        initialized: false,
      };
      this.dropdownOptions[filterKey] = [];
    }

    // Optionally emit filterValuesChange for parent
    this.filterValuesChange.emit(this.filterValues);
  }

  setFilterHidden(filterKey: string, hidden: boolean): void {
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (filter) {
      filter.hidden = hidden;
    }
  }

  onTemplateValueChange(col: any, value: any) {
    this.filterValues[col.key] = value;

    if (col.onValueChange) {
      col.onValueChange(value);
    }

    this.filterValuesChange.emit(this.filterValues);

    if (this.filterAndControlConfig.search) {
      this.onSearch(undefined, false);
    }
  }

  setFilterValidation(filterKey: string, validation?: FilterOption['validation']): void {
    const filter = this.filterAndControlConfig?.filters?.find((f) => f.key === filterKey);
    if (!filter) return;

    filter.validation = validation ? { ...validation } : undefined;

    if (validation) {
      filter.required = true;
    } else {
      filter.required = false;
    }
  }
}

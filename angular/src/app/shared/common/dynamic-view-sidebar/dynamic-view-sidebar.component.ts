import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  EventEmitter,
  HostListener,
  Injector,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
  ViewChild,
} from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { Sidebar } from 'primeng/sidebar';
import { DynamicFormConfig, FormFieldConfig, TabConfig } from '../../types/dynamic-form-types';

@Component({
  selector: 'dynamic-view-sidebar',
  templateUrl: './dynamic-view-sidebar.component.html',
  styleUrls: ['./dynamic-view-sidebar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DynamicViewSidebarComponent extends AppComponentBase implements OnInit, OnChanges {
  @ViewChild('sidebar', { static: true }) sidebar: Sidebar;

  @Input() config: DynamicFormConfig;
  @Input() visible: boolean = false;
  @Input() saving: boolean = false;
  @Input() position: 'left' | 'right' | 'top' | 'bottom' = 'right';
  @Input() styleClass: string = '';
  @Input() navigationIds: any[] = [];
  @Input() currentIndex: number = -1;
  @Input() totalCount: number = 0; // Thêm tổng số bản ghi
  @Output() onNavigate = new EventEmitter<{ id: any; index: number }>();
  @Output() onNext = new EventEmitter<{ id: any; index: number }>();
  @Output() onPrevious = new EventEmitter<{ id: any; index: number }>();
  @Output() onRequestNextPage = new EventEmitter<void>(); // Yêu cầu trang tiếp theo
  @Output() onRequestPreviousPage = new EventEmitter<void>(); // Yêu cầu trang trước đó
  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() onSave = new EventEmitter<any>();
  @Output() onCancel = new EventEmitter<void>();

  formData: any = {};
  inlineTabsState: { [fieldKey: string]: string } = {};

  constructor(private cdr: ChangeDetectorRef, private injector: Injector) {
    super(injector);
    // Initialize arrays to prevent undefined errors
    this.activeTabs = [];
    this.tabReady = [];
    this.formData = {};
    this.inlineTabsState = {};
  }

  ngOnInit() {
    if (this.config) {
      this.initializeFormData();
      this.initActiveTabs();
    }
  }

  @HostListener('document:keydown.arrowleft', ['$event'])
  onArrowLeft(event: KeyboardEvent) {
    if (this.visible && this.hasNavigation() && this.canGoPrevious()) {
      event.preventDefault();
      this.goPrevious();
    }
  }

  @HostListener('document:keydown.arrowright', ['$event'])
  onArrowRight(event: KeyboardEvent) {
    if (this.visible && this.hasNavigation() && this.canGoNext()) {
      event.preventDefault();
      this.goNext();
    }
  }

  updateTitle(title: string) {
    if (this.config) {
      this.config.title = title;
      this.cdr.detectChanges();
    }
  }

  canGoPrevious(): boolean {
    return this.navigationIds.length > 0;
  }

  canGoNext(): boolean {
    return this.navigationIds.length > 0;
  }

  goPrevious(): void {
    if (!this.canGoPrevious()) return;

    if (this.currentIndex > 0) {
      const newIndex = this.currentIndex - 1;
      const id = this.navigationIds[newIndex];
      this.onPrevious.emit({ id, index: newIndex });
      this.onNavigate.emit({ id, index: newIndex });
    } else {
      this.onRequestPreviousPage.emit();
    }
  }

  goNext(): void {
    if (!this.canGoNext()) return;

    if (this.currentIndex < this.navigationIds.length - 1) {
      const newIndex = this.currentIndex + 1;
      const id = this.navigationIds[newIndex];
      this.onNext.emit({ id, index: newIndex });
      this.onNavigate.emit({ id, index: newIndex });
    } else {
      // At end of list, request next page
      this.onRequestNextPage.emit();
    }
  }

  hasNavigation(): boolean {
    return this.navigationIds.length > 0;
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['config'] && this.config) {
      this.initializeFormData();
      this.cdr.markForCheck();
      this.initActiveTabs();
    }
    if (changes['visible']) {
      this.cdr.markForCheck();
      this.initActiveTabs();
    }
  }
  /** Khởi tạo tab active theo defaultTab hoặc tab đầu tiên */
  private initActiveTabs(): void {
    if (!this.config?.tabs?.length) {
      this.activeTabs = [];
      this.tabReady = [];
      return;
    }

    // Ensure all tabs have required properties
    const validTabs = this.config.tabs.filter((tab) => tab && tab.key && tab.label);
    if (validTabs.length === 0) {
      this.activeTabs = [];
      this.tabReady = [];
      return;
    }

    const defaultKey = this.config.defaultTab || validTabs[0].key;
    this.activeTabs = this.config.tabs.map((tab) => !!(tab && tab.key === defaultKey));
    this.tabReady = this.activeTabs.slice();

    // Ensure at least one tab is active
    if (!this.activeTabs.some((active) => active)) {
      this.activeTabs[0] = true;
      this.tabReady[0] = true;
    }
  }

  private initializeFormData() {
    const allFields = this.getAllFields();

    if (!allFields || allFields.length === 0) {
      this.formData = {};
      this.inlineTabsState = {};
      return;
    }

    const newFormData: any = {};
    const newInlineTabsState: { [k: string]: string } = {};

    allFields.forEach((field) => {
      // copy giá trị từ data nếu có key
      if (this.config?.data && Object.prototype.hasOwnProperty.call(this.config.data, field.key)) {
        newFormData[field.key] = (this.config.data as any)[field.key];
        return;
      }

      // set default theo type
      switch (field.type) {
        case 'checkbox':
          newFormData[field.key] = false;
          break;
        case 'number':
          newFormData[field.key] = null;
          break;
        case 'file':
          newFormData[field.key] = [];
          break;
        case 'array':
          newFormData[field.key] = [];
          break;
        case 'tabs':
          if (field.inlineTabs?.tabs?.length) {
            const defaultTab = field.inlineTabs.defaultTab || field.inlineTabs.tabs[0].key;
            newInlineTabsState[field.key] = defaultTab;
          }
          break;
        default:
          newFormData[field.key] = '';
          break;
      }
    });

    this.formData = newFormData;
    this.inlineTabsState = newInlineTabsState;
  }

  show(config?: DynamicFormConfig) {
    if (config) {
      this.config = config;
      this.initializeFormData();
      this.initActiveTabs();
    }
    this.visible = true;
    this.visibleChange.emit(true);
    this.cdr?.markForCheck();
  }

  hide() {
    if (!this.visible) return; // Prevent infinite loop

    this.visible = false;
    this.visibleChange.emit(false);
    this.cdr?.markForCheck();

    if (this.sidebar) {
      this.sidebar.hide();
    }
  }

  cancel() {
    this.hide();
    this.onCancel.emit();
  }

  onHide() {
    if (!this.visible) return; // Already hidden, prevent redundant calls

    this.activeTabs = this.activeTabs.map(() => false);
    this.visible = false;
    this.visibleChange.emit(false);
    this.cdr.markForCheck();
  }

  // ===== Layout: nhóm field theo dòng =====
  getFieldsByRows(): FormFieldConfig[][] {
    const fieldsToRender = this.hasInlineTabs() ? this.getMainFormFields() : this.getAllFields();
    if (fieldsToRender.length === 0) return [];

    const maxColumns = this.config?.layout?.maxColumns || 12;
    const rows: FormFieldConfig[][] = [];
    let currentRow: FormFieldConfig[] = [];
    let currentRowColumns = 0;

    const sortedFields = fieldsToRender.slice().sort((a, b) => {
      const rowA = a.layout?.row ?? 0;
      const rowB = b.layout?.row ?? 0;
      if (rowA !== rowB) return rowA - rowB;
      const orderA = a.layout?.order ?? 0;
      const orderB = b.layout?.order ?? 0;
      return orderA - orderB;
    });

    for (const field of sortedFields) {
      const fieldColumns = this.getFieldColumns(field);

      if (
        (field.layout?.row !== undefined && field.layout.row !== rows.length) ||
        (currentRowColumns + fieldColumns > maxColumns && currentRow.length > 0)
      ) {
        if (currentRow.length > 0) rows.push(currentRow);
        currentRow = [];
        currentRowColumns = 0;

        while (field.layout?.row !== undefined && rows.length < field.layout.row) {
          rows.push([]);
        }
      }

      currentRow.push(field);
      currentRowColumns += fieldColumns;
    }

    if (currentRow.length > 0) rows.push(currentRow);
    return rows;
  }

  /**
   * LẤY TẤT CẢ FIELD (đã FLATTEN):
   * - this.config.fields (top-level)
   * - this.config.tabs (các field trong tabs)
   * - và mọi field con trong inlineTabs của các field type 'tabs'
   */
  getAllFields(): FormFieldConfig[] {
    const result: FormFieldConfig[] = [];
    const seen = new Set<string>();

    const push = (f: FormFieldConfig) => {
      if (!f?.key || seen.has(f.key)) return;
      result.push(f);
      seen.add(f.key);
    };

    // 1) top-level fields
    if (this.config?.fields?.length) {
      for (const f of this.config.fields) {
        push(f);

        // 2) inline tabs (field.type === 'tabs')
        if (f.type === 'tabs' && f.inlineTabs?.tabs?.length) {
          for (const t of f.inlineTabs.tabs) {
            t.fields?.forEach(push);
          }
        }
      }
    }

    // 3) fields from tabs
    if (this.config?.tabs?.length) {
      for (const tab of this.config.tabs) {
        if (tab.fields?.length) {
          for (const f of tab.fields) {
            push(f);

            // inline tabs within tab fields
            if (f.type === 'tabs' && f.inlineTabs?.tabs?.length) {
              for (const t of f.inlineTabs.tabs) {
                t.fields?.forEach(push);
              }
            }
          }
        }
      }
    }

    return result;
  }

  // Field top-level ngoại trừ field nằm trong inline tabs (để render lưới chính)
  getMainFormFields(): FormFieldConfig[] {
    if (!this.config?.fields) return [];
    const inlineKeys = new Set<string>();

    this.config.fields.forEach((f) => {
      if (f.type === 'tabs' && f.inlineTabs?.tabs) {
        f.inlineTabs.tabs.forEach((t) => t.fields?.forEach((tf) => inlineKeys.add(tf.key)));
      }
    });

    return this.config.fields.filter((f) => f.type === 'tabs' || !inlineKeys.has(f.key));
  }

  // ===== Inline tabs =====
  setInlineTabActive(fieldKey: string, tabKey: string): void {
    this.inlineTabsState[fieldKey] = tabKey;
    this.cdr.markForCheck();
  }

  onInlineTabChange(fieldKey: string, event: any): void {
    const tabIndex = event?.index ?? 0;
    const field = (this.config?.fields || []).find((f) => f.key === fieldKey);
    const tabs = field?.inlineTabs?.tabs || [];
    if (tabs[tabIndex]) {
      this.setInlineTabActive(fieldKey, tabs[tabIndex].key);
    }
  }

  /** Lấy index theo key đang active để bind vào [activeIndex] nếu template dùng */
  getActiveInlineTabIndex(field: FormFieldConfig): number {
    const tabs = field.inlineTabs?.tabs || [];
    if (!tabs.length) return 0;
    const activeKey = this.inlineTabsState[field.key] || field.inlineTabs?.defaultTab || tabs[0].key;
    const idx = tabs.findIndex((t) => t.key === activeKey);
    return idx >= 0 ? idx : 0;
  }

  isInlineTabActive(fieldKey: string, tabKey: string): boolean {
    return this.inlineTabsState[fieldKey] === tabKey;
  }

  getInlineTabFields(field: FormFieldConfig, tabKey: string): FormFieldConfig[] {
    if (!field.inlineTabs?.tabs) return [];
    const tab = field.inlineTabs.tabs.find((t) => t.key === tabKey);
    return tab?.fields || [];
  }

  getActiveInlineTabFields(field: FormFieldConfig): FormFieldConfig[] {
    const activeTabKey = this.inlineTabsState[field.key];
    if (!activeTabKey) return [];
    return this.getInlineTabFields(field, activeTabKey);
  }

  hasInlineTabs(): boolean {
    return (this.config?.fields || []).some((f) => f.type === 'tabs' && f.inlineTabs?.tabs?.length);
  }

  getInlineTabFieldsByRows(field: FormFieldConfig, tabKey: string): FormFieldConfig[][] {
    const tabFields = this.getInlineTabFields(field, tabKey);
    if (tabFields.length === 0) return [];

    const maxColumns = this.config?.layout?.maxColumns || 12;
    const rows: FormFieldConfig[][] = [];
    let currentRow: FormFieldConfig[] = [];
    let currentRowColumns = 0;

    const sortedFields = tabFields.slice().sort((a, b) => {
      const rowA = a.layout?.row ?? 0;
      const rowB = b.layout?.row ?? 0;
      if (rowA !== rowB) return rowA - rowB;
      const orderA = a.layout?.order ?? 0;
      const orderB = b.layout?.order ?? 0;
      return orderA - orderB;
    });

    for (const tabField of sortedFields) {
      const fieldColumns = this.getFieldColumns(tabField);

      if (
        (tabField.layout?.row !== undefined && tabField.layout.row !== rows.length) ||
        (currentRowColumns + fieldColumns > maxColumns && currentRow.length > 0)
      ) {
        if (currentRow.length > 0) rows.push(currentRow);
        currentRow = [];
        currentRowColumns = 0;

        while (tabField.layout?.row !== undefined && rows.length < tabField.layout.row) {
          rows.push([]);
        }
      }

      currentRow.push(tabField);
      currentRowColumns += fieldColumns;
    }

    if (currentRow.length > 0) rows.push(currentRow);
    return rows;
  }

  // ===== Helpers =====
  getTitle(): string {
    if (!this.config) return '';
    if (this.config.isEdit && this.config.editTitle) return this.config.editTitle;
    return this.config.title;
  }

  getFieldColumns(field: FormFieldConfig): number {
    if (!field || !field.layout) return 12;
    return field.layout.columns || this.config?.layout?.defaultColumns || 12;
  }

  getFieldColClass(field: FormFieldConfig): string {
    if (!field) return 'col-12';
    const columns = this.getFieldColumns(field);
    const responsive = (field as any).layout?.responsive || {}; // { sm?, md?, lg?, xl? }

    const classes = [`col-${columns}`];
    if (responsive.sm) classes.push(`col-sm-${responsive.sm}`);
    if (responsive.md) classes.push(`col-md-${responsive.md}`);
    if (responsive.lg) classes.push(`col-lg-${responsive.lg}`);
    if (responsive.xl) classes.push(`col-xl-${responsive.xl}`);
    return classes.join(' ');
  }

  trackByRowIndex(index: number, _row: FormFieldConfig[]): number {
    return index;
  }

  trackByFieldKey(_index: number, field: FormFieldConfig): string {
    return field.key;
  }

  trackByOptionValue(_index: number, option: any): any {
    return option.value;
  }

  trackByTabKey(_index: number, tab: TabConfig): string {
    return tab?.key || `tab-${_index}`;
  }

  getOptionLabel(field: FormFieldConfig, value: any): string {
    if (!field.options) return value;
    const option = field.options.find((opt) => opt.value === value);
    return option ? option.label : value;
  }

  getOption(field: FormFieldConfig, value: any) {
    if (!field.options) return value;
    const option = field.options.find((opt) => opt.value === value);
    return option;
  }

  onLinkClick(field: FormFieldConfig, value: any): void {
    if (field.onClick) field.onClick(value);
  }

  hasRowLayout(): boolean {
    const allFields = this.getAllFields();
    if (!allFields.length) return false;
    return allFields.some((f) => f.layout && (f.layout.columns !== undefined || f.layout.row !== undefined));
  }

  // Action button methods
  getVisibleActions() {
    if (!this.config?.actions) return [];
    return this.config.actions.filter((action) => {
      if (typeof action.visible === 'function') {
        return action.visible(this.config.data);
      }
      return action.visible !== false;
    });
  }

  isActionDisabled(action: any): boolean {
    if (typeof action.disabled === 'function') {
      return action.disabled(this.config.data);
    }
    return action.disabled === true;
  }

  onActionClick(action: any): void {
    if (!this.isActionDisabled(action) && action.onClick) {
      action.onClick(this.config.data);
    }
  }

  trackByActionKey(index: number, action: any): string {
    return action.key;
  }
  isPdfUrl(val: any): boolean {
    if (!val) return false;
    const v = String(val).toLowerCase();
    // Hỗ trợ cả data-url, blob, và link có query
    return v.startsWith('data:application/pdf') || v.includes('.pdf?') || v.endsWith('.pdf');
  }

  isImageUrl(val: any): boolean {
    if (!val) return false;
    const v = String(val).toLowerCase();
    // data-image, blob, hoặc đuôi ảnh phổ biến
    return v.startsWith('data:image/') || v.startsWith('blob:') || /\.(jpg|jpeg|png|gif|bmp|webp|svg)(\?|$)/.test(v);
  }

  /**
   * Return ngStyle object for description-title width.
   * field.titleWidth can be a string like '30%', '120px' or a flex value like '1 0 auto'.
   */
  getTitleStyle(field: FormFieldConfig): { [key: string]: string } {
    const titleWidth = field?.titleWidth;
    if (!titleWidth) {
      // default: fixed percentage so title area isn't too small
      return { flex: '0 0 40%', 'max-width': '40%' };
    }

    // If titleWidth looks like a percent or px, set flex-basis/max-width
    if (/(^\d+%$)|(^\d+px$)/.test(titleWidth)) {
      return { flex: `0 0 ${titleWidth}`, 'max-width': `${titleWidth}` };
    }

    // Otherwise, allow consumers to pass a flex shorthand value
    return { flex: titleWidth } as any;
  }

  /**
   * Return ngStyle object for description-content width.
   * field.contentWidth can be a string like '65%', 'auto' or a flex value.
   */
  getContentStyle(field: FormFieldConfig): { [key: string]: string } {
    const contentWidth = field.contentWidth;
    if (!contentWidth) {
      return { flex: '1 1 auto' };
    }

    if (/(^\d+%$)|(^\d+px$)/.test(contentWidth)) {
      return { flex: `0 0 ${contentWidth}`, 'max-width': `${contentWidth}` };
    }

    return { flex: contentWidth } as any;
  }

  activeTabs: boolean[] = [];
  tabContext: any = {};
  tabReady: boolean[] = [];
  get activeTabIndex(): number {
    if (!this.activeTabs || this.activeTabs.length === 0) {
      return 0;
    }
    const index = this.activeTabs.findIndex((t) => t);
    return index >= 0 ? index : 0;
  }

  onTabViewChange(event: any) {
    if (!event || typeof event.index !== 'number') {
      return;
    }

    const index = event.index;

    // Ensure arrays are initialized and index is valid
    if (!this.activeTabs) {
      this.activeTabs = [];
    }
    if (!this.tabReady) {
      this.tabReady = [];
    }

    // Reset all tabs to false first
    for (let i = 0; i < this.activeTabs.length; i++) {
      this.activeTabs[i] = false;
    }

    // Set the selected tab as active
    if (index >= 0 && index < this.activeTabs.length) {
      this.activeTabs[index] = true;
      this.tabReady[index] = true;
    }

    this.cdr.markForCheck();
  }

  /**
   * Handles image error event for file preview images in view sidebar.
   * Sets the image src to error image.
   */
  onImageError(event: Event, field: FormFieldConfig): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      target.src = 'assets/images/error.jpg';
    }
    if (field && field.key) {
      if (!this.formData[field.key]) {
        this.formData[field.key] = {};
      }
      this.formData[field.key].preview = false;
    }
    this.cdr.markForCheck();
  }

  getFilePreview(field: FormFieldConfig): string | null {
    // Priority 1: Show newly uploaded file preview (blob URL)
    if (this.formData[field.key]?.preview) {
      return this.formData[field.key].preview;
    }

    // Priority 2: Show existing file from backend (URL path)
    if (this.formData[field.key] && typeof this.formData[field.key] === 'string') {
      const path = this.formData[field.key];

      // If it's a blob URL, return as is
      if (path.startsWith('blob:')) {
        return path;
      }

      // If it's already a full URL, return as is
      if (path.startsWith('http://') || path.startsWith('https://')) {
        return path;
      }

      // Otherwise, convert relative path to full URL
      return this.getFullPhotoUrl(path);
    }

    return null;
  }

  /**
   * ✅ Helper function: Set childInputs cho component field
   * @param tabKey - Key của tab chứa component (nếu có)
   * @param fieldKey - Key của field component
   * @param inputs - Object chứa các input properties để truyền vào component
   * @returns true nếu set thành công, false nếu không tìm thấy field
   *
   * @example
   * // Set inputs cho component trong tab
   * this.dynamicViewSidebar.setComponentInputs('historyTab', 'vehicleHistory', {
   *   vehicleData: { id: 123, plateNumber: 'ABC-123' }
   * });
   *
   * @example
   * // Set inputs cho component không trong tab (top-level fields)
   * this.dynamicViewSidebar.setComponentInputs(null, 'customComponent', {
   *   data: { userId: 456 }
   * });
   */
  setComponentInputs(tabKey: string | null, fieldKey: string, inputs: Record<string, any>): boolean {
    try {
      let targetField: FormFieldConfig | undefined;

      if (tabKey) {
        // Tìm trong tab (bao gồm cả tabs config và inlineTabs)

        // 1. Tìm trong config.tabs (top-level tabs)
        if (this.config?.tabs) {
          const tab = this.config.tabs.find((t) => t.key === tabKey);
          if (tab?.fields) {
            targetField = tab.fields.find((f) => f.key === fieldKey);
          }
        }

        // 2. Nếu không tìm thấy, tìm trong inlineTabs của các fields
        if (!targetField && this.config?.fields) {
          for (const field of this.config.fields) {
            if (field.type === 'tabs' && field.inlineTabs?.tabs) {
              const tab = field.inlineTabs.tabs.find((t) => t.key === tabKey);
              if (tab?.fields) {
                targetField = tab.fields.find((f) => f.key === fieldKey);
                if (targetField) break;
              }
            }
          }
        }
      } else {
        // Tìm trong top-level fields (không trong tab)
        if (this.config?.fields) {
          targetField = this.config.fields.find((f) => f.key === fieldKey);
        }
      }

      if (targetField && targetField.type === 'component') {
        targetField.childInputs = { ...targetField.childInputs, ...inputs };
        this.cdr.markForCheck();
        return true;
      }

      console.warn(`[setComponentInputs] Could not find component field with key "${fieldKey}"${tabKey ? ` in tab "${tabKey}"` : ''}`);
      return false;
    } catch (error) {
      console.error('[setComponentInputs] Error:', error);
      return false;
    }
  }
}

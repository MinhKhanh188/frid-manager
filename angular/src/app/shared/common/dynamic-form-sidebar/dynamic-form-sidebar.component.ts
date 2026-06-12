import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Injector,
  Input,
  OnChanges,
  OnDestroy,
  OnInit,
  Output,
  Renderer2,
  SimpleChanges,
  ViewChild,
} from '@angular/core';
import { NgForm, ValidatorFn, Validators } from '@angular/forms';
import { parseDateStringToLocalDate } from '@app/shared/helpers/date-helpers';
import { AppComponentBase } from '@shared/common/app-component-base';
import { environment } from 'environments/environment';
import { Sidebar } from 'primeng/sidebar';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { DynamicFormConfig, FormFieldConfig, FormLayoutConfig, TabConfig } from '../../types/dynamic-form-types';

@Component({
  selector: 'dynamic-form-sidebar',
  templateUrl: './dynamic-form-sidebar.component.html',
  styleUrls: ['./dynamic-form-sidebar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DynamicFormSidebarComponent extends AppComponentBase implements OnInit, OnChanges, OnDestroy {
  @ViewChild('sidebar', { static: true }) sidebar: Sidebar;
  @ViewChild('dynamicForm', { static: false }) dynamicForm: NgForm;

  @Input() config: DynamicFormConfig;
  @Input() visible: boolean = false;
  @Input() saving: boolean = false;
  @Input() position: 'left' | 'right' | 'top' | 'bottom' = 'right';
  @Input() styleClass: string = '';

  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() onSave = new EventEmitter<any>();
  @Output() onCancel = new EventEmitter<void>();
  @Output() fileSelected = new EventEmitter<{ field: FormFieldConfig; event: Event }>();

  formData: any = {};
  fileData: { [key: string]: any } = {};
  activeTabKey: string = '';
  inlineTabsState: { [key: string]: string } = {};

  // Lazy load state management
  lazyLoadState: { [key: string]: any } = {};
  dropdownOptions: { [key: string]: any[] } = {};
  filterSearchTerms: { [key: string]: Subject<string> } = {};
  dropdownScrollListeners: { [key: string]: () => void } = {};

  constructor(injector: Injector, private cdr: ChangeDetectorRef, private renderer: Renderer2) {
    super(injector);
  }

  ngOnInit() {
    if (this.config) {
      this.initializeFormData();
      this.initializeLazyLoadDropdowns();
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['config'] && this.config) {
      this.initializeFormData();
      this.initializeLazyLoadDropdowns();
      this.cdr.markForCheck();
    }
    if (changes['visible']) {
      this.cdr.markForCheck();
    }
  }

  private initializeFormData() {
    const allFields = this.getAllFields();

    if (!allFields || allFields.length === 0) {
      this.formData = {};
      this.fileData = {};
      this.inlineTabsState = {};
      return;
    }

    // Use object assign for better performance
    const newFormData: any = {};
    const newFileData: any = {};
    const newInlineTabsState: any = {};

    allFields.forEach((field) => {
      if (this.config.data && this.config.data.hasOwnProperty(field.key)) {
        // incoming data types for certain field types
        let incoming = this.config.data[field.key];
        if (field.type === 'date') {
          if (incoming == null || incoming === '') {
            incoming = null;
          } else {
            const parsed = parseDateStringToLocalDate(incoming);
            if (parsed) incoming = parsed;
          }
        } else if (field.type === 'array' && Array.isArray(incoming) && field.arrayConfig?.fields?.length) {
          const dateChildKeys = field.arrayConfig.fields
            .filter((child) => child.type === 'date' || child.type === 'datetime')
            .map((child) => child.key);

          if (dateChildKeys.length > 0) {
            incoming = incoming.map((item) => {
              if (!item || typeof item !== 'object') return item;

              const normalized = { ...item };
              dateChildKeys.forEach((childKey) => {
                const childValue = normalized[childKey];
                if (childValue == null || childValue === '') {
                  normalized[childKey] = null;
                  return;
                }

                const parsed = parseDateStringToLocalDate(childValue);
                if (parsed) {
                  normalized[childKey] = parsed;
                }
              });

              return normalized;
            });
          }
        }
        newFormData[field.key] = incoming;
      } else if (field.defaultValue !== undefined) {
        newFormData[field.key] = field.defaultValue;
      } else {
        // Set default values based on field type
        switch (field.type) {
          case 'checkbox':
            newFormData[field.key] = false;
            break;
          case 'number':
            newFormData[field.key] = null;
            break;
          case 'file':
            newFormData[field.key] = [];
            newFileData[field.key] = {
              files: [],
              preview: null,
            };
            break;
          case 'array':
            // Initialize array with minItems or empty array
            const minItems = field.arrayConfig?.minItems || 0;
            const defaultItem = field.arrayConfig?.defaultItem || {};
            newFormData[field.key] = Array(minItems)
              .fill(null)
              .map(() => ({ ...defaultItem }));
            break;
          case 'tabs':
            // Initialize inline tabs state
            if (field.inlineTabs?.tabs && field.inlineTabs.tabs.length > 0) {
              const defaultTab = field.inlineTabs.defaultTab || field.inlineTabs.tabs[0].key;
              newInlineTabsState[field.key] = defaultTab;
            }
            break;
          default:
            newFormData[field.key] = '';
        }
      }
    });

    this.formData = newFormData;
    this.fileData = newFileData;
    this.inlineTabsState = newInlineTabsState;
  }

  /**
   * Public helper to force the sidebar to re-read the current `config` and refresh its internal state.
   * Use this from parents when you mutate `config` in-place (for example updating field.options)
   * instead of swapping the `config` reference.
   */
  public refresh(): void {
    // Ensure view updates immediately
    this.cdr.detectChanges();
  }

  /**
   * Set a single field's value in the internal formData and the bound template control.
   * This is safer than mutating `config.data` from the parent because it updates the
   * DynamicFormSidebar's internal state and triggers change detection immediately.
   */
  /**
   * Set a single field's value in the internal formData and the bound template control.
   * Optionally update field options if provided.
   * @param fieldKey The key of the field to update
   * @param value The value to set
   * @param options Optional: array of options to set for the field
   */
  /**
   * Set a single field's value in the internal formData and the bound template control.
   * Optionally update field options if provided. Accepts either FormFieldConfig[] or select option objects.
   * @param fieldKey The key of the field to update
   * @param value The value to set
   * @param options Optional: array of FormFieldConfig or { value, label, disabled?, colorClass? }
   */
  public setFieldValue(fieldKey: string, value: any, option?: Partial<FormFieldConfig>): void {
    if (!fieldKey) return;

    if (!this.formData) this.formData = {};

    const fieldIndex = this.config?.fields?.findIndex((f) => f.key === fieldKey);
    if (fieldIndex === -1 || fieldIndex === undefined) return;

    const fieldDef = this.config.fields[fieldIndex];

    let shouldUpdateValidator = false;
    let newValidation = undefined;
    if (option && typeof option === 'object') {
      // Update the actual field in config.fields array
      Object.assign(this.config.fields[fieldIndex], option);
      if (option.validation || option.required !== undefined) {
        shouldUpdateValidator = true;
        newValidation = option.validation;
      }
      this.cdr.detectChanges();
    }

    if (fieldDef?.type === 'date' && value) {
      if (value == null || value === '') {
        value = null;
      } else {
        const parsed = parseDateStringToLocalDate(value);
        if (parsed) value = parsed;
      }
    }

    this.formData[fieldKey] = value;

    try {
      const control = this.dynamicForm?.controls?.[fieldKey];
      if (control) {
        control.setValue(value);
        // Nếu validation thay đổi, cập nhật lại validator cho control
        if (shouldUpdateValidator && this.config.fields[fieldIndex]) {
          const validators = this.buildValidators(this.config.fields[fieldIndex]);
          // So sánh validator cũ và mới, chỉ set nếu khác
          // (Angular không expose trực tiếp validatorFn array, nên luôn set lại)
          control.setValidators(validators);
          control.updateValueAndValidity();
        }
      }
    } catch (e) {
      // ignore if dynamicForm not available yet
    }
    this.cdr.detectChanges();
  }

  /**
   * Build validator array from field config
   */
  private buildValidators(fieldDef: FormFieldConfig): ValidatorFn[] {
    const validators: ValidatorFn[] = [];
    if (fieldDef.required) {
      validators.push(Validators.required);
    }
    if (fieldDef.validation) {
      if (fieldDef.validation.pattern) {
        validators.push(Validators.pattern(fieldDef.validation.pattern));
      }
      if (fieldDef.validation.maxLength) {
        validators.push(Validators.maxLength(fieldDef.validation.maxLength));
      }
      if (fieldDef.validation.minLength) {
        validators.push(Validators.minLength(fieldDef.validation.minLength));
      }
      if (fieldDef.validation.min != null) {
        validators.push(Validators.min(fieldDef.validation.min));
      }
      if (fieldDef.validation.max != null) {
        validators.push(Validators.max(fieldDef.validation.max));
      }
    }
    return validators;
  }

  /**
   * Update options and disabled state for a single field.
   * This avoids reassigning the whole config object in the parent and minimizes re-renders.
   */
  public setFieldOptions(fieldKey: string, options: any[], disabled: boolean = false): void {
    if (!this.config || !this.config.fields) return;

    const field = this.config.fields.find((f) => f.key === fieldKey);
    if (!field) return;

    field.options = options || [];
    field.disabled = !!disabled;

    const current = this.formData?.[fieldKey];
    const found = (options || []).find((opt) => String(opt.value) === String(current));
    if (!found) {
      if (!this.formData) this.formData = {};
      this.formData[fieldKey] = null;
      try {
        const control = this.dynamicForm?.controls?.[fieldKey];
        if (control) control.setValue(null);
      } catch (e) {}
    }
    this.cdr.detectChanges();
  }

  show(config?: DynamicFormConfig) {
    if (config) {
      this.config = config;
      this.initializeFormData();
      this.initializeLazyLoadDropdowns(); // Re-initialize lazy dropdowns with new config data
    }
    this.visible = true;
    this.visibleChange.emit(true);
    this.cdr.detectChanges();
  }

  hide() {
    if (!this.visible) return; // Prevent infinite loop

    this.visible = false;
    this.visibleChange.emit(false);
    this.cdr.markForCheck();

    if (this.sidebar) {
      this.sidebar.hide();
    }
  }

  onSubmit() {
    if (this.isFormValid()) {
      // Trim string values
      const trimmedFormData = { ...this.formData };
      Object.keys(trimmedFormData).forEach((key) => {
        if (typeof trimmedFormData[key] === 'string') {
          trimmedFormData[key] = trimmedFormData[key].trim();
        }
      });

      // 🔥 Convert tất cả trường Date/DateTime sang UTC
      const utcConverted = this.convertDateFieldsToUtc(trimmedFormData);

      // Emit xuống BE
      this.onSave.emit(utcConverted);
    } else {
      if (this.dynamicForm) {
        Object.keys(this.dynamicForm.controls).forEach((key) => {
          this.dynamicForm.controls[key].markAsTouched();
        });
        this.cdr.markForCheck();
      }
    }
  }

  cancel() {
    this.hide();
    this.onCancel.emit();
  }

  onFieldChange(fieldKey: string, value: any): void {
    const field = this.getAllFields().find((f) => f.key === fieldKey);

    // Auto uppercase transformation for text fields
    if (field?.uppercase && typeof value === 'string') {
      value = value.toUpperCase();
    }

    this.formData[fieldKey] = value;

    // When clearing a dropdown field (value is null/undefined), reset the filter search term
    if ((value === null || value === undefined) && field?.type === 'select' && field?.dropdownConfig?.lazyLoad) {
      const state = this.lazyLoadState[fieldKey];
      if (state) {
        state.filterValue = '';
        this.filterSearchTerms[fieldKey].next('');
      }
    }

    if (field?.onChange) {
      field.onChange(value);
    }
    this.cdr.markForCheck();
  }

  onNumberKeyDown(event: KeyboardEvent, field: FormFieldConfig): void {
    if (!field?.validation?.integerOnly) return;

    const blockedKeys = new Set(['.', ',', 'e', 'E', '+']);
    const key = event.key;

    if (blockedKeys.has(key)) {
      event.preventDefault();
      return;
    }

    // Prevent negative sign when configured minimum is non-negative.
    if (key === '-' && (field.validation?.min == null || field.validation.min >= 0)) {
      event.preventDefault();
    }
  }

  onNumberPaste(event: ClipboardEvent, field: FormFieldConfig): void {
    if (!field?.validation?.integerOnly) return;

    const pastedText = event.clipboardData?.getData('text') ?? '';

    if (/[^\d-]/.test(pastedText)) {
      event.preventDefault();
      return;
    }

    if (pastedText.includes('-') && (field.validation?.min == null || field.validation.min >= 0)) {
      event.preventDefault();
    }
  }

  onDone(fieldKey: string, value: any): void {
    this.formData[fieldKey] = value;
    const field = this.getAllFields().find((f) => f.key === fieldKey);
    if (field.onDone) {
      field.onDone(value);
    }
    this.cdr.markForCheck();
  }

  onHide() {
    if (!this.visible) return; // Already hidden, prevent redundant calls

    this.visible = false;
    this.visibleChange.emit(false);
    this.cdr.markForCheck();
  }

  getFieldError(field: FormFieldConfig): string | null {
    if (!this.dynamicForm) return null;

    const control = this.dynamicForm.controls[field.key];
    if (!control || !(control.dirty || control.touched)) return null;

    // ⭐ PRIORITY 1: Check for required error FIRST - use the shared empty-value rules
    if (field.required && this.isEmptyRequiredValue(field, control.value)) {
      return this.l('{0}IsRequired', this.l(field.label));
    }

    // ⭐ PRIORITY 2: Check for whitespace-only values in required text/textarea fields
    if (field.required && (field.type === 'text' || field.type === 'textarea') && control.value) {
      const trimmedValue = control.value.toString().trim();
      if (trimmedValue === '') {
        return this.l('{0}IsRequired', this.l(field.label));
      }
    }

    // ⭐ PRIORITY 3: Check explicit required error from validator
    if (control.errors?.['required']) {
      return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}IsRequired', this.l(field.label));
    }

    // ⭐ PRIORITY 4: Check other validation errors
    if (control.invalid && (control.dirty || control.touched)) {
      if (control.errors?.['maxDate']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotBeGreaterThanToday', this.l(field.label));
      }
      if (control.errors?.['minDate']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotBeLessThanMinimumDate', this.l(field.label));
      }
      if (control.errors?.['pattern']) {
        return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}FormatIsInvalid', this.l(field.label));
      }
      if (control.errors?.['minlength']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}MustBeAtLeast{1}Characters', this.l(field.label), field.validation?.minLength);
      }
      if (control.errors?.['maxlength']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotExceed{1}Characters', this.l(field.label), field.validation?.maxLength);
      }
      if (control.errors?.['min']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}MustBeAtLeast{1}', this.l(field.label), field.validation?.min);
      }
      if (control.errors?.['max']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotExceed{1}', this.l(field.label), field.validation?.max);
      }
      if (control.errors?.['email']) {
        return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}MustBeValidEmail', this.l(field.label));
      }
    }
    return null;
  }

  getArrayFieldError(arrayKey: string, index: number, field: FormFieldConfig): string | null {
    if (!this.dynamicForm) return null;

    const controlKey = this.getArrayFieldKey(arrayKey, index, field.key);
    const control = this.dynamicForm.controls[controlKey];
    if (!control) return null;

    // ⭐ PRIORITY 1: Check for required error FIRST - use the shared empty-value rules
    if (field.required && this.isEmptyRequiredValue(field, control.value)) {
      return this.l('{0}IsRequired', this.l(field.label));
    }

    // ⭐ PRIORITY 2: Check for whitespace-only values in required text/textarea fields
    if (field.required && (field.type === 'text' || field.type === 'textarea' || field.type === 'email') && control.value) {
      const trimmedValue = control.value.toString().trim();
      if (trimmedValue === '') {
        return this.l('{0}IsRequired', this.l(field.label));
      }
    }

    // ⭐ PRIORITY 3: Check explicit required error from validator
    if (control.errors?.['required']) {
      return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}IsRequired', this.l(field.label));
    }

    // ⭐ PRIORITY 4: Check other validation errors
    if (control.invalid && (control.dirty || control.touched)) {
      if (control.errors?.['minlength']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}MustBeAtLeast{1}Characters', this.l(field.label), field.validation?.minLength);
      }
      if (control.errors?.['maxlength']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotExceed{1}Characters', this.l(field.label), field.validation?.maxLength);
      }
      if (control.errors?.['min']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}MustBeAtLeast{1}', this.l(field.label), field.validation?.min);
      }
      if (control.errors?.['max']) {
        return field.validation?.errorMessage
          ? this.l(field.validation.errorMessage)
          : this.l('{0}CannotExceed{1}', this.l(field.label), field.validation?.max);
      }
      if (control.errors?.['pattern']) {
        return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}FormatIsInvalid', this.l(field.label));
      }
      if (control.errors?.['email']) {
        return field.validation?.errorMessage ? this.l(field.validation.errorMessage) : this.l('{0}MustBeValidEmail', this.l(field.label));
      }
    }
    return null;
  }

  isFieldValid(field: FormFieldConfig): boolean {
    if (!this.dynamicForm) return true;

    const control = this.dynamicForm.controls[field.key];
    if (!control) return true;

    if (field.required && (field.type === 'text' || field.type === 'textarea') && control.value) {
      const trimmedValue = control.value.toString().trim();
      if (trimmedValue === '' && (control.dirty || control.touched)) {
        return false;
      }
    }

    return control.valid || (!control.dirty && !control.touched);
  }

  isFormValid(): boolean {
    if (this.config?.contentTemplate) return true;

    if (!this.dynamicForm) return false;
    if (!this.dynamicForm.valid) return false;

    const allFields = this.getAllFields();

    // Check all validation in one pass to avoid multiple isFieldVisible calls
    for (const field of allFields) {
      // Check visibility without side effects
      const cond = (field as any).visibleWhen;
      const isVisible = cond == null ? true : this.evalCondition(cond, this.formData);

      if (!isVisible) continue;

      const value = this.formData[field.key];
      const isRequired = this.isFieldRequired(field);

      if (isRequired) {
        if (this.isEmptyRequiredValue(field, value)) {
          return false;
        }
      }

      // Validate required child fields inside form arrays
      if (field.type === 'array' && field.arrayConfig?.fields?.length) {
        const items = Array.isArray(value) ? value : [];
        const minItems = field.arrayConfig.minItems || 0;

        if (items.length < minItems) {
          return false;
        }

        for (const item of items) {
          const itemContext = { ...this.formData, ...(item || {}) };

          for (const childField of field.arrayConfig.fields) {
            const childVisible = this.isFieldVisibleWithContext(childField, itemContext);
            if (!childVisible) continue;

            const childRequired = this.isFieldRequiredWithContext(childField, itemContext);
            if (!childRequired) continue;

            const childValue = item?.[childField.key];
            if (this.isEmptyRequiredValue(childField, childValue)) {
              return false;
            }
          }
        }
      }
    }

    return true;
  }

  private isFieldVisibleWithContext(field: FormFieldConfig, contextData: any): boolean {
    const cond = (field as any).visibleWhen;
    if (cond == null) return true;

    return this.evalCondition(cond, contextData);
  }

  private isFieldRequiredWithContext(field: FormFieldConfig, contextData: any): boolean {
    const base = !!field.required;
    const cond = (field as any).requiredWhen;
    if (cond == null) return base;

    return this.evalCondition(cond, contextData);
  }

  private isEmptyRequiredValue(field: FormFieldConfig, value: any): boolean {
    if (value === null || value === undefined) return true;

    if (typeof value === 'string') {
      return value.trim() === '';
    }

    if (typeof value === 'number') {
      return Number.isNaN(value);
    }

    if (Array.isArray(value)) {
      return value.length === 0;
    }

    if (field.type === 'file') {
      // Existing uploaded file URL
      if (typeof value === 'string') {
        return value.trim() === '';
      }

      // New file selected on client-side
      if (value instanceof File) {
        return false;
      }

      // Generic payload form
      if (typeof value === 'object') {
        if (Array.isArray((value as any).files) && (value as any).files.length > 0) return false;
        if ((value as any).url || (value as any).id) return false;

        // Some upload APIs return custom object payloads.
        // Consider non-empty object as a valid selected/uploaded file value.
        if (Object.keys(value as any).length > 0) return false;
      }

      return true;
    }

    return false;
  }

  getTitle(): string {
    if (!this.config) return '';

    if (this.config.isEdit && this.config.editTitle) {
      return this.l(this.config.editTitle);
    }
    return this.l(this.config.title);
  }

  getSaveButtonLabel(): string {
    if (!this.config) return this.l(this.config?.isEdit ? 'Update' : 'Save');

    if (this.config.saveButtonLabel) {
      return this.l(this.config.saveButtonLabel);
    }
    return this.l(this.config.isEdit ? 'Update' : 'Save');
  }

  getCancelButtonLabel(): string {
    if (!this.config) return this.l('Cancel');

    if (this.config.cancelButtonLabel) {
      return this.l(this.config.cancelButtonLabel);
    }
    return this.l('Cancel');
  }

  getFieldLabel(field: FormFieldConfig): string {
    return this.l(field.label);
  }

  getTabLabel(tab: TabConfig): string {
    return this.l(tab.label);
  }

  getFieldDescription(field: FormFieldConfig): string {
    return field.description ? this.l(field.description) : '';
  }

  getFieldPlaceholder(field: FormFieldConfig): string {
    if (field.type === 'multiselect' || field.type === 'select') {
      return this.l(field.placeholder) ?? this.lLower('SelectCommon', this.l(field.label));
    } else {
      return this.l(field.placeholder) ?? this.lLower('InputCommon', this.l(field.label));
    }
  }

  getFieldColumns(field: FormFieldConfig): number {
    if (!field || !field.layout) return 12;

    return field.layout.columns || this.config?.layout?.defaultColumns || 12;
  }

  getFieldColClass(field: FormFieldConfig): string {
    if (!field) return 'col-12';

    const columns = this.getFieldColumns(field);
    const responsive = (field as any).layout?.responsive || {}; // { sm?:1-12, md?:1-12, lg?:1-12, xl?:1-12 }

    const classes = [`col-${columns}`];
    if (responsive.sm) classes.push(`col-sm-${responsive.sm}`);
    if (responsive.md) classes.push(`col-md-${responsive.md}`);
    if (responsive.lg) classes.push(`col-lg-${responsive.lg}`);
    if (responsive.xl) classes.push(`col-xl-${responsive.xl}`);

    return classes.join(' ');
  }

  trackByRowIndex(index: number, row: FormFieldConfig[]): number {
    return index;
  }

  trackByFieldKey(index: number, field: FormFieldConfig): string {
    return field.key;
  }

  trackByArrayIndex(index: number, item: any): number {
    return index;
  }

  trackByOptionValue(index: number, option: any): any {
    return option.value;
  }

  trackByTabKey(index: number, tab: TabConfig): string {
    return tab.key;
  }

  // Get all fields from config
  getAllFields(): FormFieldConfig[] {
    return this.config?.fields || [];
  }

  getFieldsByRows(): FormFieldConfig[][] {
    let fieldsToRender: FormFieldConfig[];

    if (this.hasInlineTabs()) {
      fieldsToRender = this.getMainFormFields();
    } else {
      // No tabs - render all fields
      fieldsToRender = this.getAllFields();
    }

    if (fieldsToRender.length === 0) return [];

    const maxColumns = this.config?.layout?.maxColumns || 12;
    const rows: FormFieldConfig[][] = [];
    let currentRow: FormFieldConfig[] = [];
    let currentRowColumns = 0;

    // Sort fields by row first, then by order
    const sortedFields = fieldsToRender.slice().sort((a, b) => {
      const rowA = a.layout?.row || 0;
      const rowB = b.layout?.row || 0;
      if (rowA !== rowB) return rowA - rowB;

      const orderA = a.layout?.order || 0;
      const orderB = b.layout?.order || 0;
      return orderA - orderB;
    });

    for (const field of sortedFields) {
      const fieldColumns = this.getFieldColumns(field);

      if (
        (field.layout?.row !== undefined && field.layout.row !== rows.length) ||
        (currentRowColumns + fieldColumns > maxColumns && currentRow.length > 0)
      ) {
        if (currentRow.length > 0) {
          rows.push(currentRow);
        }
        currentRow = [];
        currentRowColumns = 0;

        while (field.layout?.row !== undefined && rows.length < field.layout.row) {
          rows.push([]);
        }
      }

      currentRow.push(field);
      currentRowColumns += fieldColumns;
    }

    if (currentRow.length > 0) {
      rows.push(currentRow);
    }

    return rows.filter((r) => r && r.length > 0);
  }

  // Get main form fields (excluding fields that are inside inline tabs)
  getMainFormFields(): FormFieldConfig[] {
    if (!this.config?.fields) return [];

    // Get all field keys that are inside inline tabs
    const inlineTabFieldKeys = new Set<string>();

    this.config.fields.forEach((field) => {
      if (field.type === 'tabs' && field.inlineTabs?.tabs) {
        field.inlineTabs.tabs.forEach((tab) => {
          if (tab.fields) {
            tab.fields.forEach((tabField) => {
              inlineTabFieldKeys.add(tabField.key);
            });
          }
        });
      }
    });

    // Return only fields that are not inside inline tabs
    return this.config.fields.filter((field) => field.type === 'tabs' || !inlineTabFieldKeys.has(field.key));
  }

  // File handling methods
  onFileChange(field: FormFieldConfig, event: Event): void {
    const input = event.target as HTMLInputElement | null;
    const file = input?.files?.[0];

    if (file) {
      // Validate file size (default 5MB = 5 * 1024 * 1024 bytes)
      const maxSize = field.fileConfig?.maxSize || 5 * 1024 * 1024;
      if (file.size > maxSize) {
        this.notify.error(this.l('File_SizeLimit_Error'));
        if (input) {
          input.value = '';
        }
        return;
      }

      // Check accepted types if defined
      if (field.fileConfig?.acceptedTypes) {
        const acceptedTypes = field.fileConfig.acceptedTypes.split(',').map((t) => t.trim().toLowerCase());
        const fileExtension = '.' + file.name.split('.').pop()?.toLowerCase();
        const fileType = file.type.toLowerCase();

        const isAccepted = acceptedTypes.some((type) => {
          if (type.startsWith('.')) {
            return type === fileExtension;
          }
          if (type.includes('/*')) {
            const baseType = type.split('/')[0];
            return fileType.startsWith(baseType + '/');
          }
          return type === fileType;
        });

        if (!isAccepted) {
          this.notify.error(this.l('InvalidFileType'));
          if (input) {
            input.value = '';
          }
          return;
        }
      }

      // User selected a valid file
      this.fileData[field.key] = {
        files: [file],
        preview: URL.createObjectURL(file),
      };
    } else {
      // No file selected - clear the preview
      if (this.fileData[field.key]?.preview) {
        URL.revokeObjectURL(this.fileData[field.key].preview);
      }
      this.fileData[field.key] = {
        files: [],
        preview: null,
      };
    }

    // Update form data with file
    this.formData[field.key] = file || null;

    // Call field-specific onChange callback if provided
    if (field?.onChange) {
      try {
        field.onChange(file || null, this.formData);
      } catch (error) {}
    }

    this.fileSelected.emit({ field, event });
    this.cdr.markForCheck();
  }

  onFileRemoved(field: FormFieldConfig): void {
    // Revoke blob URL if exists
    if (this.fileData[field.key]?.preview) {
      URL.revokeObjectURL(this.fileData[field.key].preview);
    }

    // Clear file data
    this.fileData[field.key] = {
      files: [],
      preview: null,
    };

    // Clear form data (this will also clear backend URL)
    this.formData[field.key] = null;
    this.cdr.markForCheck();
  }
  onFileChangeTabView(field: FormFieldConfig, event: Event): void {
    const input = event.target as HTMLInputElement | null;
    const file = input?.files?.[0] ?? null;

    // Thu hồi blob cũ (nếu có) để tránh leak
    const oldPreview = this.fileData[field.key]?.preview;
    if (oldPreview) {
      URL.revokeObjectURL(oldPreview);
    }

    if (file) {
      const maxSize = field.fileConfig?.maxSize || 5 * 1024 * 1024;
      if (file.size > maxSize) {
        this.notify.error(this.l('File_SizeLimit_Error'));
        if (input) {
          input.value = '';
        }
        this.fileData[field.key] = {
          files: [],
          preview: null,
        };
        this.cdr.markForCheck();
        return;
      }

      if (field.fileConfig?.acceptedTypes) {
        const acceptedTypes = field.fileConfig.acceptedTypes.split(',').map((t) => t.trim().toLowerCase());
        const fileExtension = '.' + file.name.split('.').pop()?.toLowerCase();
        const fileType = file.type.toLowerCase();

        const isAccepted = acceptedTypes.some((type) => {
          if (type.startsWith('.')) {
            return type === fileExtension;
          }
          if (type.includes('/*')) {
            const baseType = type.split('/')[0];
            return fileType.startsWith(baseType + '/');
          }
          return type === fileType;
        });

        if (!isAccepted) {
          this.notify.error(this.l('InvalidFileType'));
          if (input) {
            input.value = '';
          }
          this.fileData[field.key] = {
            files: [],
            preview: null,
          };
          this.cdr.markForCheck();
          return;
        }
      }

      this.fileData[field.key] = {
        files: [file],
        preview: URL.createObjectURL(file),
      };
      // KHÔNG ghi File vào formData; nếu chưa có URL từ BE thì để null
      if (typeof this.formData[field.key] !== 'string') {
        this.formData[field.key] = null;
      }
    } else {
      this.fileData[field.key] = {
        files: [],
        preview: null,
      };
      // Không động vào formData, giữ nguyên URL cũ nếu có
    }

    // callback tùy biến nếu người dùng cấu hình
    if (field?.onChange) {
      try {
        field.onChange(file);
      } catch {}
    }

    this.fileSelected.emit({ field, event });
    this.cdr.markForCheck();
  }

  // Thay toàn bộ hàm onFileRemoved bằng phiên bản này
  onFileRemovedTabView(field: FormFieldConfig): void {
    const preview = this.fileData[field.key]?.preview;
    if (preview) {
      URL.revokeObjectURL(preview);
    }

    this.fileData[field.key] = {
      files: [],
      preview: null,
    };

    // Xóa URL hiện tại nếu người dùng bấm "Xóa"
    this.formData[field.key] = null;

    this.cdr.markForCheck();
  }
  getFilePreview(field: FormFieldConfig): string | null {
    // Priority 1: Show newly uploaded file preview (blob URL)
    if (this.fileData[field.key]?.preview) {
      return this.fileData[field.key].preview;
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
   * Check if file is an image based on extension
   */
  isImageFile(field: FormFieldConfig): boolean {
    const preview = this.getFilePreview(field);
    if (!preview) return false;

    // Check if it's a blob URL with image type
    if (preview.startsWith('blob:')) {
      // For blob URLs, check if there's a file in fileData
      const file = this.fileData[field.key]?.files?.[0];
      if (file) {
        return file.type.startsWith('image/');
      }
    }

    // Check file extension for backend URLs
    const extension = preview.toLowerCase().split('.').pop();
    return ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp', 'svg'].includes(extension);
  }

  /**
   * Check if file is a PDF based on extension
   */
  isPdfFile(field: FormFieldConfig): boolean {
    const preview = this.getFilePreview(field);
    if (!preview) return false;

    // Check if it's a blob URL with PDF type
    if (preview.startsWith('blob:')) {
      const file = this.fileData[field.key]?.files?.[0];
      if (file) {
        return file.type === 'application/pdf';
      }
    }

    // Check file extension for backend URLs
    return preview.toLowerCase().endsWith('.pdf');
  }

  /**
   * Get file type info (icon, color, label) based on extension
   */
  getFileTypeInfo(field: FormFieldConfig): {
    icon: string;
    color: string;
    label: string;
    canPreview: boolean;
  } {
    const preview = this.getFilePreview(field);
    if (!preview) return null;

    let extension = '';
    let mimeType = '';

    // Get extension and mime type
    if (preview.startsWith('blob:')) {
      const file = this.fileData[field.key]?.files?.[0];
      if (file) {
        mimeType = file.type;
        extension = file.name.toLowerCase().split('.').pop();
      }
    } else {
      extension = preview.toLowerCase().split('.').pop();
    }

    // Image files
    if (['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp', 'svg'].includes(extension) || mimeType.startsWith('image/')) {
      return { icon: 'fa-file-image', color: 'text-success', label: 'Image', canPreview: true };
    }

    // PDF files
    if (extension === 'pdf' || mimeType === 'application/pdf') {
      return { icon: 'fa-file-pdf', color: 'text-danger', label: 'PDF', canPreview: true };
    }

    // Excel files
    if (['xls', 'xlsx', 'xlsm', 'xlsb'].includes(extension) || mimeType.includes('spreadsheet') || mimeType.includes('excel')) {
      return { icon: 'fa-file-excel', color: 'text-success', label: 'Excel', canPreview: false };
    }

    // Word files
    if (['doc', 'docx', 'docm'].includes(extension) || mimeType.includes('word') || mimeType.includes('document')) {
      return { icon: 'fa-file-word', color: 'text-primary', label: 'Word', canPreview: false };
    }

    // PowerPoint files
    if (['ppt', 'pptx', 'pptm'].includes(extension) || mimeType.includes('presentation') || mimeType.includes('powerpoint')) {
      return { icon: 'fa-file-powerpoint', color: 'text-warning', label: 'PowerPoint', canPreview: false };
    }

    // Text files
    if (['txt', 'csv', 'log'].includes(extension) || mimeType.startsWith('text/')) {
      return { icon: 'fa-file-alt', color: 'text-info', label: 'Text', canPreview: false };
    }

    // Archive files
    if (['zip', 'rar', '7z', 'tar', 'gz'].includes(extension) || mimeType.includes('zip') || mimeType.includes('compressed')) {
      return { icon: 'fa-file-archive', color: 'text-secondary', label: 'Archive', canPreview: false };
    }

    // Video files
    if (['mp4', 'avi', 'mov', 'wmv', 'flv', 'mkv'].includes(extension) || mimeType.startsWith('video/')) {
      return { icon: 'fa-file-video', color: 'text-purple', label: 'Video', canPreview: false };
    }

    // Audio files
    if (['mp3', 'wav', 'ogg', 'flac', 'aac'].includes(extension) || mimeType.startsWith('audio/')) {
      return { icon: 'fa-file-audio', color: 'text-info', label: 'Audio', canPreview: false };
    }

    // Code files
    if (['js', 'ts', 'html', 'css', 'json', 'xml', 'php', 'java', 'py', 'cs'].includes(extension)) {
      return { icon: 'fa-file-code', color: 'text-dark', label: 'Code', canPreview: false };
    }

    // Default for unknown types
    return { icon: 'fa-file', color: 'text-muted', label: 'File', canPreview: false };
  }

  // Inline tabs methods
  setInlineTabActive(fieldKey: string, tabKey: string): void {
    this.inlineTabsState[fieldKey] = tabKey;
    this.cdr.markForCheck();
  }

  onInlineTabChange(fieldKey: string, event: any): void {
    const tabIndex = event.index;
    const field = this.getAllFields().find((f) => f.key === fieldKey);
    if (field?.inlineTabs?.tabs && field.inlineTabs.tabs[tabIndex]) {
      const tabKey = field.inlineTabs.tabs[tabIndex].key;
      this.setInlineTabActive(fieldKey, tabKey);
    }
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
    const allFields = this.getAllFields();
    return allFields.some((field) => field.type === 'tabs' && field.inlineTabs?.tabs && field.inlineTabs.tabs.length > 0);
  }

  getInlineTabFieldsByRows(field: FormFieldConfig, tabKey: string): FormFieldConfig[][] {
    const tabFields = this.getInlineTabFields(field, tabKey);

    if (tabFields.length === 0) return [];

    const maxColumns = this.config?.layout?.maxColumns || 12;
    const rows: FormFieldConfig[][] = [];
    let currentRow: FormFieldConfig[] = [];
    let currentRowColumns = 0;

    // Sort fields by row first, then by order
    const sortedFields = tabFields.slice().sort((a, b) => {
      const rowA = a.layout?.row || 0;
      const rowB = b.layout?.row || 0;
      if (rowA !== rowB) return rowA - rowB;

      const orderA = a.layout?.order || 0;
      const orderB = b.layout?.order || 0;
      return orderA - orderB;
    });

    for (const tabField of sortedFields) {
      const fieldColumns = this.getFieldColumns(tabField);

      // If field has explicit row, or current row would overflow
      if (
        (tabField.layout?.row !== undefined && tabField.layout.row !== rows.length) ||
        (currentRowColumns + fieldColumns > maxColumns && currentRow.length > 0)
      ) {
        // Push current row and start new one
        if (currentRow.length > 0) {
          rows.push(currentRow);
        }
        currentRow = [];
        currentRowColumns = 0;

        // Add empty rows if needed for explicit row positioning
        while (tabField.layout?.row !== undefined && rows.length < tabField.layout.row) {
          rows.push([]);
        }
      }

      currentRow.push(tabField);
      currentRowColumns += fieldColumns;
    }

    // Push the last row
    if (currentRow.length > 0) {
      rows.push(currentRow);
    }

    return rows.filter((r) => r && r.length > 0);
  }
  private evalCondition(cond: any, data: any): boolean {
    if (cond == null) return true;
    // boolean
    if (typeof cond === 'boolean') return cond;

    // function(data) => boolean
    if (typeof cond === 'function') {
      try {
        return !!cond(data);
      } catch {
        return false;
      }
    }
    // object dạng { key, equals?, in?, notIn?, predicate? }
    if (typeof cond === 'object') {
      const { key, equals, in: within, notIn, predicate } = cond as any;
      const v = key != null ? data?.[key] : undefined;
      if (predicate && typeof predicate === 'function') {
        try {
          return !!predicate(v, data);
        } catch {
          return false;
        }
      }
      if (Array.isArray(within)) return within.includes(v);

      if (Array.isArray(notIn)) return !notIn.includes(v);

      if (typeof equals !== 'undefined') return v === equals;
    }
    return false;
  }

  isFieldVisible(field: any): boolean {
    const cond = (field as any).visibleWhen;
    if (cond == null) return true;

    const show = this.evalCondition(cond, this.formData);
    // Nếu có clearOnHide và đang ẩn => xóa giá trị
    // Note: We clear the value but don't trigger change detection here to avoid infinite loop
    // Change detection will happen naturally on the next cycle
    if (!show && (field as any).clearOnHide) {
      if (this.formData && Object.prototype.hasOwnProperty.call(this.formData, field.key)) {
        this.formData[field.key] = null;
      }
    }
    return show;
  }

  isFieldRequired(field: any): boolean {
    const base = !!field.required;
    const cond = (field as any).requiredWhen;
    if (cond == null) return base;

    return this.evalCondition(cond, this.formData);
  }

  // Gọi khi bất kỳ control thay đổi, để OnPush cập nhật lại template điều kiện
  onAnyChange(): void {
    this.cdr.markForCheck();
  }

  shouldValidateField(field: FormFieldConfig): boolean {
    // If no conditional validation config, always validate based on required property
    if (!field.conditionalValidation) {
      return field.required || false;
    }

    const { dependsOn, validateWhen } = field.conditionalValidation;
    const dependentValue = this.formData[dependsOn];

    // Only validate if condition is met AND field is marked as required
    return field.required && validateWhen(dependentValue);
  }

  onFieldValueChange(field: FormFieldConfig, value: any): void {
    if (field.onChange) {
      field.onChange(value);
    }
  }

  isDevMode = !environment.production && environment.showDebugTools;
  showRawData: boolean = false;

  toggleRawData(): void {
    this.showRawData = !this.showRawData;
  }

  fileRequiredProxy(field: FormFieldConfig): string {
    const picked = this.fileData?.[field.key]?.files;
    if (Array.isArray(picked) && picked.length > 0) return 'has';

    const existing = this.formData?.[field.key];
    if (typeof existing === 'string' && existing.trim() !== '') return 'has';

    if (existing && typeof existing === 'object') {
      if (Array.isArray((existing as any).files) && (existing as any).files.length > 0) return 'has';

      if ((existing as any).url || (existing as any).id) return 'has';
    }

    return '';
  }

  getFileRequiredError(field: FormFieldConfig): string | null {
    if (!this.dynamicForm) return null;

    // Không required thì bỏ qua hoàn toàn
    if (!this.isFieldRequired(field as any)) return null;

    const proxy = this.dynamicForm.controls[field.key + '__proxy'];
    if (proxy && proxy.invalid && (proxy.dirty || proxy.touched) && proxy.errors?.['required']) {
      return this.l('{0}IsRequired', field.label);
    }
    return null;
  }
  close(): void {
    this.visible = false;
  }

  getSwitchDisplay(field: any): string {
    const v = this.formData?.[field.key];
    const cfg = field?.switchConfig;

    // ❗ Không truyền switchConfig -> giữ nguyên như cũ
    if (!cfg) {
      return v ? this.l('DisplayActive') : this.l('DisplayInActive');
    }

    // Có switchConfig -> so khớp theo trueValue/falseValue
    const isTrue = v === cfg.trueValue || v === true || v === 'true' || v === 1;

    return isTrue ? cfg.trueLabel ?? this.l('DisplayActive') : cfg.falseLabel ?? this.l('DisplayInActive');
  }

  ngOnDestroy(): void {
    Object.values(this.dropdownScrollListeners).forEach((removeListener) => {
      if (removeListener) removeListener();
    });
  }

  // Initialize lazy load filters
  initializeLazyLoadDropdowns(): void {
    const allFields = this.getAllFields();
    allFields?.forEach((field: FormFieldConfig) => {
      if ((field.type === 'select' || field.type === 'multiselect') && field.dropdownConfig?.lazyLoad) {
        const key = field.key;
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

        this.filterSearchTerms[key] = new Subject<string>();
        this.filterSearchTerms[key].pipe(debounceTime(300), distinctUntilChanged()).subscribe((searchTerm) => {
          this.onDropdownFilter(key, searchTerm);
        });

        // If there's a selected value in edit mode, pre-load it
        if (this.config?.data && this.config.data[key]) {
          this.loadSelectedItem(key, this.config.data[key]);
        } else {
        }
      }
    });
  }

  loadDropdownData(fieldKey: string, append: boolean = false): void {
    const field = this.getAllFields().find((f) => f.key === fieldKey);
    if (!field?.dropdownConfig?.onLazyLoad) return;

    const state = this.lazyLoadState[fieldKey];

    if (state.loading || (!append && state.initialized)) return;
    if (append && !state.hasMore) return;

    state.loading = true;

    field.dropdownConfig
      .onLazyLoad({
        first: state.first,
        last: state.first + state.rows,
        filter: state.filterValue,
      })
      .subscribe({
        next: (data: any) => {
          const mappedData = data.map((item) => ({
            value: item.id,
            label: item.displayName,
          }));

          if (append) {
            this.dropdownOptions[fieldKey] = [...this.dropdownOptions[fieldKey], ...mappedData];
          } else {
            this.dropdownOptions[fieldKey] = mappedData;
            state.initialized = true;
          }

          state.hasMore = data && data.length >= state.rows;
          state.loading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          state.loading = false;
          state.hasMore = false;
          this.cdr.markForCheck();
        },
      });
  }

  // Load selected item for edit mode
  loadSelectedItem(fieldKey: string, selectedValue: any): void {
    if (!selectedValue) return;

    const field = this.getAllFields().find((f) => f.key === fieldKey);
    if (!field?.dropdownConfig?.onLazyLoad) return;

    // Get the name field to search by (e.g., 'issuerName' for 'issuerId')
    const nameField = field.dropdownConfig.nameField;
    const searchTerm = nameField && this.config?.data?.[nameField] ? this.config.data[nameField] : '';
    // Search by name to load the selected item
    field.dropdownConfig
      .onLazyLoad({
        first: 0,
        last: 20,
        filter: searchTerm,
      })
      .subscribe({
        next: (data: any) => {
          const mappedData = data.map((item) => ({
            value: item.id,
            label: item.displayName,
          }));
          this.dropdownOptions[fieldKey] = mappedData;
          this.lazyLoadState[fieldKey].initialized = true;
          this.lazyLoadState[fieldKey].hasMore = data && data.length >= 20;
          this.lazyLoadState[fieldKey].filterValue = searchTerm;
          this.cdr.markForCheck();
        },
        error: (err) => {
          this.lazyLoadState[fieldKey].hasMore = false;
          this.cdr.markForCheck();
        },
      });
  }

  onDropdownFilter(fieldKey: string, searchTerm: string): void {
    const field = this.getAllFields().find((f) => f.key === fieldKey);
    if (!field?.dropdownConfig?.onFilter) return;

    const state = this.lazyLoadState[fieldKey];
    state.filterValue = searchTerm;
    state.first = 0;
    state.loading = true;
    state.hasMore = true;

    field.dropdownConfig
      .onFilter({
        filter: searchTerm,
        first: 0,
        last: state.rows,
      })
      .subscribe({
        next: (data: any) => {
          const mappedData = data.map((item) => ({
            value: item.id,
            label: item.displayName,
          }));

          this.dropdownOptions[fieldKey] = mappedData;
          state.hasMore = data && data.length >= state.rows;
          state.loading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          state.loading = false;
          state.hasMore = false;
          this.cdr.markForCheck();
        },
      });
  }

  onDropdownShow(fieldKey: string): void {
    const state = this.lazyLoadState[fieldKey];
    if (!state.initialized) {
      this.loadDropdownData(fieldKey, false);
    }

    // Set filter input value if there's a pre-loaded filterValue
    if (state.filterValue) {
      setTimeout(() => {
        this.setDropdownFilterValue(fieldKey, state.filterValue);
      }, 150);
    }

    setTimeout(() => this.attachScrollListener(fieldKey), 100);
  }

  setDropdownFilterValue(fieldKey: string, value: string): void {
    try {
      const panel = document.querySelector('.p-dropdown-panel:not(.p-hidden), .p-multiselect-panel:not(.p-hidden)');
      if (panel) {
        const filterInput = (panel.querySelector('.p-dropdown-filter') || panel.querySelector('.p-multiselect-filter')) as HTMLInputElement;
        if (filterInput) {
          filterInput.value = value;
        }
      }
    } catch (error) {}
  }

  onDropdownHide(fieldKey: string): void {
    this.removeScrollListener(fieldKey);
  }

  attachScrollListener(fieldKey: string): void {
    this.removeScrollListener(fieldKey);

    const attemptAttach = (attempt: number = 0) => {
      if (attempt > 5) return;

      const panel = document.querySelector('.p-dropdown-panel:not(.p-hidden), .p-multiselect-panel:not(.p-hidden)');
      if (!panel) {
        setTimeout(() => attemptAttach(attempt + 1), 200);
        return;
      }

      const itemsWrapper =
        panel.querySelector('.p-dropdown-items-wrapper') ||
        panel.querySelector('.p-multiselect-items-wrapper') ||
        panel.querySelector('.p-virtualscroller') ||
        panel.querySelector('.cdk-virtual-scroll-viewport');

      const scrollElement = itemsWrapper || panel;
      this.attachScrollToElement(scrollElement, fieldKey);
    };

    attemptAttach(0);
  }

  attachScrollToElement(element: Element, fieldKey: string): void {
    const scrollHandler = (event: Event) => {
      const target = event.target as HTMLElement;
      const scrollPercentage = (target.scrollTop + target.clientHeight) / target.scrollHeight;

      if (scrollPercentage > 0.8) {
        this.loadMoreData(fieldKey);
      }
    };

    this.dropdownScrollListeners[fieldKey] = this.renderer.listen(element, 'scroll', scrollHandler);
  }

  removeScrollListener(fieldKey: string): void {
    if (this.dropdownScrollListeners[fieldKey]) {
      this.dropdownScrollListeners[fieldKey]();
      delete this.dropdownScrollListeners[fieldKey];
    }
  }

  loadMoreData(fieldKey: string): void {
    const state = this.lazyLoadState[fieldKey];

    if (state.loading || !state.hasMore) return;

    state.first += state.rows;
    this.loadDropdownData(fieldKey, true);
  }

  onFilterInputChange(fieldKey: string, event: any): void {
    const searchTerm = event.filter || '';
    this.filterSearchTerms[fieldKey].next(searchTerm);
  }

  onVirtualScrollLazyLoad(fieldKey: string, event: any): void {
    const state = this.lazyLoadState[fieldKey];

    if (!event || state.loading || !state.hasMore) return;

    const requestedLast = event.last || 20;
    const currentLoaded = this.dropdownOptions[fieldKey]?.length || 0;

    if (currentLoaded > 0 && requestedLast >= currentLoaded - 5) {
      this.loadMoreData(fieldKey);
    }
  }

  getDropdownOptions(fieldKey: string): any[] {
    return this.dropdownOptions[fieldKey] || [];
  }

  /**
   * Handles image error event for file preview images.
   * Sets the image src to error image and disables preview for the field.
   */
  onFileImageError(event: Event, field: FormFieldConfig): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      target.src = 'assets/images/error.jpg';
    }
    if (field && field.key) {
      if (!this.fileData[field.key]) {
        this.fileData[field.key] = {};
      }
      this.fileData[field.key].preview = false;
    }
  }

  // Form Array Methods
  addArrayItem(field: FormFieldConfig): void {
    if (!field.arrayConfig) return;

    const currentArray = this.formData[field.key] || [];
    const maxItems = field.arrayConfig.maxItems;

    if (maxItems && currentArray.length >= maxItems) {
      this.notify.warn(this.l('MaxItemsReached', maxItems), null, { position: 'top-end' });
      return;
    }

    const defaultItem = field.arrayConfig.defaultItem || {};
    const newItem = { ...defaultItem };

    this.formData[field.key] = [...currentArray, newItem];
    this.cdr.markForCheck();
  }

  removeArrayItem(field: FormFieldConfig, index: number): void {
    if (!field.arrayConfig) return;

    const currentArray = this.formData[field.key] || [];
    const minItems = field.arrayConfig.minItems || 0;

    if (currentArray.length <= minItems) {
      this.notify.warn(this.l('MinItemsRequired', minItems), null, { position: 'top-end' });
      return;
    }

    const newArray = currentArray.filter((_: any, i: number) => i !== index);
    this.formData[field.key] = newArray;
    this.cdr.markForCheck();
  }

  getArrayItems(field: FormFieldConfig): any[] {
    return this.formData[field.key] || [];
  }

  canAddArrayItem(field: FormFieldConfig): boolean {
    if (!field.arrayConfig) return false;
    const currentArray = this.formData[field.key] || [];
    const maxItems = field.arrayConfig.maxItems;
    return !maxItems || currentArray.length < maxItems;
  }

  canRemoveArrayItem(field: FormFieldConfig): boolean {
    if (!field.arrayConfig) return false;
    const currentArray = this.formData[field.key] || [];
    const minItems = field.arrayConfig.minItems || 0;
    return currentArray.length > minItems;
  }

  getArrayFieldKey(arrayFieldKey: string, index: number, fieldKey: string): string {
    return `${arrayFieldKey}[${index}].${fieldKey}`;
  }

  getArrayFieldValue(arrayFieldKey: string, index: number, fieldKey: string): any {
    const array = this.formData[arrayFieldKey];
    if (!array || !array[index]) return null;
    return array[index][fieldKey];
  }

  setArrayFieldValue(arrayFieldKey: string, index: number, fieldKey: string, value: any): void {
    if (!this.formData[arrayFieldKey]) {
      this.formData[arrayFieldKey] = [];
    }
    if (!this.formData[arrayFieldKey][index]) {
      this.formData[arrayFieldKey][index] = {};
    }

    // Find the field definition to check for uppercase option
    const arrayField = this.getAllFields().find((f) => f.key === arrayFieldKey);
    const childField = arrayField?.arrayConfig?.fields?.find((f) => f.key === fieldKey);

    // Auto uppercase transformation for text fields in arrays
    if (childField?.uppercase && typeof value === 'string') {
      value = value.toUpperCase();
    }

    this.formData[arrayFieldKey][index][fieldKey] = value;
    this.cdr.markForCheck();
  }

  // Array File Upload Methods
  onArrayFileChange(arrayKey: string, index: number, fieldKey: string, event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input?.files?.length) {
      const file = input.files[0];

      // Store file and filename in formData
      if (!this.formData[arrayKey]) {
        this.formData[arrayKey] = [];
      }
      if (!this.formData[arrayKey][index]) {
        this.formData[arrayKey][index] = {};
      }

      // Revoke old preview URL if exists before creating new one
      const oldPreviewUrl = this.formData[arrayKey][index][fieldKey + '_preview'];
      if (oldPreviewUrl && typeof oldPreviewUrl === 'string' && oldPreviewUrl.startsWith('blob:')) {
        URL.revokeObjectURL(oldPreviewUrl);
      }

      // Delete old file data before adding new one
      delete this.formData[arrayKey][index][fieldKey + '_preview'];
      delete this.formData[arrayKey][index][fieldKey + '_fileName'];
      delete this.formData[arrayKey][index][fieldKey + '_fileType'];

      // Create preview URL for images
      if (file.type.startsWith('image/')) {
        const previewUrl = URL.createObjectURL(file);
        this.formData[arrayKey][index][fieldKey + '_preview'] = previewUrl;
      }

      this.formData[arrayKey][index][fieldKey] = file;
      this.formData[arrayKey][index][fieldKey + '_fileName'] = file.name;
      this.formData[arrayKey][index][fieldKey + '_fileType'] = file.type;

      // Find the array field and nested field config to emit event
      const arrayField = this.config?.fields?.find((f) => f.key === arrayKey);
      if (arrayField?.arrayConfig?.fields) {
        const nestedField = arrayField.arrayConfig.fields.find((f) => f.key === fieldKey);
        if (nestedField) {
          // Emit fileSelected event for parent component to handle upload
          this.fileSelected.emit({ field: nestedField, event });
        }
      }

      this.cdr.markForCheck();
    }
  }

  onArrayFileRemoved(arrayKey: string, index: number, fieldKey: string): void {
    if (this.formData[arrayKey]?.[index]) {
      // Revoke preview URL if exists
      const previewUrl = this.formData[arrayKey][index][fieldKey + '_preview'];
      if (previewUrl && typeof previewUrl === 'string' && previewUrl.startsWith('blob:')) {
        URL.revokeObjectURL(previewUrl);
      }

      delete this.formData[arrayKey][index][fieldKey];
      delete this.formData[arrayKey][index][fieldKey + '_fileName'];
      delete this.formData[arrayKey][index][fieldKey + '_fileType'];
      delete this.formData[arrayKey][index][fieldKey + '_preview'];

      // Reset the file input
      const fileInput = document.getElementById(`file_${arrayKey}_${index}_${fieldKey}`) as HTMLInputElement;
      if (fileInput) {
        fileInput.value = '';
      }

      this.cdr.markForCheck();
    }
  }

  // Helper method to trigger file input click
  triggerFileInput(elementId: string): void {
    const element = document.getElementById(elementId) as HTMLInputElement;
    if (element) {
      element.click();
    }
  }

  /**
   * Set layout config for a field by key. Useful for dynamic layout changes from parent.
   */
  public setFieldLayout(fieldKey: string, layout: FormLayoutConfig): void {
    if (!this.config || !this.config.fields) return;
    const field = this.config.fields.find((f) => f.key === fieldKey);
    if (field && layout) {
      field.layout = { ...field.layout, ...layout };
      this.cdr.detectChanges();
    }
  }

  /**
   * Reset lazy load state for a dropdown field. Use this when the data source changes
   * (e.g., parent filter changes) and you need to reload options from scratch.
   */
  public resetFieldLazyLoad(fieldKey: string): void {
    if (!this.lazyLoadState[fieldKey]) return;

    // Reset state to initial values
    this.lazyLoadState[fieldKey] = {
      first: 0,
      rows: 20,
      totalRecords: 0,
      loading: false,
      filterValue: '',
      hasMore: true,
      initialized: false,
    };

    // Clear cached options
    this.dropdownOptions[fieldKey] = [];

    // Mark for check to update UI
    this.cdr.markForCheck();
  }

  public getFormField(fieldKey: string) {
    return this.config.fields.find((f) => f.key === fieldKey);
  }

  private convertDateFieldsToUtc(formData: any): any {
    const result = { ...formData };
    const allFields = this.getAllFields();

    allFields.forEach((field) => {
      if (!result.hasOwnProperty(field.key)) return;

      if (field.type === 'date' || field.type === 'datetime') {
        const value = result[field.key];

        if (value instanceof Date) {
          result[field.key] = value.toISOString();
        } else if (typeof value === 'string' && value.trim() !== '') {
          // Parse dd/MM/yyyy
          const parts = value.split('/');
          if (parts.length === 3) {
            const day = +parts[0];
            const month = +parts[1] - 1;
            const year = +parts[2].split(' ')[0];

            const d = new Date(year, month, day);
            result[field.key] = d.toISOString();
          }
        }
      } else if (field.type === 'array' && field.arrayConfig?.fields?.length && Array.isArray(result[field.key])) {
        const arrayFields = field.arrayConfig.fields;
        result[field.key] = result[field.key].map((item: any) => {
          if (!item || typeof item !== 'object') return item;

          const normalizedItem = { ...item };

          arrayFields
            .filter((childField) => childField.type === 'date' || childField.type === 'datetime')
            .forEach((childField) => {
              const childValue = normalizedItem[childField.key];

              if (childValue instanceof Date) {
                normalizedItem[childField.key] = childValue.toISOString();
                return;
              }

              if (typeof childValue === 'string' && childValue.trim() !== '') {
                // Parse dd/MM/yyyy
                const parts = childValue.split('/');
                if (parts.length === 3) {
                  const day = +parts[0];
                  const month = +parts[1] - 1;
                  const year = +parts[2].split(' ')[0];

                  const d = new Date(year, month, day);
                  normalizedItem[childField.key] = d.toISOString();
                  return;
                }

                // Keep ISO string as-is
                const parsed = new Date(childValue);
                if (!isNaN(parsed.getTime())) {
                  normalizedItem[childField.key] = parsed.toISOString();
                }
              }
            });

          return normalizedItem;
        });
      }
    });

    return result;
  }

  updateTitle(title: string) {
    if (this.config) {
      this.config.title = title;
      this.cdr.detectChanges();
    }
  }
}

import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-select-field',
  templateUrl: './select-field.component.html',
  styleUrls: ['./select-field.component.css'],
})
export class SelectFieldComponent extends AppComponentBase implements OnInit {
  @Input() field: FormFieldConfig;
  @Input() value: any;
  @Input() saving: boolean = false;
  @Input() dropdownOptions: any[] = [];

  @Output() valueChange = new EventEmitter<any>();
  @Output() dropdownShow = new EventEmitter<void>();
  @Output() dropdownHide = new EventEmitter<void>();
  @Output() filterChange = new EventEmitter<any>();
  @Output() lazyLoad = new EventEmitter<any>();

  internalValue: any;

  constructor(injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.internalValue = this.value;
  }

  ngOnChanges(): void {
    if (this.value !== this.internalValue) {
      this.internalValue = this.value;
    }
  }

  onValueChange(newValue: any): void {
    this.valueChange.emit(newValue);
  }

  onDropdownShow(): void {
    this.dropdownShow.emit();
  }

  onDropdownHide(): void {
    this.dropdownHide.emit();
  }

  onFilterChange(event: any): void {
    this.filterChange.emit(event);
  }

  onLazyLoad(event: any): void {
    this.lazyLoad.emit(event);
  }

  getFieldLabel(): string {
    return this.field.label ? this.l(this.field.label) : '';
  }

  getPlaceholder(): string {
    if (this.field.placeholder) {
      return this.l(this.field.placeholder);
    }
    return this.l('Choose');
  }

  getDescription(): string {
    return this.field.description ? this.l(this.field.description) : '';
  }

  isRequired(): boolean {
    return this.field.required === true;
  }

  getError(): string {
    if (this.field.validation?.errorMessage) {
      return this.l(this.field.validation.errorMessage);
    }
    return '';
  }

  isLazyLoad(): boolean {
    return this.field.dropdownConfig?.lazyLoad === true;
  }
}

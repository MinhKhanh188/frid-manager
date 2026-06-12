import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-number-field',
  templateUrl: './number-field.component.html',
  styleUrls: ['./number-field.component.css'],
})
export class NumberFieldComponent extends AppComponentBase implements OnInit {
  @Input() field: FormFieldConfig;
  @Input() value: number;
  @Input() saving: boolean = false;

  @Output() valueChange = new EventEmitter<number>();

  internalValue: number;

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

  onValueChange(newValue: number): void {
    this.valueChange.emit(newValue);
  }

  getFieldLabel(): string {
    return this.field.label ? this.l(this.field.label) : '';
  }

  getPlaceholder(): string {
    if (this.field.placeholder) {
      return this.l(this.field.placeholder);
    }
    return this.field.label ? `Nhập ${this.l(this.field.label)}` : '';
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
}

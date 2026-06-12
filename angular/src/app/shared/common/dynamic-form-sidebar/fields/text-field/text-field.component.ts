import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-text-field',
  templateUrl: './text-field.component.html',
  styleUrls: ['./text-field.component.css'],
})
export class TextFieldComponent extends AppComponentBase implements OnInit {
  @Input() field: FormFieldConfig;
  @Input() value: any;
  @Input() saving: boolean = false;

  @Output() valueChange = new EventEmitter<any>();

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

  getFieldLabel(): string {
    return this.field.label ? this.l(this.field.label) : '';
  }

  getPlaceholder(): string {
    if (this.field.placeholder) {
      return this.l(this.field.placeholder);
    }
    // Default: "Nhập + Label"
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

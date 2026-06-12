import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-time-field',
  templateUrl: './time-field.component.html',
  styleUrls: ['./time-field.component.css'],
})
export class TimeFieldComponent extends AppComponentBase implements OnInit {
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
    return this.field.placeholder ? this.l(this.field.placeholder) : '';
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

import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-checkbox-field',
  templateUrl: './checkbox-field.component.html',
  styleUrls: ['./checkbox-field.component.css'],
})
export class CheckboxFieldComponent extends AppComponentBase implements OnInit {
  @Input() field: FormFieldConfig;
  @Input() value: boolean;
  @Input() saving: boolean = false;

  @Output() valueChange = new EventEmitter<boolean>();

  internalValue: boolean;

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

  onValueChange(newValue: boolean): void {
    this.valueChange.emit(newValue);
  }

  getFieldLabel(): string {
    return this.field.label ? this.l(this.field.label) : '';
  }

  getDescription(): string {
    return this.field.description ? this.l(this.field.description) : '';
  }

  isRequired(): boolean {
    return this.field.required === true;
  }

  getStatusLabel(): string {
    if (this.internalValue) {
      return this.l(this.field.checkboxStatues?.[0] ?? 'DisplayActive');
    } else {
      return this.l(this.field.checkboxStatues?.[1] ?? 'DisplayInActive');
    }
  }
}

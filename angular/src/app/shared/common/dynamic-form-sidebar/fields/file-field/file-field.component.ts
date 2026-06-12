import { Component, EventEmitter, Injector, Input, OnInit, Output } from '@angular/core';
import { FormFieldConfig } from '@app/shared/types/dynamic-form-types';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'app-file-field',
  templateUrl: './file-field.component.html',
  styleUrls: ['./file-field.component.css'],
})
export class FileFieldComponent extends AppComponentBase implements OnInit {
  @Input() field: FormFieldConfig;
  @Input() value: any;
  @Input() saving: boolean = false;
  @Input() fileData: any = {};

  @Output() valueChange = new EventEmitter<any>();
  @Output() fileChange = new EventEmitter<any>();
  @Output() fileRemoved = new EventEmitter<void>();

  constructor(injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {}

  getFieldLabel(): string {
    return this.field.label ? this.l(this.field.label) : '';
  }

  isRequired(): boolean {
    return this.field.required === true;
  }

  getDescription(): string {
    return this.field.description ? this.l(this.field.description) : '';
  }

  getError(): string {
    if (this.field.validation?.errorMessage) {
      return this.l(this.field.validation.errorMessage);
    }
    return '';
  }

  onFileInputChange(event: any): void {
    this.fileChange.emit(event);
  }

  onFileRemove(): void {
    this.fileRemoved.emit();
  }

  getFileRequiredError(): string {
    if (this.isRequired() && !this.fileData[this.field.key]?.file && !this.value) {
      return this.l('ThisFieldIsRequired');
    }
    return '';
  }

  fileRequiredProxy(): any {
    return this.fileData[this.field.key]?.file || this.value || null;
  }

  getFilePreviewUrl(): string {
    if (this.fileData[this.field.key]?.preview) {
      return this.fileData[this.field.key].preview;
    }
    if (this.value) {
      return this.value;
    }
    return '';
  }

  isImageFile(): boolean {
    const preview = this.getFilePreviewUrl();
    if (!preview) return false;
    return /\.(jpg|jpeg|png|gif|bmp|webp|svg)$/i.test(preview);
  }

  isPdfFile(): boolean {
    const preview = this.getFilePreviewUrl();
    if (!preview) return false;
    return /\.pdf$/i.test(preview);
  }

  getFileTypeInfo(): { icon: string; color: string; label: string } | null {
    const preview = this.getFilePreviewUrl();
    if (!preview) return null;

    if (this.isImageFile()) {
      return { icon: 'fa-file-image', color: 'text-success', label: 'Image' };
    }
    if (this.isPdfFile()) {
      return { icon: 'fa-file-pdf', color: 'text-danger', label: 'PDF' };
    }
    if (/\.(doc|docx)$/i.test(preview)) {
      return { icon: 'fa-file-word', color: 'text-primary', label: 'Word' };
    }
    if (/\.(xls|xlsx)$/i.test(preview)) {
      return { icon: 'fa-file-excel', color: 'text-success', label: 'Excel' };
    }
    if (/\.(zip|rar|7z)$/i.test(preview)) {
      return { icon: 'fa-file-archive', color: 'text-warning', label: 'Archive' };
    }
    return { icon: 'fa-file', color: 'text-secondary', label: 'File' };
  }

  onImageError(event: any): void {
    console.error('Image load error:', event);
  }

  getSelectedFileName(fileInput: any): string {
    if (fileInput && fileInput.files && fileInput.files.length > 0) {
      return fileInput.files[0].name;
    }
    return '';
  }

  hasSelectedFile(fileInput: any): boolean {
    return fileInput && fileInput.files && fileInput.files.length > 0;
  }
}

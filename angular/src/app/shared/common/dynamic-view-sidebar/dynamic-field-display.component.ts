import { ChangeDetectionStrategy, Component, EventEmitter, Injector, Input, Output } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'dynamic-field-display',
  templateUrl: './dynamic-field-display.component.html',
  styleUrls: ['./dynamic-view-sidebar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DynamicFieldDisplayComponent extends AppComponentBase {
  @Input() field: any;
  @Input() value: any;
  @Input() titleStyle: any;
  @Input() contentStyle: any;

  @Output() linkClick = new EventEmitter<{ field: any; value: any }>();
  @Output() imageError = new EventEmitter<{ event: any; field: any }>();

  constructor(injector: Injector) {
    super(injector);
  }

  getOptionLabel(field: any, value: any): string {
    if (!field?.options || value == null) {
      return '';
    }
    const option = field.options.find((opt) => opt.value === value);
    return option?.label || '';
  }

  getOption(field: any, value: any): any {
    if (!field?.options || value == null) {
      return null;
    }
    return field.options.find((opt) => opt.value === value);
  }

  onLinkClick(field: any, value: any): void {
    this.linkClick.emit({ field, value });
  }

  onImageError(event: any, field: any): void {
    this.imageError.emit({ event, field });
  }

  isPdfUrl(url: string): boolean {
    if (!url || typeof url !== 'string') return false;
    return url.toLowerCase().endsWith('.pdf');
  }
  // Helper methods to check file type from URL
  isImageUrl(url: string): boolean {
    if (!url || typeof url !== 'string') return false;
    const imageExtensions = ['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.webp'];
    const lowerUrl = url.toLowerCase();
    return imageExtensions.some((ext) => lowerUrl.includes(ext));
  }

  trackByFieldKey(_index: number, field: any): string {
    return field.key;
  }

  getFieldColClass(field: any): string {
    if (!field) return 'col-12';
    const columns = field.layout?.columns || 12;
    const responsive = field.layout?.responsive || {};

    const classes = [`col-${columns}`];
    if (responsive.sm) classes.push(`col-sm-${responsive.sm}`);
    if (responsive.md) classes.push(`col-md-${responsive.md}`);
    if (responsive.lg) classes.push(`col-lg-${responsive.lg}`);
    if (responsive.xl) classes.push(`col-xl-${responsive.xl}`);
    return classes.join(' ');
  }

  getTitleStyle(field: any): { [key: string]: string } {
    const titleWidth = field?.titleWidth;
    if (!titleWidth) {
      return { flex: '0 0 40%', 'max-width': '40%' };
    }

    if (/(^\d+%$)|(^\d+px$)/.test(titleWidth)) {
      return { flex: `0 0 ${titleWidth}`, 'max-width': `${titleWidth}` };
    }

    return { flex: titleWidth } as any;
  }

  getContentStyle(field: any): { [key: string]: string } {
    const contentWidth = field?.contentWidth;
    if (!contentWidth) {
      return { flex: '1 1 auto' };
    }

    if (/(^\d+%$)|(^\d+px$)/.test(contentWidth)) {
      return { flex: `0 0 ${contentWidth}`, 'max-width': `${contentWidth}` };
    }

    return { flex: contentWidth } as any;
  }

  downloadFileFromUrl(url: string, fileName: string) {
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.target = '_blank';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  // Format number with thousand separators
  formatNumber(value: any): string {
    if (value == null || value === '') return '';
    const num = parseFloat(value);
    if (isNaN(num)) return value?.toString() || '';
    return num.toLocaleString('vi-VN');
  }

  // Format money with currency symbol
  formatMoney(value: any): string {
    if (value == null || value === '') return '';
    const num = parseFloat(value);
    if (isNaN(num)) return value?.toString() || '';
    return new Intl.NumberFormat('vi-VN', {
      style: 'currency',
      currency: 'VND',
    }).format(num);
  }
}

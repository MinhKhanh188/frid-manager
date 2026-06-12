import { ChangeDetectionStrategy, Component, EventEmitter, Injector, Input, Output } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
  selector: 'dynamic-inline-tabs',
  templateUrl: './dynamic-inline-tabs.component.html',
  styleUrls: ['./dynamic-view-sidebar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DynamicInlineTabsComponent extends AppComponentBase {
  @Input() field: any;
  @Input() formData: any;

  @Output() tabChange = new EventEmitter<{ fieldKey: string; event: any }>();
  @Output() linkClick = new EventEmitter<{ field: any; value: any }>();
  @Output() imageError = new EventEmitter<{ event: any; field: any }>();

  constructor(injector: Injector) {
    super(injector);
  }

  onInlineTabChange(fieldKey: string, event: any): void {
    this.tabChange.emit({ fieldKey, event });
  }

  getInlineTabFieldsByRows(field: any, tabKey: string): any[][] {
    if (!field?.inlineTabs?.tabs) {
      return [];
    }

    const tab = field.inlineTabs.tabs.find((t) => t.key === tabKey);
    if (!tab?.fields) {
      return [];
    }

    const rows: any[][] = [];
    let currentRow: any[] = [];

    tab.fields.forEach((tabField) => {
      if (tabField.row !== undefined) {
        // Field specifies a row
        if (!rows[tabField.row]) {
          rows[tabField.row] = [];
        }
        rows[tabField.row].push(tabField);
      } else {
        // No row specified, add to current row
        currentRow.push(tabField);
      }
    });

    // Add remaining fields in currentRow if any
    if (currentRow.length > 0) {
      rows.push(currentRow);
    }

    // Filter out empty rows
    return rows.filter((row) => row && row.length > 0);
  }

  getFieldColClass(field: any): string {
    if (field?.colClass) {
      return field.colClass;
    }
    // Check layout.columns
    if (field?.layout?.columns) {
      return `col-${field.layout.columns}`;
    }
    return 'col-12';
  }

  getTitleStyle(field: any): any {
    return field?.titleStyle || {};
  }

  getContentStyle(field: any): any {
    return field?.contentStyle || {};
  }

  trackByTabKey(index: number, tab: any): any {
    return tab?.key || index;
  }

  trackByRowIndex(index: number): number {
    return index;
  }

  trackByFieldKey(index: number, field: any): any {
    return field?.key || index;
  }

  onLinkClickHandler(field: any, value: any): void {
    this.linkClick.emit({ field, value });
  }

  onImageErrorHandler(event: any, field: any): void {
    this.imageError.emit({ event, field });
  }
}

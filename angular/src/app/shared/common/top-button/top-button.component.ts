import { Component, ComponentRef, Input, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { TabConfig } from '../common-tab/tab';

@Component({
  selector: 'app-top-button',
  templateUrl: './top-button.component.html',
  styleUrls: ['./top-button.component.scss']
})
export class TopButtonComponent  extends AppComponentBase{
  @Input() selectedTabComponentRef: ComponentRef<any>;

  @Input() selectedTab!: TabConfig;
  exportToExcel(): void {
    this.selectedTabComponentRef.instance.exportToExcel();
  }
  onUploadExcelError(): void {
    this.selectedTabComponentRef.instance.onUploadExcelError();

  }
  uploadExcel(data: { files: File }) {
    this.selectedTabComponentRef.instance.uploadExcel(data);
  }
  urlSampleExcel(): string {
    return this.l(
      'ImportToExcelSampleFileDownloadInfo',
      `<a href=${this.selectedTabComponentRef.instance.urlSampleExcel}>${this.l('ClickHere')}</a>`
    );
  }
 
}

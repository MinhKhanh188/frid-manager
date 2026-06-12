import { AfterContentInit, Component, ComponentRef, ContentChildren, Injector, Input, OnInit, QueryList, TemplateRef, ViewChild, ViewContainerRef } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { TabConfig } from './tab';

@Component({
  selector: 'app-common-tab',
  templateUrl: './common-tab.component.html',
  styleUrls: ['./common-tab.component.scss']
})
export class CommonTabComponent extends AppComponentBase implements OnInit {
  @Input() tabs: TabConfig[];
  selectedTab!: TabConfig;    // tab đang được chọn

  @ViewChild('tabContainer', { read: ViewContainerRef, static: true })
  tabContainer!: ViewContainerRef;

  selectedTabComponentRef: ComponentRef<any>;
  constructor(private injector: Injector) {
    super(injector);
  }
  ngOnInit(): void {
    this.selectedTab = this.tabs[0];
    this.loadSelectedTabComponent();
  }
  changeTab(event: any): void {
    const index = event.index;
    this.selectedTab = this.tabs[index];
    this.loadSelectedTabComponent();
  }
  loadSelectedTabComponent(): void {
    this.tabContainer.clear();
    if (this.selectedTab?.component) {
      const componentRef = this.tabContainer.createComponent(this.selectedTab.component);
      this.selectedTabComponentRef = componentRef;

      if (this.selectedTab.buttons?.some(x => x.type === 'excel')) {
        this.validateExcelFunctions(this.selectedTabComponentRef.instance);
      }
    }
  }
  private validateExcelFunctions(instance: any): void {
    const requiredMethods = [
      'exportToExcel',
      // 'onUploadExcelError',
      'uploadExcel',
      'urlSampleExcel'
    ];

    const missingMethods = requiredMethods.filter(method =>
      typeof instance[method] !== 'function' && typeof instance[method] !== 'string'
    );

    if (missingMethods.length > 0) {
      const componentName = instance.constructor.name;
      console.error(
        `[CommonTab] Component "${componentName}" is missing required methods: ${missingMethods.join(', ')}`
      );
    }
  }
}

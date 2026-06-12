import { AfterContentInit, Component, ComponentRef, ContentChildren, Injector, Input, OnInit, QueryList, TemplateRef, ViewChild, ViewContainerRef } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CommonTabComponent } from '../common-tab/common-tab.component';
import { TabConfig } from '../common-tab/tab';

@Component({
  selector: 'app-common-tab-with-button',
  templateUrl: './common-tab-with-button.component.html',
  styleUrls: ['./common-tab-with-button.component.css']
})
export class CommonTabWithButtonComponent extends AppComponentBase {
  @Input() tabs: TabConfig[];
  @ViewChild('commonTab') commonTab!: CommonTabComponent;
}

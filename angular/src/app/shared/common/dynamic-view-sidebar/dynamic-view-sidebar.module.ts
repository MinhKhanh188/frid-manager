import { CommonModule, DatePipe } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';

// PrimeNG Modules
import { ButtonModule } from 'primeng/button';
import { CalendarModule } from 'primeng/calendar';
import { DropdownModule } from 'primeng/dropdown';
import { ImageModule } from 'primeng/image';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { SidebarModule } from 'primeng/sidebar';
import { TabViewModule } from 'primeng/tabview';
import { DvsProxyComponent } from './dvs-proxy.component';
import { DynamicFieldDisplayComponent } from './dynamic-field-display.component';
import { DynamicInlineTabsComponent } from './dynamic-inline-tabs.component';
import { DynamicViewSidebarComponent } from './dynamic-view-sidebar.component';
import { DynamicFormSidebarModule } from '../dynamic-form-sidebar/dynamic-form-sidebar.module';

@NgModule({
  declarations: [DynamicViewSidebarComponent, DvsProxyComponent, DynamicFieldDisplayComponent, DynamicInlineTabsComponent],
  imports: [
    CommonModule,
    FormsModule,
    SidebarModule,
    ButtonModule,
    InputTextModule,
    InputTextareaModule,
    InputNumberModule,
    DropdownModule,
    CalendarModule,
    TabViewModule,
    ImageModule,
     DynamicFormSidebarModule,
         DynamicViewSidebarModule,

  ],
  providers: [DatePipe],
  exports: [DynamicViewSidebarComponent, DvsProxyComponent, DynamicFieldDisplayComponent],
})
export class DynamicViewSidebarModule {}

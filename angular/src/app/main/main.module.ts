import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AppCommonModule } from '@app/shared/common/app-common.module';

import { AutoCompleteModule } from 'primeng/autocomplete';
import { PaginatorModule } from 'primeng/paginator';
import { EditorModule } from 'primeng/editor';
import { InputMaskModule } from 'primeng/inputmask';
import { FileUploadModule } from 'primeng/fileupload';
import { TableModule } from 'primeng/table';
import { DropdownModule } from 'primeng/dropdown'; // ← added

import { UtilsModule } from '@shared/utils/utils.module';
import { CountoModule } from 'angular2-counto';
import { ModalModule } from 'ngx-bootstrap/modal';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { TooltipModule } from 'ngx-bootstrap/tooltip';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { PopoverModule } from 'ngx-bootstrap/popover';
import { MainRoutingModule } from './main-routing.module';
import { InputSwitchModule } from 'primeng/inputswitch';
import { ButtonModule } from 'primeng/button';
import { TabMenuModule } from 'primeng/tabmenu';
import { BsDatepickerConfig, BsDaterangepickerConfig, BsLocaleService } from 'ngx-bootstrap/datepicker';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgxBootstrapDatePickerConfigService } from 'assets/ngx-bootstrap/ngx-bootstrap-datepicker-config.service';
import { SubheaderModule } from '@app/shared/common/sub-header/subheader.module';
import { CalendarModule } from 'primeng/calendar';
import { MultiSelectModule } from 'primeng/multiselect';
import { CheckboxModule } from 'primeng/checkbox';
import { SelectButtonModule } from 'primeng/selectbutton';
import { DragDropModule } from 'primeng/dragdrop';
import { SidebarModule } from 'primeng/sidebar';

import { TabViewModule } from 'primeng/tabview';

import { RadioButtonModule } from 'primeng/radiobutton';

import { AdminSharedModule } from '@app/admin/shared/admin-shared.module';
import { TreeModule } from 'primeng/tree';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { BreadcrumbModule } from 'primeng/breadcrumb';
import { CardModule } from 'primeng/card';
import { ChartModule } from 'primeng/chart';
import { NgxChartsModule } from '@swimlane/ngx-charts';

// Batch Management Components
import { BatchListComponent } from './old/batch-list/batch-list.component';
import { BatchDetailComponent } from './old/batch-list/batch-detail.component';

// Stock Import Components
import { StockImportComponent } from './stock-import/stock-import.component';
import { StockImportDetailComponent } from './stock-import/stock-import-detail.component';

// Inventory Management Components
import { InventoryDashboardComponent } from './old/inventory-dashboard/inventory-dashboard.component';
import { CardLookupWarehouseComponent } from './old/card-lookup-warehouse/card-lookup-warehouse.component';

// Distribution & Recall Components
import { DistributionOrderListComponent } from './old/distribution-order-list/distribution-order-list.component';
import { DistributionOrderDetailComponent } from './old/distribution-order-detail/distribution-order-detail.component';
import { RecallOrderListComponent } from './old/recall-order-list/recall-order-list.component';
import { RecallOrderDetailComponent } from './old/recall-order-detail/recall-order-detail.component';
import { CardLookupAgencyComponent } from './old/card-lookup-agency/card-lookup-agency.component';

// Lifecycle Monitor Components
import { LifecycleMonitorComponent } from './old/lifecycle-monitor/lifecycle-monitor.component';
import { LifecycleStatisticsComponent } from './old/lifecycle-statistics/lifecycle-statistics.component';

// Reports Components
import { InventoryReportComponent } from './old/inventory-report/inventory-report.component';
import { DistributionReportComponent } from './old/distribution-report/distribution-report.component';

// Master Reference Data Components
import { OrganizationManagementComponent } from './old/organization-management/organization-management.component';
import { CreateOrEditOrganizationModalComponent } from './old/organization-management/create-or-edit-organization-modal.component';
import { StaffManagementComponent } from './old/staff-management/staff-management.component';
import { CreateOrEditStaffModalComponent } from './old/staff-management/create-or-edit-staff-modal.component';
import { DomainValueManagementComponent } from './old/domain-value-management/domain-value-management.component';
import { CreateOrEditDomainValueModalComponent } from './old/domain-value-management/create-or-edit-domain-value-modal.component';

NgxBootstrapDatePickerConfigService.registerNgxBootstrapDatePickerLocales();

@NgModule({
  imports: [
    CardModule,
    ChartModule,
    NgxChartsModule,
    FileUploadModule,
    AutoCompleteModule,
    PaginatorModule,
    EditorModule,
    InputMaskModule,
    TableModule,
    DropdownModule, // ← added
    CommonModule,
    FormsModule,
    ModalModule,
    TabsModule,
    TooltipModule,
    AppCommonModule,
    UtilsModule,
    MainRoutingModule,
    CountoModule,
    BsDatepickerModule.forRoot(),
    BsDropdownModule.forRoot(),
    PopoverModule.forRoot(),
    SubheaderModule,
    TabViewModule,
    BsDatepickerModule.forRoot(),
    BsDropdownModule.forRoot(),
    PopoverModule.forRoot(),
    SidebarModule,
    FileUploadModule,
    CalendarModule,
    MultiSelectModule,
    CheckboxModule,
    SelectButtonModule,
    DragDropModule,
    SubheaderModule,
    InputSwitchModule,
    ButtonModule,
    TabMenuModule,
    RadioButtonModule,
    AdminSharedModule,
    TreeModule,
    NgxSliderModule,
    BreadcrumbModule,
  ],
  declarations: [
    BatchListComponent,
    BatchDetailComponent,
    StockImportComponent,
    StockImportDetailComponent,
    InventoryDashboardComponent,
    CardLookupWarehouseComponent,
    DistributionOrderListComponent,
    DistributionOrderDetailComponent,
    RecallOrderListComponent,
    RecallOrderDetailComponent,
    CardLookupAgencyComponent,
    LifecycleMonitorComponent,
    LifecycleStatisticsComponent,
    InventoryReportComponent,
    DistributionReportComponent,
    OrganizationManagementComponent,
    CreateOrEditOrganizationModalComponent,
    StaffManagementComponent,
    CreateOrEditStaffModalComponent,
    DomainValueManagementComponent,
    CreateOrEditDomainValueModalComponent,
  ],
  providers: [
    {
      provide: BsDatepickerConfig,
      useFactory: NgxBootstrapDatePickerConfigService.getDatepickerConfig,
    },
    {
      provide: BsDaterangepickerConfig,
      useFactory: NgxBootstrapDatePickerConfigService.getDaterangepickerConfig,
    },
    {
      provide: BsLocaleService,
      useFactory: NgxBootstrapDatePickerConfigService.getDatepickerLocale,
    },
  ],
})
export class MainModule {}

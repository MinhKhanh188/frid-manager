import { CommonModule } from '@angular/common';
import { ModuleWithProviders, NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AppLocalizationService } from '@app/shared/common/localization/app-localization.service';
import { AppNavigationService } from '@app/shared/layout/nav/app-navigation.service';
import { AppBsModalModule } from '@shared/common/appBsModal/app-bs-modal.module';
import { ITSCommonModule } from '@shared/common/common.module';
import { UtilsModule } from '@shared/utils/utils.module';
import { CountoModule } from 'angular2-counto';
import { NgxBootstrapDatePickerConfigService } from 'assets/ngx-bootstrap/ngx-bootstrap-datepicker-config.service';
import { BsDatepickerConfig, BsDatepickerModule, BsDaterangepickerConfig, BsLocaleService } from 'ngx-bootstrap/datepicker';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { ModalModule } from 'ngx-bootstrap/modal';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { TooltipModule } from 'ngx-bootstrap/tooltip';
import { PerfectScrollbarModule } from 'ngx-perfect-scrollbar';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { CalendarModule } from 'primeng/calendar';
import { CheckboxModule } from 'primeng/checkbox';
import { ChipModule } from 'primeng/chip';
import { FileUploadModule } from 'primeng/fileupload';
import { PaginatorModule } from 'primeng/paginator';
import { TableModule } from 'primeng/table';
import { TabViewModule } from 'primeng/tabview';
import { MultiSelectModule } from 'primeng/multiselect';
import { AppAuthService } from './auth/app-auth.service';
import { AppRouteGuard } from './auth/auth-route-guard';
import { CommonTabWithButtonComponent } from './common-tab-with-button/common-tab-with-button.component';
import { CommonTabComponent } from './common-tab/common-tab.component';
import { CommonTableComponent } from './common-table/common-table.component';
import { EntityChangeDetailModalComponent } from './entityHistory/entity-change-detail-modal.component';
import { EntityTypeHistoryModalComponent } from './entityHistory/entity-type-history-modal.component';
import { CheckboxInputTypeComponent } from './input-types/checkbox-input-type/checkbox-input-type.component';
import { ComboboxInputTypeComponent } from './input-types/combobox-input-type/combobox-input-type.component';
import { MultipleSelectComboboxInputTypeComponent } from './input-types/multiple-select-combobox-input-type/multiple-select-combobox-input-type.component';
import { SingleLineStringInputTypeComponent } from './input-types/single-line-string-input-type/single-line-string-input-type.component';
import { KeyValueListManagerComponent } from './key-value-list-manager/key-value-list-manager.component';
import { CommonLookupModalComponent } from './lookup/common-lookup-modal.component';
import { PasswordInputWithShowButtonComponent } from './password-input-with-show-button/password-input-with-show-button.component';
import { SubheaderModule } from './sub-header/subheader.module';
import { TableFilterComponent } from './table-filter/table-filter.component';
import { DatePickerInitialValueSetterDirective } from './timing/date-picker-initial-value.directive';
import { DateRangePickerInitialValueSetterDirective } from './timing/date-range-picker-initial-value.directive';
import { DateTimeService } from './timing/date-time.service';
import { TimeZoneComboComponent } from './timing/timezone-combo.component';
import { TopButtonComponent } from './top-button/top-button.component';
import { UploadFileCommonComponent } from './upload-file-common/upload-file-common.component';
import { UploadFileComponent } from './upload-file/upload-file.component';
import { DialogModule } from 'primeng/dialog';
import { DialogService, DynamicDialogModule } from 'primeng/dynamicdialog';
import { ShowErrorCameraComponent } from './show-error-camera/show-error-camera.component';
import { VideoStreamComponent } from './video-stream/video-stream.component';
import { CustomToastComponent } from './custom-toast/custom-toast.component';
import { ToastrModule } from '@node_modules/ngx-toastr';
import { TreeModule } from 'primeng/tree';
import { PropertiesSelectComponent } from './properties-select/properties-select.component';
import { TimeFilterComponent } from './time-filter/time-filter.component';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ModalModule.forRoot(),
    UtilsModule,
    ITSCommonModule,
    TableModule,
    PaginatorModule,
    TabsModule.forRoot(),
    BsDropdownModule.forRoot(),
    BsDatepickerModule.forRoot(),
    PerfectScrollbarModule,
    CountoModule,
    AppBsModalModule,
    AutoCompleteModule,
    TooltipModule,
    FileUploadModule,
    ChipModule,
    SubheaderModule,
    TabViewModule,
    CheckboxModule,
    CalendarModule,
    MultiSelectModule,
    DialogModule,
    DynamicDialogModule,
    ToastrModule.forRoot({
      toastComponent: CustomToastComponent,
      enableHtml: true,
      positionClass: 'toast-bottom-right',
      timeOut: 10000,
    }),
    TreeModule,
  ],
  declarations: [
    TimeZoneComboComponent,
    CommonLookupModalComponent,
    EntityTypeHistoryModalComponent,
    EntityChangeDetailModalComponent,
    DateRangePickerInitialValueSetterDirective,
    DatePickerInitialValueSetterDirective,
    SingleLineStringInputTypeComponent,
    ComboboxInputTypeComponent,
    CheckboxInputTypeComponent,
    MultipleSelectComboboxInputTypeComponent,
    PasswordInputWithShowButtonComponent,
    KeyValueListManagerComponent,
    CommonTableComponent,
    UploadFileComponent,
    CommonTabComponent,
    TopButtonComponent,
    CommonTabWithButtonComponent,
    TableFilterComponent,
    UploadFileCommonComponent,
    ShowErrorCameraComponent,
    VideoStreamComponent,
    CustomToastComponent,
    PropertiesSelectComponent,
    TimeFilterComponent
  ],
  exports: [
    TimeZoneComboComponent,
    CommonLookupModalComponent,
    EntityTypeHistoryModalComponent,
    EntityChangeDetailModalComponent,
    DateRangePickerInitialValueSetterDirective,
    DatePickerInitialValueSetterDirective,
    PasswordInputWithShowButtonComponent,
    KeyValueListManagerComponent,
    CommonTableComponent,
    UploadFileComponent,
    CommonTabComponent,
    CommonTabWithButtonComponent,
    TableFilterComponent,
    UploadFileCommonComponent,
    DialogModule,
    DynamicDialogModule,
    ShowErrorCameraComponent,
    VideoStreamComponent,
    CustomToastComponent,
    PropertiesSelectComponent,
    TimeFilterComponent
  ],
  providers: [
    DateTimeService,
    AppLocalizationService,
    AppNavigationService,
    { provide: BsDatepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerConfig },
    { provide: BsDaterangepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDaterangepickerConfig },
    { provide: BsLocaleService, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerLocale },
    DialogService,
  ],
})
export class AppCommonModule {
  static forRoot(): ModuleWithProviders<AppCommonModule> {
    return {
      ngModule: AppCommonModule,
      providers: [AppAuthService, AppRouteGuard],
    };
  }
}

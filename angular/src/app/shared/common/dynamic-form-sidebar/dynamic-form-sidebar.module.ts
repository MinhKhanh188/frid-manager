import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';

// PrimeNG Modules
import { ButtonModule } from 'primeng/button';
import { CalendarModule } from 'primeng/calendar';
import { DropdownModule } from 'primeng/dropdown';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { MultiSelectModule } from 'primeng/multiselect';
import { SidebarModule } from 'primeng/sidebar';
import { TabViewModule } from 'primeng/tabview';

import { UtilsModule } from '@shared/utils/utils.module';
import { ImageModule } from 'primeng/image';
import { RadioButtonModule } from 'primeng/radiobutton';
import { CalendarInputDirective } from '../contants/date-input.directive';
import { UploadFileModule } from '../upload-file/upload-file.module';
import { DynamicFormSidebarComponent } from './dynamic-form-sidebar.component';

@NgModule({
  declarations: [DynamicFormSidebarComponent, CalendarInputDirective],
  imports: [
    CommonModule,
    FormsModule,
    SidebarModule,
    ButtonModule,
    InputTextModule,
    InputTextareaModule,
    InputNumberModule,
    DropdownModule,
    MultiSelectModule,
    RadioButtonModule,
    CalendarModule,
    TabViewModule,
    UploadFileModule,
    ImageModule,
    UtilsModule,
  ],
  providers: [CalendarInputDirective],
  exports: [DynamicFormSidebarComponent],
})
export class DynamicFormSidebarModule {}

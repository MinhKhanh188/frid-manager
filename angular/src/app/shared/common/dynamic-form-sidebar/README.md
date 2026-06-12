# Dynamic Form Sidebar Component

Một component tái sử dụng cho việc tạo form động sử dụng PrimeNG Sidebar với giao diện đẹp mắt.

## Cài đặt

### 1. Import Module

Thêm `DynamicFormSidebarModule` vào module của bạn:

```typescript
import { DynamicFormSidebarModule } from '@app/shared/common/dynamic-form-sidebar/dynamic-form-sidebar.module';

@NgModule({
  imports: [
    // ... other imports
    DynamicFormSidebarModule,
  ],
  // ...
})
export class YourModule {}
```

### 2. Sử dụng Component

#### Trong Template:

```html
<dynamic-form-sidebar
  [config]="formConfig"
  [visible]="isVisible"
  [saving]="isSaving"
  position="right"
  (visibleChange)="onVisibilityChange($event)"
  (onSave)="onSave($event)"
  (onCancel)="onCancel()"
>
</dynamic-form-sidebar>
```

#### Trong TypeScript:

```typescript
import { DynamicFormConfig, FormFieldConfig } from '@app/shared/common/dynamic-form-sidebar/dynamic-form-sidebar.component';

export class YourComponent {
  formConfig: DynamicFormConfig;
  isVisible = false;
  isSaving = false;

  ngOnInit() {
    this.initializeForm();
  }

  private initializeForm() {
    const fields: FormFieldConfig[] = [
      {
        key: 'name',
        label: 'Tên',
        type: 'text',
        required: true,
        placeholder: 'Nhập tên',
        validation: {
          minLength: 2,
          maxLength: 50,
        },
      },
      {
        key: 'email',
        label: 'Email',
        type: 'email',
        required: true,
        placeholder: 'Nhập email',
      },
      {
        key: 'age',
        label: 'Tuổi',
        type: 'number',
        validation: {
          min: 18,
          max: 65,
        },
      },
      {
        key: 'description',
        label: 'Mô tả',
        type: 'textarea',
        placeholder: 'Nhập mô tả',
      },
      {
        key: 'status',
        label: 'Trạng thái',
        type: 'checkbox',
      },
      {
        key: 'category',
        label: 'Danh mục',
        type: 'select',
        options: [
          { value: 1, label: 'Danh mục 1' },
          { value: 2, label: 'Danh mục 2' },
        ],
      },
      {
        key: 'birthDate',
        label: 'Ngày sinh',
        type: 'date',
      },
    ];

    this.formConfig = {
      title: 'Tạo mới',
      editTitle: 'Chỉnh sửa',
      fields: fields,
      isEdit: false,
    };
  }

  showForm(editData?: any) {
    if (editData) {
      this.formConfig.isEdit = true;
      this.formConfig.data = editData;
    } else {
      this.formConfig.isEdit = false;
      this.formConfig.data = {};
    }
    this.isVisible = true;
  }

  onSave(formData: any) {
    this.isSaving = true;
    // Xử lý lưu dữ liệu

    // Giả lập API call
    setTimeout(() => {
      this.isSaving = false;
      this.isVisible = false;
    }, 2000);
  }

  onCancel() {
    this.isVisible = false;
  }

  onVisibilityChange(visible: boolean) {
    this.isVisible = visible;
  }
}
```

## Cấu hình Field Types

### Text Input

```typescript
{
  key: 'fieldName',
  label: 'Label',
  type: 'text',
  required: true,
  placeholder: 'Placeholder text',
  validation: {
    minLength: 2,
    maxLength: 50,
    pattern: '^[a-zA-Z]+$'
  },
  description: 'Field description'
}
```

### Number Input

```typescript
{
  key: 'age',
  label: 'Age',
  type: 'number',
  validation: {
    min: 18,
    max: 65
  }
}
```

### Email Input

```typescript
{
  key: 'email',
  label: 'Email',
  type: 'email',
  required: true
}
```

### Textarea

```typescript
{
  key: 'description',
  label: 'Description',
  type: 'textarea',
  validation: {
    maxLength: 500
  }
}
```

### Select Dropdown

```typescript
{
  key: 'category',
  label: 'Category',
  type: 'select',
  options: [
    { value: 1, label: 'Option 1' },
    { value: 2, label: 'Option 2' }
  ]
}
```

### Date Input

```typescript
{
  key: 'birthDate',
  label: 'Birth Date',
  type: 'date'
}
```

### Checkbox

```typescript
{
  key: 'isActive',
  label: 'Active',
  type: 'checkbox'
}
```

## Props

### Inputs

- `config: DynamicFormConfig` - Cấu hình form
- `visible: boolean` - Hiển thị/ẩn sidebar
- `saving: boolean` - Trạng thái đang lưu
- `position: 'left' | 'right' | 'top' | 'bottom'` - Vị trí sidebar (mặc định: 'right')
- `styleClass: string` - CSS class tùy chỉnh

### Outputs

- `visibleChange: EventEmitter<boolean>` - Thay đổi trạng thái hiển thị
- `onSave: EventEmitter<any>` - Khi form được submit
- `onCancel: EventEmitter<void>` - Khi form bị hủy

## Validation

Component hỗ trợ các loại validation:

- `required` - Bắt buộc
- `minLength/maxLength` - Độ dài tối thiểu/tối đa
- `min/max` - Giá trị tối thiểu/tối đa (cho number)
- `pattern` - Regex pattern
- `email` - Validation email tự động

## Styling

Bạn có thể tùy chỉnh styling bằng cách override CSS classes:

```css
.dynamic-form-sidebar {
  width: 500px; /* Thay đổi độ rộng */
}

.dynamic-form-sidebar .p-sidebar-content {
  padding: 2rem; /* Thay đổi padding */
}
```

## Example với Department

Xem file `/examples/create-or-edit-department-sidebar.component.ts` để biết cách sử dụng với Department entity.

## Features

- ✅ Responsive design
- ✅ Validation tự động
- ✅ Multiple field types
- ✅ Loading states
- ✅ Error handling
- ✅ Customizable styling
- ✅ TypeScript support
- ✅ PrimeNG integration
- ✅ Accessibility support

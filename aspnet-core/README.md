# MEFOBASE - Hướng Dẫn Tích Hợp Chức Năng Mới

## 🔥 CẬP NHẬT: Nâng Cấp Lên .NET 9.0

Project MEFOBASE đã được nâng cấp lên .NET 9.0! Các thay đổi chính:

### ✅ Đã Hoàn Thành:
- **Target Framework**: Tất cả projects đã được cập nhật lên `net9.0`
- **Core.Shared**: Nâng cấp lên `netstandard2.1` 
- **Entity Framework Core**: Cập nhật lên phiên bản `9.0.0`
- **Docker Images**: Cập nhật base images lên .NET 9.0
- **NuGet Packages**: Cập nhật các packages Microsoft lên phiên bản tương thích

### 🚀 Yêu Cầu Hệ Thống:
- **.NET 9.0 SDK** (phiên bản 9.0.100 trở lên)
- **Visual Studio 2022 v17.8+** hoặc **VS Code** với C# extension
- **SQL Server 2019+** hoặc **SQL Server LocalDB**

### 📦 Cách Cài Đặt .NET 9:
1. Tải .NET 9.0 SDK từ: https://dotnet.microsoft.com/download/dotnet/9.0
2. Cài đặt và khởi động lại máy
3. Verify bằng lệnh: `dotnet --version`

### 🔧 Lệnh Build & Run:
```powershell
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run Web.Host
cd src\MEFOBASE.Web.Host
dotnet run

# Run tests
dotnet test
```

### 🐛 Troubleshooting .NET 9:
- **Lỗi package compatibility**: Chạy `dotnet clean` và `dotnet restore`
- **Migration issues**: Rebuild database với EF Core 9.0 tools
- **Docker build fails**: Ensure Docker Desktop supports .NET 9.0

---

## 📖 Tổng Quan

MEFOBASE là một ứng dụng dựa trên ASP.NET Zero Framework với Clean Architecture. Hướng dẫn này sẽ giúp bạn tích hợp một chức năng hoàn chỉnh từ A-Z một cách dễ dàng.

## 🏗️ Kiến Trúc Project

```
src/
├── MEFOBASE.Core/              # Domain Layer - Entities, Business Logic
├── MEFOBASE.Core.Shared/       # Shared Constants, Enums
├── MEFOBASE.Application/       # Application Services, DTOs
├── MEFOBASE.Application.Shared/# Interface của Application Services
├── MEFOBASE.EntityFrameworkCore/# Data Access Layer, DbContext
├── MEFOBASE.Web.Core/         # Web Infrastructure
├── MEFOBASE.Web.Host/         # API Controllers, Startup
└── MEFOBASE.Migrator/         # Database Migration Tool
```

## 🚀 Tích Hợp Chức Năng Mới - Hướng Dẫn Từng Bước

### Bước 1: Tạo Entity (Domain Model)

**Vị trí:** `src/MEFOBASE.Core/{ModuleName}/`

```csharp
// Ví dụ: src/MEFOBASE.Core/Products/Product.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace MEFOBASE.Products
{
    [Table("Products")]
    public class Product : FullAuditedEntity<long>
    {
        [Required]
        [StringLength(ProductConsts.MaxNameLength)]
        public virtual string Name { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxDescriptionLength)]
        public virtual string Description { get; set; }

        public virtual decimal Price { get; set; }

        public virtual bool IsActive { get; set; }
    }
}
```

### Bước 2: Tạo Constants

**Vị trí:** `src/MEFOBASE.Core.Shared/{ModuleName}/`

```csharp
// Ví dụ: src/MEFOBASE.Core.Shared/Products/ProductConsts.cs
namespace MEFOBASE.Products
{
    public class ProductConsts
    {
        public const int MaxNameLength = 255;
        public const int MinNameLength = 1;
        public const int MaxDescriptionLength = 1000;
        public const int MinDescriptionLength = 1;
    }
}
```

### Bước 3: Thêm Entity vào DbContext

**Vị trí:** `src/MEFOBASE.EntityFrameworkCore/EntityFrameworkCore/MEFOBASEDbContext.cs`

```csharp
public virtual DbSet<Product> Products { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Product>(b =>
    {
        b.ToTable(MEFOBASEConsts.DatabaseTablePrefix + "Products");
        b.ConfigureByConvention();
        b.Property(p => p.Name).HasMaxLength(ProductConsts.MaxNameLength);
        b.Property(p => p.Description).HasMaxLength(ProductConsts.MaxDescriptionLength);
    });
}
```

### Bước 4: Tạo DTOs

**Vị trí:** `src/MEFOBASE.Application.Shared/{ModuleName}/Dtos/`

```csharp
// CreateOrEditProductDto.cs
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Products.Dtos
{
    public class CreateOrEditProductDto
    {
        public long? Id { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxDescriptionLength)]
        public string Description { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
    }
}

// ProductDto.cs
using Abp.Application.Services.Dto;

namespace MEFOBASE.Products.Dtos
{
    public class ProductDto : FullAuditedEntityDto<long>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}

// GetAllProductsInput.cs
using Abp.Application.Services.Dto;

namespace MEFOBASE.Products.Dtos
{
    public class GetAllProductsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public string NameFilter { get; set; }
        public bool? IsActiveFilter { get; set; }
    }
}

// GetProductForViewDto.cs
namespace MEFOBASE.Products.Dtos
{
    public class GetProductForViewDto
    {
        public ProductDto Product { get; set; }
    }
}
```

### Bước 5: Tạo Application Service Interface

**Vị trí:** `src/MEFOBASE.Application.Shared/{ModuleName}/`

```csharp
// IProductsAppService.cs
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Products.Dtos;

namespace MEFOBASE.Products
{
    public interface IProductsAppService : IApplicationService
    {
        Task<PagedResultDto<GetProductForViewDto>> GetAll(GetAllProductsInput input);
        
        Task<GetProductForViewDto> GetProductForView(long id);
        
        Task<GetProductForEditOutput> GetProductForEdit(EntityDto<long> input);
        
        Task CreateOrEdit(CreateOrEditProductDto input);
        
        Task Delete(EntityDto<long> input);
    }
}
```

### Bước 6: Implement Application Service

**Vị trí:** `src/MEFOBASE.Application/{ModuleName}/`

```csharp
// ProductsAppService.cs
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using MEFOBASE.Authorization;
using MEFOBASE.Products.Dtos;

namespace MEFOBASE.Products
{
    [AbpAuthorize(AppPermissions.Pages_Products)]
    public class ProductsAppService : MEFOBASEAppServiceBase, IProductsAppService
    {
        private readonly IRepository<Product, long> _productRepository;

        public ProductsAppService(IRepository<Product, long> productRepository)
        {
            _productRepository = productRepository;
        }

        public virtual async Task<PagedResultDto<GetProductForViewDto>> GetAll(GetAllProductsInput input)
        {
            var filteredProducts = _productRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name.Contains(input.NameFilter))
                .WhereIf(input.IsActiveFilter.HasValue, e => e.IsActive == input.IsActiveFilter);

            var pagedAndFilteredProducts = filteredProducts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var products = from o in pagedAndFilteredProducts
                          select new GetProductForViewDto()
                          {
                              Product = ObjectMapper.Map<ProductDto>(o)
                          };

            var totalCount = await filteredProducts.CountAsync();

            return new PagedResultDto<GetProductForViewDto>(
                totalCount,
                await products.ToListAsync()
            );
        }

        public virtual async Task<GetProductForViewDto> GetProductForView(long id)
        {
            var product = await _productRepository.GetAsync(id);

            var output = new GetProductForViewDto { Product = ObjectMapper.Map<ProductDto>(product) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Products_Edit)]
        public virtual async Task<GetProductForEditOutput> GetProductForEdit(EntityDto<long> input)
        {
            var product = await _productRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetProductForEditOutput
            {
                Product = ObjectMapper.Map<CreateOrEditProductDto>(product)
            };

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditProductDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Products_Create)]
        protected virtual async Task Create(CreateOrEditProductDto input)
        {
            var product = ObjectMapper.Map<Product>(input);

            await _productRepository.InsertAsync(product);
        }

        [AbpAuthorize(AppPermissions.Pages_Products_Edit)]
        protected virtual async Task Update(CreateOrEditProductDto input)
        {
            var product = await _productRepository.FirstOrDefaultAsync((long)input.Id);
            ObjectMapper.Map(input, product);
        }

        [AbpAuthorize(AppPermissions.Pages_Products_Delete)]
        public virtual async Task Delete(EntityDto<long> input)
        {
            await _productRepository.DeleteAsync(input.Id);
        }
    }
}
```

### Bước 7: Thêm Permissions

**Vị trí:** `src/MEFOBASE.Core/Authorization/AppPermissions.cs`

```csharp
// Thêm vào class AppPermissions
public const string Pages_Products = "Pages.Products";
public const string Pages_Products_Create = "Pages.Products.Create";
public const string Pages_Products_Edit = "Pages.Products.Edit";
public const string Pages_Products_Delete = "Pages.Products.Delete";
```

**Vị trí:** `src/MEFOBASE.Core/Authorization/AppAuthorizationProvider.cs`

```csharp
// Thêm vào method SetPermissions
var products = administration.CreateChildPermission(AppPermissions.Pages_Products, L("Products"));
products.CreateChildPermission(AppPermissions.Pages_Products_Create, L("CreateNewProduct"));
products.CreateChildPermission(AppPermissions.Pages_Products_Edit, L("EditProduct"));
products.CreateChildPermission(AppPermissions.Pages_Products_Delete, L("DeleteProduct"));
```

### Bước 8: Thêm Localization

**Vị trí:** `src/MEFOBASE.Core/Localization/MEFOBASE/MEFOBASE.xml`

```xml
<text name="Products">Products</text>
<text name="CreateNewProduct">Create new product</text>
<text name="EditProduct">Edit product</text>
<text name="DeleteProduct">Delete product</text>
<text name="ProductName">Product name</text>
<text name="Description">Description</text>
<text name="Price">Price</text>
<text name="IsActive">Is active</text>
```

### Bước 9: Thêm Object Mapping

**Vị trí:** `src/MEFOBASE.Application/CustomDtoMapper.cs`

```csharp
// Thêm vào method CreateMappings
configuration.CreateMap<CreateOrEditProductDto, Product>().ReverseMap();
configuration.CreateMap<ProductDto, Product>().ReverseMap();
```

### Bước 10: Tạo API Controller

**Vị trí:** `src/MEFOBASE.Web.Core/Controllers/{ModuleName}Controller.cs`

```csharp
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using MEFOBASE.Authorization;
using MEFOBASE.Products;
using MEFOBASE.Products.Dtos;
using Abp.Application.Services.Dto;

namespace MEFOBASE.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    [AbpMvcAuthorize(AppPermissions.Pages_Products)]
    public class ProductsController : MEFOBASEControllerBase
    {
        private readonly IProductsAppService _productsAppService;

        public ProductsController(IProductsAppService productsAppService)
        {
            _productsAppService = productsAppService;
        }

        [HttpGet]
        public async Task<PagedResultDto<GetProductForViewDto>> GetAll(GetAllProductsInput input)
        {
            return await _productsAppService.GetAll(input);
        }

        [HttpGet]
        public async Task<GetProductForViewDto> GetProductForView(long id)
        {
            return await _productsAppService.GetProductForView(id);
        }

        [HttpGet]
        public async Task<GetProductForEditOutput> GetProductForEdit(long id)
        {
            return await _productsAppService.GetProductForEdit(new EntityDto<long> { Id = id });
        }

        [HttpPost]
        public async Task CreateOrEdit([FromBody] CreateOrEditProductDto input)
        {
            await _productsAppService.CreateOrEdit(input);
        }

        [HttpDelete]
        public async Task Delete(long id)
        {
            await _productsAppService.Delete(new EntityDto<long> { Id = id });
        }
    }
}
```

### Bước 11: Tạo Database Migration

```powershell
# Mở Package Manager Console và chạy
Add-Migration "Added_Product_Entity"
Update-Database
```

## ✅ Checklist Hoàn Thành

- [ ] ✅ Entity được tạo trong Core layer
- [ ] ✅ Constants được định nghĩa trong Core.Shared
- [ ] ✅ DbContext được cập nhật
- [ ] ✅ DTOs được tạo đầy đủ
- [ ] ✅ Interface Application Service được định nghĩa
- [ ] ✅ Application Service được implement
- [ ] ✅ Permissions được thêm
- [ ] ✅ Localization được cập nhật
- [ ] ✅ Object mapping được cấu hình
- [ ] ✅ API Controller được tạo
- [ ] ✅ Database migration được tạo và chạy

## 🛠️ Debug và Test

### Test API bằng Swagger
1. Chạy project: `dotnet run`
2. Truy cập: `https://localhost:44301/swagger`
3. Test các endpoint đã tạo

### Test bằng Postman
```json
POST https://localhost:44301/api/Products/CreateOrEdit
{
    "name": "iPhone 15",
    "description": "Latest iPhone model",
    "price": 999.99,
    "isActive": true
}
```

## 📚 Tài Liệu Tham Khảo

- [ASP.NET Zero Documentation](https://www.aspnetzero.com/Documents/Development-Guide-Core)
- [ABP Framework](https://aspnetboilerplate.com/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## 💡 Tips cho Junior Developer

1. **Luôn follow naming convention**: PascalCase cho class/property, camelCase cho variable
2. **Sử dụng async/await** cho tất cả database operations
3. **Implement permission checking** cho mọi action
4. **Test thoroughly** trước khi commit code
5. **Add logging** cho các business logic quan trọng
6. **Handle exceptions** properly với try-catch và user-friendly messages

## 🔍 Troubleshooting

### Lỗi thường gặp:

**1. Migration Error:**
```
The entity type 'Product' requires a primary key
```
**Fix:** Thêm `[Key]` attribute hoặc inherit từ Entity<T>

**2. Permission Denied:**
```
Abp.Authorization.AbpAuthorizationException
```
**Fix:** Kiểm tra permission được define và assign cho user/role

**3. Mapping Error:**
```
Missing map from Product to ProductDto
```
**Fix:** Thêm mapping configuration trong CustomDtoMapper.cs
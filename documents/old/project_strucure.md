# Project Structure — frid-manager

```
frid-manager/
├── .gitignore
├── README.md
├── feature_proposal.md
├── project_strucure.md
│
├── angular/                                        # Angular Frontend (ABP AspNetZero)
│   ├── angular.json
│   ├── package.json
│   ├── yarn.lock
│   ├── tsconfig.json
│   ├── bundles.json
│   ├── gulpfile.js
│   ├── karma.conf.js
│   ├── proxy.conf.json
│   ├── web.config
│   ├── Dockerfile
│   ├── ITS.AngularUI.sln
│   ├── nswag/                                      # NSwag API client generation config
│   ├── e2e/                                        # End-to-end tests (Protractor)
│   └── src/
│       ├── index.html
│       ├── main.ts
│       ├── polyfills.ts
│       ├── styles.css
│       ├── root.module.ts
│       ├── root.component.ts
│       ├── root-routing.module.ts
│       ├── AppPreBootstrap.ts
│       ├── environments/                           # environment.ts / environment.prod.ts
│       ├── assets/                                 # Static assets (images, i18n, etc.)
│       ├── account/                                # Login, register, password reset pages
│       ├── shared/                                 # Cross-cutting concerns
│       │   ├── AppConsts.ts
│       │   ├── AppEnums.ts
│       │   ├── locale-mapping.service.ts
│       │   ├── animations/
│       │   ├── common/                             # Shared components & directives
│       │   ├── constants/
│       │   ├── helpers/
│       │   ├── multi-tenancy/
│       │   ├── service-proxies/                    # Auto-generated API client proxies (NSwag)
│       │   ├── services/                           # Shared Angular services
│       │   └── utils/
│       └── app/
│           ├── app.module.ts
│           ├── app.component.ts
│           ├── app-routing.module.ts
│           ├── shared/                             # App-level shared components & utilities
│           │   ├── app-shared.module.ts
│           │   ├── core.less
│           │   ├── ngx-spinner-text.service.ts
│           │   ├── common/                         # Reusable UI components & directives
│           │   │   ├── app-common.module.ts
│           │   │   ├── auth/
│           │   │   ├── common-tab/
│           │   │   ├── common-tab-with-button/
│           │   │   ├── common-table/
│           │   │   ├── contants/
│           │   │   ├── custom-toast/
│           │   │   ├── customizable-dashboard/
│           │   │   ├── dynamic-entity-property-manager/
│           │   │   ├── dynamic-form-sidebar/
│           │   │   ├── dynamic-view-sidebar/
│           │   │   ├── entityHistory/
│           │   │   ├── input-types/
│           │   │   ├── key-value-list-manager/
│           │   │   ├── localization/
│           │   │   ├── lookup/
│           │   │   ├── password-input-with-show-button/
│           │   │   ├── properties-select/
│           │   │   ├── session-timeout/
│           │   │   ├── show-error-camera/
│           │   │   ├── sub-header/
│           │   │   ├── table-filter/
│           │   │   ├── time-filter/
│           │   │   ├── timeliner/
│           │   │   ├── timing/
│           │   │   ├── top-button/
│           │   │   ├── upload-file/
│           │   │   ├── upload-file-common/
│           │   │   └── video-stream/
│           │   ├── layout/                         # App shell layout components
│           │   │   ├── layout.less
│           │   │   ├── footer.component.ts
│           │   │   ├── scroll-top.component.ts
│           │   │   ├── link-account-modal.component.ts
│           │   │   ├── linked-accounts-modal.component.ts
│           │   │   ├── create-new-user-delegation-modal.component.ts
│           │   │   ├── user-delegations-modal.component.ts
│           │   │   ├── linked-account.service.ts
│           │   │   ├── chat/
│           │   │   ├── nav/
│           │   │   ├── notifications/
│           │   │   ├── profile/
│           │   │   ├── theme-selection/
│           │   │   ├── themes/
│           │   │   ├── toggle-dark-mode/
│           │   │   └── topbar/
│           │   ├── services/                       # App-level Angular services
│           │   │   └── signalr.service.ts
│           │   └── ultil/                          # Utility helpers
│           │       ├── notification.service.ts
│           │       └── util.service.ts
│           ├── admin/                              # Administration module
│           │   ├── admin.module.ts
│           │   ├── admin-routing.module.ts
│           │   ├── audit-logs/
│           │   ├── dashboard/
│           │   ├── demo-ui-components/
│           │   ├── dynamic-properties/
│           │   ├── editions/
│           │   ├── install/
│           │   ├── languages/
│           │   ├── login-attempts/
│           │   ├── maintenance/
│           │   ├── mass-notifications/
│           │   ├── organization-units/
│           │   ├── roles/
│           │   ├── settings/
│           │   ├── subscription-management/
│           │   ├── tenants/
│           │   ├── ui-customization/
│           │   ├── users/
│           │   └── webhook-subscription/
│           └── main/                               # Business feature module (RFID Management)
│               ├── main.module.ts
│               ├── main-routing.module.ts
│               ├── stock-import/                   # Phân hệ 1 — Import batch (nhập kho) screen
│               │   ├── stock-import.component.ts
│               │   ├── stock-import.component.html
│               │   ├── stock-import.component.css
│               │   ├── stock-import-detail.component.ts
│               │   ├── stock-import-detail.component.html
│               │   └── stock-import-detail.component.css
│               └── old/                            # Subfolders relocated/nested under old/
│                   ├── dashboard/
│                   ├── configuration/
│                   ├── batch-list/                     # Phân hệ 1 — Batch list & batch details screen
│                   │   ├── batch-list.component.ts
│                   │   ├── batch-list.component.html
│                   │   ├── batch-list.component.css
│                   │   ├── batch-detail.component.ts
│                   │   ├── batch-detail.component.html
│                   │   └── batch-detail.component.css
│                   ├── inventory-dashboard/            # Phân hệ 2 — Inventory dashboard screen
│                   │   ├── inventory-dashboard.component.ts
│                   │   ├── inventory-dashboard.component.html
│                   │   └── inventory-dashboard.component.css
│                   ├── card-lookup-warehouse/          # Phân hệ 2 — Warehouse card lookup screen
│                   │   ├── card-lookup-warehouse.component.ts
│                   │   ├── card-lookup-warehouse.component.html
│                   │   └── card-lookup-warehouse.component.css
│                   ├── distribution-order-list/        # Phân hệ 3 — Distribution orders screen
│                   │   ├── distribution-order-list.component.ts
│                   │   ├── distribution-order-list.component.html
│                   │   └── distribution-order-list.component.css
│                   ├── distribution-order-detail/      # Phân hệ 3 — Distribution order details screen
│                   │   ├── distribution-order-detail.component.ts
│                   │   ├── distribution-order-detail.component.html
│                   │   └── distribution-order-detail.component.css
│                   ├── recall-order-list/              # Phân hệ 3 — Recall orders screen
│                   │   ├── recall-order-list.component.ts
│                   │   ├── recall-order-list.component.html
│                   │   └── recall-order-list.component.css
│                   ├── recall-order-detail/            # Phân hệ 3 — Recall order details screen
│                   │   ├── recall-order-detail.component.ts
│                   │   ├── recall-order-detail.component.html
│                   │   └── recall-order-detail.component.css
│                   ├── card-lookup-agency/             # Phân hệ 3 — Agency card lookup screen
│                   │   ├── card-lookup-agency.component.ts
│                   │   ├── card-lookup-agency.component.html
│                   │   └── card-lookup-agency.component.css
│                   ├── lifecycle-monitor/              # Phân hệ 4 — Card lifecycle monitor screen
│                   │   ├── lifecycle-monitor.component.ts
│                   │   ├── lifecycle-monitor.component.html
│                   │   └── lifecycle-monitor.component.css
│                   ├── lifecycle-statistics/           # Phân hệ 4 — Card lifecycle statistics screen
│                   │   ├── lifecycle-statistics.component.ts
│                   │   ├── lifecycle-statistics.component.html
│                   │   └── lifecycle-statistics.component.css
│                   ├── inventory-report/               # Phân hệ 5 — Inventory reports screen
│                   │   ├── inventory-report.component.ts
│                   │   ├── inventory-report.component.html
│                   │   └── inventory-report.component.css
│                   ├── distribution-report/            # Phân hệ 5 — Distribution reports screen
│                   │   ├── distribution-report.component.ts
│                   │   ├── distribution-report.component.html
│                   │   └── distribution-report.component.css
│                   ├── organization-management/        # Phân hệ 6 — Organization master data screen
│                   │   ├── organization-management.component.ts
│                   │   ├── organization-management.component.html
│                   │   └── organization-management.component.css
│                   ├── domain-value-management/        # Phân hệ 6 — Domain lookup value master data screen
│                   │   ├── domain-value-management.component.ts
│                   │   ├── domain-value-management.component.html
│                   │   ├── domain-value-management.component.css
│                   │   ├── create-or-edit-domain-value-modal.component.ts
│                   │   └── create-or-edit-domain-value-modal.component.html
│                   └── staff-management/               # Phân hệ 6 — Staff master data screen
│                       ├── staff-management.component.ts
│                       ├── staff-management.component.html
│                       └── staff-management.component.css
│
└── aspnet-core/                                    # ASP.NET Core Backend (ABP AspNetZero)
    ├── MEFOBASE.Web.sln
    ├── common.props
    ├── Delete-BIN-OBJ-Folders.bat
    ├── docker/
    ├── build/
    ├── etc/
    ├── src/
    │   ├── MEFOBASE.Core.Shared/                   # [Layer 1] Shared kernel (netstandard2.0)
    │   │   └── MEFOBASECoreSharedModule.cs
    │   │
    │   ├── MEFOBASE.Core/                          # [Layer 2] Domain / Business Logic (net7.0)
    │   │   ├── MEFOBASECoreModule.cs
    │   │   ├── MEFOBASEServiceBase.cs
    │   │   ├── MEFOBASEDomainServiceBase.cs
    │   │   ├── AppVersionHelper.cs
    │   │   ├── AppFolders.cs
    │   │   ├── TimeSpanToStringJsonConverter.cs
    │   │   ├── Authentication/
    │   │   ├── Authorization/                      # Permissions, roles, users, LDAP
    │   │   │   ├── AppPermissions.cs
    │   │   │   ├── AppAuthorizationProvider.cs
    │   │   │   ├── PermissionChecker.cs
    │   │   │   ├── Delegation/
    │   │   │   ├── Impersonation/
    │   │   │   ├── Ldap/
    │   │   │   ├── Roles/
    │   │   │   └── Users/
    │   │   ├── Chat/
    │   │   ├── Common/
    │   │   ├── Configuration/
    │   │   ├── CustomInputTypes/
    │   │   ├── DashboardCustomization/
    │   │   ├── Debugging/
    │   │   ├── DynamicEntityProperties/
    │   │   ├── Editions/
    │   │   ├── EntityHistory/
    │   │   ├── Features/
    │   │   ├── Friendships/
    │   │   ├── Graphics/
    │   │   ├── Identity/
    │   │   ├── Infrastructure/
    │   │   │   └── Repositories/                  # Repository interfaces
    │   │   │       ├── IHaveTotalCount.cs          # Shared pagination result DTO
    │   │   │       └── IRfidRepositoryBase.cs      # [NEW] RFID repo contract + raw SQL hooks
    │   │   ├── Localization/
    │   │   ├── MasterData/                         # Domain entity: AdministrativeCategory
    │   │   │   └── AdministrativeCategory.cs
    │   │   ├── MultiTenancy/
    │   │   ├── Net/
    │   │   ├── Notifications/
    │   │   ├── Organizations/
    │   │   ├── RabbitMq/                           # Message broker (producer)
    │   │   │   ├── IRabbitProducer.cs
    │   │   │   └── RabbitProducer.cs
    │   │   ├── RfidOwner/                          # [NEW] RFID domain entities (CSDL_RFID / rfid_owner schema)
    │   │   │   ├── DomainValue.cs                  # Reference lookup table
    │   │   │   ├── Organization.cs                 # Provider & agency nodes
    │   │   │   ├── Staff.cs                        # Internal & external staff
    │   │   │   ├── GoodsGroup.cs                   # Card product group catalog
    │   │   │   ├── Goods.cs                        # Card product type catalog
    │   │   │   ├── ProviderSerialBatch.cs          # Production serial batch
    │   │   │   ├── ProviderSerialConfig.cs         # [NEW] Production serial format/prefix configuration
    │   │   │   ├── RfidCard.cs                     # Core RFID card record
    │   │   │   ├── CardEtagBinding.cs              # Card ↔ e-tag binding log
    │   │   │   ├── InventoryOrder.cs               # Inbound / distribution / recall orders
    │   │   │   ├── InventoryMovement.cs            # Physical movement transaction
    │   │   │   ├── InventoryMovementSerial.cs      # Per-serial movement detail
    │   │   │   ├── CardLifecycleLog.cs             # Full status-change audit trail
    │   │   │   └── InventoryBalance.cs             # Aggregated stock snapshot
    │   │   ├── Security/
    │   │   ├── SignalRCommon/
    │   │   ├── Storage/
    │   │   ├── Timing/
    │   │   ├── Url/
    │   │   ├── Web/
    │   │   └── Webhooks/
    │   │
    │   ├── MEFOBASE.Application.Shared/            # [Layer 3] Application contracts (netstandard2.0)
    │   │   ├── AppConsts.cs
    │   │   ├── MEFOBASEApplicationSharedModule.cs
    │   │   ├── Authorization/                      # Auth DTOs & interfaces
    │   │   ├── Auditing/
    │   │   ├── Caching/
    │   │   ├── Chat/
    │   │   ├── Common/
    │   │   ├── Configuration/
    │   │   ├── DemoUiComponents/
    │   │   ├── Dto/
    │   │   ├── DynamicEntityProperties/
    │   │   ├── DynamicEntityPropertyValues/
    │   │   ├── Editions/
    │   │   ├── Friendships/
    │   │   ├── Localization/
    │   │   ├── Logging/
    │   │   ├── MasterData/                         # Administrative category DTOs
    │   │   │   ├── AdministrativeCategoryDto.cs
    │   │   │   ├── CreateOrEditAdministrativeCategoryDto.cs
    │   │   │   ├── GetAdministrativeCategoryForEditOutput.cs
    │   │   │   └── GetAdministrativeCategoryForViewDto.cs
    │   │   ├── MultiTenancy/
    │   │   ├── Notifications/
    │   │   ├── Organizations/
    │   │   ├── Sessions/
    │   │   ├── Tenants/
    │   │   ├── Timing/
    │   │   ├── TransportManagement/                # Transport & aviation management contracts
    │   │   │   ├── IAircraftsAppService.cs
    │   │   │   ├── IVehicleRestrictedManagementsAppService.cs
    │   │   │   ├── IVehicleRestrictedManagementAreasAppService.cs
    │   │   │   ├── Aircrafts/
    │   │   │   ├── Dtos/
    │   │   │   └── VehicleRestrictedManagements/
    │   │   ├── UiCustomization/
    │   │   ├── VehicleControlManager/              # RFID vehicle control contracts
    │   │   │   ├── AirTransportPilots/
    │   │   │   └── CommercialPilots/
    │   │   ├── WebHooks/
    │   │   └── RfidOwner/                          # [NEW] RFID management contracts & DTOs
    │   │       ├── Batches/
    │   │       │   ├── Dto/
    │   │       │   │   ├── GetProviderSerialBatchesInput.cs
    │   │       │   │   ├── ImportBatchResultDto.cs
    │   │       │   │   ├── ProviderSerialConfigDto.cs
    │   │       │   │   └── ProviderSerialBatchListDto.cs
    │   │       │   └── IProviderSerialBatchesAppService.cs
    │   │       ├── Cards/
    │   │       │   └── Dto/
    │   │       │       ├── GetRfidCardsInput.cs
    │   │       │       └── RfidCardListDto.cs
    │   │       ├── Common/
    │   │       │   ├── Dto/
    │   │       │   │   └── RfidLookupDtos.cs
    │   │       │   └── IRfidCommonLookupAppService.cs
    │   │       ├── Distribution/
    │   │       │   ├── Dto/
    │   │       │   │   └── DistributionRecallDtos.cs
    │   │       │   └── IInboundDistributionAppService.cs
    │   │       ├── Inventory/
    │   │       │   ├── Dto/
    │   │       │   │   ├── GetInventoryBalancesInput.cs
    │   │       │   │   └── InventoryBalanceSummaryDto.cs
    │   │       │   └── IInventoryAppService.cs
    │   │       ├── Lifecycle/
    │   │       │   ├── Dto/
    │   │       │   │   ├── GetCardLifecycleTraceInputDto.cs
    │   │       │   │   ├── CardLifecycleTraceResultDto.cs
    │   │       │   │   ├── GetLifecycleStatisticsInputDto.cs
    │   │       │   │   └── LifecycleStatisticsResultDto.cs
    │   │       │   └── ILifecycleMonitorAppService.cs
    │   │       ├── MasterData/
    │   │       │   ├── Dto/
    │   │       │   │   ├── GetStaffsInput.cs
    │   │       │   │   ├── StaffListDto.cs
    │   │       │   │   ├── GetOrganizationsInput.cs
    │   │       │   │   ├── OrganizationListDto.cs
    │   │       │   │   ├── GetDomainValuesInput.cs
    │   │       │   │   └── DomainValueListDto.cs
    │   │       │   ├── IStaffAppService.cs
    │   │       │   ├── IOrganizationAppService.cs
    │   │       │   └── IDomainValueAppService.cs
    │   │       └── Reports/
    │   │           ├── Dto/
    │   │           │   ├── GetInventoryBalanceReportInput.cs
    │   │           │   └── InventoryBalanceReportDto.cs
    │   │           └── IReportAppService.cs
    │   │
    │   ├── MEFOBASE.Application/                   # [Layer 4] Application services (net7.0)
    │   │   ├── MEFOBASEApplicationModule.cs
    │   │   ├── MEFOBASEAppServiceBase.cs
    │   │   ├── CustomDtoMapper.cs
    │   │   ├── RfidOwner/                          # [NEW] RFID application services
    │   │   │   ├── Batches/
    │   │   │   │   └── ProviderSerialBatchesAppService.cs
    │   │   │   ├── Common/
    │   │   │   │   └── RfidCommonLookupAppService.cs
    │   │   │   ├── Distribution/
    │   │   │   │   └── InboundDistributionAppService.cs
    │   │   │   ├── Inventory/
    │   │   │   │   └── InventoryAppService.cs
    │   │   │   ├── Lifecycle/
    │   │   │   │   └── LifecycleMonitorAppService.cs
    │   │   │   ├── MasterData/
    │   │   │   │   ├── StaffAppService.cs
    │   │   │   │   ├── OrganizationAppService.cs
    │   │   │   │   └── DomainValueAppService.cs
    │   │   │   └── Reports/
    │   │   │       └── ReportAppService.cs
    │   │   ├── Auditing/
    │   │   ├── Authorization/
    │   │   ├── Caching/
    │   │   ├── Chat/
    │   │   ├── Common/
    │   │   ├── Configuration/
    │   │   ├── DashboardCustomization/
    │   │   ├── DataExporting/
    │   │   ├── DemoUiComponents/
    │   │   ├── DynamicEntityProperties/
    │   │   ├── Editions/
    │   │   ├── Friendships/
    │   │   ├── Gdpr/
    │   │   ├── HealthChecks/
    │   │   ├── IO/
    │   │   ├── Install/
    │   │   ├── Localization/
    │   │   ├── Logging/
    │   │   ├── MultiTenancy/
    │   │   ├── Notifications/
    │   │   ├── Organizations/
    │   │   ├── Security/
    │   │   ├── Sessions/
    │   │   ├── Tenants/
    │   │   ├── Timing/
    │   │   ├── UiCustomization/
    │   │   ├── Url/
    │   │   └── WebHooks/
    │   │
    │   ├── MEFOBASE.EntityFrameworkCore/           # [Layer 5] Data access / EF Core (net7.0)
    │   │   ├── Authorization/
    │   │   ├── EntityFrameworkCore/
    │   │   │   ├── MEFOBASEDbContext.cs            # Main DbContext (NBLC / "Default" conn)
    │   │   │   ├── MEFOBASEDbContextConfigurer.cs
    │   │   │   ├── MEFOBASEDbContextFactory.cs
    │   │   │   ├── MEFOBASEEntityFrameworkCoreModule.cs  # Registers both DbContexts
    │   │   │   ├── RfidDbContext.cs               # [NEW] Secondary DbContext (CSDL_RFID / "Data" conn)
    │   │   │   ├── RfidDbContextConfigurer.cs     # [NEW] Npgsql wiring for RfidDbContext
    │   │   │   ├── AbpZeroDbMigrator.cs
    │   │   │   ├── DatabaseCheckHelper.cs
    │   │   │   ├── PredicateBuilder.cs
    │   │   │   └── Repositories/
    │   │   │       └── MEFOBASERepositoryBase.cs  # ABP EF Core base (MEFOBASEDbContext)
    │   │   ├── Repositories/                      # [NEW] RFID-specific repository implementations
    │   │   │   └── RfidRepositoryBase.cs          # [NEW] EF Core base bound to RfidDbContext
    │   │   ├── Migrations/
    │   │   │   ├── 20260428020759_init.cs          # Initial migration
    │   │   │   ├── 20260428020759_init.Designer.cs
    │   │   │   ├── MEFOBASEDbContextModelSnapshot.cs
    │   │   │   └── Seed/                           # Data seeding
    │   │   ├── MultiTenancy/
    │   │   └── Organizations/
    │   │
    │   ├── MEFOBASE.GraphQL/                       # [Optional] GraphQL API layer (net7.0)
    │   │
    │   ├── MEFOBASE.Migrator/                      # [Tool] DB migration runner
    │   │
    │   ├── MEFOBASE.Mobile.Shared/                 # [Shared] Mobile API contracts
    │   │
    │   ├── MEFOBASE.Web.Core/                      # [Layer 6] Web infrastructure (net7.0)
    │   │   ├── MEFOBASEWebCoreModule.cs
    │   │   ├── Authentication/                     # JWT Bearer, OAuth handlers
    │   │   ├── Chat/
    │   │   ├── Common/
    │   │   ├── Configuration/
    │   │   ├── Controllers/                        # Base API controllers
    │   │   ├── DashboardCustomization/
    │   │   ├── Extensions/
    │   │   ├── HealthCheck/
    │   │   ├── Helpers/
    │   │   ├── IdentityServer/
    │   │   ├── Models/
    │   │   ├── MultiTenancy/
    │   │   ├── Navigation/
    │   │   ├── RabbitMQ/                           # RabbitMQ consumer integration
    │   │   │   ├── IRabbitConsumer.cs
    │   │   │   ├── RabbitConsumer.cs
    │   │   │   └── Dto/
    │   │   ├── ReceiverAIData/                     # AI/RFID data receiver service
    │   │   │   ├── IReceiverAIService.cs
    │   │   │   └── ReceiverAIService.cs
    │   │   ├── Security/
    │   │   ├── Session/
    │   │   ├── SignalR/                            # Real-time hub
    │   │   ├── Swagger/
    │   │   ├── UiCustomization/
    │   │   ├── Url/
    │   │   └── Xss/
    │   │
    │   └── MEFOBASE.Web.Host/                      # [Layer 7] API Host entry point (net7.0)
    │       ├── Dockerfile
    │       ├── appsettings.json                    # Default config
    │       ├── appsettings.Production.json
    │       ├── appsettings.Staging.json
    │       ├── log4net.config
    │       ├── log4net.Production.config
    │       ├── Startup/
    │       │   ├── Program.cs                      # Application entry point
    │       │   ├── Startup.cs                      # DI & middleware pipeline
    │       │   ├── MEFOBASEWebHostModule.cs
    │       │   ├── AuthConfigurer.cs
    │       │   └── ExternalLoginInfoProviders/
    │       ├── Controllers/
    │       ├── Models/
    │       ├── Views/
    │       ├── Url/
    │       └── wwwroot/
    │
    ├── test/                                       # Test projects
    │   ├── MEFOBASE.Tests/                         # Unit & integration tests
    │   ├── MEFOBASE.Test.Base/                     # Shared test infrastructure
    │   ├── MEFOBASE.GraphQL.Tests/                 # GraphQL API tests
    │   └── MEFOBASE.ConsoleApiClient/              # Console-based API client for testing
    │
    └── AspNetZeroRadTool/                          # ABP RAD (Rapid Application Development) tool
```

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│  Angular Frontend (angular/)                                 │
│  Admin Module  │  Main Module  │  Shared  │  Account         │
└────────────────────────┬────────────────────────────────────┘
                         │ HTTP / REST / SignalR / RabbitMQ
┌────────────────────────▼────────────────────────────────────┐
│  MEFOBASE.Web.Host  (ASP.NET Core API Host)                  │
│  MEFOBASE.Web.Core  (JWT Auth, SignalR, Swagger, RabbitMQ)   │
├─────────────────────────────────────────────────────────────┤
│  MEFOBASE.Application  (Application Services, CQRS-like)     │
│  MEFOBASE.Application.Shared  (DTOs, Contracts, Interfaces)  │
├─────────────────────────────────────────────────────────────┤
│  MEFOBASE.Core  (Domain Entities, Business Rules, Auth)       │
│  MEFOBASE.Core.Shared  (Shared Kernel)                       │
├─────────────────────────────────────────────────────────────┤
│  MEFOBASE.EntityFrameworkCore  (DbContext, Repositories, EF) │
│  PostgreSQL Database (NBLC + CSDL_RFID)                      │
└─────────────────────────────────────────────────────────────┘
```

## Key Technology Stack

| Layer        | Technology                                              |
|--------------|---------------------------------------------------------|
| Frontend     | Angular 15+, TypeScript, ABP Angular UI                 |
| API Host     | ASP.NET Core 7, IdentityServer, Swagger                 |
| App Layer    | ABP Framework (AspNetZero), AutoMapper                  |
| Domain       | C# Domain Entities, ABP Authorization                   |
| Data Access  | Entity Framework Core 7, PostgreSQL                     |
| Messaging    | RabbitMQ (Producer in Core, Consumer in Web.Core)       |
| Real-time    | SignalR                                                 |
| Auth         | JWT Bearer, OAuth2, LDAP                                |
| Testing      | xUnit, ABP Test Base                                    |
| Containers   | Docker, Docker Compose                                  |


IN aspnet-core\src\MEFOBASE.Web.Host\appsettings.json

"ConnectionStrings": {
        "Default": "Server=10.0.229.55;Port=30009;Database=NBLC;User Id=admin;Password=Etc@1234",
        "Data": "Server=10.0.229.55;Port=30009;Database=CSDL_RFID;User Id=admin;Password=Etc@1234"
    },

 Default is for app abp framework, Data is the database used for feature function.
using MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos;
using MEFOBASE.TransportManagement.VehicleRestrictedManagements;
using MEFOBASE.TransportManagement.Aircrafts.Dtos;
using MEFOBASE.TransportManagement.Aircrafts;
using MEFOBASE.RfidOwner;
using MEFOBASE.RfidOwner.Batches.Dto;
using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.VehicleControlManager.AirTransportPilots;
using MEFOBASE.VehicleControlManager.Dtos;
using MEFOBASE.VehicleControlManager;
using MEFOBASE.Configuration.Dtos;
using MEFOBASE.Configuration;
using MEFOBASE.TransportManagement.Dtos;
using MEFOBASE.TransportManagement;
using MEFOBASE.Common.Dtos;
using MEFOBASE.Common;
using MEFOBASE.MasterData.Dtos;
using MEFOBASE.MasterData;
using Abp.Application.Editions;
using Abp.Application.Features;
using Abp.Auditing;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.DynamicEntityProperties;
using Abp.EntityHistory;
using Abp.Localization;
using Abp.Notifications;
using Abp.Organizations;
using Abp.UI.Inputs;
using Abp.Webhooks;
using AutoMapper;
using IdentityServer4.Extensions;
using MEFOBASE.Auditing.Dto;
using MEFOBASE.Authorization.Accounts.Dto;
using MEFOBASE.Authorization.Delegation;
using MEFOBASE.Authorization.Permissions.Dto;
using MEFOBASE.Authorization.Roles;
using MEFOBASE.Authorization.Roles.Dto;
using MEFOBASE.Authorization.Users;
using MEFOBASE.Authorization.Users.Delegation.Dto;
using MEFOBASE.Authorization.Users.Dto;
using MEFOBASE.Authorization.Users.Importing.Dto;
using MEFOBASE.Authorization.Users.Profile.Dto;
using MEFOBASE.Chat;
using MEFOBASE.Chat.Dto;
using MEFOBASE.DynamicEntityProperties.Dto;
using MEFOBASE.Editions;
using MEFOBASE.Editions.Dto;
using MEFOBASE.Friendships;
using MEFOBASE.Friendships.Cache;
using MEFOBASE.Friendships.Dto;
using MEFOBASE.Localization.Dto;
using MEFOBASE.MultiTenancy;
using MEFOBASE.MultiTenancy.Dto;
using MEFOBASE.MultiTenancy.HostDashboard.Dto;
using MEFOBASE.MultiTenancy.Payments;
using MEFOBASE.MultiTenancy.Payments.Dto;
using MEFOBASE.Notifications.Dto;
using MEFOBASE.Organizations.Dto;
using MEFOBASE.Sessions.Dto;
using MEFOBASE.WebHooks.Dto;
using MEFOBASE.VehicleControlManager.CommercialPilots.Dtos;
using MEFOBASE.VehicleControlManager.CommercialPilots;

namespace MEFOBASE
{
    internal static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {


            configuration.CreateMap<CreateOrEditConfigFieldDto, ConfigField>().ReverseMap();
            configuration.CreateMap<ConfigFieldDto, ConfigField>().ReverseMap();

            configuration.CreateMap<CreateOrEditAdministrativeCategoryDto, AdministrativeCategory>().ReverseMap();
            configuration.CreateMap<AdministrativeCategoryDto, AdministrativeCategory>().ReverseMap();
            configuration.CreateMap<CreateOrEditFileAttachmentDto, FileAttachment>().ReverseMap();
            configuration.CreateMap<FileAttachmentDto, FileAttachment>().ReverseMap();
            //Inputs
            configuration.CreateMap<CheckboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<SingleLineStringInputType, FeatureInputTypeDto>();
            configuration.CreateMap<ComboboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<IInputType, FeatureInputTypeDto>()
                .Include<CheckboxInputType, FeatureInputTypeDto>()
                .Include<SingleLineStringInputType, FeatureInputTypeDto>()
                .Include<ComboboxInputType, FeatureInputTypeDto>();
            configuration.CreateMap<StaticLocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>();
            configuration.CreateMap<ILocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>()
                .Include<StaticLocalizableComboboxItemSource, LocalizableComboboxItemSourceDto>();
            configuration.CreateMap<LocalizableComboboxItem, LocalizableComboboxItemDto>();
            configuration.CreateMap<ILocalizableComboboxItem, LocalizableComboboxItemDto>()
                .Include<LocalizableComboboxItem, LocalizableComboboxItemDto>();

            //Chat
            configuration.CreateMap<ChatMessage, ChatMessageDto>();
            configuration.CreateMap<ChatMessage, ChatMessageExportDto>();

            //Feature
            configuration.CreateMap<FlatFeatureSelectDto, Feature>().ReverseMap();
            configuration.CreateMap<Feature, FlatFeatureDto>();

            //Role
            configuration.CreateMap<RoleEditDto, Role>().ReverseMap();
            configuration.CreateMap<Role, RoleListDto>();
            configuration.CreateMap<UserRole, UserListRoleDto>();

            //Edition
            configuration.CreateMap<EditionEditDto, SubscribableEdition>().ReverseMap();
            configuration.CreateMap<EditionCreateDto, SubscribableEdition>();
            configuration.CreateMap<EditionSelectDto, SubscribableEdition>().ReverseMap();
            configuration.CreateMap<SubscribableEdition, EditionInfoDto>();

            configuration.CreateMap<Edition, EditionInfoDto>().Include<SubscribableEdition, EditionInfoDto>();

            configuration.CreateMap<SubscribableEdition, EditionListDto>();
            configuration.CreateMap<Edition, EditionEditDto>();
            configuration.CreateMap<Edition, SubscribableEdition>();
            configuration.CreateMap<Edition, EditionSelectDto>();

            //Payment
            configuration.CreateMap<SubscriptionPaymentDto, SubscriptionPayment>().ReverseMap();
            configuration.CreateMap<SubscriptionPaymentListDto, SubscriptionPayment>().ReverseMap();
            configuration.CreateMap<SubscriptionPayment, SubscriptionPaymentInfoDto>();

            //Permission
            configuration.CreateMap<Permission, FlatPermissionDto>();
            configuration.CreateMap<Permission, FlatPermissionWithLevelDto>();

            //Language
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageEditDto>();
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageListDto>();
            configuration.CreateMap<NotificationDefinition, NotificationSubscriptionWithDisplayNameDto>();
            configuration.CreateMap<ApplicationLanguage, ApplicationLanguageEditDto>()
                .ForMember(ldto => ldto.IsEnabled, options => options.MapFrom(l => !l.IsDisabled));

            //Tenant
            configuration.CreateMap<Tenant, RecentTenant>();
            configuration.CreateMap<Tenant, TenantLoginInfoDto>();
            configuration.CreateMap<Tenant, TenantListDto>();
            configuration.CreateMap<TenantEditDto, Tenant>().ReverseMap();
            configuration.CreateMap<CurrentTenantInfoDto, Tenant>().ReverseMap();

            //User
            configuration.CreateMap<User, UserEditDto>()
                .ForMember(dto => dto.Password, options => options.Ignore())
                .ReverseMap()
                .ForMember(user => user.Password, options => options.Ignore());
            configuration.CreateMap<User, UserLoginInfoDto>();
            configuration.CreateMap<User, UserListDto>();
            configuration.CreateMap<User, ChatUserDto>();
            configuration.CreateMap<User, OrganizationUnitUserListDto>();
            configuration.CreateMap<Role, OrganizationUnitRoleListDto>();
            configuration.CreateMap<CurrentUserProfileEditDto, User>().ReverseMap();
            configuration.CreateMap<UserLoginAttemptDto, UserLoginAttempt>().ReverseMap();
            configuration.CreateMap<ImportUserDto, User>();

            //AuditLog
            configuration.CreateMap<AuditLog, AuditLogListDto>();
            configuration.CreateMap<EntityChange, EntityChangeListDto>();
            configuration.CreateMap<EntityPropertyChange, EntityPropertyChangeDto>();

            //Friendship
            configuration.CreateMap<Friendship, FriendDto>();
            configuration.CreateMap<FriendCacheItem, FriendDto>();

            //OrganizationUnit
            configuration.CreateMap<OrganizationUnit, OrganizationUnitDto>();

            //Webhooks
            configuration.CreateMap<WebhookSubscription, GetAllSubscriptionsOutput>();
            configuration.CreateMap<WebhookSendAttempt, GetAllSendAttemptsOutput>()
                .ForMember(webhookSendAttemptListDto => webhookSendAttemptListDto.WebhookName,
                    options => options.MapFrom(l => l.WebhookEvent.WebhookName))
                .ForMember(webhookSendAttemptListDto => webhookSendAttemptListDto.Data,
                    options => options.MapFrom(l => l.WebhookEvent.Data));

            configuration.CreateMap<WebhookSendAttempt, GetAllSendAttemptsOfWebhookEventOutput>();

            configuration.CreateMap<DynamicProperty, DynamicPropertyDto>().ReverseMap();
            configuration.CreateMap<DynamicPropertyValue, DynamicPropertyValueDto>().ReverseMap();
            configuration.CreateMap<DynamicEntityProperty, DynamicEntityPropertyDto>()
                .ForMember(dto => dto.DynamicPropertyName,
                    options => options.MapFrom(entity => entity.DynamicProperty.DisplayName.IsNullOrEmpty() ? entity.DynamicProperty.PropertyName : entity.DynamicProperty.DisplayName));
            configuration.CreateMap<DynamicEntityPropertyDto, DynamicEntityProperty>();

            configuration.CreateMap<DynamicEntityPropertyValue, DynamicEntityPropertyValueDto>().ReverseMap();

            //User Delegations
            configuration.CreateMap<CreateUserDelegationDto, UserDelegation>();

            // RFID Batches mapping
            configuration.CreateMap<ProviderSerialBatch, ProviderSerialBatchListDto>();

        }
    }
}
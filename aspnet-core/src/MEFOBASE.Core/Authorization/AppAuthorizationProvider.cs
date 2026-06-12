using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Localization;
using Abp.MultiTenancy;

namespace MEFOBASE.Authorization
{
    /// <summary>
    /// Application's authorization provider.
    /// Defines permissions for the application.
    /// See <see cref="AppPermissions"/> for all permission names.
    /// </summary>
    public class AppAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public AppAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public AppAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }

        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            //COMMON PERMISSIONS (FOR BOTH OF TENANTS AND HOST)

            var pages = context.GetPermissionOrNull(AppPermissions.Pages) ?? context.CreatePermission(AppPermissions.Pages, L("Pages"));

           

            var restrictedAreaVehiclePermits = pages.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehiclePermits, L("RestrictedAreaVehiclePermits"));
            restrictedAreaVehiclePermits.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehiclePermits_Create, L("CreateNewRestrictedAreaVehiclePermit"));
            restrictedAreaVehiclePermits.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehiclePermits_Edit, L("EditRestrictedAreaVehiclePermit"));
            restrictedAreaVehiclePermits.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehiclePermits_Delete, L("DeleteRestrictedAreaVehiclePermit"));

            var restrictedAreaActivityLicenses = pages.CreateChildPermission(AppPermissions.Pages_RestrictedAreaActivityLicenses, L("RestrictedAreaActivityLicenses"));
            restrictedAreaActivityLicenses.CreateChildPermission(AppPermissions.Pages_RestrictedAreaActivityLicenses_Create, L("CreateNewRestrictedAreaActivityLicense"));
            restrictedAreaActivityLicenses.CreateChildPermission(AppPermissions.Pages_RestrictedAreaActivityLicenses_Edit, L("EditRestrictedAreaActivityLicense"));
            restrictedAreaActivityLicenses.CreateChildPermission(AppPermissions.Pages_RestrictedAreaActivityLicenses_Delete, L("DeleteRestrictedAreaActivityLicense"));

            var aviationTechnicalCertificates = pages.CreateChildPermission(AppPermissions.Pages_AviationTechnicalCertificates, L("AviationTechnicalCertificates"));
            aviationTechnicalCertificates.CreateChildPermission(AppPermissions.Pages_AviationTechnicalCertificates_Create, L("CreateNewAviationTechnicalCertificate"));
            aviationTechnicalCertificates.CreateChildPermission(AppPermissions.Pages_AviationTechnicalCertificates_Edit, L("EditAviationTechnicalCertificate"));
            aviationTechnicalCertificates.CreateChildPermission(AppPermissions.Pages_AviationTechnicalCertificates_Delete, L("DeleteAviationTechnicalCertificate"));

            var restrictedAreaVehicleInspections = pages.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehicleInspections, L("RestrictedAreaVehicleInspections"));
            restrictedAreaVehicleInspections.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehicleInspections_Create, L("CreateNewRestrictedAreaVehicleInspection"));
            restrictedAreaVehicleInspections.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehicleInspections_Edit, L("EditRestrictedAreaVehicleInspection"));
            restrictedAreaVehicleInspections.CreateChildPermission(AppPermissions.Pages_RestrictedAreaVehicleInspections_Delete, L("DeleteRestrictedAreaVehicleInspection"));

            var documentTypes = pages.CreateChildPermission(AppPermissions.Pages_DocumentTypes, L("DocumentTypes"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Create, L("CreateNewDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Edit, L("EditDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Delete, L("DeleteDocumentType"));

            var aircraftApprovals = pages.CreateChildPermission(AppPermissions.Pages_AircraftApprovals, L("AircraftApprovals"));
            aircraftApprovals.CreateChildPermission(AppPermissions.Pages_AircraftApprovals_Create, L("CreateNewAircraftApproval"));
            aircraftApprovals.CreateChildPermission(AppPermissions.Pages_AircraftApprovals_Edit, L("EditAircraftApproval"));
            aircraftApprovals.CreateChildPermission(AppPermissions.Pages_AircraftApprovals_Delete, L("DeleteAircraftApproval"));

            var commercialPilots = pages.CreateChildPermission(AppPermissions.Pages_CommercialPilots, L("CommercialPilots"));
            commercialPilots.CreateChildPermission(AppPermissions.Pages_CommercialPilots_Create, L("CreateNewCommercialPilots"));
            commercialPilots.CreateChildPermission(AppPermissions.Pages_CommercialPilots_Edit, L("EditCommercialPilots"));
            commercialPilots.CreateChildPermission(AppPermissions.Pages_CommercialPilots_Delete, L("DeleteCommercialPilots"));

            var commercialPilotsRequest = pages.CreateChildPermission(AppPermissions.Pages_CommercialPilotsRequests, L("CommercialPilotsRequests"));
            commercialPilotsRequest.CreateChildPermission(AppPermissions.Pages_CommercialPilotsRequests_Create, L("CreateNewCommercialPilotsRequests"));
            commercialPilotsRequest.CreateChildPermission(AppPermissions.Pages_CommercialPilotsRequests_Edit, L("EditCommercialPilotsRequests"));
            commercialPilotsRequest.CreateChildPermission(AppPermissions.Pages_CommercialPilotsRequests_Delete, L("DeleteCommercialPilotsRequests"));

            var commercialPilotsApproval = pages.CreateChildPermission(AppPermissions.Pages_CommercialPilotsApproval, L("CommercialPilotsApproval"));
            commercialPilotsApproval.CreateChildPermission(AppPermissions.Pages_CommercialPilotsApproval_Approval, L("ApprovalCommercialPilotsApproval"));
            commercialPilotsApproval.CreateChildPermission(AppPermissions.Pages_CommercialPilotsApproval_Reject, L("RejectCommercialPilotsApproval"));

            var airTransportPilotsApproval = pages.CreateChildPermission(AppPermissions.Pages_AirTransportPilotsApproval, L("AirTransportPilotsApproval"));
            airTransportPilotsApproval.CreateChildPermission(AppPermissions.Pages_AirTransportPilotsApproval_Approval, L("ApprovalAirTransportPilotsApproval"));
            airTransportPilotsApproval.CreateChildPermission(AppPermissions.Pages_AirTransportPilotsApproval_Reject, L("RejectAirTransportPilotsApproval"));

            var pilotApprovalRequests = pages.CreateChildPermission(AppPermissions.Pages_PilotApprovalRequests, L("PilotApprovalRequests"));
            pilotApprovalRequests.CreateChildPermission(AppPermissions.Pages_PilotApprovalRequests_Create, L("CreateNewPilotApprovalRequests"));
            pilotApprovalRequests.CreateChildPermission(AppPermissions.Pages_PilotApprovalRequests_Edit, L("EditPilotApprovalRequests"));
            pilotApprovalRequests.CreateChildPermission(AppPermissions.Pages_PilotApprovalRequests_Delete, L("DeletePilotApprovalRequests"));

            var vehicleRestrictedManagementAreas = pages.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedManagementAreas, L("VehicleRestrictedManagementAreas"));
            vehicleRestrictedManagementAreas.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedManagementAreas_Create, L("CreateNewVehicleRestrictedManagementArea"));
            vehicleRestrictedManagementAreas.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedManagementAreas_Edit, L("EditVehicleRestrictedManagementArea"));
            vehicleRestrictedManagementAreas.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedManagementAreas_Delete, L("DeleteVehicleRestrictedManagementArea"));

            var airTransportPilots = pages.CreateChildPermission(AppPermissions.Pages_AirTransportPilots, L("AirTransportPilots"));
            airTransportPilots.CreateChildPermission(AppPermissions.Pages_AirTransportPilots_Create, L("CreateNewAirTransportPilot"));
            airTransportPilots.CreateChildPermission(AppPermissions.Pages_AirTransportPilots_Edit, L("EditAirTransportPilot"));
            airTransportPilots.CreateChildPermission(AppPermissions.Pages_AirTransportPilots_Delete, L("DeleteAirTransportPilot"));

            var vehicleManagements = pages.CreateChildPermission(AppPermissions.Pages_VehicleManagements, L("VehicleManagements"));
            vehicleManagements.CreateChildPermission(AppPermissions.Pages_VehicleManagements_Create, L("CreateNewVehicleManagement"));
            vehicleManagements.CreateChildPermission(AppPermissions.Pages_VehicleManagements_Edit, L("EditVehicleManagement"));
            vehicleManagements.CreateChildPermission(AppPermissions.Pages_VehicleManagements_Delete, L("DeleteVehicleManagement"));

            var configFields = pages.CreateChildPermission(AppPermissions.Pages_ConfigFields, L("ConfigFields"));
            configFields.CreateChildPermission(AppPermissions.Pages_ConfigFields_Create, L("CreateNewConfigField"));
            configFields.CreateChildPermission(AppPermissions.Pages_ConfigFields_Edit, L("EditConfigField"));
            configFields.CreateChildPermission(AppPermissions.Pages_ConfigFields_Delete, L("DeleteConfigField"));

            var aircrafts = pages.CreateChildPermission(AppPermissions.Pages_Aircrafts, L("Aircrafts"));
            aircrafts.CreateChildPermission(AppPermissions.Pages_Aircrafts_Create, L("CreateNewAircraft"));
            aircrafts.CreateChildPermission(AppPermissions.Pages_Aircrafts_Edit, L("EditAircraft"));
            aircrafts.CreateChildPermission(AppPermissions.Pages_Aircrafts_Delete, L("DeleteAircraft"));

            var aviationInfrastructures = pages.CreateChildPermission(AppPermissions.Pages_AviationInfrastructures, L("AviationInfrastructures"));
            aviationInfrastructures.CreateChildPermission(AppPermissions.Pages_AviationInfrastructures_Create, L("CreateNewAviationInfrastructure"));
            aviationInfrastructures.CreateChildPermission(AppPermissions.Pages_AviationInfrastructures_Edit, L("EditAviationInfrastructure"));
            aviationInfrastructures.CreateChildPermission(AppPermissions.Pages_AviationInfrastructures_Delete, L("DeleteAviationInfrastructure"));

            var infrastructureGroups = pages.CreateChildPermission(AppPermissions.Pages_InfrastructureGroups, L("InfrastructureGroups"));
            infrastructureGroups.CreateChildPermission(AppPermissions.Pages_InfrastructureGroups_Create, L("CreateNewInfrastructureGroup"));
            infrastructureGroups.CreateChildPermission(AppPermissions.Pages_InfrastructureGroups_Edit, L("EditInfrastructureGroup"));
            infrastructureGroups.CreateChildPermission(AppPermissions.Pages_InfrastructureGroups_Delete, L("DeleteInfrastructureGroup"));

            var vehicleRestrictedArea = pages.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedArea, L("VehicleRestrictedArea"));
            vehicleRestrictedArea.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedArea_Create, L("CreateNewVehicleRestrictedArea"));
            vehicleRestrictedArea.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedArea_Edit, L("EditVehicleRestrictedArea"));
            vehicleRestrictedArea.CreateChildPermission(AppPermissions.Pages_VehicleRestrictedArea_Delete, L("DeleteVehicleRestrictedArea"));


            var restrictedAreases = pages.CreateChildPermission(AppPermissions.Pages_RestrictedAreases, L("RestrictedAreases"));
            restrictedAreases.CreateChildPermission(AppPermissions.Pages_RestrictedAreases_Create, L("CreateNewRestrictedAreas"));
            restrictedAreases.CreateChildPermission(AppPermissions.Pages_RestrictedAreases_Edit, L("EditRestrictedAreas"));
            restrictedAreases.CreateChildPermission(AppPermissions.Pages_RestrictedAreases_Delete, L("DeleteRestrictedAreas"));

            var administrativeCategories = pages.CreateChildPermission(AppPermissions.Pages_AdministrativeCategories, L("AdministrativeCategories"));
            administrativeCategories.CreateChildPermission(AppPermissions.Pages_AdministrativeCategories_Create, L("CreateNewAdministrativeCategory"));
            administrativeCategories.CreateChildPermission(AppPermissions.Pages_AdministrativeCategories_Edit, L("EditAdministrativeCategory"));
            administrativeCategories.CreateChildPermission(AppPermissions.Pages_AdministrativeCategories_Delete, L("DeleteAdministrativeCategory"));

            var fileAttachments = pages.CreateChildPermission(AppPermissions.Pages_FileAttachments, L("FileAttachments"));
            fileAttachments.CreateChildPermission(AppPermissions.Pages_FileAttachments_Create, L("CreateNewFileAttachment"));
            fileAttachments.CreateChildPermission(AppPermissions.Pages_FileAttachments_Edit, L("EditFileAttachment"));
            fileAttachments.CreateChildPermission(AppPermissions.Pages_FileAttachments_Delete, L("DeleteFileAttachment"));

            var aircraftTypes = pages.CreateChildPermission(AppPermissions.Pages_AircraftTypes, L("AircraftTypes"));
            aircraftTypes.CreateChildPermission(AppPermissions.Pages_AircraftTypes_Create, L("CreateNewAircraftType"));
            aircraftTypes.CreateChildPermission(AppPermissions.Pages_AircraftTypes_Edit, L("EditAircraftType"));
            aircraftTypes.CreateChildPermission(AppPermissions.Pages_AircraftTypes_Delete, L("DeleteAircraftType"));

            var wards = pages.CreateChildPermission(AppPermissions.Pages_Wards, L("Wards"));
            wards.CreateChildPermission(AppPermissions.Pages_Wards_Create, L("CreateNewWard"));
            wards.CreateChildPermission(AppPermissions.Pages_Wards_Edit, L("EditWard"));
            wards.CreateChildPermission(AppPermissions.Pages_Wards_Delete, L("DeleteWard"));

            var districts = pages.CreateChildPermission(AppPermissions.Pages_Districts, L("Districts"));
            districts.CreateChildPermission(AppPermissions.Pages_Districts_Create, L("CreateNewDistrict"));
            districts.CreateChildPermission(AppPermissions.Pages_Districts_Edit, L("EditDistrict"));
            districts.CreateChildPermission(AppPermissions.Pages_Districts_Delete, L("DeleteDistrict"));

            var provinces = pages.CreateChildPermission(AppPermissions.Pages_Provinces, L("Provinces"));
            provinces.CreateChildPermission(AppPermissions.Pages_Provinces_Create, L("CreateNewProvince"));
            provinces.CreateChildPermission(AppPermissions.Pages_Provinces_Edit, L("EditProvince"));
            provinces.CreateChildPermission(AppPermissions.Pages_Provinces_Delete, L("DeleteProvince"));

            var governingUnits = pages.CreateChildPermission(AppPermissions.Pages_GoverningUnits, L("GoverningUnits"));
            governingUnits.CreateChildPermission(AppPermissions.Pages_GoverningUnits_Create, L("CreateNewGoverningUnit"));
            governingUnits.CreateChildPermission(AppPermissions.Pages_GoverningUnits_Edit, L("EditGoverningUnit"));
            governingUnits.CreateChildPermission(AppPermissions.Pages_GoverningUnits_Delete, L("DeleteGoverningUnit"));

            var statuses = pages.CreateChildPermission(AppPermissions.Pages_Statuses, L("Statuses"));
            statuses.CreateChildPermission(AppPermissions.Pages_Statuses_Create, L("CreateNewStatus"));
            statuses.CreateChildPermission(AppPermissions.Pages_Statuses_Edit, L("EditStatus"));
            statuses.CreateChildPermission(AppPermissions.Pages_Statuses_Delete, L("DeleteStatus"));

            var exploitationTypes = pages.CreateChildPermission(AppPermissions.Pages_ExploitationTypes, L("ExploitationTypes"));
            exploitationTypes.CreateChildPermission(AppPermissions.Pages_ExploitationTypes_Create, L("CreateNewExploitationType"));
            exploitationTypes.CreateChildPermission(AppPermissions.Pages_ExploitationTypes_Edit, L("EditExploitationType"));
            exploitationTypes.CreateChildPermission(AppPermissions.Pages_ExploitationTypes_Delete, L("DeleteExploitationType"));

            var organizationTypes = pages.CreateChildPermission(AppPermissions.Pages_OrganizationTypes, L("OrganizationTypes"));
            organizationTypes.CreateChildPermission(AppPermissions.Pages_OrganizationTypes_Create, L("CreateNewOrganizationType"));
            organizationTypes.CreateChildPermission(AppPermissions.Pages_OrganizationTypes_Edit, L("EditOrganizationType"));
            organizationTypes.CreateChildPermission(AppPermissions.Pages_OrganizationTypes_Delete, L("DeleteOrganizationType"));

            var aviationEmployees = pages.CreateChildPermission(AppPermissions.Pages_AviationEmployees, L("AviationEmployees"));
            aviationEmployees.CreateChildPermission(AppPermissions.Pages_AviationEmployees_Create, L("CreateNewAviationEmployee"));
            aviationEmployees.CreateChildPermission(AppPermissions.Pages_AviationEmployees_Edit, L("EditAviationEmployee"));
            aviationEmployees.CreateChildPermission(AppPermissions.Pages_AviationEmployees_Delete, L("DeleteAviationEmployee"));

            var countries = pages.CreateChildPermission(AppPermissions.Pages_Countries, L("Countries"));
            countries.CreateChildPermission(AppPermissions.Pages_Countries_Create, L("CreateNewCountry"));
            countries.CreateChildPermission(AppPermissions.Pages_Countries_Edit, L("EditCountry"));
            countries.CreateChildPermission(AppPermissions.Pages_Countries_Delete, L("DeleteCountry"));

            var jobTitles = pages.CreateChildPermission(AppPermissions.Pages_JobTitles, L("JobTitles"));
            jobTitles.CreateChildPermission(AppPermissions.Pages_JobTitles_Create, L("CreateNewJobTitle"));
            jobTitles.CreateChildPermission(AppPermissions.Pages_JobTitles_Edit, L("EditJobTitle"));
            jobTitles.CreateChildPermission(AppPermissions.Pages_JobTitles_Delete, L("DeleteJobTitle"));

            var employeeGroups = pages.CreateChildPermission(AppPermissions.Pages_EmployeeGroups, L("EmployeeGroups"));
            employeeGroups.CreateChildPermission(AppPermissions.Pages_EmployeeGroups_Create, L("CreateNewEmployeeGroup"));
            employeeGroups.CreateChildPermission(AppPermissions.Pages_EmployeeGroups_Edit, L("EditEmployeeGroup"));
            employeeGroups.CreateChildPermission(AppPermissions.Pages_EmployeeGroups_Delete, L("DeleteEmployeeGroup"));


            var aviationOrganizations = pages.CreateChildPermission(AppPermissions.Pages_AviationOrganizations, L("AviationOrganizations"));
            aviationOrganizations.CreateChildPermission(AppPermissions.Pages_AviationOrganizations_Create, L("CreateNewAviationOrganization"));
            aviationOrganizations.CreateChildPermission(AppPermissions.Pages_AviationOrganizations_Edit, L("EditAviationOrganization"));
            aviationOrganizations.CreateChildPermission(AppPermissions.Pages_AviationOrganizations_Delete, L("DeleteAviationOrganization"));

            var administrativeUnits = pages.CreateChildPermission(AppPermissions.Pages_AdministrativeUnits, L("AdministrativeUnits"));
            administrativeUnits.CreateChildPermission(AppPermissions.Pages_AdministrativeUnits_Create, L("CreateNewAdministrativeUnit"));
            administrativeUnits.CreateChildPermission(AppPermissions.Pages_AdministrativeUnits_Edit, L("EditAdministrativeUnit"));
            administrativeUnits.CreateChildPermission(AppPermissions.Pages_AdministrativeUnits_Delete, L("DeleteAdministrativeUnit"));

            pages.CreateChildPermission(AppPermissions.Pages_DemoUiComponents, L("DemoUiComponents"));

            var administration = pages.CreateChildPermission(AppPermissions.Pages_Administration, L("Administration"));

            var roles = administration.CreateChildPermission(AppPermissions.Pages_Administration_Roles, L("Roles"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Create, L("CreatingNewRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Edit, L("EditingRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Delete, L("DeletingRole"));

            var users = administration.CreateChildPermission(AppPermissions.Pages_Administration_Users, L("Users"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Create, L("CreatingNewUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Edit, L("EditingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Delete, L("DeletingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangePermissions, L("ChangingPermissions"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Impersonation, L("LoginForUsers"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Unlock, L("Unlock"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangeProfilePicture, L("UpdateUsersProfilePicture"));

            var languages = administration.CreateChildPermission(AppPermissions.Pages_Administration_Languages, L("Languages"));
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Create, L("CreatingNewLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Edit, L("EditingLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Delete, L("DeletingLanguages"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_ChangeTexts, L("ChangingTexts"));
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_ChangeDefaultLanguage, L("ChangeDefaultLanguage"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_AuditLogs, L("AuditLogs"));

            var organizationUnits = administration.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits, L("OrganizationUnits"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree, L("ManagingOrganizationTree"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers, L("ManagingMembers"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles, L("ManagingRoles"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_UiCustomization, L("VisualSettings"));

            var webhooks = administration.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription, L("Webhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Create, L("CreatingWebhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Edit, L("EditingWebhooks"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_ChangeActivity, L("ChangingWebhookActivity"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Detail, L("DetailingSubscription"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ListSendAttempts, L("ListingSendAttempts"));
            webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ResendWebhook, L("ResendingWebhook"));

            var dynamicProperties = administration.CreateChildPermission(AppPermissions.Pages_Administration_DynamicProperties, L("DynamicProperties"));
            dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicProperties_Create, L("CreatingDynamicProperties"));
            dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicProperties_Edit, L("EditingDynamicProperties"));
            dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicProperties_Delete, L("DeletingDynamicProperties"));

            var dynamicPropertyValues = dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicPropertyValue, L("DynamicPropertyValue"));
            dynamicPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicPropertyValue_Create, L("CreatingDynamicPropertyValue"));
            dynamicPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicPropertyValue_Edit, L("EditingDynamicPropertyValue"));
            dynamicPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicPropertyValue_Delete, L("DeletingDynamicPropertyValue"));

            var dynamicEntityProperties = dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityProperties, L("DynamicEntityProperties"));
            dynamicEntityProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityProperties_Create, L("CreatingDynamicEntityProperties"));
            dynamicEntityProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityProperties_Edit, L("EditingDynamicEntityProperties"));
            dynamicEntityProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityProperties_Delete, L("DeletingDynamicEntityProperties"));

            var dynamicEntityPropertyValues = dynamicProperties.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityPropertyValue, L("EntityDynamicPropertyValue"));
            dynamicEntityPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityPropertyValue_Create, L("CreatingDynamicEntityPropertyValue"));
            dynamicEntityPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityPropertyValue_Edit, L("EditingDynamicEntityPropertyValue"));
            dynamicEntityPropertyValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicEntityPropertyValue_Delete, L("DeletingDynamicEntityPropertyValue"));

            var massNotification = administration.CreateChildPermission(AppPermissions.Pages_Administration_MassNotification, L("MassNotifications"));
            massNotification.CreateChildPermission(AppPermissions.Pages_Administration_MassNotification_Create, L("MassNotificationCreate"));

            //TENANT-SPECIFIC PERMISSIONS

            pages.CreateChildPermission(AppPermissions.Pages_Tenant_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Tenant);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement, L("Subscription"), multiTenancySides: MultiTenancySides.Tenant);

            //HOST-SPECIFIC PERMISSIONS

            var editions = pages.CreateChildPermission(AppPermissions.Pages_Editions, L("Editions"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Create, L("CreatingNewEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Edit, L("EditingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Delete, L("DeletingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_MoveTenantsToAnotherEdition, L("MoveTenantsToAnotherEdition"), multiTenancySides: MultiTenancySides.Host);

            var tenants = pages.CreateChildPermission(AppPermissions.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Create, L("CreatingNewTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Edit, L("EditingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_ChangeFeatures, L("ChangingFeatures"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Delete, L("DeletingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Impersonation, L("LoginForTenants"), multiTenancySides: MultiTenancySides.Host);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Host);

            var maintenance = administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Maintenance, L("Maintenance"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            maintenance.CreateChildPermission(AppPermissions.Pages_Administration_NewVersion_Create, L("SendNewVersionNotification"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_HangfireDashboard, L("HangfireDashboard"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Host);
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, MEFOBASEConsts.LocalizationSourceName);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using C8.TradeLicense.Models;
using C8.TradeLicense.ViewModels;

namespace C8.TradeLicense.Helpers
{
    /// <summary>
    /// Orders an in-memory list so the newest captured row is first.
    /// Call these extension methods on the list after search filters and immediately before paging or returning a grid.
    /// A later date wins. When the date is the same (often date-only), the higher primary key wins.
    /// </summary>
    public static class ListSort
    {
        public static IEnumerable<License> ToSortedlicenses(this IEnumerable<License> licenses)
        {
            return licenses
                .OrderByDescending(license => license.ApplicationDateTime)
                .ThenByDescending(license => license.CreatedDateTime)
                .ThenByDescending(license => license.LicenseId);
        }

        public static IEnumerable<RenewalHistory> ToSortedRenewalHistories(this IEnumerable<RenewalHistory> renewalHistories)
        {
            return renewalHistories
                .OrderByDescending(renewalHistory => renewalHistory.CreatedDateTime)
                .ThenByDescending(renewalHistory => renewalHistory.RenewalHistoryId);
        }

        public static IEnumerable<MigratedLicense> ToSortedMigratedLicenses(this IEnumerable<MigratedLicense> migratedLicenses)
        {
            return migratedLicenses
                .OrderByDescending(migratedLicense => migratedLicense.ApplicationDateTime)
                .ThenByDescending(migratedLicense => migratedLicense.CreatedDateTime)
                .ThenByDescending(migratedLicense => migratedLicense.MLicenseId);
        }

        public static IEnumerable<Business> ToSortedBusinesses(this IEnumerable<Business> businesses)
        {
            return businesses
                .OrderByDescending(business => business.CreatedDateTime)
                .ThenByDescending(business => business.BusinessId);
        }

        public static IEnumerable<Client> Clients(this IEnumerable<Client> clients)
        {
            return clients
                .OrderByDescending(client => client.CreatedDateTime)
                .ThenByDescending(client => client.ClientId);
        }

        public static IEnumerable<User> ToSortedUsers(this IEnumerable<User> users)
        {
            return users
                .OrderByDescending(user => user.CreatedDateTime)
                .ThenByDescending(user => user.UserId);
        }

        public static IEnumerable<Department> ToSortedDepartments(this IEnumerable<Department> departments)
        {
            return departments
                .OrderByDescending(department => department.CreatedDateTime)
                .ThenByDescending(department => department.DepartmentId);
        }

        public static IEnumerable<DepartmentContact> DepartmentContacts(this IEnumerable<DepartmentContact> departmentContacts)
        {
            return departmentContacts
                .OrderByDescending(departmentContact => departmentContact.CreatedDateTime)
                .ThenByDescending(departmentContact => departmentContact.DepartmentContactId);
        }

        public static IEnumerable<Enquiry> ToSortedEnquiries(this IEnumerable<Enquiry> enquiries)
        {
            return enquiries
                .OrderByDescending(enquiry => enquiry.CreatedDateTime)
                .ThenByDescending(enquiry => enquiry.EnquiryId);
        }

        public static IEnumerable<InspectionRequest> InspectionRequests(this IEnumerable<InspectionRequest> inspectionRequests)
        {
            return inspectionRequests
                .OrderByDescending(inspectionRequest => inspectionRequest.CreatedDateTime)
                .ThenByDescending(inspectionRequest => inspectionRequest.InspectionRequestId);
        }

        public static IEnumerable<InspectionResponse> ToSortedInspectionResponses(this IEnumerable<InspectionResponse> inspectionResponses)
        {
            return inspectionResponses
                .OrderByDescending(inspectionResponse => inspectionResponse.CreatedDateTime)
                .ThenByDescending(inspectionResponse => inspectionResponse.InspectionResponseId);
        }

        public static IEnumerable<InspectionAppeal> ToSortedAppeals(this IEnumerable<InspectionAppeal> appeals)
        {
            return appeals
                .OrderByDescending(appeal => appeal.AppealDateTime ?? appeal.AppealDate)
                .ThenByDescending(appeal => appeal.InspectionAppealId);
        }

        public static IEnumerable<InspectionAppealsReviews> ToSortedAppealReviews(this IEnumerable<InspectionAppealsReviews> appealReviews)
        {
            return appealReviews
                .OrderByDescending(appealReview => appealReview.CreatedDateTime)
                .ThenByDescending(appealReview => appealReview.InspectionAppealsReviewId);
        }

        public static IEnumerable<ManagerReview> ManagerReviews(this IEnumerable<ManagerReview> managerReviews)
        {
            return managerReviews
                .OrderByDescending(managerReview => managerReview.CreatedDateTime)
                .ThenByDescending(managerReview => managerReview.ManagerReviewId);
        }

        public static IEnumerable<AdministratorReview> ToSortedAdministratorReviews(this IEnumerable<AdministratorReview> administratorReviews)
        {
            return administratorReviews
                .OrderByDescending(administratorReview => administratorReview.CreatedDateTime)
                .ThenByDescending(administratorReview => administratorReview.AdministratorReviewId);
        }

        public static IEnumerable<ChiefReview> ToSortedChiefReviews(this IEnumerable<ChiefReview> chiefReviews)
        {
            return chiefReviews
                .OrderByDescending(chiefReview => chiefReview.CreatedDateTime)
                .ThenByDescending(chiefReview => chiefReview.ChiefReviewId);
        }

        public static IEnumerable<RevokeCancelReview> RevokeCancelReviews(this IEnumerable<RevokeCancelReview> revokeCancelReviews)
        {
            return revokeCancelReviews
                .OrderByDescending(revokeCancelReview => revokeCancelReview.CreatedDateTime)
                .ThenByDescending(revokeCancelReview => revokeCancelReview.RevokeCancelReviewId);
        }

        public static IEnumerable<Refusal> ToSortedRefusals(this IEnumerable<Refusal> refusals)
        {
            return refusals
                .OrderByDescending(refusal => refusal.CreatedDateTime)
                .ThenByDescending(refusal => refusal.RefusalId);
        }

        public static List<AmendmentListVM> ToSortedAmendments(this IEnumerable<AmendmentListVM> amendments)
        {
            return amendments
                .OrderByDescending(amendment => amendment.RequestedDate)
                .ThenByDescending(amendment => amendment.AmendmentId)
                .ToList();
        }

        public static IEnumerable<Audit> ToSortedAudits(this IEnumerable<Audit> audits)
        {
            return audits
                .OrderByDescending(audit => audit.AuditDateTime)
                .ThenByDescending(audit => audit.AuditId);
        }

        public static IEnumerable<Region> ToSortedRegions(this IEnumerable<Region> regions)
        {
            return regions
                .OrderByDescending(region => region.CreatedDateTime)
                .ThenByDescending(region => region.RegionId);
        }

        public static IEnumerable<Status> Statuses(this IEnumerable<Status> statuses)
        {
            return statuses
                .OrderByDescending(status => status.CreatedDateTime)
                .ThenByDescending(status => status.StatusId);
        }

        public static IEnumerable<LicenseType> ToSortedLicenseTypes(this IEnumerable<LicenseType> licenseTypes)
        {
            return licenseTypes
                .OrderByDescending(licenseType => licenseType.CreatedDateTime)
                .ThenByDescending(licenseType => licenseType.LicenseTypeId);
        }

        public static IEnumerable<Document> ToSortedDocuments(this IEnumerable<Document> documents)
        {
            return documents
                .OrderByDescending(document => document.CreatedDateTime)
                .ThenByDescending(document => document.DocumentId);
        }

        public static IEnumerable<ItemType> ItemTypes(this IEnumerable<ItemType> itemTypes)
        {
            return itemTypes
                .OrderByDescending(itemType => itemType.CreatedDateTime)
                .ThenByDescending(itemType => itemType.ItemTypeId);
        }

        public static IEnumerable<ItemSubCategory> ToSortedItemSubCategories(this IEnumerable<ItemSubCategory> itemSubCategories)
        {
            return itemSubCategories
                .OrderByDescending(itemSubCategory => itemSubCategory.CreatedDateTime)
                .ThenByDescending(itemSubCategory => itemSubCategory.ItemSubCategoryId);
        }

        public static IEnumerable<ItemCondition> ItemConditions(this IEnumerable<ItemCondition> itemConditions)
        {
            return itemConditions
                .OrderByDescending(itemCondition => itemCondition.CreatedDateTime)
                .ThenByDescending(itemCondition => itemCondition.ItemConditionId);
        }

        public static IEnumerable<Condition> ToSortedConditions(this IEnumerable<Condition> conditions)
        {
            return conditions
                .OrderByDescending(condition => condition.CreatedDateTime)
                .ThenByDescending(condition => condition.ConditionId);
        }

        public static IEnumerable<DocumentType> ToSortedDocumentTypes(this IEnumerable<DocumentType> documentTypes)
        {
            return documentTypes
                .OrderByDescending(documentType => documentType.CreatedDateTime)
                .ThenByDescending(documentType => documentType.DocumentTypeId);
        }

        public static IEnumerable<DocumentCheckList> DocumentCheckLists(this IEnumerable<DocumentCheckList> documentCheckLists)
        {
            return documentCheckLists
                .OrderByDescending(documentCheckList => documentCheckList.CreatedDateTime)
                .ThenByDescending(documentCheckList => documentCheckList.DocumentCheckListId);
        }

        public static IEnumerable<BusinessType> ToSortedBusinessTypes(this IEnumerable<BusinessType> businessTypes)
        {
            return businessTypes
                .OrderByDescending(businessType => businessType.CreatedDateTime)
                .ThenByDescending(businessType => businessType.BusinessTypeId);
        }

        public static IEnumerable<BusinessOperationType> BusinessOperationTypes(this IEnumerable<BusinessOperationType> businessOperationTypes)
        {
            return businessOperationTypes
                .OrderByDescending(businessOperationType => businessOperationType.CreatedDateTime)
                .ThenByDescending(businessOperationType => businessOperationType.BusinessOperationTypeId);
        }

        public static IEnumerable<OperationStructureType> ToSortedOperationStructureTypes(this IEnumerable<OperationStructureType> operationStructureTypes)
        {
            return operationStructureTypes
                .OrderByDescending(operationStructureType => operationStructureType.CreatedDateTime)
                .ThenByDescending(operationStructureType => operationStructureType.OperationStructureTypeId);
        }

        public static IEnumerable<StatusType> ToSortedStatusTypes(this IEnumerable<StatusType> statusTypes)
        {
            return statusTypes
                .OrderByDescending(statusType => statusType.CreatedDateTime)
                .ThenByDescending(statusType => statusType.StatusTypeId);
        }

        public static IEnumerable<TitleDeedType> TitleDeedTypes(this IEnumerable<TitleDeedType> titleDeedTypes)
        {
            return titleDeedTypes
                .OrderByDescending(titleDeedType => titleDeedType.CreatedDateTime)
                .ThenByDescending(titleDeedType => titleDeedType.TitleDeedTypeId);
        }

        public static IEnumerable<AppSetting> ToSortedAppSettings(this IEnumerable<AppSetting> appSettings)
        {
            return appSettings
                .OrderByDescending(appSetting => appSetting.CreatedDateTime)
                .ThenByDescending(appSetting => appSetting.Id);
        }

        public static IEnumerable<DepartmentServiceLevelAgreement> ToSortedDepartmentServiceLevels(this IEnumerable<DepartmentServiceLevelAgreement> departmentServiceLevels)
        {
            return departmentServiceLevels
                .OrderByDescending(departmentServiceLevel => departmentServiceLevel.CreatedDateTime)
                .ThenByDescending(departmentServiceLevel => departmentServiceLevel.DepartmentSlaId);
        }

        public static IEnumerable<LicenseApplicationConditions> ToSortedLicenseApplicationConditions(this IEnumerable<LicenseApplicationConditions> licenseApplicationConditions)
        {
            return licenseApplicationConditions
                .OrderByDescending(licenseApplicationCondition => licenseApplicationCondition.CreatedDateTime)
                .ThenByDescending(licenseApplicationCondition => licenseApplicationCondition.LicenseApplicationConditionsId);
        }
    }
}

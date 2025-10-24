using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_ShowroomProfile : ModelBase
    {
        public string ShowroomId { get; set; }
        public string ShowroomName { get; set; }
        public string District { get; set; }        
        public string DistrictName { get; set; }        
        public string Thana { get; set; }        
        public string Area { get; set; }        
        public string FullAddress { get; set; }
        public DateTime? OpeningDate { get; set; } 
        public string BusinessType { get; set; }
        public double? FloorSpaceSqFt { get; set; }
        public int? NumberOfFloors { get; set; }
        public double? TotalSquareFeet { get; set; }
        public int? AverageDailyFootfall { get; set; }
        public string NearbyLandmark { get; set; }
        public string MarketGeoLocation { get; set; }
        public DateTime? AgreementStartDate { get; set; }
        public DateTime? AgreementEndDate { get; set; }
        public string RentalAgreementCopyPath { get; set; }
        public DateTime? RenewalExpiryDate { get; set; }
        public string DeedAndChequeCopyPath { get; set; }
        public int? NoticePeriodMonths { get; set; }
        public string? MFSType { get; set; }
        public string RentEscalationClause { get; set; }
        public decimal? AdvanceAgreementRent { get; set; }
        public bool IsApprovedByHOD { get; set; }
        public decimal? DevelopmentCost { get; set; }
        public string ContactEmail { get; set; }        
        public string PaymentFrequency { get; set; }
        public string FileType { get; set; }
        public string PaymentEvent { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }
        [NotMapped]
        public SM_UserInfo userInfo { get; set; } = new SM_UserInfo();
        [NotMapped]
        public SM_PropertyOwnerInfo propertyOwnerInfo { get; set; } = new SM_PropertyOwnerInfo();
        [NotMapped]
        public SM_PaymentInfo paymentInfo { get; set; } = new SM_PaymentInfo();
        [NotMapped]
        public SM_RentPaymentInfo rentPaymentInfo { get; set; } = new SM_RentPaymentInfo();
        [NotMapped]
        public SM_UploadedFile uploadFileInfo { get; set; } = new SM_UploadedFile();
        [NotMapped]
        public SM_EscalationClause escalationClause { get; set; } = new SM_EscalationClause();
        [NotMapped]
        public List<SM_ShowroomProfile> ShowroomProfileList { get; set; }
        [NotMapped]
        public List<SM_PropertyOwnerInfo> propertyOwnerList { get; set; } = new List<SM_PropertyOwnerInfo>();
        public List<SM_PaymentInfo> paymentInfoList { get; set; } = new List<SM_PaymentInfo>();
        public List<SM_UserInfo> userInfoList { get; set; } = new List<SM_UserInfo>();
        public List<SM_UploadedFile> uploadedFileList { get; set; } = new List<SM_UploadedFile>();
    }
}

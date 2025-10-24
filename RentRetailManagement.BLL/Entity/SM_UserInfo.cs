using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_UserInfo : ModelBase
    {
        public string Id { get; set; }
        public string ShowroomId { get; set; }
        public string ShowroomCode { get; set; }
        public string PartyCode { get; set; }
        public string ContactPerson { get; set; }
        public string UserContactNumber { get; set; }
        public string UserContactEmail { get; set; }
        public string BusinessUnit { get; set; }
        public string PaymentType { get; set; }
        public string PaymentTypeName { get; set; }
        public string BusinessUnitName { get; set; }
        public double? ShowroomSize { get; set; }
        public int? NumberOfEmployees { get; set; }
        public double? UserPaymentAllocationPercent { get; set; }
        public string ERPLocationCode { get; set; }
        public string UserInfoRemarks { get; set; }
        public string PayeeBank { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }
    }
}

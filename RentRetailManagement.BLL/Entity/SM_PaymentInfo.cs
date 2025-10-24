using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_PaymentInfo : ModelBase
    {
        public string Id { get; set; }
        public string AccountType { get; set; }
        public string ShowroomId { get; set; }
        public string AccountTypeName { get; set; }
        public string AccountName { get; set; }
        public string BranchName { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string RoutingNumber { get; set; }
        public string Note { get; set; }
        public string BNKPAYMContactNo { get; set; }
        public decimal? RentAllocationPercent { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }

    }
}

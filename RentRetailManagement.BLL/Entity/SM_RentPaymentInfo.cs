using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_RentPaymentInfo : ModelBase
    {
        public decimal? MonthlyRentAmount { get; set; }
        public decimal? AdjustmentFromAdvance { get; set; }
        public decimal? NetPayable { get; set; }
        public decimal? JointVentureAmount { get; set; }
        public string RentIncrementClause { get; set; }  // e.g., +10% every 3 years
        public DateTime? PaymentDueDate { get; set; }  // e.g., 1st of every month
        public string PaymentStatus { get; set; }  // Paid / Pending / Overdue
        public decimal? TotalAmountPaidYTD { get; set; }
        public string LastPaymentReference { get; set; }
        public bool AutoGeneratePaymentSchedules { get; set; }
        public bool TrackOverdueRent { get; set; }
        public bool ApprovalRequiredBeforePayment { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }
    }
}

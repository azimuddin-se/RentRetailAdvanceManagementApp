using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_EscalationClause
    {
        public string MonthlyRentAmount { get; set; }
        public string AdjustmentFromAdvance { get; set; }
        public string NetPayable { get; set; }
        public string RentIncrementAfterMonth { get; set; }
        public string IncrementAmount { get; set; }
        public string IncrementalTotalAmount { get; set; }
        
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_PropertyOwnerInfo : ModelBase
    {
        public string PropertyOwnerName { get; set; }
        public string ShowRoomId { get; set; }
        public string Id { get; set; }
        public string ContactNumber { get; set; }
        public string NIDOrTIN { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }
    }
}

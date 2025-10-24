using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_UploadedFile : ModelBase
    {
        public string Id { get; set; }
        public string ShowroomId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Category { get; set; }
        public string CategoryName { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int IsActive { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class District : ModelBase
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string DivisionId { get; set; }
    }
}

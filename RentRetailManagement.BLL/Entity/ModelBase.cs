using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class ModelBase
    {
        public ModelBase()
        {
            isAdd = true;
            isDelete = false;
            isOld = false;
        }
        public void MarkOld()
        {
            isAdd = false;
            isDelete = false;
            isOld = true;
            
        }
        public bool isOld { get; set; }
        public bool isDelete { get; set; }
        public bool isAdd { get; set; }
        public string ErrorMsg { get; set; }
        public int ErrorCode { get; set; }
    }
}

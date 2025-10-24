using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class ApiRequest<T>
    {
        public string Flag { get; set; }      // For Insert, Update, Fetch, etc.
        public T Data { get; set; }           // Actual object data
        public string RequestedBy { get; set; } // Optional: user info, session info, etc.
    }
}

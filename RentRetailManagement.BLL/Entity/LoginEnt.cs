using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentRetailManagement.BLL.Entity
{
    public class LoginEnt
    {
        [Required(ErrorMessage = "Staff ID is required")]
        [MaxLength(10, ErrorMessage = "Staff ID must be 10 characters or less")]
        public string StaffId { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MaxLength(20, ErrorMessage = "Password must be 20 characters or less")]
        public string Password { get; set; }
    }
}

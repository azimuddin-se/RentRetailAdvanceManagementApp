using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlazorBootstrap;

namespace RentRetailManagement.BLL.Entity
{
    public class SM_MenuTree
    {
        public int Id { get; set; }
        public string TextEng { get; set; }
        public string Url { get; set; }
        public int? ParentId { get; set; }
        public int OrderColumn { get; set; }
        public IconName Icon { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleUrl { get; set; }
        public int ChildCount { get; set; }

        // Navigation support
        public List<SM_MenuTree> Children { get; set; } = new();
    }
}

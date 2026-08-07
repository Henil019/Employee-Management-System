using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EMS.Models
{
    public class Dashboard
    {
        public int TotalEmployees { get; set; }

        public int TotalDepartments { get; set; }

        public int TotalExecutives { get; set; }

        public int ActiveEmployees { get; set; }
    }
}
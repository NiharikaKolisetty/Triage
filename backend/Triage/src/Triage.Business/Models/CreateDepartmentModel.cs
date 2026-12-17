using System;
using System.Collections.Generic;
using System.Text;

namespace Triage.Business.Models
{
    public class CreateDepartmentModel
    {
        public string DepartmentCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
    }
}

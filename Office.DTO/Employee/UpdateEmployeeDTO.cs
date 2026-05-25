using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Employee {
    public class UpdateEmployeeDTO {
        public string EmployeeID { get; set; }
        public string FullName { get; set; }
        public List<DropdownDTO>? EmployeeLevelDropdown { get; set; }
        public string EmployeeLevel { get; set;  }
        public string? Address { get; set; }
    }
}
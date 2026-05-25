using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Employee {
    public class IndexEmployeeDTO {
        public List<RowEmployeeDTO> Table { get; set;  }
        public int TotalPages { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Attendance {
    public class IndexAttendaceDTO {
        public string FullName { get; set; }
        public string EmployeeLevel { get; set; }
        public List<RowAttendanceDTO> Tables {  get; set; }
        public int TotalPages { get; set; }
    }
}

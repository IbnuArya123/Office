using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Attendance {
    public class RowAttendanceDTO {
        public string Date { get; set; }
        public string? SignIn { get; set; }
        public string? SignOff { get; set; }
        public string WorkDuration { get; set; }
    }
}

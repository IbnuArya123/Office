using Office.DTO.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Attendance {
    public class SignInSignOutDTO {
        public string? Id { get; set; }
        public string? EmployeeId {  get; set; }
        public string WorkDate { get; set; }
        public string? SignIn {  get; set; }

        [CheckSignOffTime(ErrorMessage = "Minimal waktu kerja adalah 2 jam, sebelum Sign-Out.")]
        public string? SignOff { get; set; }
    }
}

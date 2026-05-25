using Office.DataAccess.Models;
using Office.DTO.Attendance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Validation {
    internal class CheckSignOffTimeAttribute : ValidationAttribute {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) {
            try {
                if (value == null) {
                    return ValidationResult.Success;
                }
                string signOff = value.ToString();
                var dto = (SignInSignOutDTO)validationContext.ObjectInstance;
                string username = dto.EmployeeId;
                string workDate = dto.WorkDate;
                bool isValid = ValidSignOffTime(username, workDate, signOff);
                if (!isValid) {
                    return new ValidationResult(ErrorMessage);
                }
            }
            catch {
                return new ValidationResult("Invalid Data Type");
            }
            return ValidationResult.Success;
        }

        public bool ValidSignOffTime(string employeeId, string workDate, string signOff) {
            bool isValid = false;
            using(var dbContext = new OfficeContext()) {
                var employee = dbContext.Attendances.SingleOrDefault(emp => emp.EmployeeNumber == employeeId && emp.WorkDate == DateTime.Parse(workDate));
                if(employee.SignIn == null || employee == null) {
                    return isValid = true;
                }

                TimeSpan signInTime = (TimeSpan)employee.SignIn;
                TimeSpan currentSignOff = TimeSpan.Parse(signOff);
                TimeSpan minimumAllowedSignOff = signInTime.Add(TimeSpan.FromMinutes(120));
                isValid = currentSignOff >= minimumAllowedSignOff;
                return isValid;
            }
        }
    }
}

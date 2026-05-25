using Microsoft.IdentityModel.Tokens;
using Office.DataAccess.Models;
using Office.DTO;
using Office.DTO.Attendance;
using Office.DTO.Employee;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Office.Provider {
    public class AttendanceProvider : BaseProvider {

        #region singleton
        private static AttendanceProvider _instance = new AttendanceProvider();

        public static AttendanceProvider GetSingleton() { return _instance; }

        private AttendanceProvider() { }
        #endregion

        public IndexAttendaceDTO GetEmployeeAttendance(AttendanceMonthAndYearDTO inputDto, int page) {
            IndexAttendaceDTO dto;
            using (var dbContext = new OfficeContext()) {
                var queryEmployee = dbContext.Employees
                    .Where(emp => emp.EmployeeId == inputDto.EmployeeId)
                    .Select(emp => new {
                        FullName = GetFullName(emp.FirstName, emp.MiddleName, emp.LastName),
                        emp.EmpType
                    }).SingleOrDefault();

                var attendanceQuery = dbContext.Attendances
                    .Where(att => att.EmployeeNumber == inputDto.EmployeeId &&
                    att.WorkDate.Month == inputDto.Month + 1 &&
                    att.WorkDate.Year == inputDto.Year)
                    .OrderBy(att  => att.WorkDate)
                    .Select(att => new RowAttendanceDTO {
                        Date = ToIndoDate(att.WorkDate),
                        SignIn = ToIndoTime(att.SignIn),
                        SignOff = ToIndoTime(att.SignOff),
                        WorkDuration = GetWorkDuration(att.SignIn, att.SignOff)
                    });

                var totalPages = GetTotalPages(attendanceQuery.Count());
                attendanceQuery = attendanceQuery.Skip(GetSkip(page)).Take((int)_rowPerPage);

                dto = new IndexAttendaceDTO {
                    FullName = queryEmployee.FullName,
                    EmployeeLevel = queryEmployee.EmpType,
                    Tables = attendanceQuery.Count() > 0 ? attendanceQuery.ToList() : null,
                    TotalPages = totalPages
                };
            }
            return dto;
        }

        public string IsSignIn(string username) {
            using (var dbContext = new OfficeContext()) {
                var selectedEmployee = dbContext.Attendances.SingleOrDefault(emp => emp.EmployeeNumber == username &&
                emp.WorkDate == DateTime.Now.Date);

                if(selectedEmployee == null) {
                    return "Belum-Absen";
                }

                if (selectedEmployee.SignIn != null && selectedEmployee.SignOff == null) {
                    return "Sudah-Sign-In";
                }
                else if (selectedEmployee.SignIn != null && selectedEmployee.SignOff != null) {
                    return "Sudah-Absen";
                }
                return "Belum-Absen";
            }
        }

        public void SignIn(SignInSignOutDTO dto) {
            using(var dbContext = new OfficeContext()) {
                var selectedEmployee = dbContext.Employees.SingleOrDefault(emp => emp.EmployeeId == dto.EmployeeId);
                var attendance = new Attendance {
                    Id = GetAttendanceId(selectedEmployee.FirstName),
                    EmployeeNumber = dto.EmployeeId,
                    WorkDate = HTMLDateToDatabase(dto.WorkDate),
                    SignIn = HTMLTimeToDatabase(dto.SignIn)
                };
                dbContext.Attendances.Add(attendance);
                dbContext.SaveChanges();
            }
        }

        public void SignOut(SignInSignOutDTO dto) {
            using(var dbContext = new OfficeContext()) {
                var selectedAttendance = dbContext.Attendances.SingleOrDefault(emp => emp.EmployeeNumber == dto.EmployeeId &&
                emp.WorkDate == HTMLDateToDatabase(dto.WorkDate).Date);
                selectedAttendance.SignOff = HTMLTimeToDatabase(dto.SignOff);
                dbContext.SaveChanges();
            };
        }

        public List<DropdownDTO> GetYearDropdown() {
            var dropdown = new List<DropdownDTO>();
            for(var index = DateTime.Now.Year - 1; index <= DateTime.Now.Year + 20; index++) {
                dropdown.Add(new DropdownDTO {
                    Value = index,
                    DisplayName = index.ToString()
                });
            }
            return dropdown;
        }

        public List<DropdownDTO> GetMonthDropdown() {
            var dropdown = new List<DropdownDTO>();
            for(int index = 0; index <= 11; index++) {
                dropdown.Add(new DropdownDTO {
                    Value = index,
                    DisplayName = DateTimeFormatInfo.InvariantInfo.MonthNames[index]
                });
            }
            return dropdown;
        }
    }
}

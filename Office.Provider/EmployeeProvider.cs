using Office.DataAccess.Models;
using Office.DTO;
using Office.DTO.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.Provider {
    public class EmployeeProvider : BaseProvider {

        #region singleton
        private static EmployeeProvider _instance = new EmployeeProvider();

        public static EmployeeProvider GetSingleton() { return _instance; }

        private EmployeeProvider() { }
        #endregion
                
        public IndexEmployeeDTO GetEmployeeTable(int page, string role, string username) {
            IndexEmployeeDTO dto;
            using (var dbContext = new OfficeContext()) {
                var user = dbContext.Accounts.SingleOrDefault(acc => acc.Username == username);
                var query = dbContext.Employees
                    .Where(e => e.ResignDate == null)
                    .OrderBy(e => e.EmpType)
                    .ThenBy(e => e.JoinDate)
                    .ThenBy(e => e.FirstName)
                    .Select(e => new RowEmployeeDTO {
                        EmployeeId = e.EmployeeId,
                        FullName = GetFullName(e.FirstName, e.MiddleName, e.LastName),
                        JoinDate = ToIndoDate(e.JoinDate),
                        Status = e.EmpType
                    });
                if (role == "Manager") {
                    query = query.Where(e => e.Status == "Staff" || e.Status == "Part-Timer" || e.EmployeeId == user.EmployeeId);
                }
                var totalPages = GetTotalPages(query.Count());
                query = query.Skip(GetSkip(page)).Take((int)_rowPerPage);

                dto = new IndexEmployeeDTO {
                    Table = query.ToList(),
                    TotalPages = totalPages
                };
            }
            return dto;
        }

        public IndexEmployeeDetailDTO GetEmployeeDetail(string employeeID, string role) {
            IndexEmployeeDetailDTO dto;
            using(var dbContext = new OfficeContext()) {
                bool isAuthorized = (role == "Admin" || role == "Manager");
                var query = dbContext.Employees
                            .Where(emp => emp.EmployeeId == employeeID)
                            .Select(emp => new {
                                emp.EmployeeId,
                                emp.FirstName,
                                emp.MiddleName,
                                emp.LastName,
                                emp.JoinDate,
                                emp.Gender,
                                emp.BirthDate,
                                RecievedTasks = emp.TaskTaskRecievers.Select(t => new {
                                    t.TaskDate,
                                    t.TaskName
                                }),
                                GivenTasks = emp.TaskTaskGivers.Select(t => new {
                                    t.TaskDate,
                                    t.TaskName
                                })
                            }).SingleOrDefault();
                var taskQuery = query.RecievedTasks
                    .Concat(query.GivenTasks)
                    .OrderByDescending(t => t.TaskDate)
                    .Select(t => new RowEmployeeTaskDTO {
                        TaskDate = ToIndoDate(t.TaskDate),
                        TaskName = t.TaskName,
                    }).ToList();

                dto = new IndexEmployeeDetailDTO {
                    EmployeeID = query.EmployeeId,
                    EmployeeName = GetFullName(query.FirstName, query.MiddleName, query.LastName),
                    Age = GetEmployeeAge(query.BirthDate),
                    Gender = query.Gender,
                    JoinDate = ToIndoDate(query.JoinDate),
                    Tasks = isAuthorized ? taskQuery : new List<RowEmployeeTaskDTO>()
                };
                return dto;
            }
        }

        public void RegisterStaff(InsertEmployeeDTO dto) {
            using (var dbContext = new OfficeContext()) {
                int count = dbContext.Employees.Count();
                var hashpassword = BCrypt.Net.BCrypt.HashPassword(GetGenericPassword(dto.EmployeeLevel));
                var staffEntity = new Employee {
                    EmployeeId = GetEmployeeID(dto.FirstName, dto.EmployeeLevel, count),
                    FirstName = dto.FirstName,
                    MiddleName = dto.MiddleName,
                    LastName = dto.LastName,
                    BirthDate = HTMLDateToDatabase(dto.BirthDate),
                    JoinDate = HTMLDateToDatabase(DateTime.Now.ToString()),
                    Gender = dto.Gender,
                    EmpType = dto.EmployeeLevel,
                    Address = dto.Address,
                    Citizenship = dto.Citizenship
                };
                var accountEntity = new Account {
                    Username = dto.Username,
                    Password = hashpassword,
                    Role = dto.EmployeeLevel,
                    EmployeeId = staffEntity.EmployeeId,
                };
                dbContext.Employees.Add(staffEntity);
                dbContext.SaveChanges();
                dbContext.Accounts.Add(accountEntity);
                dbContext.SaveChanges();
            }
        }

        public UpdateEmployeeDTO GetSingleEmployee(string employeeId, string role) {
            UpdateEmployeeDTO dto;
            using (var dbContext = new OfficeContext()) {
                var selectedData = dbContext.Employees.SingleOrDefault(emp => emp.EmployeeId == employeeId);
                dto = new UpdateEmployeeDTO {
                    EmployeeID = employeeId,
                    FullName = GetFullName(selectedData.FirstName, selectedData.MiddleName, selectedData.LastName),
                    Address = selectedData.Address,
                    EmployeeLevel = selectedData.EmpType,
                    EmployeeLevelDropdown = GetEmployeeLevelDropdown(role)
                };
            }
            return dto;
        }

        public void UpdateEmployee(UpdateEmployeeDTO dto) {
            using (var dbContext = new OfficeContext()) {
                var selectedEntity = dbContext.Employees.SingleOrDefault(emp => emp.EmployeeId == dto.EmployeeID);
                selectedEntity.EmpType = dto.EmployeeLevel;
                if (!string.IsNullOrWhiteSpace(dto.Address)) {
                    selectedEntity.Address = dto.Address;
                }
                dbContext.SaveChanges();
            }
        }

        public void Resign(string employeeId) {
            using (var dbContext = new OfficeContext()) {
                var selectedStaffEntity = dbContext.Employees.SingleOrDefault(emp => emp.EmployeeId == employeeId);
                var selectedAttendanceEntity = dbContext.Attendances.Where(attendance => attendance.EmployeeNumber == employeeId).ToList();
                var selectedAccEntity = dbContext.Accounts.SingleOrDefault(acc => acc.EmployeeId == employeeId);

                dbContext.Attendances.RemoveRange(selectedAttendanceEntity);
                selectedStaffEntity.ResignDate = DateTime.Now;
                dbContext.Accounts.Remove(selectedAccEntity);
                dbContext.SaveChanges();
            }
        }

        public List<DropdownDTO> GetEmployeeLevelDropdown(string role) {
            var dropdown = new List<DropdownDTO>();
            var empLevels = Enum.GetValues(typeof(EmployeeLevel))
                    .Cast<EmployeeLevel>()
                    .ToList();
            if (role == "Manager") {
                empLevels = empLevels
                .Where(level => level != EmployeeLevel.MNG)
                .ToList();
            }
            foreach (var empLevel in empLevels) {
                string levelText = GetEmployeeLevel(empLevel);
                dropdown.Add(new DropdownDTO {
                    Value = levelText,
                    DisplayName = levelText
                });
            }
            return dropdown;
        }

        public List<DropdownDTO> GetManagerDropdown() {
            var dropdown = new List<DropdownDTO>();
            using (var dbContext = new OfficeContext()) {
                var manager = dbContext.Employees
                    .Where(e => e.EmpType.Equals("Manager"))
                    .Select(e => new DropdownDTO {
                        Value = e.EmployeeId,
                        DisplayName = GetFullName(e.FirstName, e.MiddleName, e.LastName)
                    });
                dropdown = manager.ToList();
            }
            return dropdown;
        }

        public List<DropdownDTO> GetStaffOrPartTimerDropdown() {
            var dropdown = new List<DropdownDTO>();
            using (var dbContext = new OfficeContext()) {
                var manager = dbContext.Employees
                    .Where(e => e.EmpType.Equals("Staff") || e.EmpType.Equals("Part-Time"))
                    .Where(e => e.ResignDate == null)
                    .Select(e => new DropdownDTO {
                        Value = e.EmployeeId,
                        DisplayName = GetFullName(e.FirstName, e.MiddleName, e.LastName)
                    });
                dropdown = manager.ToList();
            }
            return dropdown;
        }
    }
}

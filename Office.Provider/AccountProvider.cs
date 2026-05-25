using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Office.DataAccess.Models;
using Office.DTO;
using Office.DTO.Account;
using Office.DTO.Employee;

namespace Office.Provider {
    public class AccountProvider : BaseProvider {

        #region singleton
        private static AccountProvider _instance = new AccountProvider();

        public static AccountProvider GetSingleton() { return _instance; }

        private AccountProvider() { }
        #endregion
                
        public bool IsAuthenticated(LoginDTO dto) {
            using(var dbContext = new OfficeContext()) {
                var accountExist = dbContext.Accounts.SingleOrDefault(acc => acc.Username == dto.Username);
                if(accountExist != null) {
                    return BCrypt.Net.BCrypt.Verify(dto.Password, accountExist.Password);
                }
                return false;
            }
        }

        public string GetAccountRole(string username) {
            using(var dbContext = new OfficeContext()) {
                var role = dbContext.Accounts.SingleOrDefault(acc => acc.Username == username);
                return role.Role;
            }
        }

        public string GetUserFullName(string username) {
            using(var dbContext = new OfficeContext()) {
                var account = dbContext.Accounts.SingleOrDefault(acc => acc.Username == username);
                var employee = dbContext.Employees.SingleOrDefault(emp => emp.EmployeeId == account.EmployeeId);
                return GetFullName(employee.FirstName, employee.MiddleName, employee.LastName);
            }
        }

        public string GetAccountEmployeeId(string username) {
            using(var dbContext = new OfficeContext()) {
                var account = dbContext.Accounts.SingleOrDefault(acc => acc.Username == username);
                return account.EmployeeId;
            }
        }

        public void ChangePassword(ChangePasswordDTO dto) {
            var hashPassword = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            using (var dbContext = new OfficeContext()) {
                var selectedEntity = dbContext.Accounts.SingleOrDefault(acc => acc.Username == dto.Username);
                selectedEntity.Password = hashPassword;
                dbContext.SaveChanges();
            }
        }
    }
}

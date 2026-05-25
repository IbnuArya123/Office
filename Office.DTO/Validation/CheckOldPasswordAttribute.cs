using BCrypt.Net;
using Office.DataAccess.Models;
using Office.DTO.Account;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Validation {
    internal class CheckOldPasswordAttribute : ValidationAttribute {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) {
            try {
                if(value == null) {
                    return new ValidationResult(ErrorMessage);
                }
                string oldPassword = value.ToString();
                var dto = (ChangePasswordDTO)validationContext.ObjectInstance;
                bool isSame = IsOldPasswordSame(dto.Username, oldPassword);
                if (isSame) {
                    return ValidationResult.Success;
                }
            } catch {
                return new ValidationResult("Invalid Data Type");
            }
            return new ValidationResult(ErrorMessage);
        }

        public bool IsOldPasswordSame(string username, string password) {
            bool isSame = false;
            using(var dbContext = new OfficeContext()) {
                var account = dbContext.Accounts.SingleOrDefault(acc => acc.Username == username);
                isSame = BCrypt.Net.BCrypt.Verify(password, account.Password);
            }
            return isSame;
        }
    }
}

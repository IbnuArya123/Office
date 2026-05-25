using Microsoft.EntityFrameworkCore;
using Office.DataAccess.Models;
using Office.DTO.Account;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Validation {
    internal class CheckUsernameAndPassword : ValidationAttribute {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) {
            try {
                string password = value.ToString();
                var dto = (LoginDTO)validationContext.ObjectInstance;
                string username = dto.Username;
                bool isValid = IsAccountPasswordCorrect(username, password);
                if (isValid) {
                    return ValidationResult.Success;
                }
            } catch {
                return new ValidationResult("Invalid Data Type");
            }
            return new ValidationResult(ErrorMessage);
        }

        public bool IsAccountPasswordCorrect(string username, string password) {
            bool isValid = false;
            using(var dbContext = new OfficeContext()) {
                var account = dbContext.Accounts.SingleOrDefault(acc => EF.Functions.Collate(acc.Username, "Latin1_General_BIN") == username);
                if(account == null) {
                    return isValid;
                }
                isValid = BCrypt.Net.BCrypt.Verify(password, account.Password);
            }

            return isValid;
        }
    }
}

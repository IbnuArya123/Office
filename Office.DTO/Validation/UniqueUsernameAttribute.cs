using Office.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Validation {
    internal class UniqueUsernameAttribute : ValidationAttribute {
        public override bool IsValid(object? value) {
            if (value == null) return true;
            string username = value.ToString();
            return !FoundSameUsername(username);
        }

        public bool FoundSameUsername(string username) {
            bool found = false;
            using (var dbContext = new OfficeContext()) {
                found = dbContext.Accounts.Any(acc => acc.Username == username);
            }
            return found;
        }
    }
}

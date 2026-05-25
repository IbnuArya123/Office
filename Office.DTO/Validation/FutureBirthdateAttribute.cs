using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Validation {
    internal class FutureBirthdateAttribute : ValidationAttribute {
        public override bool IsValid(object? value) {
            if (value == null) {
                return true;
            }
            DateTime birthdate = DateTime.Parse(value.ToString()!);
            return birthdate < DateTime.Now;
        }
    }
}

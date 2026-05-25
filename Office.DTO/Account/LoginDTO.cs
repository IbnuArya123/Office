using Office.DTO.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Account {
    public class LoginDTO {
        [Required(ErrorMessage = "Harap masukkan Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Harap masukkan Password")]
        [CheckUsernameAndPassword(ErrorMessage = "Username atau Password salah")]
        public string Password { get; set; }
    }
}

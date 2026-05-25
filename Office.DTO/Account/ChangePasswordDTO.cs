using Office.DTO.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Account {
    public class ChangePasswordDTO {
        public string Username { get; set; }

        [Required(ErrorMessage = "Harap masukkan password lama anda")]
        [CheckOldPassword(ErrorMessage = "Harap masukkan password lama anda")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Harap masukkan password baru anda")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Harap masukkan konfirmasi password baru anda")]
        [Compare("NewPassword", ErrorMessage = "Password tidak sama")]
        public string NewPasswordConfirmation { get; set; }
    }
}

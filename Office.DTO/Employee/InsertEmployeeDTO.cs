using Office.DTO.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Employee {
    public class InsertEmployeeDTO {
        public string? EmployeeID { get; set; }

        [Required(ErrorMessage = "Harap masukkan username")]
        [UniqueUsername(ErrorMessage = "Username ini sudah ada")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Masukkan nama depan")]
        public string FirstName {  get; set; }
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Masukkan nama belakang")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Masukkan tanggal lahir")]
        [FutureBirthdate(ErrorMessage = "Masukkan tanggal lahir yang benar")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = "Masukkan gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Masukkan kependudukan")]
        public string Citizenship { get; set; }

        [Required(ErrorMessage = "Masukkan alamat")]
        public string Address { get; set; }
        public List<DropdownDTO>? EmployeeLevelDropdown { get; set; }

        [Required(ErrorMessage = "Masukkan level pegawai")]
        public string EmployeeLevel { get; set; }
    }
}

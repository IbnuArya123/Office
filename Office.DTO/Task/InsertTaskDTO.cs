using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Task {
    public class InsertTaskDTO {
        [Required(ErrorMessage = "Masukkan nama task")]
        public string TaskName { get; set; }
        [Required(ErrorMessage = "Masukkan tanggal task")]
        public string TaskDate { get; set; }
        public string? TaskGiver { get; set; }
        [Required(ErrorMessage = "Masukkan pegawai yang menerima task")]
        public string TaskReciever { get; set; }
    }
}

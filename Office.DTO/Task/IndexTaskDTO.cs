using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Task {
    public class IndexTaskDTO {
        public List<RowTaskDTO> Table {  get; set; }
        public int TotalPages { get; set; }
    }
}

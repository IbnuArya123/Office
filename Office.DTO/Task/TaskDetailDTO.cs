using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.DTO.Task {
    public class TaskDetailDTO {
        public string TaskID { get; set; }
        public string TaskName { get; set; }
        public string TaskDate { get; set; }
        public string TaskGiver {  get; set; }
        public string TaskReciever { get; set; }
    }
}

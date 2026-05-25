using System;
using System.Collections.Generic;

namespace Office.DataAccess.Models
{
    public partial class Task
    {
        public string TaskId { get; set; } = null!;
        public string TaskName { get; set; } = null!;
        public string? TaskGiverId { get; set; }
        public string? TaskRecieverId { get; set; }
        public DateTime TaskDate { get; set; }

        public virtual Employee? TaskGiver { get; set; }
        public virtual Employee? TaskReciever { get; set; }
    }
}

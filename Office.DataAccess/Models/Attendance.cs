using System;
using System.Collections.Generic;

namespace Office.DataAccess.Models
{
    public partial class Attendance
    {
        public string Id { get; set; } = null!;
        public string? EmployeeNumber { get; set; }
        public DateTime WorkDate { get; set; }
        public TimeSpan? SignIn { get; set; }
        public TimeSpan? SignOff { get; set; }

        public virtual Employee? EmployeeNumberNavigation { get; set; }
    }
}

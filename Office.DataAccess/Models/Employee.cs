using System;
using System.Collections.Generic;

namespace Office.DataAccess.Models
{
    public partial class Employee
    {
        public Employee()
        {
            Accounts = new HashSet<Account>();
            Attendances = new HashSet<Attendance>();
            TaskTaskGivers = new HashSet<Task>();
            TaskTaskRecievers = new HashSet<Task>();
        }

        public string EmployeeId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string? Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? ResignDate { get; set; }
        public string EmpType { get; set; } = null!;
        public string? Address { get; set; }
        public string? Citizenship { get; set; }

        public virtual ICollection<Account> Accounts { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
        public virtual ICollection<Task> TaskTaskGivers { get; set; }
        public virtual ICollection<Task> TaskTaskRecievers { get; set; }
    }
}

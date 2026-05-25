using System;
using System.Collections.Generic;

namespace Office.DataAccess.Models
{
    public partial class Account
    {
        public string Username { get; set; } = null!;
        public string? Password { get; set; }
        public string? Role { get; set; }
        public string? EmployeeId { get; set; }

        public virtual Employee? Employee { get; set; }
    }
}

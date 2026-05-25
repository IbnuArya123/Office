using System;
using System.Collections.Generic;

namespace Office.DataAccess.Models
{
    public partial class TimeOffRequest
    {
        public string Id { get; set; } = null!;
        public string? Requesting { get; set; }
        public DateTime StartDayOff { get; set; }
        public DateTime EndDayOff { get; set; }
        public string? Approval { get; set; }
        public string? Reason { get; set; }
        public string? RequestStatus { get; set; }

        public virtual Employee? ApprovalNavigation { get; set; }
        public virtual Employee? RequestingNavigation { get; set; }
    }
}

using System;

namespace Fresher_Onboarding___Performance_Tracking_System.Models
{
    public class WFHRequest
    {
        public int Id { get; set; }
        public int FresherId { get; set; }
        public string FresherName { get; set; }   
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } = "Pending"; 
        public int? ApproverId { get; set; }
        public string ApproverName { get; set; } 
        public DateTime? ApprovedAt { get; set; }
    }
}

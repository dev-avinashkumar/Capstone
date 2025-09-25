using System;

namespace Fresher_Onboarding___Performance_Tracking_System.Models
{
    public class Assessment
    {
        public int Id { get; set; }
        public int FresherId { get; set; }          
        public string Type { get; set; }          
        public int Score { get; set; }
        public string Comments { get; set; }
        public int? SubmittedById { get; set; }     
        public string SubmittedByName { get; set; } 
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}

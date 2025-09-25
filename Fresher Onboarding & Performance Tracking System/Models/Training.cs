using System;

namespace Fresher_Onboarding___Performance_Tracking_System.Models
{
    public class Training
    {
        public int Id { get; set; }
        public int FresherId { get; set; }
        public string FresherName { get; set; }   
        public string Title { get; set; }        
        public string Description { get; set; }   
        public int DurationDays { get; set; }     
        public string Status { get; set; } = "Assigned"; 
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public int MentorId { get; set; }
        public string MentorName { get; set; } 
    }
}

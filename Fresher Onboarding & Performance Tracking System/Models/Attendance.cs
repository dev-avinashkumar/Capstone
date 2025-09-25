using System;

namespace Fresher_Onboarding___Performance_Tracking_System.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int FresherId { get; set; }     
        public string FresherName { get; set; } 
        public DateTime Date { get; set; }
        public string Status { get; set; }     
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
    }
}

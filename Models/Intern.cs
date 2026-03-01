using System;

namespace InternManagementSystem.Models
{
    public class Intern
    {
        public int     Id             { get; set; }
        public string  InternNumber   { get; set; }
        public string  FirstName      { get; set; }
        public string  LastName       { get; set; }
        public string  FullName       => $"{FirstName} {LastName}";
        public string  Email          { get; set; }
        public string  Phone          { get; set; }
        public string  University     { get; set; }
        public string  FieldOfStudy   { get; set; }
        public string  Qualification  { get; set; }
        public string  Division       { get; set; }   // Career division / business unit
        public string  Skills         { get; set; }   // Comma-separated technical & soft skills
        public int?    DepartmentId   { get; set; }
        public string  DepartmentName { get; set; }
        public int?    SupervisorId   { get; set; }
        public string  SupervisorName { get; set; }
        public int?    UserId         { get; set; }   // linked system account
        public DateTime? StartDate    { get; set; }
        public DateTime? EndDate      { get; set; }
        public string  Status         { get; set; }   // "Active" | "Completed" | "Terminated"
        public string  Notes          { get; set; }
        public DateTime CreatedAt     { get; set; }
        public DateTime UpdatedAt     { get; set; }

        public string DurationDisplay
        {
            get
            {
                if (StartDate == null) return "N/A";
                var end    = EndDate ?? DateTime.Today;
                var months = ((end.Year - StartDate.Value.Year) * 12) + end.Month - StartDate.Value.Month;
                return months == 1 ? "1 month" : $"{months} months";
            }
        }

        public override string ToString() => FullName;
    }
}

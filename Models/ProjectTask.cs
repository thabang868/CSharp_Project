using System;

namespace InternManagementSystem.Models
{
    public class ProjectTask
    {
        public int      Id                 { get; set; }
        public int      ProjectId          { get; set; }
        public string   ProjectTitle       { get; set; }   // populated by JOIN
        public string   Title              { get; set; }
        public string   Description        { get; set; }
        public string   Status             { get; set; } = "Doing";  // "Doing" | "Done"
        public int?     CreatedByUserId    { get; set; }
        public DateTime CreatedAt          { get; set; }
        public DateTime UpdatedAt          { get; set; }

        public bool IsDone => Status == "Done";
    }
}

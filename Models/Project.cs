using System;

namespace InternManagementSystem.Models
{
    public class Project
    {
        public int      Id                   { get; set; }
        public int      InternId             { get; set; }
        public string   InternName           { get; set; }   // populated by JOIN
        public string   InternDept           { get; set; }   // populated by JOIN
        public string   Title                { get; set; }
        public string   Description          { get; set; }
        public DateTime? StartDate           { get; set; }
        public DateTime? DueDate             { get; set; }
        public string   Status               { get; set; } = "In Progress";
        public int      Progress             { get; set; }   // 0 – 100
        public int?     ApprovedByStaffId    { get; set; }
        public int?     ApprovedByUserId     { get; set; }
        public string   ApprovedByName       { get; set; }   // populated by JOIN
        public DateTime? ApprovedAt          { get; set; }
        public string   ProcessType          { get; set; } = "Agile";
        public string   Duration             { get; set; }
        public int?     DeptId               { get; set; }
        public string   DeptName             { get; set; }   // populated by JOIN
        public string   Notes                { get; set; }
        public string   PriorityFlag         { get; set; }   // null | "Red" | "Yellow" | "Green"
        public int?     ManagerId            { get; set; }
        public string   ManagerName          { get; set; }   // populated by JOIN
        public DateTime CreatedAt            { get; set; }
        public DateTime UpdatedAt            { get; set; }

        public bool   IsApproved      => ApprovedAt.HasValue;
        public string FlagEmoji       => PriorityFlag == "Red"    ? "🔴"
                                       : PriorityFlag == "Yellow" ? "🟡"
                                       : PriorityFlag == "Green"  ? "🟢" : "";
        public string ProgressDisplay => $"{Progress}%";
        public bool   IsOverdue       => DueDate.HasValue && DueDate.Value < DateTime.Today && Status != "Completed";
    }
}

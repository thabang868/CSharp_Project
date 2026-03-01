using System;

namespace InternManagementSystem.Models
{
    public class User
    {
        public int      Id              { get; set; }
        public string   Username        { get; set; }
        public string   PasswordHash    { get; set; }
        public string   Email           { get; set; }
        public string   Role            { get; set; }   // "Admin" | "Manager" | "Candidate"
        public string   AccessLevel     { get; set; } = "ReadOnly";
        public DateTime  CreatedAt      { get; set; }
        public DateTime? LastLogin      { get; set; }
        public bool      IsActive       { get; set; }
        // Approval workflow
        public bool      EmailVerified  { get; set; }
        public string    ApprovalStatus { get; set; } = "Approved";  // Pending | Approved | Rejected
        public int?      ApprovedBy     { get; set; }
        public DateTime? ApprovedAt     { get; set; }
        public string    RejectionReason { get; set; }

        // Role helpers
        public bool IsAdmin     => Role?.ToLower() == "admin";
        public bool IsStaff     => Role?.ToLower() == "manager" || Role?.ToLower() == "staff" || IsAdmin;
        public bool IsCandidate => Role?.ToLower() == "candidate";

        // Permission hierarchy: FullControl > WriteModify > ReadExecute > ReadOnly
        // Admin always has FullControl regardless of stored access_level
        public bool HasFullControl   => IsAdmin || AccessLevel == "FullControl";
        public bool HasWriteAccess   => HasFullControl || AccessLevel == "WriteModify";
        public bool HasApproveAccess => HasWriteAccess || AccessLevel == "ReadExecute";

        public string AccessLevelDisplay => AccessLevel switch
        {
            "FullControl" => "Full Control",
            "WriteModify" => "Write / Modify",
            "ReadExecute" => "Read & Execute",
            _             => "Read-Only"
        };
    }
}

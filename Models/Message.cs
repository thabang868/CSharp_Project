using System;

namespace InternManagementSystem.Models
{
    public class Message
    {
        public int      Id              { get; set; }
        public int?     SenderUserId    { get; set; }
        public string   SenderName      { get; set; }   // populated by JOIN
        public string   SenderEmail     { get; set; }   // populated by JOIN
        public string   Subject         { get; set; }
        public string   Body            { get; set; }
        public bool     IsRead          { get; set; }
        public int?     ParentId        { get; set; }
        public DateTime CreatedAt       { get; set; }
        public int?     RecipientUserId { get; set; }
        public string   RecipientName   { get; set; }   // populated by JOIN
        public string   RecipientEmail  { get; set; }   // populated by JOIN
        public string   RecipientType   { get; set; }   // empty = direct; "Broadcast"|"Project" = notification

        public bool   IsReply     => ParentId.HasValue;
        public bool   IsBroadcast => !string.IsNullOrEmpty(RecipientType);

        public string TimeAgo
        {
            get
            {
                var diff = DateTime.Now - CreatedAt;
                if (diff.TotalMinutes < 2)  return "just now";
                if (diff.TotalHours   < 1)  return $"{(int)diff.TotalMinutes}m ago";
                if (diff.TotalDays    < 1)  return $"{(int)diff.TotalHours}h ago";
                if (diff.TotalDays    < 7)  return $"{(int)diff.TotalDays}d ago";
                return CreatedAt.ToString("dd MMM yyyy");
            }
        }
    }
}

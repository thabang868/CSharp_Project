using System;
using System.Drawing;

namespace InternManagementSystem.Models
{
    /// <summary>Represents a single conversation thread in the messaging panel.</summary>
    public class Conversation
    {
        public int      OtherUserId  { get; set; }
        public string   OtherName    { get; set; }
        public string   OtherEmail   { get; set; }
        public string   OtherRole    { get; set; }
        public string   LastSubject  { get; set; }
        public string   LastBody     { get; set; }
        public DateTime LastAt       { get; set; }
        public int      UnreadCount  { get; set; }

        public string TimeAgo
        {
            get
            {
                var diff = DateTime.Now - LastAt;
                if (diff.TotalMinutes < 2)  return "just now";
                if (diff.TotalHours   < 1)  return $"{(int)diff.TotalMinutes}m ago";
                if (diff.TotalDays    < 1)  return $"{(int)diff.TotalHours}h ago";
                if (diff.TotalDays    < 7)  return $"{(int)diff.TotalDays}d ago";
                return LastAt.ToString("dd MMM");
            }
        }

        public string Initials
        {
            get
            {
                var parts = (OtherName ?? "?").Split(
                    new[] { ' ', '@' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    return string.Concat(parts[0][0], parts[1][0]).ToUpper();
                return parts.Length > 0
                    ? parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper()
                    : "?";
            }
        }

        public Color AvatarColor
        {
            get
            {
                switch ((OtherRole ?? "").ToLower())
                {
                    case "admin":     return Color.FromArgb(31, 41, 55);
                    case "manager":   return Color.FromArgb(6, 162, 180);
                    case "candidate": return Color.FromArgb(59, 130, 246);
                    default:          return Color.FromArgb(107, 114, 128);
                }
            }
        }
    }
}

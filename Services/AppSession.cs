using InternManagementSystem.Models;

namespace InternManagementSystem.Services
{
    public static class AppSession
    {
        public static User CurrentUser    { get; private set; }
        public static int? LinkedInternId { get; private set; }   // set when a Candidate logs in

        public static bool IsLoggedIn   => CurrentUser != null;
        public static bool IsAdmin      => CurrentUser?.IsAdmin      ?? false;
        public static bool IsCandidate  => CurrentUser?.IsCandidate  ?? false;

        public static bool CanWrite     => CurrentUser?.HasWriteAccess   ?? false;
        public static bool CanDelete    => CurrentUser?.HasFullControl    ?? false;
        public static bool CanApprove   => CurrentUser?.HasApproveAccess  ?? false;

        public static void Login(User user, int? linkedInternId = null)
        {
            CurrentUser    = user;
            LinkedInternId = linkedInternId;
        }

        public static void Logout()
        {
            CurrentUser    = null;
            LinkedInternId = null;
        }
    }
}

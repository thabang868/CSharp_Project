using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace InternManagementSystem.Services
{
    /// <summary>
    /// Sends transactional emails via SMTP (Gmail or any provider).
    /// Configure in App.config under appSettings.
    /// If SmtpUsername is empty the service is considered unconfigured.
    /// </summary>
    public static class EmailService
    {
        /// <summary>Returns true when SMTP credentials are set in App.config.</summary>
        public static bool IsConfigured =>
            !string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["SmtpUsername"]);

        /// <summary>Generates a random 6-digit verification code.</summary>
        public static string GenerateCode() =>
            new Random().Next(100000, 999999).ToString();

        /// <summary>
        /// Sends a verification code email to the recipient.
        /// Throws if SMTP fails — caller should catch and handle gracefully.
        /// </summary>
        public static void SendVerificationCode(string toEmail, string recipientName, string code)
        {
            string host  = ConfigurationManager.AppSettings["SmtpHost"]     ?? "smtp.gmail.com";
            int    port  = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
            string uname = ConfigurationManager.AppSettings["SmtpUsername"] ?? "";
            string pwd   = ConfigurationManager.AppSettings["SmtpPassword"] ?? "";
            bool   ssl   = bool.Parse(ConfigurationManager.AppSettings["SmtpSsl"] ?? "true");
            string from  = ConfigurationManager.AppSettings["SmtpFromAddress"] ?? uname;

            using (var client = new SmtpClient(host, port))
            {
                client.Credentials    = new NetworkCredential(uname, pwd);
                client.EnableSsl      = ssl;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.Timeout        = 15000;

                var msg = new MailMessage(from, toEmail)
                {
                    Subject    = "Candidate Management System — Account Verification",
                    IsBodyHtml = true,
                    Body       = BuildEmailBody(recipientName, code)
                };
                client.Send(msg);
            }
        }

        private static string BuildEmailBody(string name, string code) => $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:540px;margin:auto'>
  <div style='background:#1a2e4a;padding:24px 28px;border-radius:6px 6px 0 0'>
    <h2 style='color:#ffffff;margin:0;font-size:20px'>Candidate Management System</h2>
    <p style='color:#9bb8d3;margin:4px 0 0;font-size:13px'>Gijima ICT</p>
  </div>
  <div style='background:#f8fafc;padding:32px 28px;border:1px solid #e2e8f0;
              border-top:none;border-radius:0 0 6px 6px'>
    <p style='font-size:16px;color:#1e293b;margin-top:0'>Hi <strong>{name}</strong>,</p>
    <p style='color:#475569;line-height:1.6'>
      Your account has been registered in the Candidate Management System.
      Please use the verification code below to activate your account:
    </p>
    <div style='text-align:center;margin:28px 0'>
      <span style='font-size:38px;font-weight:bold;letter-spacing:12px;
                   color:#1a2e4a;background:#e8f0fe;padding:16px 24px;
                   border-radius:8px;display:inline-block'>{code}</span>
    </div>
    <p style='color:#64748b;line-height:1.6'>
      Enter this code in the verification dialog that is currently open on screen.
    </p>
    <p style='color:#94a3b8;font-size:12px;border-top:1px solid #e2e8f0;
              padding-top:16px;margin-bottom:0'>
      This code expires in 15 minutes. If you did not request this,
      please contact your manager or system administrator immediately.
    </p>
  </div>
</div>";
    }
}

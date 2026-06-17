using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DriveHub.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        private readonly IConfiguration _configuration;

        public EmailSender(ILogger<EmailSender> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("DRIVEHUB", "noreply@drivehub.com"));
            email.To.Add(new MailboxAddress("", toEmail));
            email.Subject = subject;

            // Branded HTML email with DRIVEHUB logo
            var htmlContent = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4; }}
                    .container {{ max-width: 600px; margin: 20px auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; }}
                    .header {{ background-color: #1a1a2e; text-align: center; padding: 30px 20px; }}
                    .logo {{ font-size: 42px; font-weight: bold; color: #ffffff; }}
                    .tagline {{ font-size: 14px; color: #cccccc; }}
                    .content {{ padding: 40px 30px; color: #333333; }}
                    .button {{ display: inline-block; background-color: #e74c3c; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; }}
                    .footer {{ background-color: #f8f9fa; text-align: center; padding: 20px; font-size: 12px; color: #999999; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <div class='logo'>DRIVEHUB</div>
                        <div class='tagline'>FIND IT. DRIVE IT. OWN IT.</div>
                    </div>
                    <div class='content'>
                        {message}
                    </div>
                    <div class='footer'>
                        <p>© 2024 DRIVEHUB. All rights reserved.</p>
                        <p>FIND IT. DRIVE IT. OWN IT.</p>
                    </div>
                </div>
            </body>
            </html>
            ";

            email.Body = new TextPart("html") { Text = htmlContent };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync("smtp-relay.sendinblue.com", 587, false);
                await client.AuthenticateAsync(_configuration["Brevo:Login"], _configuration["Brevo:Password"]);
                await client.SendAsync(email);
                await client.DisconnectAsync(true);
            }
        }
    }
}
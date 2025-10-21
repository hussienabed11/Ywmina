using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using Ywmina.Core.Interface;
using TextFormat = MimeKit.Text.TextFormat;

namespace Ywmina.Core.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var emailSettings = _config.GetSection("EmailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["SenderEmail"]));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            // استخدام BodyBuilder لتحسين الأداء
            var builder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = builder.ToMessageBody();

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            try
            {
                // اتصل بشكل أسرع بدون مصافحة SSL إضافية
                await smtp.ConnectAsync(
                    emailSettings["SmtpServer"],
                    int.Parse(emailSettings["Port"]),
                    MailKit.Security.SecureSocketOptions.Auto
                );

                // استخدم AuthenticateAsync في حالة الضرورة فقط
                if (!string.IsNullOrWhiteSpace(emailSettings["Username"]))
                {
                    await smtp.AuthenticateAsync(emailSettings["Username"], emailSettings["Password"]);
                }

                // إرسال الرسالة بدون تأخير
                await smtp.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ فشل إرسال البريد: {ex.Message}");
                throw;
            }
            finally
            {
                // قطع الاتصال بلُطف
                await smtp.DisconnectAsync(true);
            }
        }


    }
}

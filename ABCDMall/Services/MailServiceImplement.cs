using System.Diagnostics;
using System.Net.Mail;
using System.Net;

namespace ABCDMall.Services
{
    public class MailServiceImplement : MailService
    {
        private IConfiguration configuration;

        public MailServiceImplement(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public bool Send(string from, string to, string subject, string body)
        {
            try
            {
                var host = configuration["Gmail:Host"].ToString();
                var port = int.Parse(configuration["Gmail:Port"].ToString());
                var username = configuration["Gmail:Username"].ToString();
                var password = configuration["Gmail:Password"].ToString();
                var enable = bool.Parse(configuration["Gmail:SMTP:starttls:enable"].ToString());
                var smtpCLient = new SmtpClient()
                {
                    Host = host,
                    Port = port,
                    EnableSsl = enable,
                    Credentials = new NetworkCredential(username, password)
                };

                var mailMessage = new MailMessage(from, to, subject, body);
                mailMessage.IsBodyHtml = true;

                smtpCLient.Send(mailMessage);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
    }
}

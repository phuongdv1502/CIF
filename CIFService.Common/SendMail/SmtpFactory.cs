using System;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using CIFService.Common.SendMail.Model;

namespace CIFService.Common.SendMail
{
    public abstract class SmtpFactory
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        protected SmtpFactory()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-us");
        }

        public virtual async Task<string> SendAsync(MailAddress mailFrom, MailAddress mailTo, MailAddress reply, string subject, string body, SmtpInfo smtp)
        {
            //validate param input
            var errorMsg = ValidateParam.ValidateParamForSendMail(mailFrom, mailTo, subject, body, smtp);
            if (!string.Equals(string.Empty, errorMsg))
            {
                return errorMsg;
            }
            try
            {
                //Send mail.
                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Host = smtp.SmtpHost;
                    smtpClient.Port = smtp.SmtpPort;
                    smtpClient.UseDefaultCredentials = false;
                    if (smtp.HasAuthentication)
                    {
                        smtpClient.Credentials = new NetworkCredential(smtp.AuthenticationUserName,
                                                                       smtp.AuthenticationPassword);
                    }

                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.EnableSsl = true;

                    using (var mailMessage = new MailMessage())
                    {
                        mailMessage.From = mailFrom;

                        mailMessage.To.Add(mailTo);
                        mailMessage.Subject = subject;
                        mailMessage.Body = body;
                        mailMessage.IsBodyHtml = true;
                        mailMessage.Priority = MailPriority.Low;

                        smtpClient.Send(mailMessage);
                        return string.Empty;
                    }
                }
            }
            catch (Exception)
            {
                errorMsg = Constants.Exception.ToString();
            }
            return errorMsg;
        }
    }
}

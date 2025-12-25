using System.Net.Mail;
using CIFService.Common.SendMail.Model;

namespace CIFService.Common.SendMail
{
    public class ValidateParam
    {
        public static string ValidateParamForSendMail(MailAddress mailFrom, MailAddress mailTo, string subject, string body,
                                             SmtpInfo smtp)
        {
            var errorMsg = string.Empty;
            if (mailFrom == null)
            {
                errorMsg = Constants.MailFromNull.ToString();
            }

            if (mailTo == null)
            {
                errorMsg = Constants.MailToNull.ToString();
            }

            if (subject == null)
            {
                errorMsg = Constants.SubjectNull.ToString();
            }

            if (body == null)
            {
                errorMsg = Constants.BodyNull.ToString();
            }

            if (smtp == null)
            {
                errorMsg = Constants.SmtpNull.ToString();
            }
            return errorMsg;
        }

    }
}

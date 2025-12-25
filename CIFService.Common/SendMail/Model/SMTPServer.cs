using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Common.SendMail.Model
{
    public class SMTPServer
    {
        public string Server { get; set; }
        public int Port { get; set; }
        public string EmailSender { get; set; }
    }
}

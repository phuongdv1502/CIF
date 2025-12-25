namespace CIFService.Common.SendMail.Model
{
    public class SenderData
    {

        public string address { get; set; }

        public string created_at { get; set; }

        public string sent { get; set; }

        public bool is_enabled { get; set; }

        public int hard_bounces { get; set; }

        public int soft_bounces { get; set; }

        public int rejects { get; set; }

        public int complaints { get; set; }

        public int unsubs { get; set; }

        public int opens { get; set; }

        public int clicks { get; set; }
    }


    public class SendingStats
    {

        public int sent { get; set; }

        public int hard_bounces { get; set; }

        public int soft_bounces { get; set; }

        public int rejects { get; set; }

        public int complaints { get; set; }

        public int unsubs { get; set; }

        public int opens { get; set; }

        public int unique_opens { get; set; }

        public int clicks { get; set; }

        public int unique_clicks { get; set; }
    }


    public class Days
    {

        public SendingStats today { get; set; }

        public SendingStats last_7_days { get; set; }

        public SendingStats last_30_days { get; set; }

        public SendingStats last_60_days { get; set; }

        public SendingStats last_90_days { get; set; }

        public SendingStats all_time { get; set; }

    }


    public class UserInformation
    {

        public string username { get; set; }

        public string created_at { get; set; }

        public string public_id { get; set; }

        public int reputation { get; set; }

        public int hourly_quota { get; set; }

        public int backlog { get; set; }

        public Days stats { get; set; }
    }
}

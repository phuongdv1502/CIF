using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CIFService.Common.Utils
{
    public static class Utils
    {
        public static DateTime GetDateFrom(DateTime dateFrom, int timeZone)
        {
            return new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 0, 0, 0).AddHours(-timeZone);
        }

        public static DateTime GetDateTo(DateTime dateTo, int timeZone)
        {
            return new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0).AddDays(1).AddHours(-timeZone);
        }

        public static DateTime GetUTCDateOnly(DateTime inputDateTime)
        {
            return inputDateTime.ToUniversalTime().Date;
        }

        public static DateTime GetUTCDateTime(DateTime inputDateTime)
        {
            return inputDateTime.ToUniversalTime();
        }

        public static string GetFormatDate(DateTime inputDateTime, string format)
        {
            return inputDateTime.ToString(format);
        }

        /// <summary>
        /// Chuyển datetime sang string dạng dd-MM-yyyy
        /// </summary>
        /// <param name="inputDateTime"></param>
        /// <returns></returns>
        public static string DateToStringVN(DateTime inputDateTime)
        {
            return inputDateTime.ToString("dd-MM-yyyy");
        }

        /// <summary>
        /// Chuyển string sang ngày tháng định dạng dd-MM-yyyy
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static DateTime StringToDateVN(string input)
        {
            string[] part = input.Split('-');
            return new DateTime(int.Parse(part[2]), int.Parse(part[1]), int.Parse(part[0]), 0, 0, 0);
        }


        public static string GetRelativeTimeAgo(DateTime dateTime)
        {
            const int SECOND = 1;
            const int MINUTE = 60 * SECOND;
            const int HOUR = 60 * MINUTE;
            const int DAY = 24 * HOUR;
            const int MONTH = 30 * DAY;

            var ts = new TimeSpan(DateTime.UtcNow.Ticks - dateTime.Ticks);
            double delta = Math.Abs(ts.TotalSeconds);

            if (delta < 1 * MINUTE)
                return ts.Seconds == 1 ? "one second ago" : (ts.Seconds == 0 ? 1 : ts.Seconds) + " seconds ago";

            if (delta < 2 * MINUTE)
                return "a minute ago";

            if (delta < 45 * MINUTE)
                return ts.Minutes + " minutes ago";

            if (delta < 90 * MINUTE)
                return "an hour ago";

            if (delta < 24 * HOUR)
                return ts.Hours + " hours ago";

            if (delta < 48 * HOUR)
                return "yesterday";

            if (delta < 30 * DAY)
                return ts.Days + " days ago";

            if (delta < 12 * MONTH)
            {
                int months = Convert.ToInt32(Math.Floor((double)ts.Days / 30));
                return months <= 1 ? "one month ago" : months + " months ago";
            }

            return "";
        }

        public static string RemoveSpecial(string input, string[] removeCharacters)
        {
            foreach (var itemRemove in removeCharacters)
            {
                input = Regex.Replace(input, itemRemove, "");
            }
            return input;
        }

        public static string GetFileNameWithoutExt(string fileName)
        {
            // get name without extention
            var arr = fileName.Split(".");
            if (arr.Length > 1)
                return fileName.Split(".")[0];

            return fileName;
        }

        public static string ConvertFilename(string fileName)
        {
            return fileName.Trim().Replace(" ", "_").Replace("/", "_").Replace("\\", "_");
        }


        public static string GenCifCode(string year)
        {
            if (string.IsNullOrEmpty(year))
            {
                year = (DateTime.Now.Year + "").Substring((DateTime.Now.Year + "").Length - 2, 2);
            }
            else
            {
                year = year.Substring(year.Length - 2, 2);
            }
            Random RandNum = new Random();
            int RandomNumber = RandNum.Next(10000000, 99999999);
            return year + "" + RandomNumber;
        }
        public static string RemoveSpecialCharacters(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

           
            string removableChars = Regex.Escape(@"@&'()<>#/\<>");
            string pattern = "[" + removableChars + "]";

            text = Regex.Replace(text, pattern, "");

            return text;
        }
        public static long? ConvertToUnixTimeStamp(DateTime? dateTime)
        {
            if (!dateTime.HasValue || dateTime == DateTime.MinValue) return null;

            var date = DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
            var dateTimeOffset = new DateTimeOffset(date);
            return dateTimeOffset.ToLocalTime().ToUnixTimeSeconds();
        }
        public static long? ConvertDateToUnixTimeStamp(DateTime? dateTime)
        {
            if (!dateTime.HasValue || dateTime == DateTime.MinValue) return null;
            var date = DateTime.SpecifyKind(dateTime.Value.Date, DateTimeKind.Utc);
            var dateTimeOffset = new DateTimeOffset(date.Date.AddHours(12));
            return dateTimeOffset.ToLocalTime().ToUnixTimeSeconds();
        }
        public static DateTime? ConvertToDateTime(long? unixTimeStamp)
        {
            if (!unixTimeStamp.HasValue) return null;

            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp.Value).ToLocalTime();
            return dtDateTime;
        }

    }
}

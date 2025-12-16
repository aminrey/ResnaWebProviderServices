using System;
using MD.PersianDateTime.Standard;

namespace ResnaWebServices.CommonLayer.PublicClasses
{
    public static class ConvertDateTime
    {

        public static DateTime ConvertShamsiToMiladi(string date)
        {
            PersianDateTime persianDateTime = PersianDateTime.Parse(date);
            return persianDateTime.ToDateTime();
        }

        public static string ConvertMiladiToShamsi(this DateTime? date, string format)
        {
            PersianDateTime persianDateTime = new PersianDateTime(date);
            return persianDateTime.ToString(format);
        }

        public static string ToPersianDate(this DateTime date)
        {
            PersianDateTime persianDateTime = new PersianDateTime(date);
            return persianDateTime.ToString("yyyy/MM/dd");
        }

        public static string ToPersianDate(this DateTime? date)
        {
            if (date == null)
                return string.Empty;
            
            PersianDateTime persianDateTime = new PersianDateTime(date);
            return persianDateTime.ToString("yyyy/MM/dd");
        }

        public static string ConvertShamsiToMiladi(DateTime? docDate)
        {
            if (docDate == null)
                return string.Empty;
            
            PersianDateTime persianDateTime = new PersianDateTime(docDate);
            return persianDateTime.ToString("yyyy/MM/dd");
        }
    }
}

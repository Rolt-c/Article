using System.Globalization;

namespace ArticlProject.Code
{
    public static class ArabicDate
    {
        /// <summary>Formats a UTC date for display, e.g. 5 مارس 2026.</summary>
        public static string Format(DateTime utc)
        {
            var local = DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();
            try
            {
                return local.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("ar-EG"));
            }
            catch (CultureNotFoundException)
            {
                return local.ToString("yyyy-MM-dd");
            }
        }
    }
}

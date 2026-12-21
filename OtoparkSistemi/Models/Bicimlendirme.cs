using System;

namespace OtoparkSistemi.Models
{
    public static class Bicimlendirme
    {
        /// <summary>1 saat 25 dk -> "1 sa 25 dk"</summary>
        public static string Sure(TimeSpan sure)
        {
            if (sure < TimeSpan.Zero)
            {
                sure = TimeSpan.Zero;
            }
            return ((int)sure.TotalHours) + " sa " + sure.Minutes + " dk";
        }
    }
}

using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace E_CommerceWebApp.Services
{
    public static class SupportedCultures
    {
        public const string Default = "en";
        public static readonly string[] Names = { "en", "ar" };

        public static bool IsSupported(string? culture) =>
            culture != null && Names.Contains(culture, StringComparer.OrdinalIgnoreCase);

        public static RequestLocalizationOptions Options()
        {
            var cultures = Names.Select(Create).ToList();
            var options = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(Default),
                SupportedCultures = cultures,
                SupportedUICultures = cultures,
            };
            // cookie first, then ?culture= for quick testing; ignore the browser's Accept-Language
            options.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new CookieRequestCultureProvider(),
                new QueryStringRequestCultureProvider(),
            };
            return options;
        }

        // Arabic UI text, but keep Latin digits, "." decimals and the Gregorian calendar
        // so prices, forms and dates behave the same in both languages
        private static CultureInfo Create(string name)
        {
            var culture = new CultureInfo(name);
            culture.NumberFormat = CultureInfo.InvariantCulture.NumberFormat;
            culture.DateTimeFormat.Calendar = new GregorianCalendar();
            return culture;
        }
    }
}

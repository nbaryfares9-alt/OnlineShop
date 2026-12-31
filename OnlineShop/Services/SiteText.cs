using System.Globalization;
using OnlineShop.Data;

namespace OnlineShop.Services
{
    // The language (English or Hebrew) and the currency (dollar or shekel) that the visitor chose.
    // Both choices are kept in the session. The views and the controllers use this class
    // to write every text and every price.
    public class SiteText
    {
        // Invisible direction marks. They keep English names, numbers and prices in one piece
        // when they stand inside a Hebrew (right-to-left) sentence.
        private const string LeftToRightMark = "\u200E";
        private const string IsolateStart = "\u2068";
        private const string IsolateEnd = "\u2069";

        private readonly ISession _session;
        private readonly decimal _usdToIlsRate;

        public SiteText(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            _session = accessor.HttpContext!.Session;

            // The prices in the database are in dollars. The shekel price is calculated with this rate.
            _usdToIlsRate = configuration.GetValue<decimal>("Shop:UsdToIlsRate");
        }

        public bool IsHebrew
        {
            get { return _session.GetString("Language") == "he"; }
        }

        public bool IsShekel
        {
            get { return _session.GetString("Currency") == "ILS"; }
        }

        // For <html lang="..." dir="...">
        public string Language
        {
            get { return IsHebrew ? "he" : "en"; }
        }

        public string Direction
        {
            get { return IsHebrew ? "rtl" : "ltr"; }
        }

        public string CurrencySymbol
        {
            get { return IsShekel ? "₪" : "$"; }
        }

        // T = translate. The English text is also the key of the Hebrew dictionary.
        // A text that is not in the dictionary stays in English.
        public string T(string english)
        {
            if (IsHebrew && HebrewTexts.All.TryGetValue(english, out string? hebrew))
            {
                return hebrew;
            }

            return english;
        }

        // A text with values inside: T("{0} was added to your cart.", product.Name)
        public string T(string english, params object[] values)
        {
            if (IsHebrew)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = IsolateStart + values[i] + IsolateEnd;
                }
            }

            return string.Format(T(english), values);
        }

        // A price of the database (dollars), written in the chosen currency: $1,299.00 or ₪4,806.30
        public string Price(decimal dollars)
        {
            decimal amount = IsShekel ? Math.Round(dollars * _usdToIlsRate, 2) : dollars;
            string sign = amount < 0 ? "-" : "";
            string text = sign + CurrencySymbol + Math.Abs(amount).ToString("N2", CultureInfo.InvariantCulture);

            return IsHebrew ? LeftToRightMark + text + LeftToRightMark : text;
        }

        // The other way: an amount the customer typed in the chosen currency (the price filter), in dollars
        public decimal ToDollars(decimal amount)
        {
            return IsShekel ? amount / _usdToIlsRate : amount;
        }

        // A price the administrator typed in shekels, in dollars. The database keeps every price in dollars.
        public decimal ShekelsToDollars(decimal shekels)
        {
            return Math.Round(shekels / _usdToIlsRate, 2);
        }

        // How many shekels one dollar is, for example 3.70
        public decimal UsdToIlsRate
        {
            get { return _usdToIlsRate; }
        }

        // December 28, 2026   or   28.12.2026
        public string Date(DateTime date)
        {
            return IsHebrew
                ? LeftToRightMark + date.ToString("dd.MM.yyyy") + LeftToRightMark
                : date.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);
        }

        // December 28, 2026 at 14:06   or   28.12.2026 14:06
        public string DateAndTime(DateTime date)
        {
            return IsHebrew
                ? LeftToRightMark + date.ToString("dd.MM.yyyy HH:mm") + LeftToRightMark
                : date.ToString("MMMM d, yyyy 'at' HH:mm", CultureInfo.InvariantCulture);
        }
    }
}

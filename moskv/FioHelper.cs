using System;
using System.Linq;

namespace moskv
{
    public static class FioHelper
    {
        /// <summary>Иванов Иван Иванович -> Иванов И. И.</summary>
        public static string Shorten(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            var parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0];

            string result = parts[0];
            for (int i = 1; i < parts.Length; i++)
                if (parts[i].Length > 0)
                    result += " " + parts[i][0] + ".";
            return result;
        }

        /// <summary>+7 (900) 111-22-33 -> +7******2233</summary>
        public static string MaskPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return "";
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length < 5) return phone;

            string last4 = digits.Substring(digits.Length - 4);
            return "+7******" + last4;
        }

        /// <summary>Каждое слово с большой буквы (для автоввода ФИО).</summary>
        public static string TitleCase(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(text.ToLower());
        }
    }
}
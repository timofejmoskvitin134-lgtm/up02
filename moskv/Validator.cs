using System.Text.RegularExpressions;

namespace moskv
{
    public static class Validator
    {
        // Только русские буквы, пробел и дефис (для ФИО, названий)
        public static bool IsRussianText(string text)
        {
            return Regex.IsMatch(text, @"^[А-Яа-яЁё\s\-]+$");
        }

        // Только цифры (для цен, количеств, артикулов)
        public static bool IsDigitsOnly(string text)
        {
            return Regex.IsMatch(text, @"^[0-9]+$");
        }

        // Логин: 4-32 символа, русские и английские буквы
        public static bool IsValidLogin(string text)
        {
            return Regex.IsMatch(text, @"^[a-zA-Zа-яА-ЯЁё]{4,32}$");
        }

        // Пароль: 8-64 символа, русские, английские буквы и цифры
        public static bool IsValidPassword(string text)
        {
            return Regex.IsMatch(text, @"^[a-zA-Zа-яА-ЯЁё0-9]{8,64}$");
        }

        // Категория: 3-20 символов, русские буквы
        public static bool IsValidCategory(string text)
        {
            return Regex.IsMatch(text, @"^[А-Яа-яЁё\s\-]{3,20}$");
        }
    }
}
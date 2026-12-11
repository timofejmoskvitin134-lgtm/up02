namespace moskv
{
    /// <summary>
    /// Хранит данные залогиненного пользователя на всё время работы приложения.
    /// </summary>
    public static class CurrentUser
    {
        public static int UserID { get; set; } = 0;
        public static string FullName { get; set; } = "";
        public static string Role { get; set; } = "";

        public static void Clear()
        {
            UserID = 0;
            FullName = "";
            Role = "";
        }
    }
}
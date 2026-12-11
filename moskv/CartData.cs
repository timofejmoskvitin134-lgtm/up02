using System.Collections.Generic;

namespace moskv
{
    // Класс для одной позиции в корзине
    public class CartItem
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Cost * Quantity;
    }

    // Статический класс для хранения корзины в памяти
    public static class GlobalCart
    {
        public static List<CartItem> Items { get; set; } = new List<CartItem>();

        public static int SelectedClientID { get; set; } = 0;
        public static string SelectedClientName { get; set; } = "";

        public static void Clear()
        {
            Items.Clear();
            SelectedClientID = 0;
            SelectedClientName = "";
        }
    }
}
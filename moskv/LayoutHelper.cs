using System.Drawing;
using System.Windows.Forms;

namespace moskv
{
    public static class LayoutHelper
    {
        /// <summary>
        /// Автоматически расставляет якоря (Anchor) для всех элементов формы.
        /// Вызывать в самом начале Load каждой формы.
        /// </summary>
        public static void Apply(Form form)
        {
            // 1. Настройки самой формы
            form.AutoScaleMode = AutoScaleMode.Font;
            if (form.MinimumSize.Width == 0)
                form.MinimumSize = new Size(900, 600);

            // 2. Расставляем якоря для элементов
            ApplyAnchors(form, form.ClientSize);
        }

        private static void ApplyAnchors(Control parent, Size parentSize)
        {
            foreach (Control c in parent.Controls)
            {
                // ТАБЛИЦЫ — растягиваются во все стороны
                if (c is DataGridView)
                {
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                }
                // GroupBox (рамка) — если большой, растягиваем его целиком
                else if (c is GroupBox gb)
                {
                    if (gb.Width > parentSize.Width * 0.6 && gb.Height > parentSize.Height * 0.5)
                        gb.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                    ApplyAnchors(gb, gb.Size); // рекурсия внутрь рамки
                }
                // Панели — тоже растягиваем
                else if (c is Panel pnl && !(c is TableLayoutPanel))
                {
                    pnl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    ApplyAnchors(pnl, pnl.Size);
                }
                // КНОПКИ — привязываем к ближайшему углу
                else if (c is Button || (c is Label lbl && !lbl.AutoSize))
                {
                    bool isBottom = c.Top > parentSize.Height * 0.65;
                    bool isRight = c.Left > parentSize.Width * 0.5;

                    if (isBottom && isRight) c.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                    else if (isBottom) c.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                    else if (isRight) c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    // По умолчанию (верх-лево) Anchor уже стоит
                }
                // ТЕКСТБОКСЫ / ComboBox — растягиваем по ширине, если они длинные
                else if (c is TextBox || c is ComboBox || c is DateTimePicker || c is RichTextBox)
                {
                    if (c.Width > parentSize.Width * 0.25)
                        c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                }
            }
        }
    }
}
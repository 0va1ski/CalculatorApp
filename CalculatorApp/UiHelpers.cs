using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApp {
    // Набор методов-расширений для элементов интерфейса:
    // перетаскивание формы, анимация панелей, история и память
    public static class UiHelpers {
        // WinAPI-функции для перетаскивания окна за произвольный элемент управления
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private const int WmNcLButtonDown = 0xA1;
        private const int HtCaption = 0x2;

        // Позволяет перетаскивать форму мышью за указанный элемент управления (обычно верхняя панель)
        public static void MoveForm(this Control control, IntPtr handle) {
            control.MouseMove += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left) {
                    ReleaseCapture();
                    SendMessage(handle, WmNcLButtonDown, HtCaption, 0);
                }
            };
        }


        // Анимированное раскрытие панели до высоты 320 пикселей
        public static async void AnimatePanel(this Panel panel) {
            int initialHeight = panel.Height;
            int finalHeight = 320;
            const int animationDuration = 120;
            const int steps = 12;

            int deltaHeight = (finalHeight - initialHeight) / steps;
            int interval = animationDuration / steps;

            for (int i = 0; i < steps; i++) {
                panel.Height += deltaHeight;
                await Task.Delay(interval);
            }
            panel.Height = finalHeight;
        }


        // Настраивает RichTextBox для отображения истории / памяти и добавляет его на панель
        public static void ApplyRichTextBoxSettings(this RichTextBox richTextBox, Panel panel) {
            panel.Controls.Add(richTextBox);
            panel.BringToFront();
            richTextBox.Dock = DockStyle.Fill;
            richTextBox.BackColor = Color.FromArgb(23, 19, 19);
            richTextBox.BorderStyle = BorderStyle.None;
            richTextBox.ReadOnly = true;
        }

        // Показывает панель с нужным RichTextBox (история или память)
        public static void DisplayPanel(this Panel panel, RichTextBox textBox) {
            panel.AnimatePanel();
            panel.BackColor = Color.FromArgb(23, 19, 19);
            foreach (Control control in panel.Controls.OfType<RichTextBox>())
                control.Hide();
            textBox.Show();
        }

        // Скрывает панель (сводит высоту к 1 пикселю)
        public static void HidePanel(this Panel panel) {
            panel.Height = 1;
        }

        // Выводит значение памяти в RichTextBox
        public static void ShowMemory(this RichTextBox textBox, string memory) {
            textBox.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            textBox.ForeColor = Color.WhiteSmoke;
            textBox.Text = memory;
            textBox.SelectionAlignment = HorizontalAlignment.Right;
        }

        // Добавляет запись о выполненном вычислении в историю
        public static void ShowHistory(this RichTextBox textBox, string firstNum, string secondNum, string result, Operation operation) {
            textBox.SelectionAlignment = HorizontalAlignment.Right;

            Font fontSmall = new Font("Segoe UI", 12);
            Font fontLarge = new Font("Segoe UI", 18, FontStyle.Bold);

            textBox.SelectionFont = fontSmall;
            textBox.SelectionColor = Color.Gray;

            string line = CalculatorEngine.FormatWithResult(firstNum, operation, secondNum, string.Empty);
            textBox.SelectedText = Environment.NewLine + line + Environment.NewLine;

            textBox.SelectionFont = fontLarge;
            textBox.SelectionColor = Color.White;
            textBox.SelectedText = result + Environment.NewLine;
        }
    }
}

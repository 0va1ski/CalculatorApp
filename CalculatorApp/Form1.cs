using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp {
    /// ГЛАВНАЯ ФОРМА КАЛЬКУЛЯТОРА
    /// Отвечает только за обработку событий UI и координацию состояния
    /// Вся математика вынесена в CalculatorEngine, вспомогательные UI-методы — в UiHelpers
    public partial class Form1 : Form {
        // СОСТОЯНИЕ КАЛЬКУЛЯТОРА

        private bool operationStarted = false;   // true — после нажатия операции ожидается ввод нового числа

        private string firstNum = string.Empty;  // Первый операнд (левая часть выражения) 
        private string secondNum = string.Empty; // Второй операнд (правая часть выражения)
        private string result = string.Empty;    // Результат последнего вычисления

        private Operation operation = Operation.None; // Текущая выбранная бинарная операция (+, −, ×, ÷)

        private bool memoryPanelOn = false;   // Панель памяти открыта
        private string memory = string.Empty; // Значение, сохраненное в памяти (MS / MR / M+ / M−)
        private double memoryTemp = 0;        // Временное значение для M+ / M−        
        private bool memorySet = false;       // Флаг: memoryTemp уже инициализирован       

        private bool historyPanelOn = false; // Панель истории открыта
        // RichTextBox (элемент управления для отображения, ввода и редактирования форматированного текста)
        // Для истории и памяти создаются программно
        private readonly RichTextBox historyTextBox = new RichTextBox();
        private readonly RichTextBox memoryTextBox = new RichTextBox();


        // КОНСТРУКТОР

        public Form1() {
            InitializeComponent();

            // Разрешаем перетаскивать окно за верхнюю панель
            pnlTop.MoveForm(Handle);

            txtResultDisplay.SelectionStart = 0;

            // Настраиваем текстовые поля истории и памяти
            historyTextBox.ApplyRichTextBoxSettings(pnlText);
            memoryTextBox.ApplyRichTextBoxSettings(pnlText);
        }


        // УПРАВЛЕНИЕ ОКНОМ
        private void btnExit_Click(object sender, EventArgs e) {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e) {
            WindowState = FormWindowState.Minimized;
        }

        private void btnExit_MouseMove(object sender, MouseEventArgs e) {
            ((Button)sender).BackColor = Color.FromArgb(200, 44, 20);
        }

        private void btns_MouseMove(object sender, MouseEventArgs e) {
            ((Button)sender).BackColor = Color.FromArgb(45, 40, 40);
        }

        private void btns_MouseLeave(object sender, EventArgs e) {
            ((Button)sender).BackColor = Color.Transparent;
        }


        // ВВОД ЦИФР

        private void NumButton_Click(object sender, EventArgs e) {
            string digit = ((Button)sender).Text;

            // Запрещаем вторую запятую в числе
            if (digit == "," && txtResultDisplay.Text.Contains(","))
                return;

            // Заменяем ведущий ноль (кроме случая "0,")
            if (txtResultDisplay.Text == "0" && digit != ",")
                txtResultDisplay.Text = string.Empty;

            // Если только что нажали операцию — начинаем ввод нового числа
            if (operationStarted) {
                txtResultDisplay.Text = (digit == ",") ? "0," : digit;
            } else txtResultDisplay.Text += digit;

            operationStarted = false;
        }


        // БИНАРНЫЕ ОПЕРАЦИИ

        // Если уже есть незавершенная операция и пользователь ввел второе число,
        // сначала вычисляем промежуточный результат, затем назначаем новую операцию

        private void ApplyBinaryOperation(Operation newOperation) {
            // Есть незавершенная операция и пользователь уже ввел второе число
            if (operation != Operation.None && !operationStarted && !string.IsNullOrEmpty(firstNum)) {
                // Вычисляем промежуточный результат
                if (!TryComputeAndShow(firstNum, txtResultDisplay.Text, operation, out string intermediate))
                    return; // Ошибка (деление на 0 и т.п.) — прерываем

                firstNum = intermediate;
                result = intermediate;
            } else firstNum = txtResultDisplay.Text; // Просто запоминаем текущее число как первый операнд

            operation = newOperation;
            operationStarted = true;
            txtOperationDisplay.Text = CalculatorEngine.FormatPending(firstNum, operation);
        }

        private void btnAdd_Click(object sender, EventArgs e) {
            // Вся логика (включая цепочку) выполняется в Click,
            // чтобы к моменту расчета промежуточного результата
            // поле operation еще содержало предыдущую операцию
            ApplyBinaryOperation(Operation.Add);
        }

        private void btnSubtract_Click(object sender, EventArgs e) {
            ApplyBinaryOperation(Operation.Subtract);
        }

        private void btnMultiply_Click(object sender, EventArgs e) {
            ApplyBinaryOperation(Operation.Multiply);
        }

        private void btnDivide_Click(object sender, EventArgs e) {
            ApplyBinaryOperation(Operation.Divide);
        }


        // УНАРНЫЕ ОПЕРАЦИИ

        // Общая логика мгновенного выполнения унарной операции над текущим числом на дисплее
        private void ApplyUnaryOperation(Operation unaryOp) {
            string current = txtResultDisplay.Text;

            if (!double.TryParse(current, out double num))
                return;

            var calcResult = CalculatorEngine.Calculate(unaryOp, num, 0);

            if (calcResult.IsError) {
                ShowError(calcResult.ErrorMessage);
                return;
            }

            result = calcResult.Value.ToString();
            txtResultDisplay.Text = result;
            txtOperationDisplay.Text = CalculatorEngine.FormatWithResult(current, unaryOp, string.Empty, result);

            // Добавляем в историю
            historyTextBox.ShowHistory(current, string.Empty, result, unaryOp);

            // После унарной операции результат становится «готовым» числом
            firstNum = string.Empty;
            secondNum = string.Empty;
            operation = Operation.None;
            operationStarted = true; // Следующий ввод цифры начнет новое число
        }

        private void btnSqrt_Click(object sender, EventArgs e) {
            ApplyUnaryOperation(Operation.Sqrt);
        }

        private void btnSquare_Click(object sender, EventArgs e) {
            ApplyUnaryOperation(Operation.Square);
        }

        private void btnReciprocal_Click(object sender, EventArgs e) {
            ApplyUnaryOperation(Operation.Reciprocal);
        }


        // ПРОЦЕНТ

        private void btnPercent_Click(object sender, EventArgs e) {
            if (!double.TryParse(txtResultDisplay.Text, out double percent))
                return;

            double percentResult;

            // Если есть первый операнд и операция +/− — процент от первого числа
            if (double.TryParse(firstNum, out double num)
                && (operation == Operation.Add || operation == Operation.Subtract)) {
                percentResult = CalculatorEngine.Percentage(num, percent);
            } else percentResult = percent / 100.0;

            secondNum = percentResult.ToString();
            txtResultDisplay.Text = secondNum;
            operationStarted = true;

            if (!string.IsNullOrEmpty(firstNum))
                txtOperationDisplay.Text = CalculatorEngine.FormatPercent(firstNum, operation, secondNum);
        }


        // РАВНО

        private void btnEquals_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(firstNum) || operation == Operation.None)
                // Нечего вычислять
                return;

            secondNum = txtResultDisplay.Text;

            if (!TryComputeAndShow(firstNum, secondNum, operation, out string res))
                return;

            result = res;
            historyTextBox.ShowHistory(firstNum, secondNum, result, operation);

            // После «=» результат становится новым «первым» числом, операция сбрасывается
            firstNum = result;
            secondNum = string.Empty;
            operation = Operation.None;
            operationStarted = true;
        }


        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ВЫЧИСЛЕНИЯ

        // Парсит операнды, вызывает CalculatorEngine и выводит результат (или ошибку)
        // Возвращает true при успешном вычислении
        private bool TryComputeAndShow(string left, string right, Operation op, out string resultText) {
            resultText = "0";

            if (!double.TryParse(left, out double num1) || !double.TryParse(right, out double num2))
                return false;

            var calcResult = CalculatorEngine.Calculate(op, num1, num2);

            if (calcResult.IsError) {
                ShowError(calcResult.ErrorMessage);
                return false;
            }

            resultText = calcResult.Value.ToString();
            txtResultDisplay.Text = resultText;
            txtOperationDisplay.Text = CalculatorEngine.FormatWithResult(left, op, right, resultText);
            return true;
        }

        // Показывает сообщение об ошибке и сбрасывает состояние операции
        private void ShowError(string message) {
            txtResultDisplay.Text = message;
            txtOperationDisplay.Text = string.Empty;
            firstNum = string.Empty;
            secondNum = string.Empty;
            result = string.Empty;
            operation = Operation.None;
            operationStarted = true;
        }


        // ОЧИСТКА

        private void btnBackspace_Click(object sender, EventArgs e) {
            if (txtResultDisplay.Text.Length > 0)
                txtResultDisplay.Text = txtResultDisplay.Text.Substring(0, txtResultDisplay.Text.Length - 1);

            if (string.IsNullOrEmpty(txtResultDisplay.Text))
                txtResultDisplay.Text = "0";
        }

        private void btnClear_Click(object sender, EventArgs e) {
            txtResultDisplay.Text = "0";
            txtOperationDisplay.Text = string.Empty;
            firstNum = string.Empty;
            secondNum = string.Empty;
            result = string.Empty;
            operation = Operation.None;
            operationStarted = false;
        }

        private void btnClearEntry_Click(object sender, EventArgs e) {
            txtResultDisplay.Text = "0";
        }

        private void btnNegate_Click(object sender, EventArgs e) {
            if (double.TryParse(txtResultDisplay.Text, out double value))
                txtResultDisplay.Text = (-1 * value).ToString();
        }


        // ПАМЯТЬ

        private void btnMemorySave_Click(object sender, EventArgs e) {
            memory = txtResultDisplay.Text;
            btnMemoryClear.Enabled = true;
            btnMRecall.Enabled = true;
            btnShowMemory.Enabled = true;
        }

        private void btnMemoryClear_Click(object sender, EventArgs e) {
            memory = string.Empty;
            btnMemoryClear.Enabled = false;
            btnMRecall.Enabled = false;
            btnShowMemory.Enabled = false;
            memoryTextBox.Clear();
            pnlText.HidePanel();
        }

        private void btnShowMemory_Click(object sender, EventArgs e) {
            if (!memoryPanelOn) {
                memoryTextBox.Clear();
                pnlText.DisplayPanel(memoryTextBox);
                memoryTextBox.ShowMemory(memory);
                memoryPanelOn = true;
            }
            else {
                pnlText.HidePanel();
                memoryPanelOn = false;
            }
        }

        private void btnMRecall_Click(object sender, EventArgs e) {
            txtResultDisplay.Text = memory;
        }

        private void btnMAdd_Click(object sender, EventArgs e) {
            memoryTextBox.Clear();
            double mem = double.Parse(memory);

            if (!memorySet) {
                memoryTemp = mem;
                memorySet = true;
            }

            double res = mem + memoryTemp;
            memory = res.ToString();
            memoryTextBox.ShowMemory(memory);
        }

        private void btnMSubstract_Click(object sender, EventArgs e) {
            memoryTextBox.Clear();
            double mem = double.Parse(memory);

            if (!memorySet) {
                memoryTemp = mem;
                memorySet = true;
            }

            double res = mem - memoryTemp;
            memory = res.ToString();
            memoryTextBox.ShowMemory(memory);
        }


        // ИСТОРИЯ

        private void btnHistory_Click(object sender, EventArgs e) {
            if (!historyPanelOn) {
                pnlText.DisplayPanel(historyTextBox);
                historyPanelOn = true;
            }
            else {
                pnlText.HidePanel();
                historyPanelOn = false;
            }
        }

        // Клик по дисплею / панели скрывает выпадающую панель истории/памяти
        private void txtResultDisplay_Click(object sender, MouseEventArgs e) {
            pnlText.HidePanel();
        }
    }
}

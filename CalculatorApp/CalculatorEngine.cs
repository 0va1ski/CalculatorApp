using System;

namespace CalculatorApp {
    // Движок вычислений: выполняет математические операции
    // и проверяет недопустимые случаи (деление на ноль, корень из отрицательного числа)
    // Класс статический — не хранит состояние, только вычисляет результат
    public static class CalculatorEngine {
        // Результат вычисления: либо число, либо текст ошибки
        public class CalculationResult {            
            public double Value { get; set; }        // Числовой результат (актуален, если IsError == false)
            public bool IsError { get; set; }        // true — произошла ошибка (деление на 0 / корень из отрицательного)
            public string ErrorMessage { get; set; } // Текст сообщения об ошибке для отображения на экране

            public static CalculationResult Success(double value) {
                return new CalculationResult { Value = value, IsError = false, ErrorMessage = string.Empty };
            }

            public static CalculationResult Error(string message) {
                return new CalculationResult { Value = 0, IsError = true, ErrorMessage = message };
            }
        }

        // Выполняет бинарную или унарную операцию над числами
        // <param name="operation">Тип операции</param>
        // <param name="firstNum">Первый операнд (для унарных — единственный)</param>
        // <param name="secondNum">Второй операнд (для унарных не используется)</param>
        public static CalculationResult Calculate(Operation operation, double firstNum, double secondNum) {
            switch (operation) {
                case Operation.Add:
                    return CalculationResult.Success(firstNum + secondNum);

                case Operation.Subtract:
                    return CalculationResult.Success(firstNum - secondNum);

                case Operation.Multiply:
                    return CalculationResult.Success(firstNum * secondNum);

                case Operation.Divide:
                    // Проверка деления на ноль
                    if (secondNum == 0.0)
                        return CalculationResult.Error("Деление на 0");
                    return CalculationResult.Success(firstNum / secondNum);

                case Operation.Square:
                    return CalculationResult.Success(firstNum * firstNum);

                case Operation.Sqrt:
                    // Проверка отрицательности под корнем
                    if (firstNum < 0.0)
                        return CalculationResult.Error("Недопустимый ввод");
                    return CalculationResult.Success(Math.Sqrt(firstNum));

                case Operation.Reciprocal:
                    // 1/x также не определен при x == 0
                    if (firstNum == 0.0)
                        return CalculationResult.Error("Деление на 0");
                    return CalculationResult.Success(1.0 / firstNum);

                default:
                    return CalculationResult.Success(0);
            }
        }

        // Вычисляет процент: num * percent / 100
        public static double Percentage(double num, double percent) {
            return num * percent / 100.0;
        }

        // Возвращает текстовый символ операции для отображения на экране
        public static string GetSymbol(Operation operation) {
            switch (operation) {
                case Operation.Add: return "+";
                case Operation.Subtract: return "–";
                case Operation.Multiply: return "×";
                case Operation.Divide: return "÷";
                case Operation.Square: return "^2";
                case Operation.Sqrt: return "√";
                case Operation.Reciprocal: return "1/";
                default: return string.Empty;
            }
        }

        // Формирует строку вида "a + b = c" (или унарный вариант) для истории и дисплея операций
        public static string FormatWithResult(string firstNum, Operation operation, string secondNum, string result) {
            if (operation == Operation.Square)
                return $"{firstNum} {GetSymbol(operation)} = {result}";
            if (operation == Operation.Sqrt)
                return $"{GetSymbol(operation)}{firstNum} = {result}";
            if (operation == Operation.Reciprocal)
                return $"{GetSymbol(operation)}({firstNum}) = {result}";
            return $"{firstNum} {GetSymbol(operation)} {secondNum} = {result}";
        }

        public static string FormatPending(string firstNum, Operation operation) {
            return $"{firstNum} {GetSymbol(operation)}";
        }

        // Формирует строку для процента: "a + b"
        public static string FormatPercent(string firstNum, Operation operation, string secondNum) {
            return $"{firstNum} {GetSymbol(operation)} {secondNum}";
        }
    }
}

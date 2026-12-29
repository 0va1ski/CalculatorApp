namespace CalculatorApp {
    // Перечисление поддерживаемых математических операций калькулятора
    public enum Operation {
        None,      // Операция не выбрана        
        Add,       // Сложение        
        Subtract,  // Вычитание        
        Multiply,  // Умножение        
        Divide,    // Деление        
        Square,    // Возведение в квадрат (x²)        
        Sqrt,      // Извлечение квадратного корня (√x)
        Reciprocal // Обратное число (1/x)
    }
}

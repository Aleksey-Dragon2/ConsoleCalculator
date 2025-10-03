namespace Week1Task1
{
    internal class Program
    {
        static double ReadDouble(string message)
        {
            Console.Write(message);
            double number;
            while (!double.TryParse(Console.ReadLine(), out number))
                Console.Write("Ошибка ввода. Введите число:");
            return number;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Неделя 1, задание 1");
            Console.WriteLine("Калькулятор");
            while (true)
            {
                double firstNumber = ReadDouble("Введите первое число:");

                Console.Write("Введите операцию (+, -, *, /):");
                char operation;
                while (!char.TryParse(Console.ReadLine(), out operation) ||
                    (operation != '+' && operation != '-' && operation != '*' && operation != '/'))
                    Console.Write("Ошибка ввода. Введите операцию (+, -, *, /):");

                double secondNumber = ReadDouble("Введите второе число:");

                switch (operation)
                {
                    case '+': Console.WriteLine($"Результат: {firstNumber + secondNumber}"); break;
                    case '-': Console.WriteLine($"Результат: {firstNumber - secondNumber}"); break; 
                    case '*': Console.WriteLine($"Результат: {firstNumber * secondNumber}"); break;
                    case '/':
                        {
                            if (secondNumber == 0)
                                Console.WriteLine("Ошибка: Деление на ноль невозможно.");
                            else
                                Console.WriteLine($"Результат: {firstNumber / secondNumber}");
                            break;
                        }
                    default:
                        break;
                }
                Console.WriteLine("Хотите продолжить? (enter - продолжить, exit - выход):");
                if (Console.ReadLine().ToLower().Trim() == "exit")
                    break;

                
            }
        }
    }
}

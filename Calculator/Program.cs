namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double firstNum, secondNum, next;
            string operation;
            do
            {
                Console.WriteLine("Введите первое число");
                firstNum = InputDouble();

                Console.WriteLine("Введите операцию: `+`,  `-`,  `*`, `/`");
                operation = Console.ReadLine();

                Console.WriteLine("Введите второе число");
                secondNum = InputDouble();

                switch (operation)
                {
                    case "+": Console.WriteLine($"{firstNum} + {secondNum} = {firstNum + secondNum}"); break;
                    case "-": Console.WriteLine($"{firstNum} - {secondNum} = {firstNum - secondNum}"); break;
                    case "*": Console.WriteLine($"{firstNum} * {secondNum} = {firstNum * secondNum}"); break;
                    case "/": if (secondNum == 0) { Console.WriteLine("Нельзя делить на ноль"); break; }
                        Console.WriteLine($"{firstNum} / {secondNum} = {firstNum / secondNum}"); break;
                    default: Console.WriteLine("Такой операции нет"); break;
                }

                Console.WriteLine("Хотите продолжить?\n" +
                    "0: Нет\n" +
                    "1: Да");

                next = int.Parse(Console.ReadLine());
                Console.Clear();
            }
            while (next > 0);
        }

        static double InputDouble()
        {
            while (true)
            {
                try
                {
                    return double.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Неверный формат. Введите число.");
                }
            }
        }
    }
}

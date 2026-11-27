using System;

namespace PersonLibrary
{
    public static class Input
    {
        public static int ReadInt(string text, int min, int max)
        {
            int number = 0;
            bool isCorrect = false;

            do
            {
                Console.Write(text);
                string line = Console.ReadLine();
                if (line == null)
                    return min;

                try
                {
                    number = Convert.ToInt32(line);
                    if (number < min || number > max)
                        Console.WriteLine($"Ошибка: нужно число от {min} до {max}.");
                    else
                        isCorrect = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: нужно ввести целое число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: слишком большое число.");
                }
            }
            while (!isCorrect);

            return number;
        }

        public static string ReadText(string text)
        {
            Console.Write(text);
            string line = Console.ReadLine();
            while (line != null && line.Trim() == "")
            {
                Console.WriteLine("Ошибка: строка не должна быть пустой.");
                Console.Write(text);
                line = Console.ReadLine();
            }

            if (line == null)
                return "";
            return line.Trim();
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите размер массива: ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int size))
        {
            Console.WriteLine("Ошибка: введите целое число!");
            return;
        }
        if (size < 1)
        {
            Console.WriteLine("Ошибка: размер массива должен быть от 1 до 10!");
            return;
        }
        if (size > 10)
        {
            Console.WriteLine("Ошибка: размер массива должен быть от 1 до 10!");
            return;
        }
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
        {
            Console.Write($"Введите элемент {i}: ");
            string inputUnit = Console.ReadLine();
            if (!int.TryParse(inputUnit, out int unit))
            {
                Console.WriteLine("Ошибка: введите целое число!");
                return;
            }
            numbers[i] = unit;
        }
        int[] numbersMax = numbers.ToArray();
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size - i - 1; j++)
            {
                if (numbersMax[j] > numbersMax[j + 1])
                {
                    int temp = numbersMax[j];
                    numbersMax[j] = numbersMax[j + 1];
                    numbersMax[j + 1] = temp;
                }
                Console.WriteLine($"Максимальный элемент: {numbersMax[size - 1]}");
            }
        }
        int positiveCount = 0;
        for (int i = 0; i < size; i++)
        {
            if (numbers[i] > 0)
            {
                positiveCount++;
            }
        }
        Console.WriteLine($"Количество положительных чисел: {positiveCount}");
        Console.Write("Введите число для поиска: ");
        string targetInput = Console.ReadLine();
        if (!int.TryParse(targetInput, out int target))
        {
            Console.WriteLine("Ошибка: введите целое число!");
            return;
        }
        bool found = false;
        int foundIndex = -1;
        for (int i = 0; i < size; i++)
        {
            if (numbers[i] == target)
            {
                found = true;
                foundIndex = i;
                break;
            }
        }
        if (found)
        {
            Console.WriteLine($"Число {target} найдено по индексу {foundIndex}");
        }
        else
        {
            Console.WriteLine($"Число {target} не найдено в массиве");
        }
    }
}

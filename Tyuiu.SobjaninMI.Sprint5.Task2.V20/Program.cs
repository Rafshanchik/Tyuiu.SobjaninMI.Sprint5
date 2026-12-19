using Tyuiu.SobjaninMI.Sprint5.Task2.V20.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #2. Вариант #20");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* В матрице 3 × 3 заменить положительные числа на 1, отрицательные на 0.");
Console.WriteLine("* Сохранить результат в OutPutFileTask2.csv и вывести на экран.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
Console.WriteLine(border);

int[,] matrix = new int[3, 3];
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        while (true)
        {
            Console.Write($"Строка {i + 1}, столбец {j + 1}: ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (int.TryParse(input, out matrix[i, j]))
            {
                break;
            }

            Console.WriteLine("Введите целое число.");
        }
    }
}

DataService ds = new DataService();
string path = ds.SaveToFileTextData(matrix);

Console.WriteLine(border);
Console.WriteLine("* РЕЗУЛЬТАТ:");
Console.WriteLine(border);
foreach (string row in File.ReadLines(path))
{
    Console.WriteLine(row);
}
Console.WriteLine($"Файл: {path}");
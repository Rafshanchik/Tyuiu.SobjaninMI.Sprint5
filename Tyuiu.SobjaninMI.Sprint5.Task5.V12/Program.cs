using Tyuiu.SobjaninMI.Sprint5.Task5.V12.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #5. Вариант #12. Чтение набора целых чисел");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* От суммы положительных целых чисел вычесть сумму отрицательных целых чисел.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

string path = args.Length > 0
    ? args[0]
    : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask5V12.txt");

if (!File.Exists(path))
{
    Console.WriteLine($"Файл не найден: {path}");
    Console.WriteLine("Положи входной файл в C:\\DataSprint5 или передай путь при запуске.");
    return;
}

Console.WriteLine($"Файл: {path}");
DataService ds = new DataService();

Console.WriteLine(border);
Console.WriteLine("* РЕЗУЛЬТАТ:");
Console.WriteLine($"Разность сумм: {ds.LoadFromDataFile(path)}");

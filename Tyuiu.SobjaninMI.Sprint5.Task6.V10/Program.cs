using Tyuiu.SobjaninMI.Sprint5.Task6.V10.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #6. Вариант #10. Подсчёт слов в тексте");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* Найти, сколько слов из четырёх букв находится в файле.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

string path = args.Length > 0
    ? args[0]
    : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask6V10.txt");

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
Console.WriteLine($"Слов из четырёх букв: {ds.LoadFromDataFile(path)}");

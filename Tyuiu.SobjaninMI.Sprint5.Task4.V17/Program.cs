using Tyuiu.SobjaninMI.Sprint5.Task4.V17.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #4. Вариант #17. Чтение числа из текстового файла");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* Прочитать x из файла, вычислить sin(2 / (3x)) + x² и округлить до трёх знаков.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

string path = args.Length > 0
    ? args[0]
    : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V0.txt");
if (args.Length == 0 && !File.Exists(path))
{
    string variantPath = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V17.txt");
    if (File.Exists(variantPath))
    {
        path = variantPath;
    }
}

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
Console.WriteLine($"y = {ds.LoadFromDataFile(path)}");

using Tyuiu.SobjaninMI.Sprint5.Task7.V19.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #7. Вариант #19. Удаление пар символов из текста");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* Удалить из текста все пары букв «с» без учёта регистра и сохранить результат в новом файле.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

string path = args.Length > 0
    ? args[0]
    : Path.Combine(@"C:\DataSprint5", "InPutDataFileTask7V19.txt");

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
string outputPath = ds.LoadDataAndSave(path);
Console.WriteLine(File.ReadAllText(outputPath));
Console.WriteLine($"Файл: {outputPath}");

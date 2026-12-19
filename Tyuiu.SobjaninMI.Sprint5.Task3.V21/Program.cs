using Tyuiu.SobjaninMI.Sprint5.Task3.V21.Lib;

Console.Title = "Спринт #5 | Собянин М. И. | СМАРТб-26-1";
const string border = "***************************************************************************";

Console.WriteLine(border);
Console.WriteLine("* Спринт #5. Обработка файлов");
Console.WriteLine("* Задание #3. Вариант #21. Запись в бинарный файл");
Console.WriteLine("* Студент: Собянин Михаил Игоревич | СМАРТб-26-1");
Console.WriteLine(border);
Console.WriteLine("* УСЛОВИЕ:");
Console.WriteLine("* Вычислить (x² + 1) / √(4x² − 3) при x = 3, округлить до трёх знаков и записать в OutPutFileTask3.bin.");
Console.WriteLine(border);
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

const int x = 3;
Console.WriteLine($"x = {x}");

DataService ds = new DataService();
string path = ds.SaveToFileTextData(x);
using BinaryReader reader = new BinaryReader(File.OpenRead(path));

Console.WriteLine(border);
Console.WriteLine("* РЕЗУЛЬТАТ:");
Console.WriteLine($"y = {reader.ReadDouble()}");
Console.WriteLine($"Файл: {path}");

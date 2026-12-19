using Tyuiu.SobjaninMI.Sprint5.Practice.Lib;

DataService ds = new DataService();

Console.WriteLine("Упражнение 1. Перенос строки и дописывание");
Console.WriteLine(@"Записываем ""4\n-2"", потом дописываем ""7"".");
Console.WriteLine("Сколько строк получится? Что будет в последней строке?");
Console.WriteLine("Нажми Enter, чтобы проверить.");
Console.ReadLine();

string textPath = Path.Combine(Path.GetTempPath(), "Tyuiu.Sprint5.Practice.txt");
string[] lines = ds.AppendAndReadLines(textPath, "4\n-2");
for (int i = 0; i < lines.Length; i++)
{
    Console.WriteLine($"Строка {i + 1}: {lines[i]}");
}

Console.WriteLine($"Файл: {textPath}");
Console.WriteLine(@"Сравни обычный текст ""4/n-2"" и строку с @ — @""4\n-2"".");
Console.WriteLine("Если перед n написать /, это будет обычная косая черта.");
Console.WriteLine(@"Если начать строку с @, символы \ и n останутся как есть.");
Console.WriteLine();

Console.WriteLine("Упражнение 2. Как прочитать числа из бинарного файла");
Console.WriteLine("Записываем целое 12 и дробное 2.5. Какие методы чтения нужны?");
Console.WriteLine("Нажми Enter, чтобы проверить.");
Console.ReadLine();

string binaryPath = Path.Combine(Path.GetTempPath(), "Tyuiu.Sprint5.Practice.bin");
ds.WriteBinaryNumbers(binaryPath);

using BinaryReader reader = new BinaryReader(File.OpenRead(binaryPath));
int wholeNumber = reader.ReadInt32();
double fractionalNumber = reader.ReadDouble();

Console.WriteLine($"ReadInt32() прочитал {wholeNumber} (4 байта).");
Console.WriteLine($"ReadDouble() прочитал {fractionalNumber} (8 байт).");
Console.WriteLine($"Размер файла: {reader.BaseStream.Length} байт.");
Console.WriteLine($"Файл: {binaryPath}");

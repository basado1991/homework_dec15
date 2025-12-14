var cnt = new PrimeCounter(Environment.ProcessorCount);

Console.Write("Введите нижний предел: ");
int a = int.Parse(Console.ReadLine()!);
Console.Write("Введите верхний предел: ");
int b = int.Parse(Console.ReadLine()!);

Console.WriteLine($"Количество простых чисел на ({a}, {b}): {cnt.Count(a, b)}");

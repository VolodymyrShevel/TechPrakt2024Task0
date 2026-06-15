Console.Write("Введіть перше число: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Введіть друге число: ");
double b = double.Parse(Console.ReadLine()!);

double sum = a + b;
Console.WriteLine($"Сума {a} + {b} = {sum}");

double a, b, c, D;
Console.Write("Введiть a: ");
a = double.Parse(Console.ReadLine());
Console.Write("Введiть b: ");
b = double.Parse(Console.ReadLine());
Console.Write("Введiть c: ");
c = double.Parse(Console.ReadLine());
D = b * b - 4 * a * c;
Console.WriteLine($"Дискримiнант D = {D}");
if (D > 0)
{
    double x1 = (-b + Math.Sqrt(D)) / (2 * a);
    double x2 = (-b - Math.Sqrt(D)) / (2 * a);
    Console.WriteLine($"Коренi: x1 = {x1}, x2 = {x2}");
}
else if (D == 0)
{
    double x = -b / (2 * a);
    Console.WriteLine($"Корiнь: x = {x}");
}
else Console.WriteLine("Коренiв немає");

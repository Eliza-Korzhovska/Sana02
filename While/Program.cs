int n;
Console.Write("Введiть натуральне число n: ");
n = int.Parse(Console.ReadLine());
double a = 0;
for (int i = 1; i <= n; i++)
    a += Math.Pow(-1, i) / (2 * i + 1);
double b = 0;
int j = 1;
while (j <= n)
{
    b += 1 + 1.0 / (j * j);
    j++;
}
double c = 0;
double factorial = 1;
int k = 1;
do
{
    factorial *= k;
    c += factorial;
    k++;
}
while (k <= n);
Console.WriteLine($"a = {a}");
Console.WriteLine($"b = {b}");
Console.WriteLine($"c = {c}");
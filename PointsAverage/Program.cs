double mark, sum = 0, average;
for (int i = 1; i <= 5; i++) 
{
    Console.Write($"Введiть оцiнку {i}: ");
    mark = double.Parse(Console.ReadLine());
    sum += mark;
}
average = sum / 5.0;
Console.WriteLine($"Середнiй бал: {average}");
if (average >= 50)
    Console.WriteLine("Студент допущений до екзамену.");
else
    Console.WriteLine("Студент не допущений до екзамену.");
    

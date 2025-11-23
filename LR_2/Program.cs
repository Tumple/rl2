using System.Security.Cryptography.X509Certificates;

while (true)
{
    Console.WriteLine("Enter number of task");
    switch (Console.ReadLine())
    {
        case "1":
            Task1();
            break;
        case "2":
            Task2();
            break;
        case "3":
            Task3();
            break;


    }
}
static void Task1()
{
        Console.WriteLine("Enter a");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter b");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter c");
        double c = double.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b != 0)
            {
                Console.WriteLine($"Линейное: x = {-c / b}");
                return;
            }
            Console.WriteLine(c == 0 ? "Бесконечно много решений" : "Решений нет");
            return;
        }

        double D = Math.Pow(b, 2) - 4 * a * c;
        if (D > 0)
        {
            Console.WriteLine($"Два корня: {((-0.5 * (b + Math.CopySign(Math.Sqrt(D), b))) / a)} {(c / (-0.5 * (b + Math.CopySign(Math.Sqrt(D), b))))}");
        }
        else if (D == 0)
        {
            Console.WriteLine($"Кратный корень: {-b / (2 * a)}");
        }
        else
        {
            Console.WriteLine($"Комплексные: {(-b / (2 * a))}+{(Math.Sqrt(-D) / (2 * a))}i {(-b / (2 * a))}-{(Math.Sqrt(-D) / (2 * a))}i");
        }
}
static void Task2()
{
    string a = Console.ReadLine();
    string b= Console.ReadLine();

    Console.WriteLine(Enumerable.Range(0,Math.Max(0,a.Length-b.Length+1)).Count(i=>string.Compare(a,i,b,0,b.Length,StringComparison.Ordinal) == 0));
}

static void Task3()
{
    var random = new Random();
    Console.WriteLine("Enter length");
    int n = int.Parse(Console.ReadLine());

    var nums = new List<int>(n);

    for (int i = 0; i < n; i++)
        nums.Add(int.Parse(Console.ReadLine()));

    Console.WriteLine("Massive");
    Console.WriteLine(string.Join(", ", nums));

    Console.WriteLine(string.Join(", ", nums.GroupBy(x=>x)
        .Where(n=>n.Count()>1)
        .Select(n=>n.Key)
        .ToArray()
        )
    );
}


Console.Write("Введите a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите b: ");
double b = Convert.ToDouble(Console.ReadLine());

double u = b % a;
double r;
r = a % b;
/*double i;
i = c % 3;
double w = d % 3;
/*double o;
o = (s - 1) / 3 + 100;

double q = w / 10;
double u;
u = Math.Round(q, 0);
double c22;
c22 = w % 10;
double p;
p = Math.Round(c22, 0);

double i;
i = o / 100;
double c9 = Math.Round(i, 0);
double c = o / 10;
double l = Math.Round(c, 0) % 10;
double v = o % 10;
double x = Math.Round(v, 0);
double z;
z = r % 2;
double j = (s - 1) % 3;
/*double q = p + 1;
double u;
u = Math.Round(q, 0);
/*double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (u == 0)
{
    Console.WriteLine($"a делитель.");
}
else if (r == 0)
{
    Console.WriteLine($"b делитель.");
}
else
{
    Console.WriteLine($"Никто не делитель.");
}

/*else if (i == 0)
{
    Console.WriteLine($"{s}.");
}
else if (w == 0)
{
    Console.WriteLine($"{e}.");
}
else
{
    Console.WriteLine($".");
}

double min = z + b + c + d;

/*if (a < min)
{
    Console.WriteLine($"min = {a}.");
}
else
{
    Console.WriteLine($".");
}

Console.WriteLine($"{max}.");
Console.WriteLine($"{r}.");*/
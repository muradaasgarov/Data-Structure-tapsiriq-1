Console.Write("Tam ədəd daxil edin: ");
int n = int.Parse(Console.ReadLine()!);

int say = 0;

do
{
    n /= 10;
    say++;
} while (n != 0);

Console.WriteLine(say);
Console.Write("Müsbət tam ədəd daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());

int x = n;
while (x > 1 && x % 2 == 0)
    x /= 2;

if (n > 0 && x == 1)
    Console.WriteLine(n + " ədədi 2-nin qüvvətidir.");
else
    Console.WriteLine(n + " ədədi 2-nin qüvvəti deyil.");

Console.ReadLine();
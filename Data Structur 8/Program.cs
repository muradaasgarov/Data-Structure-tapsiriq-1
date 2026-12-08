Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

Console.Write("Axtarılan ədəd: ");
int axtarilan = Convert.ToInt32(Console.ReadLine()!);

int say = 0;
for (int i = 0; i < n; i++)
{
    if (arr[i] == axtarilan)
        say++;
}

Console.WriteLine(say);
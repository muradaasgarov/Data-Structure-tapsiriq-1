Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

int min = arr[0];
for (int i = 1; i < n; i++)
{
    if (arr[i] < min)
        min = arr[i];
}

Console.WriteLine("Ən kiçik element: " + min);
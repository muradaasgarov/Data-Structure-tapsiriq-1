Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

for (int i = 0; i < n; i++)
{
    if (arr[i] >= 0)
        arr[i] += 2;
}

Console.WriteLine("Nəticə: " + string.Join(" ", arr));

Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32 (Console.ReadLine()!);
}

int m = arr[0];
foreach (int x in arr)
    if (x > m) m = x;

Console.WriteLine("Ən böyük element: " + m);
Console.ReadLine();


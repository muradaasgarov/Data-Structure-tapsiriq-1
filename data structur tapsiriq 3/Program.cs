Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

int cem = arr[0] + arr[arr.Length - 1];

Console.WriteLine("İlk və son elementlərin cəmi: " + cem);
Console.ReadLine();
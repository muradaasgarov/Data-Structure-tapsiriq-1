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

int sol = 0;
int sag = arr.Length - 1;
int index = -1;

while (sol <= sag)
{
    int orta = (sol + sag) / 2;

    if (arr[orta] == axtarilan)
    {
        index = orta;
        break;
    }
    else if (arr[orta] < axtarilan)
        sol = orta + 1;
    else
        sag = orta - 1;
}

Console.WriteLine(index);

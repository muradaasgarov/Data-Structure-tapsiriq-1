      Console.Write("Neçə element olacaq? ");
      int n = Convert.ToInt32(Console.ReadLine());

      int[] arr = new int[n];       int sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"{i + 1}-ci elementi daxil edin: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
            sum += arr[i];
        }

        Console.WriteLine("Elementlərin cəmi: " + sum);
    


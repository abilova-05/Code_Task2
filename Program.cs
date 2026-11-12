
//////////////Task 1

//void PrintBookLabel()
//{
//    Console.Write("Kitab adini daxil edin:");
//    string bookName = Console.ReadLine();

//    Console.Write("Kitab muellifini daxil edin:");
//    string bookAuthor = Console.ReadLine();

//    Console.WriteLine(bookName);
//    Console.WriteLine(bookAuthor);
//}
//PrintBookLabel();

/////////////////////////////////////////////////////////////////
///
//string CreateBookLabel(string bookName, string bookAuthor)
//{
//    return $"{bookName}\n{bookAuthor}";
//}

//Console.WriteLine(CreateBookLabel("Cinayet ve Ceza", "Dostoyevski"));



///////////// Task2

//void PrintOrderTotal()
//{
//    Console.Write("Mehsulun qiymetin daxil edin");
//    int priceInput = int.Parse(Console.ReadLine());

//    Console.WriteLine("Mehsulun sayin daxil edin");
//    int quantityInput = int.Parse(Console.ReadLine());

//    int total = priceInput * quantityInput;
//    Console.WriteLine($"Umumi mebleg: {total}");
//}
//PrintOrderTotal();

/////////////////////////////////////////////////////////

//decimal CalculateTotal(decimal price, int quantity)
//{
//    return price * quantity;
//}

//Console.WriteLine(CalculateTotal(10.5m, 3));


/////////Task3

//void PrintSavingsPlan(int day,int amount)
//{
//    for(int i = 1; i<=day; i++)
//    {
//        amount *=i;
//        Console.WriteLine($"{i}ci gun {amount}azn pul xerclendi");
//    }

//}
//PrintSavingsPlan(5, 10);

/////////////////////////////////////////////////

//string CreateSavingsPlan(int day, decimal amount)
//{
//    decimal total = 0;
//    string result = "";

//    for (int i = 1; i <= day; i++)
//    {
//        total += amount;
//        result += $"{i}-ci gun: {total} AZN\n";
//    }

//    return result;
//}

//Console.WriteLine(CreateSavingsPlan(5, 10));


///////////////////Task4

//void PrintPasswordResult(string password)
//{
//    bool hasNumber = false;

//    foreach (char item in password)
//    {
//        if (char.IsDigit(item))
//        {
//            hasNumber = true;
//            break;
//        }
//    }

//    if (password.Length >= 8 && hasNumber)
//    {
//        Console.WriteLine("Sifre uygundur.");
//    }
//    else
//    {
//        Console.WriteLine("Sifre uygun deyil.");
//    }
//}

//PrintPasswordResult("Valida123");

/////////////////////////////////////////////

//bool IsValidPassword(string password)
//{
//    bool hasNumber = false;

//    foreach (char item in password)
//    {
//        if (char.IsDigit(item))
//        {
//            hasNumber = true;
//            break;
//        }
//    }

//    return password.Length >= 8 && hasNumber;
//}

//Console.WriteLine(IsValidPassword("Valida123"));




///////Task5
void PrintReceipt(int[] ages)
{
    decimal total = 0;

    for (int i = 0; i < ages.Length; i++)
    {
        if (ages[i] < 12)
        {
            total += 4;
        }
        else if (ages[i] <= 64)
        {
            total += 8;
        }
        else
        {
            total += 6;
        }
    }

    Console.WriteLine($"Bilet sayi: {ages.Length}");
    Console.WriteLine($"Umumi mebleg: {total} AZN");
}

PrintReceipt(new int[] { 10, 25, 70, 15 });


////////////////////////////
///
decimal GetTicketPrice(int age)
{
    if (age < 12)
    {
        return 4;
    }
    else if (age <= 64)
    {
        return 8;
    }
    else
    {
        return 6;
    }
}

decimal CalculateGroupTotal(int[] ages)
{
    decimal total = 0;

    for (int i = 0; i < ages.Length; i++)
    {
        total += GetTicketPrice(ages[i]);
    }

    return total;
}

Console.WriteLine(CalculateGroupTotal(new int[] { 10, 25, 70, 15 }));

///////Task6
///
//void PrintAverage(int[] numbers)
//{
//    int sum = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        sum += numbers[i];
//    }

//    double average = (double)sum / numbers.Length;

//    Console.WriteLine(average);
//}

//PrintAverage(new int[] { 2, 3 });


///////////////////////////////

//double CalculateAverage(int[] numbers)
//{
//    int sum = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        sum += numbers[i];
//    }

//    return (double)sum / numbers.Length;
//}

//Console.WriteLine(CalculateAverage(new int[] { 2, 3 }));

/////////Task7

//void PrintWithNegativesReplaced(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < 0)
//        {
//            numbers[i] = 0;
//        }
//    }

//    Console.WriteLine(string.Join(", ", numbers));
//}

//PrintWithNegativesReplaced(new int[] { -3, 5, -1, 2 });

///////////////////////////
/////
//int[] ReplaceNegativesWithZero(int[] numbers)
//{
//    int[] result = new int[numbers.Length];

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < 0)
//        {
//            result[i] = 0;
//        }
//        else
//        {
//            result[i] = numbers[i];
//        }
//    }

//    return result;
//}

//Console.WriteLine(string.Join(", ", ReplaceNegativesWithZero(new int[] { -3, 5, -1, 2 })));



/////////////Task8
/////
//void PrintTemperatureChanges(int[] temperatures)
//{
//    int[] result = new int[temperatures.Length - 1];

//    for (int i = 1; i < temperatures.Length; i++)
//    {
//        result[i - 1] = temperatures[i] - temperatures[i - 1];
//    }

//    Console.WriteLine(string.Join(", ", result));
//}

//PrintTemperatureChanges(new int[] { 18, 21, 19, 19 });

/////////////////////////////


//int[] GetTemperatureChanges(int[] temperatures)
//{
//    int[] result = new int[temperatures.Length - 1];

//    for (int i = 1; i < temperatures.Length; i++)
//    {
//        result[i - 1] = temperatures[i] - temperatures[i - 1];
//    }

//    return result;
//}

//Console.WriteLine(string.Join(", ", GetTemperatureChanges(new int[] { 18, 21, 19, 19 })));
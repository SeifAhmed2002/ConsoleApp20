using System;

class Program
{
    #region Enums
    enum DayOfWeek
    {
        Saturday, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday
    }

    enum Grade { A, B, C, D, F }
    #endregion

    static void Main()
    {
        #region Part1_Q1_DayOfWeek
        Console.Write("Enter day number (0-6): ");
        int dayNum = int.Parse(Console.ReadLine());

        DayOfWeek day = (DayOfWeek)dayNum;
        Console.WriteLine("Day: " + day);

        switch (day)
        {
            case DayOfWeek.Friday:
            case DayOfWeek.Saturday:
                Console.WriteLine("Weekend");
                break;
            default:
                Console.WriteLine("Workday");
                break;
        }
        #endregion


        #region Part2_Q1_ArrayStatistics
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());

        int[] arr = new int[size];
        int sum = 0, max, min;

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Element {i}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        max = min = arr[0];

        for (int i = 0; i < size; i++)
        {
            sum += arr[i];
            if (arr[i] > max) max = arr[i];
            if (arr[i] < min) min = arr[i];
        }

        double avg = (double)sum / size;

        Console.WriteLine($"Sum = {sum}");
        Console.WriteLine($"Average = {avg}");
        Console.WriteLine($"Max = {max}");
        Console.WriteLine($"Min = {min}");

        Console.Write("Reverse: ");
        for (int i = size - 1; i >= 0; i--)
            Console.Write(arr[i] + " ");
        Console.WriteLine();
        #endregion


        #region Part2_Q2_2DArray
        int[,] grades = new int[3, 4];
        double total = 0;

        for (int i = 0; i < 3; i++)
        {
            double studentSum = 0;
            Console.WriteLine($"Student {i + 1}:");

            for (int j = 0; j < 4; j++)
            {
                grades[i, j] = int.Parse(Console.ReadLine());
                studentSum += grades[i, j];
                total += grades[i, j];
            }

            Console.WriteLine($"Average = {studentSum / 4}");
        }

        Console.WriteLine($"Class Average = {total / 12}");
        #endregion


        #region Part3_Q1_Calculator
        Console.Write("Enter first number: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Operation (+ - * /): ");
        char op = Console.ReadLine()[0];

        double result = 0;

        switch (op)
        {
            case '+': result = Add(n1, n2); break;
            case '-': result = Subtract(n1, n2); break;
            case '*': result = Multiply(n1, n2); break;
            case '/':
                if (n2 != 0)
                    result = Divide(n1, n2);
                else
                {
                    Console.WriteLine("Cannot divide by zero");
                    break;
                }
                break;
        }

        Console.WriteLine("Result = " + result);
        #endregion


        #region Part3_Q2_Circle
        Console.Write("Enter radius: ");
        double r = double.Parse(Console.ReadLine());

        double area, circ;
        CalculateCircle(r, out area, out circ);

        Console.WriteLine($"Area = {area}");
        Console.WriteLine($"Circumference = {circ}");
        #endregion


        #region MiniProject
        int[] scores = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Student {i + 1} score: ");
            scores[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 5; i++)
        {
            Grade g = GetGrade(scores[i]);
            Console.WriteLine($"Score: {scores[i]} -> Grade: {g}");
        }

        double avgScore = CalculateAverage(scores);
        GetMinMax(scores, out int minScore, out int maxScore);

        Console.WriteLine($"Average = {avgScore}");
        Console.WriteLine($"Min = {minScore}");
        Console.WriteLine($"Max = {maxScore}");
        #endregion


        #region Q5_PasswordValidation
        int attempts = 0;
        bool isValid = false;

        do
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSpace = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsDigit(c)) hasDigit = true;
                if (char.IsWhiteSpace(c)) hasSpace = true;
            }

            if (password.Length < 8)
                Console.WriteLine("❌ At least 8 characters");

            if (!hasUpper)
                Console.WriteLine("❌ Must contain uppercase");

            if (!hasDigit)
                Console.WriteLine("❌ Must contain digit");

            if (hasSpace)
                Console.WriteLine("❌ No spaces allowed");

            if (password.Length >= 8 && hasUpper && hasDigit && !hasSpace)
            {
                isValid = true;
                Console.WriteLine("✅ Password accepted!");
                break;
            }

            attempts++;

        } while (attempts < 5);

        if (!isValid)
            Console.WriteLine("🚫 Account locked");
        #endregion
    }


    #region Methods
    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b) => a / b;

    static void CalculateCircle(double r, out double area, out double circ)
    {
        area = Math.PI * r * r;
        circ = 2 * Math.PI * r;
    }

    static Grade GetGrade(int score)
    {
        if (score >= 90) return Grade.A;
        else if (score >= 80) return Grade.B;
        else if (score >= 70) return Grade.C;
        else if (score >= 60) return Grade.D;
        else return Grade.F;
    }

    static double CalculateAverage(int[] arr)
    {
        double sum = 0;
        foreach (int x in arr) sum += x;
        return sum / arr.Length;
    }

    static void GetMinMax(int[] arr, out int min, out int max)
    {
        min = max = arr[0];
        foreach (int x in arr)
        {
            if (x < min) min = x;
            if (x > max) max = x;
        }
    }
    #endregion
}

using System;

class Program
{
    static void Main()
    {
        #region Q5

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
                if (char.IsUpper(c))
                    hasUpper = true;

                if (char.IsDigit(c))
                    hasDigit = true;

                if (char.IsWhiteSpace(c))
                    hasSpace = true;
            }

            if (password.Length < 8)
                Console.WriteLine("❌ Password must be at least 8 characters.");

            if (!hasUpper)
                Console.WriteLine("❌ Must contain at least one uppercase letter.");

            if (!hasDigit)
                Console.WriteLine("❌ Must contain at least one digit.");

            if (hasSpace)
                Console.WriteLine("❌ Must NOT contain spaces.");

            if (password.Length >= 8 && hasUpper && hasDigit && !hasSpace)
            {
                isValid = true;
                Console.WriteLine("✅ Password accepted!");
                break;
            }

            attempts++;

        } while (attempts < 5);

        if (!isValid)
        {
            Console.WriteLine("🚫 Account locked");
        }

        #endregion
    }
}

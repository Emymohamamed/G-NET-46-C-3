using System.Diagnostics;
using System.Text;

namespace Session4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01 - String vs StringBuilder Performance

            // (a) Why inefficient:
            // string is immutable => every += creates a new object in memory (Heap)
            // This causes high memory usage and slow performance for large loops

            // Inefficient version
            Stopwatch sw1 = Stopwatch.StartNew();

            string productList = "";
            for (int i = 1; i <= 5000; i++)
            {
                productList += "PROD-" + i + ",";
            }

            sw1.Stop();
            Console.WriteLine($"String Time: {sw1.ElapsedMilliseconds} ms");

            // Efficient version using StringBuilder
            Stopwatch sw2 = Stopwatch.StartNew();

            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= 5000; i++)
            {
                sb.Append("PROD-").Append(i).Append(",");
            }

            string productList2 = sb.ToString();

            sw2.Stop();
            Console.WriteLine($"StringBuilder Time: {sw2.ElapsedMilliseconds} ms");

            #endregion


            #region Question 02 - Ticket Pricing System

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter Day (1-7, 6=Fri, 7=Sat): ");
            int day = int.Parse(Console.ReadLine());

            Console.Write("Student ID? (yes/no): ");
            bool isStudent = Console.ReadLine().ToLower() == "yes";

            double price = 0;

            // Base price
            if (age < 5)
                price = 0;
            else if (age <= 12)
                price = 30;
            else if (age <= 59)
                price = 50;
            else
                price = 25;

            Console.WriteLine($"Base Price: {price}");

            // Weekend surcharge
            if (price > 0 && (day == 6 || day == 7))
            {
                price += 10;
                Console.WriteLine("Weekend surcharge: +10");
            }

            // Student discount
            if (price > 0 && isStudent)
            {
                double discount = price * 0.2;
                price -= discount;
                Console.WriteLine($"Student discount: -{discount}");
            }

            Console.WriteLine($"Final Price: {price}");

            #endregion


            #region Question 03 - Switch Statement & Switch Expression

            string fileExtension = ".pdf";
            string fileType;

            // (a) Traditional switch
            switch (fileExtension)
            {
                case ".pdf":
                    fileType = "PDF Document";
                    break;
                case ".doc":
                case ".docx":
                    fileType = "Word Document";
                    break;
                case ".xls":
                case ".xlsx":
                    fileType = "Excel Spreadsheet";
                    break;
                case ".jpg":
                case ".png":
                case ".gif":
                    fileType = "Image File";
                    break;
                default:
                    fileType = "Unknown File Type";
                    break;
            }

            Console.WriteLine(fileType);

            // (b) Switch expression
            fileType = fileExtension switch
            {
                ".pdf" => "PDF Document",
                ".doc" or ".docx" => "Word Document",
                ".xls" or ".xlsx" => "Excel Spreadsheet",
                ".jpg" or ".png" or ".gif" => "Image File",
                _ => "Unknown File Type"
            };

            Console.WriteLine(fileType);

            #endregion


            #region Question 04 - Ternary Operator

            int temperature = 35;

            string weatherAdvice =
                temperature < 0 ? "Freezing! Stay indoors." :
                temperature < 15 ? "Cold. Wear a jacket." :
                temperature < 25 ? "Pleasant weather." :
                temperature < 35 ? "Warm. Stay hydrated." :
                "Hot! Avoid sun exposure.";

            Console.WriteLine(weatherAdvice);

            // Answer:
            // Ternary is shorter but harder to read for many conditions
            // if-else is better for clarity and maintenance

            #endregion


            #region Question 05 - Password Validation

            int attempts = 0;
            bool validPassword = false;

            do
            {
                Console.Write("Enter Password: ");
                string password = Console.ReadLine();
                attempts++;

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
                    Console.WriteLine("❌  Must be at least 8 characters");
                if (!hasUpper)
                    Console.WriteLine("❌ Must contain uppercase letter");
                if (!hasDigit)
                    Console.WriteLine("❌ Must contain digit");
                if (hasSpace)
                    Console.WriteLine("❌ Must not contain spaces");

                if (password.Length >= 8 && hasUpper && hasDigit && !hasSpace)
                {
                    validPassword = true;
                    Console.WriteLine("✅ Password accepted!");
                }

                if (attempts == 5 && !validPassword)
                {
                    Console.WriteLine("🔒 Account locked");
                    break;
                }

            } while (!validPassword);

            #endregion


            #region Question 06 - Array Processing

            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

            // (a) Failing scores
            Console.WriteLine("Failing Scores (<50):");
            foreach (int s in scores)
                if (s < 50)
                    Console.WriteLine(s);

            // (b) First score above 90
            foreach (int s in scores)
            {
                if (s > 90)
                {
                    Console.WriteLine($"First score above 90: {s}");
                    break;
                }
            }

            // (c) Average excluding <40
            int sum = 0, count = 0;
            foreach (int s in scores)
            {
                if (s >= 40)
                {
                    sum += s;
                    count++;
                }
            }
            Console.WriteLine($"Average: {(double)sum / count}");

            // (d) Grade ranges
            int A = 0, B = 0, C = 0, D = 0, F = 0;

            foreach (int s in scores)
            {
                if (s >= 90) A++;
                else if (s >= 80) B++;
                else if (s >= 70) C++;
                else if (s >= 60) D++;
                else F++;
            }

            Console.WriteLine($"A:{A}, B:{B}, C:{C}, D:{D}, F:{F}");

            #endregion
        }
    }
}



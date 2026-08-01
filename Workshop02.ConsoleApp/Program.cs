using System;
using System.Globalization;
using Workshop02.ConsoleApp.Demos;

namespace Workshop02.ConsoleApp
{
    internal class Program
    {
        private static void Main()
        {
            // Keeps decimal output as 5.5 (not 5,5) whatever the machine's regional settings are.
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("  C# Basics - Workshop 02  |  .NET Track");
                Console.WriteLine("==========================================");
                Console.WriteLine("  SESSION DEMOS");
                Console.WriteLine("   1. Arrays  (Array class, 1D / 2D / Jagged)");
                Console.WriteLine("   2. Parameter Passing  (value, ref, out, in, params)");
                Console.WriteLine("   3. Null Safety  (Nullable<T>, ?. ?? ??= !)");
                Console.WriteLine("   4. Class vs Struct vs Record");
                Console.WriteLine("   5. Enums  (underlying types, conversions, [Flags])");
                Console.WriteLine();
                Console.WriteLine("  ANSWER KEY");
                Console.WriteLine("   6. Run all 19 questions");
                Console.WriteLine();
                Console.WriteLine("   0. Exit");
                Console.WriteLine("------------------------------------------");
                Console.Write("  Choose: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ArrayDemo.Run();
                        break;

                    case "2":
                        ParameterPassingDemo.Run();
                        break;

                    case "3":
                        NullSafetyDemo.Run();
                        break;

                    case "4":
                        TypesDemo.Run();
                        break;

                    case "5":
                        EnumsDemo.Run();
                        break;

                    case "6":
                        AnswerKey.RunAll();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("  Invalid choice, try again.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("  Press Enter to go back to the menu...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }
    }
}

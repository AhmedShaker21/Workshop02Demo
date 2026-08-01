using System;
using CSharpBasicsLib.Arrays;
using CSharpBasicsLib.Functions;
using CSharpBasicsLib.NullSafety;
using CSharpBasicsLib.RefValue;
using CSharpBasicsLib.Types;

namespace Workshop02.ConsoleApp
{
    /// <summary>
    /// Runs every question of the Workshop 02 bank with Example 1 from the slide,
    /// so the expected output can be shown next to the question during correction.
    /// </summary>
    public static class AnswerKey
    {
        public static void RunAll()
        {
            Q01(); Q02(); Q03(); Q04(); Q05();
            Q06(); Q07(); Q08();
            Q09(); Q10();
            Q11(); Q12(); Q13();
            Q14(); Q15(); Q16(); Q17(); Q18(); Q19();
        }

        private static void Header(int number, string title)
        {
            Console.WriteLine();
            Console.WriteLine($"----- Q{number:00}  {title} -----");
        }

        // ================= ARRAYS =================

        public static void Q01()
        {
            Header(1, "Bubble Sort with Swap");

            int[] data = { 4, 2, 7, 1, 3 };
            ArrayTasks.BubbleSort(data);

            Console.WriteLine(ArrayTasks.Join(data));
        }

        public static void Q02()
        {
            Header(2, "Rotate an Array by K");

            int[] rotated = ArrayTasks.RotateLeft(new[] { 1, 2, 3, 4, 5 }, 2);
            Console.WriteLine(ArrayTasks.Join(rotated));

            int[] wrapped = ArrayTasks.RotateLeft(new[] { 10, 20, 30, 40 }, 6);
            Console.WriteLine(ArrayTasks.Join(wrapped) + "   (K = 6 on 4 elements)");
        }

        public static void Q03()
        {
            Header(3, "Frequency Counter");

            ArrayTasks.PrintFrequency(new[] { 3, 5, 3, 7, 5, 3 });
        }

        public static void Q04()
        {
            Header(4, "Matrix Transpose & Diagonal Sum");

            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };

            ArrayTasks.PrintMatrix(ArrayTasks.Transpose(matrix));

            if (ArrayTasks.TryGetDiagonalSum(matrix, out int sum))
            {
                Console.WriteLine($"Diagonal Sum = {sum}");
            }
            else
            {
                Console.WriteLine("Not square");
            }
        }

        public static void Q05()
        {
            Header(5, "Merge, Remove Duplicates & Sort");

            int[] result = ArrayTasks.MergeDistinct(new[] { 5, 1, 3 }, new[] { 3, 9, 1, 7 });
            Console.WriteLine(ArrayTasks.Join(result));
        }

        // ================= FUNCTIONS =================

        public static void Q06()
        {
            Header(6, "Array Statistics with out");

            FunctionTasks.GetStats(new[] { 4, 8, 1, 9 }, out int min, out int max, out int sum, out double avg);

            Console.WriteLine($"Min = {min}");
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Sum = {sum}");
            Console.WriteLine($"Avg = {avg}");
        }

        public static void Q07()
        {
            Header(7, "params Calculator");

            Console.WriteLine($"Sum = {FunctionTasks.Sum(3, 6, 9, 12)}");
            Console.WriteLine($"Average = {FunctionTasks.Average(3, 6, 9, 12)}");

            Console.WriteLine($"Sum = {FunctionTasks.Sum()}          (called with no arguments)");
            Console.WriteLine($"Average = {FunctionTasks.Average()}      (called with no arguments)");
        }

        public static void Q08()
        {
            Header(8, "Binary Search - Two Ways");

            int[] sorted = { 2, 4, 6, 8, 10, 12 };

            Console.WriteLine($"Iterative: {FunctionTasks.SearchIterative(sorted, 10)}");
            Console.WriteLine($"Recursive: {FunctionTasks.SearchRecursive(sorted, 10, 0, sorted.Length - 1)}");
        }

        // ================= NULL SAFETY =================

        public static void Q09()
        {
            Header(9, "Safe Divide with int?");

            Console.WriteLine(NullTasks.Describe(NullTasks.SafeDivide(20, 4)));
            Console.WriteLine(NullTasks.Describe(NullTasks.SafeDivide(7, 0)));
        }

        public static void Q10()
        {
            Header(10, "Null-Safe Name List");

            string?[] names = { "Ahmed", null, "Sara" };

            NullTasks.PrintLengths(names);
            Console.WriteLine($"Final: {string.Join(", ", NullTasks.FillUnknown(names))}");
        }

        // ================= ENUMS / STRUCT =================

        public static void Q11()
        {
            Header(11, "Grade Calculator");

            int mark = 87;

            if (!GradeCalculator.IsValidMark(mark))
            {
                Console.WriteLine("Mark must be between 0 and 100");
                return;
            }

            Grade grade = GradeCalculator.FromMark(mark);

            Console.WriteLine($"Grade = {grade}");
            Console.WriteLine($"Value = {(int)grade}");
        }

        public static void Q12()
        {
            Header(12, "[Flags] Permission System");

            Permission granted = PermissionService.Grant(new[] { "Read", "Write", "Delete" });

            Console.WriteLine($"Granted: {granted}");
            Console.WriteLine($"Value: {(int)granted}");
            Console.WriteLine($"Has Write: {PermissionService.Has(granted, Permission.Write)}");
        }

        public static void Q13()
        {
            Header(13, "Point Struct & Value Semantics");

            Point p1 = new Point(0, 0);
            Point p2 = new Point(3, 4);

            Console.WriteLine($"Distance = {Math.Round(p1.DistanceTo(p2), 2)}");

            Point p3 = p1;        // a struct is COPIED here
            p3.X = 100;

            Console.WriteLine($"p1.X after changing p3.X = {p1.X}");
        }

        // ================= BY VALUE vs BY REFERENCE =================

        public static void Q14()
        {
            Header(14, "Swap - by Value vs by Ref");

            int a = 5, b = 9;

            RefValueTasks.SwapByValue(a, b);
            Console.WriteLine($"After SwapByValue: {a} {b}");

            RefValueTasks.SwapByRef(ref a, ref b);
            Console.WriteLine($"After SwapByRef: {a} {b}");
        }

        public static void Q15()
        {
            Header(15, "Change an Element vs Replace the Array");

            int[] data = { 10, 20, 30 };

            RefValueTasks.ChangeElement(data);
            Console.WriteLine($"ChangeElement: {string.Join(" ", data)}");

            RefValueTasks.ReplaceArray(data);
            Console.WriteLine($"ReplaceArray: {string.Join(" ", data)}");

            RefValueTasks.ReplaceArrayByRef(ref data);
            Console.WriteLine($"ReplaceArrayByRef: {string.Join(" ", data)}");
        }

        public static void Q16()
        {
            Header(16, "Struct vs Class - Same Code, Different Result");

            int start = 5;

            Box box = new Box { Value = start };
            RefValueTasks.ModifyBoxByValue(box);
            Console.WriteLine($"Box (by value): {box.Value}");

            box = new Box { Value = start };
            RefValueTasks.ModifyBoxByRef(ref box);
            Console.WriteLine($"Box (by ref):   {box.Value}");

            Bag bag = new Bag { Value = start };
            RefValueTasks.ModifyBag(bag);
            Console.WriteLine($"Bag (by value): {bag.Value}");
        }

        public static void Q17()
        {
            Header(17, "String - a Reference Type that Acts Like a Value");

            string text = "route";

            RefValueTasks.ChangeText(text);
            Console.WriteLine($"After ChangeText: {text}");

            RefValueTasks.ChangeTextByRef(ref text);
            Console.WriteLine($"After ChangeTextByRef: {text}");
        }

        public static void Q18()
        {
            Header(18, "Running Min / Max with ref");

            int[] input = { 4, 9, 2, 7 };     // 0 ends the input, so it is not part of the data

            int min = 0, max = 0, count = 0;

            foreach (int value in input)
            {
                RefValueTasks.Track(value, ref min, ref max, ref count);
            }

            Console.WriteLine($"Min = {min}");
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Count = {count}");
        }

        public static void Q19()
        {
            Header(19, "Shallow Copy vs Deep Copy");

            int[] original = { 1, 2, 3 };

            int[] shallow = RefValueTasks.ShallowCopy(original);
            shallow[0] = 99;
            Console.WriteLine($"Shallow -> original: {string.Join(" ", original)}");

            original = new[] { 1, 2, 3 };     // rebuild before the second test

            int[] deep = RefValueTasks.DeepCopy(original);
            deep[0] = 99;
            Console.WriteLine($"Deep    -> original: {string.Join(" ", original)}");
        }
    }
}

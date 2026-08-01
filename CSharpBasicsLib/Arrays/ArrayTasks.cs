using System;

namespace CSharpBasicsLib.Arrays
{
    /// <summary>
    /// Model answers for Questions 1 - 5 (Arrays).
    /// No LINQ, no Dictionary - loops and arrays only.
    /// </summary>
    public static class ArrayTasks
    {
        // ------------------------------------------------------------------
        // Q1 - Bubble Sort with a Swap helper that takes ref parameters.
        // ------------------------------------------------------------------
        public static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        public static void BubbleSort(int[] data)
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < data.Length - 1 - i; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        // An array element can be passed by ref - it is a real variable.
                        Swap(ref data[j], ref data[j + 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break; // already sorted, stop early
                }
            }
        }

        // ------------------------------------------------------------------
        // Q2 - Rotate the array K positions to the LEFT.
        //      K may be bigger than the array length.
        // ------------------------------------------------------------------
        public static int[] RotateLeft(int[] source, int k)
        {
            int n = source.Length;
            int[] result = new int[n];

            if (n == 0)
            {
                return result;
            }

            k %= n;          // 6 % 4 -> 2
            if (k < 0)
            {
                k += n;      // supports a negative K as well
            }

            for (int i = 0; i < n; i++)
            {
                result[i] = source[(i + k) % n];
            }

            return result;
        }

        // ------------------------------------------------------------------
        // Q3 - Frequency of every distinct value, in order of first appearance.
        // ------------------------------------------------------------------
        public static void PrintFrequency(int[] data)
        {
            bool[] alreadyCounted = new bool[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                if (alreadyCounted[i])
                {
                    continue;
                }

                int count = 1;

                for (int j = i + 1; j < data.Length; j++)
                {
                    if (data[j] == data[i])
                    {
                        count++;
                        alreadyCounted[j] = true;
                    }
                }

                Console.WriteLine($"{data[i]} -> {count}");
            }
        }

        // ------------------------------------------------------------------
        // Q4 - Transpose a 2D array + sum of the main diagonal.
        // ------------------------------------------------------------------
        public static int[,] Transpose(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[,] result = new int[cols, rows];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    result[c, r] = matrix[r, c];
                }
            }

            return result;
        }

        /// <summary>Returns false when the matrix is not square.</summary>
        public static bool TryGetDiagonalSum(int[,] matrix, out int sum)
        {
            sum = 0;

            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return false;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                sum += matrix[i, i];
            }

            return true;
        }

        public static void PrintMatrix(int[,] matrix)
        {
            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                for (int c = 0; c < matrix.GetLength(1); c++)
                {
                    Console.Write(matrix[r, c]);
                    if (c < matrix.GetLength(1) - 1)
                    {
                        Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }
        }

        // ------------------------------------------------------------------
        // Q5 - Merge two arrays, drop duplicates, sort ascending.
        // ------------------------------------------------------------------
        public static int[] MergeDistinct(int[] first, int[] second)
        {
            int[] merged = new int[first.Length + second.Length];
            Array.Copy(first, 0, merged, 0, first.Length);
            Array.Copy(second, 0, merged, first.Length, second.Length);

            int[] buffer = new int[merged.Length];
            int size = 0;

            foreach (int value in merged)
            {
                bool exists = false;

                for (int i = 0; i < size; i++)
                {
                    if (buffer[i] == value)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    buffer[size] = value;
                    size++;
                }
            }

            int[] result = new int[size];
            Array.Copy(buffer, result, size);
            Array.Sort(result);

            return result;
        }

        /// <summary>Small helper so the console app can print any int[] on one line.</summary>
        public static string Join(int[] data)
        {
            return string.Join(" ", data);
        }
    }
}

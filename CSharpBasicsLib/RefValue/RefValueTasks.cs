using System;

namespace CSharpBasicsLib.RefValue
{
    // Two tiny types that differ ONLY in the keyword used to declare them.
    public struct Box
    {
        public int Value;
    }

    public class Bag
    {
        public int Value;
    }

    /// <summary>
    /// Model answers for Questions 14 - 19 (Passing by Value vs Passing by Reference).
    /// In every pair below the two methods contain the SAME body.
    /// Only the parameter declaration changes - and that changes everything.
    /// </summary>
    public static class RefValueTasks
    {
        // ------------------------------------------------------------------
        // Q14 - Swap: the by-value version compiles, runs, and changes nothing.
        // ------------------------------------------------------------------
        public static void SwapByValue(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            // a and b are copies on the Stack. The caller never sees this.
        }

        public static void SwapByRef(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
            // a and b ARE the caller's variables.
        }

        // ------------------------------------------------------------------
        // Q15 - Changing the object vs changing WHICH object.
        // ------------------------------------------------------------------
        public static void ChangeElement(int[] data)
        {
            data[0] = 999;
            // Works. The copy is the reference, and it points at the caller's array.
        }

        public static void ReplaceArray(int[] data)
        {
            data = new int[] { 1, 1, 1 };
            // Lost. Only the local copy of the reference now points somewhere else.
        }

        public static void ReplaceArrayByRef(ref int[] data)
        {
            data = new int[] { 1, 1, 1 };
            // Works. ref means "the caller's variable", so the caller re-points too.
        }

        // ------------------------------------------------------------------
        // Q16 - Same code, two different results: struct vs class.
        //       Three distinct names - no overloading is used here.
        // ------------------------------------------------------------------
        public static void ModifyBoxByValue(Box b)
        {
            b.Value = 100;   // b is a full copy of the struct
        }

        public static void ModifyBoxByRef(ref Box b)
        {
            b.Value = 100;   // b is the caller's struct
        }

        public static void ModifyBag(Bag g)
        {
            g.Value = 100;   // g is a copy of the reference to the same object
        }

        // ------------------------------------------------------------------
        // Q17 - string is a reference type, but it behaves like a value type
        //       because it is immutable.
        // ------------------------------------------------------------------
        public static void ChangeText(string text)
        {
            text = text.ToUpper();
            // ToUpper() BUILDS A NEW STRING. The local copy of the reference
            // now points at it - the caller's reference never moved.
        }

        public static void ChangeTextByRef(ref string text)
        {
            text = text.ToUpper();
            // Now the caller's own reference is re-pointed at the new string.
        }

        // ------------------------------------------------------------------
        // Q18 - ref can accumulate state across calls, out cannot:
        //       out throws the previous value away, so it can never read it.
        // ------------------------------------------------------------------
        public static void Track(int value, ref int min, ref int max, ref int count)
        {
            if (count == 0)
            {
                min = value;
                max = value;
            }
            else
            {
                if (value < min)
                {
                    min = value;
                }

                if (value > max)
                {
                    max = value;
                }
            }

            count++;
        }

        // ------------------------------------------------------------------
        // Q19 - Shallow copy vs deep copy.
        // ------------------------------------------------------------------
        public static int[] ShallowCopy(int[] source)
        {
            return source;   // same object, new name - nothing was copied
        }

        public static int[] DeepCopy(int[] source)
        {
            int[] result = new int[source.Length];

            for (int i = 0; i < source.Length; i++)
            {
                result[i] = source[i];
            }

            return result;   // a brand-new array on the Heap
        }
    }
}

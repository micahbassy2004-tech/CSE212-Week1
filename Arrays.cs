using System;
using System.Collections.Generic;

public class Arrays
{
    public static double[] MultiplesOf(double start, int count)
    {
        // PLAN:
        // 1. Create an array of size equal to count.
        // 2. Loop from index 0 to count - 1.
        // 3. Multiply start by (index + 1).
        // 4. Store result in array.
        // 5. Return the array.

        double[] result = new double[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = start * (i + 1);
        }
        return result;
    }

    public static void RotateListRight(List<int> data, int amount)
    {
        // PLAN:
        // 1. Split the list at (Count - amount)
        // 2. Take last 'amount' elements as rightPart
        // 3. Take the remaining elements as leftPart
        // 4. Clear the original list
        // 5. Add rightPart first, then leftPart

        int splitIndex = data.Count - amount;
        List<int> rightPart = data.GetRange(splitIndex, amount);
        List<int> leftPart = data.GetRange(0, splitIndex);

        data.Clear();
        data.AddRange(rightPart);
        data.AddRange(leftPart);
    }
}

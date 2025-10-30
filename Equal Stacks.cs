using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'equalStacks' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER_ARRAY h1
     *  2. INTEGER_ARRAY h2
     *  3. INTEGER_ARRAY h3
     */

    public static int equalStacks(List<int> h1, List<int> h2, List<int> h3)
    {
         // Calculate cumulative heights from top to bottom
        Stack<int> s1 = CalculateCumulativeStack(h1);
        Stack<int> s2 = CalculateCumulativeStack(h2);
        Stack<int> s3 = CalculateCumulativeStack(h3);
        
        // Find common height by popping from the tallest stack
        while (s1.Count > 0 && s2.Count > 0 && s3.Count > 0) {
            int height1 = s1.Peek();
            int height2 = s2.Peek();
            int height3 = s3.Peek();
            
            if (height1 == height2 && height2 == height3) {
                return height1;
            }
            
            // Pop from the tallest stack
            if (height1 >= height2 && height1 >= height3) {
                s1.Pop();
            } else if (height2 >= height1 && height2 >= height3) {
                s2.Pop();
            } else {
                s3.Pop();
            }
        }
        
        return 0;
    }
    
    private static Stack<int> CalculateCumulativeStack(List<int> stack) {
        Stack<int> result = new Stack<int>();
        int sum = 0;
        
        // Reverse to get cumulative sums from bottom to top
        for (int i = stack.Count - 1; i >= 0; i--) {
            sum += stack[i];
            result.Push(sum);
        }
        
        return result;
    }

    // Alternative approach using cumulative sums with lists
    public static int equalStacksAlternative(List<int> h1, List<int> h2, List<int> h3) {
        // Calculate cumulative sums from bottom to top
        List<int> sum1 = CalculateCumulativeList(h1);
        List<int> sum2 = CalculateCumulativeList(h2);
        List<int> sum3 = CalculateCumulativeList(h3);
        
        // Use HashSet for O(1) lookups
        HashSet<int> set1 = new HashSet<int>(sum1);
        HashSet<int> set2 = new HashSet<int>(sum2);
        HashSet<int> set3 = new HashSet<int>(sum3);
        
        // Find the maximum common height
        int maxHeight = 0;
        foreach (int height in sum1) {
            if (set2.Contains(height) && set3.Contains(height)) {
                maxHeight = Math.Max(maxHeight, height);
            }
        }
        
        return maxHeight;
    }
    
    private static List<int> CalculateCumulativeList(List<int> stack) {
        List<int> result = new List<int>();
        int sum = 0;
        
        for (int i = stack.Count - 1; i >= 0; i--) {
            sum += stack[i];
            result.Add(sum);
        }
        
        return result;
    }


    }

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int n1 = Convert.ToInt32(firstMultipleInput[0]);

        int n2 = Convert.ToInt32(firstMultipleInput[1]);

        int n3 = Convert.ToInt32(firstMultipleInput[2]);

        List<int> h1 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h1Temp => Convert.ToInt32(h1Temp)).ToList();

        List<int> h2 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h2Temp => Convert.ToInt32(h2Temp)).ToList();

        List<int> h3 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h3Temp => Convert.ToInt32(h3Temp)).ToList();

        int result = Result.equalStacks(h1, h2, h3);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}

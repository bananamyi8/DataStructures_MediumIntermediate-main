using System;
using System.Collections.Generic;
using System.IO;



class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        int q = int.Parse(Console.ReadLine());
        Stack<int> stackNewestOnTop = new Stack<int>(); 
        Stack<int> stackOldestOnTop = new Stack<int>(); 

        for (int i = 0; i < q; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            int type = int.Parse(parts[0]);

            if (type == 1)
            {
                int value = int.Parse(parts[1]);
                stackNewestOnTop.Push(value);
            }
            else
            {
                if (stackOldestOnTop.Count == 0)
                {
                    while (stackNewestOnTop.Count > 0)
                    {
                        stackOldestOnTop.Push(stackNewestOnTop.Pop());
                    }
                }

                if (type == 2)
                {
                    if (stackOldestOnTop.Count > 0)
                        stackOldestOnTop.Pop();
                }
                else if (type == 3)
                {
                    if (stackOldestOnTop.Count > 0)
                        Console.WriteLine(stackOldestOnTop.Peek());
                }
            }
        }
    }
}

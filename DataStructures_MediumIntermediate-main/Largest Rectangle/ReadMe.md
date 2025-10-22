Algorithm (Largest Histogram Rectangle):

Use a stack to keep track of indices with non-decreasing heights.

Loop through each bar:

If the stack is empty or current bar is higher/equal, push index onto stack.

Else, pop from stack, compute area using popped bar as smallest height; update max area.

After loop, process remaining stack to compute remaining areas.

Return the biggest area found.
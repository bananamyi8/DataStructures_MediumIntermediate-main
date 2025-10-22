Algorithm (Check Balanced Brackets):

Create an empty stack.

Loop over each character in string:

If it's an opening bracket, push to stack.

If it's a closing bracket:

If stack is empty, return "NO".

Else, pop from stack and check if it matches (corresponds to same bracket type).

If mismatch, return "NO".

After loop, if stack is empty, return "YES", else "NO".
Algorithm (Detect Linked List Cycle – Floyd's Algorithm):

Start with two pointers:

slow (moves one step at a time)

fast (moves two steps at a time)

Traverse the list:

At each step:

Move slow by one, fast by two.

If fast pointer or its next is null, end (no cycle).

If slow equals fast, cycle detected.

Return result accordingly.
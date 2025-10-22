Algorithm Steps:

Create an array to track minimum steps for each number; initialize all to -1.

Mark starting number n with distance zero and put in queue.

While the queue has items:

Remove one item (current number).

If current is zero, return its distance (minimum steps).

Try decrementing by one:

If not visited, record steps and enqueue.

For every pair of divisors (i, current/i) of current:

Take the bigger, if not visited, record steps and enqueue.

If no path found, return -1.
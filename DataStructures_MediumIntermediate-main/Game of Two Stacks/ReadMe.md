Algorithm (Maximum Elements from Two Stacks with Sum Limit):

Take as many items from stack A as possible without exceeding maxSum.

Track the running sum and item count.

Try to take items one by one from stack B:

Add B’s next item to the sum.

If sum exceeds maxSum, remove items from A until sum is back under the limit.

Track the max count of items taken.

Return the final count.
Algorithm (Queue with Two Stacks):

Use two stacks:

One for newest elements (push stack)

One for oldest/front elements (pop/peek stack)

For each operation:

Enqueue: Push onto newest stack.

Dequeue/Peek: If oldest stack is empty, move all from newest to oldest (reverse).

For dequeue, pop from oldest; for peek, output front/peek from oldest.
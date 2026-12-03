using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    public class CustomPriorityQueue<T>
    {
        private readonly T[] items;
        private readonly int[] priorities;
        private int count;

        // Constructor
        public CustomPriorityQueue(int capacity = 100)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Capacity must be greater than zero.");
            }

            items = new T[capacity];
            priorities = new int[capacity];
            count = 0;
        }

        // Returns the number of stored elements.
        public int Count
        {
            get { return count; }
        }

        // Checks whether the priority queue is empty.
        public bool IsEmpty()
        {
            return count == 0;
        }

        // Checks whether the priority queue is full.
        public bool IsFull()
        {
            return count == items.Length;
        }

        // Inserts an element according to its priority.
        public void Enqueue(T item, int priority)
        {
            if (IsFull())
            {
                throw new InvalidOperationException(
                    "Priority queue overflow.");
            }

            if (priority <= 0)
            {
                throw new ArgumentException(
                    "Priority must be greater than zero.");
            }

            int position = count - 1;

            // Shift elements with lower processing priority.
            while (position >= 0 &&
                   priorities[position] > priority)
            {
                items[position + 1] = items[position];

                priorities[position + 1] =
                    priorities[position];

                position--;
            }

            // Insert the element in its correct position.
            items[position + 1] = item;
            priorities[position + 1] = priority;

            count++;
        }

        // Removes and returns the highest-priority element.
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Priority queue underflow.");
            }

            T removedItem = items[0];

            // Shift the remaining elements forward.
            for (int i = 0; i < count - 1; i++)
            {
                items[i] = items[i + 1];

                priorities[i] = priorities[i + 1];
            }

            count--;

            // Clear the unused position.
            items[count] = default!;
            priorities[count] = 0;

            return removedItem;
        }

        // Returns the highest-priority element
        // without removing it.
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Priority queue is empty.");
            }

            return items[0];
        }

        // Returns the priority of the front element.
        public int PeekPriority()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Priority queue is empty.");
            }

            return priorities[0];
        }
    }
}
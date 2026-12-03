using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    public class CustomQueue<T>
    {
        private readonly T[] items;
        private int front;
        private int rear;
        private int count;

        // Initializes the queue with a specified capacity.
        public CustomQueue(int capacity = 100)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Capacity must be greater than zero.");
            }

            items = new T[capacity];
            front = 0;
            rear = 0;
            count = 0;
        }

        // Returns the number of stored elements.
        public int Count
        {
            get { return count; }
        }

        // Determines whether the queue is empty.
        public bool IsEmpty()
        {
            return count == 0;
        }

        // Determines whether the queue is full.
        public bool IsFull()
        {
            return count == items.Length;
        }

        // Inserts an element at the rear of the queue.
        public void Enqueue(T item)
        {
            if (IsFull())
            {
                throw new InvalidOperationException(
                    "Queue overflow. Maximum capacity reached.");
            }

            items[rear] = item;
            rear = (rear + 1) % items.Length;
            count++;
        }

        // Removes and returns the front element.
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Queue underflow. The queue is empty.");
            }

            T item = items[front];
            items[front] = default!;
            front = (front + 1) % items.Length;
            count--;

            return item;
        }

        // Returns the front element without removing it.
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "The queue is empty.");
            }

            return items[front];
        }
    }
}
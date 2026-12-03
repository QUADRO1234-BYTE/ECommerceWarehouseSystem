using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    public class CustomStack<T>
    {
        private readonly T[] items;
        private int top;

        // Initializes the stack with a specified capacity.
        public CustomStack(int capacity = 100)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Capacity must be greater than zero.");
            }

            items = new T[capacity];
            top = -1;
        }

        // Returns the number of stored elements.
        public int Count
        {
            get { return top + 1; }
        }

        // Determines whether the stack is empty.
        public bool IsEmpty()
        {
            return top == -1;
        }

        // Determines whether the stack is full.
        public bool IsFull()
        {
            return top == items.Length - 1;
        }

        // Inserts an element at the top of the stack.
        public void Push(T item)
        {
            if (IsFull())
            {
                throw new InvalidOperationException(
                    "Stack overflow. Maximum capacity reached.");
            }

            top++;
            items[top] = item;
        }

        // Removes and returns the top element.
        public T Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Stack underflow. The stack is empty.");
            }

            T item = items[top];
            items[top] = default!;
            top--;

            return item;
        }

        // Returns the top element without removing it.
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "The stack is empty.");
            }

            return items[top];
        }
    }
}
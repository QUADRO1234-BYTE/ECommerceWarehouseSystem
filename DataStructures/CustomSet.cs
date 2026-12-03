using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    public class CustomSet<T>
    {
        private T[] items;
        private int count;

        // Constructor
        public CustomSet(int capacity = 10)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Capacity must be greater than zero.");
            }

            items = new T[capacity];
            count = 0;
        }

        // Returns the number of unique elements.
        public int Count
        {
            get { return count; }
        }

        // Checks whether the set is empty.
        public bool IsEmpty()
        {
            return count == 0;
        }

        // Iterative linear search.
        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (object.Equals(items[i], item))
                {
                    return true;
                }
            }

            return false;
        }

        // Public recursive search method.
        public bool ContainsRecursive(T item)
        {
            return RecursiveSearch(item, 0);
        }

        // Recursive linear search implementation.
        private bool RecursiveSearch(T item, int index)
        {
            // Base case: end of the set is reached.
            if (index >= count)
            {
                return false;
            }

            // Base case: requested element is found.
            if (object.Equals(items[index], item))
            {
                return true;
            }

            // Recursive case: examine the next element.
            return RecursiveSearch(item, index + 1);
        }

        // Adds a unique element to the set.
        public bool Add(T item)
        {
            // Prevent duplicate elements.
            if (Contains(item))
            {
                return false;
            }

            // Expand the array when necessary.
            if (count == items.Length)
            {
                Resize();
            }

            items[count] = item;
            count++;

            return true;
        }

        // Removes an existing element from the set.
        public bool Remove(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (object.Equals(items[i], item))
                {
                    // Shift remaining elements forward.
                    for (int j = i; j < count - 1; j++)
                    {
                        items[j] = items[j + 1];
                    }

                    count--;

                    // Clear the unused position.
                    items[count] = default!;

                    return true;
                }
            }

            return false;
        }

        // Expands the internal array capacity.
        private void Resize()
        {
            int newCapacity = items.Length * 2;

            T[] newItems = new T[newCapacity];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }

        // Combines all unique elements of two sets.
        public CustomSet<T> Union(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();

            // Add elements from the current set.
            for (int i = 0; i < count; i++)
            {
                result.Add(items[i]);
            }

            // Add elements from the other set.
            for (int i = 0; i < other.count; i++)
            {
                result.Add(other.items[i]);
            }

            return result;
        }

        // Returns elements common to both sets.
        public CustomSet<T> Intersection(
            CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();

            for (int i = 0; i < count; i++)
            {
                if (other.Contains(items[i]))
                {
                    result.Add(items[i]);
                }
            }

            return result;
        }

        // Returns elements present in the current set
        // but not present in the other set.
        public CustomSet<T> Difference(
            CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();

            for (int i = 0; i < count; i++)
            {
                if (!other.Contains(items[i]))
                {
                    result.Add(items[i]);
                }
            }

            return result;
        }

        // Returns a copy of all stored elements.
        public T[] ToArray()
        {
            T[] result = new T[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = items[i];
            }

            return result;
        }
    }
}
using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    public class CustomMap<TKey, TValue>
        where TKey : notnull
    {
        // Represents an individual hash table entry.
        private class Node
        {
            public TKey Key;
            public TValue Value;
            public Node? Next;

            public Node(TKey key, TValue value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private readonly Node?[] buckets;
        private int count;

        // Initializes the hash table.
        public CustomMap(int capacity = 101)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Capacity must be greater than zero.");
            }

            buckets = new Node?[capacity];
            count = 0;
        }

        // Returns the number of stored entries.
        public int Count
        {
            get { return count; }
        }

        // Determines whether the map is empty.
        public bool IsEmpty()
        {
            return count == 0;
        }

        // Calculates the appropriate hash bucket index.
        private int GetBucketIndex(TKey key)
        {
            uint hash = unchecked((uint)key.GetHashCode());

            return (int)(hash % (uint)buckets.Length);
        }

        // Inserts a unique key-value association.
        // Resolves hash collisions through separate chaining.
        public bool Add(TKey key, TValue value)
        {
            int index = GetBucketIndex(key);

            Node? current = buckets[index];

            // Prevents duplicate key registration.
            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    return false;
                }

                current = current.Next;
            }

            // Creates a new hash table entry.
            Node newNode = new Node(key, value);

            // Connects the new entry to the existing chain.
            newNode.Next = buckets[index];

            // Updates the bucket reference.
            buckets[index] = newNode;

            count++;

            return true;
        }

        // Retrieves a value associated with a key.
        public bool TryGetValue(TKey key, out TValue value)
        {
            int index = GetBucketIndex(key);

            Node? current = buckets[index];

            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    value = current.Value;

                    return true;
                }

                current = current.Next;
            }

            value = default!;

            return false;
        }

        // Determines whether a key exists.
        public bool ContainsKey(TKey key)
        {
            return TryGetValue(key, out _);
        }

        // Updates an existing key-value association.
        public bool Update(TKey key, TValue value)
        {
            int index = GetBucketIndex(key);

            Node? current = buckets[index];

            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    current.Value = value;

                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        // Removes an existing key-value association.
        public bool Remove(TKey key)
        {
            int index = GetBucketIndex(key);

            Node? current = buckets[index];
            Node? previous = null;

            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    if (previous == null)
                    {
                        buckets[index] = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }

                    count--;

                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        // Returns a copy of all stored keys.
        public TKey[] GetKeys()
        {
            TKey[] result = new TKey[count];

            int position = 0;

            for (int i = 0; i < buckets.Length; i++)
            {
                Node? current = buckets[i];

                while (current != null)
                {
                    result[position] = current.Key;

                    position++;

                    current = current.Next;
                }
            }

            return result;
        }

        // Returns a copy of all stored values.
        public TValue[] GetValues()
        {
            TValue[] result = new TValue[count];

            int position = 0;

            for (int i = 0; i < buckets.Length; i++)
            {
                Node? current = buckets[i];

                while (current != null)
                {
                    result[position] = current.Value;

                    position++;

                    current = current.Next;
                }
            }

            return result;
        }
    }
}
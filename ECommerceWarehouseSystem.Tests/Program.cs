using System;
using ECommerceWarehouseSystem.DataStructures;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.Services;

namespace ECommerceWarehouseSystem.Tests
{
    internal class Program
    {
        private static int passed = 0;
        private static int failed = 0;

        static void Main(string[] args)
        {
            Console.Title = "Automated System Testing";

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(new string('=', 65));
            Console.WriteLine("E-COMMERCE WAREHOUSE MANAGEMENT SYSTEM");
            Console.WriteLine("AUTOMATED DATA STRUCTURE TESTING");
            Console.WriteLine(new string('=', 65));

            Console.ResetColor();

            Console.WriteLine(
                $"Testing Date: {DateTime.Now:MMMM dd, yyyy}");

            Console.WriteLine();

            RunTest("TC13", "Duplicate Order Validation",
                TestDuplicateOrder);

            RunTest("TC16", "Standard Order FIFO Processing",
                TestStandardOrderFIFO);

            RunTest("TC39", "Stack Overflow Prevention",
                TestStackOverflow);

            RunTest("TC40", "Queue Overflow Prevention",
                TestQueueOverflow);

            RunTest("TC41", "Priority Queue Overflow Prevention",
                TestPriorityQueueOverflow);

            RunTest("TC42", "Circular Queue Wraparound",
                TestCircularQueue);

            RunTest("TC43", "Hash Collision Handling",
                TestHashCollision);

            RunTest("TC44", "Recursive Search - Missing Element",
                TestRecursiveSearch);

            // Additional regression tests.

            RunTest("BT01", "Stack Underflow Prevention",
                TestStackUnderflow);

            RunTest("BT02", "Queue Underflow Prevention",
                TestQueueUnderflow);

            RunTest("BT03", "Priority Queue Underflow Prevention",
                TestPriorityQueueUnderflow);

            RunTest("BT04", "Set Uniqueness",
                TestSetUniqueness);

            RunTest("BT05", "Equal Priority FIFO Processing",
                TestEqualPriority);

            DisplaySummary();

            Environment.ExitCode = failed == 0 ? 0 : 1;

            Console.WriteLine(
                "\nPress Enter to close the testing utility.");

            Console.ReadLine();
        }

        // Executes an individual test case.
        private static void RunTest(
            string testID,
            string testName,
            Action testMethod)
        {
            Console.WriteLine(new string('-', 65));

            Console.WriteLine(
                $"{testID} - {testName}");

            try
            {
                testMethod();

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("RESULT: PASSED");

                Console.ResetColor();

                passed++;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("RESULT: FAILED");

                Console.WriteLine(
                    $"Reason: {ex.Message}");

                Console.ResetColor();

                failed++;
            }
        }

        // Verifies whether a condition is satisfied.
        private static void Assert(
            bool condition,
            string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        // Verifies expected overflow or underflow exceptions.
        private static void ExpectInvalidOperation(
            Action operation)
        {
            try
            {
                operation();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(
                    $"Expected exception: {ex.Message}");

                return;
            }

            throw new Exception(
                "Expected InvalidOperationException was not thrown.");
        }

        // TC13 - Duplicate Order Validation
        private static void TestDuplicateOrder()
        {
            ProductManager products =
                new ProductManager();

            OrderManager orders =
                new OrderManager(products);

            Assert(
                products.RegisterProduct("TEST001", "Test Product"),
                "Product registration failed.");

            bool firstOrder = orders.RegisterOrder(
                "TESTORD001",
                "Test Customer",
                "Test Address",
                "TEST001",
                1,
                OrderPriority.Standard);

            bool duplicateOrder = orders.RegisterOrder(
                "TESTORD001",
                "Another Customer",
                "Test Address",
                "TEST001",
                2,
                OrderPriority.Standard);

            Assert(
                firstOrder,
                "Initial order registration failed.");

            Assert(
                !duplicateOrder,
                "Duplicate order was incorrectly accepted.");

            Assert(
                orders.TotalOrders == 1,
                "Duplicate order affected the total record count.");

            Assert(
                orders.PendingStandardOrders == 1,
                "Duplicate order affected the standard queue.");

            Console.WriteLine(
                "Duplicate order successfully rejected.");

            Console.WriteLine(
                $"Total orders: {orders.TotalOrders}");

            Console.WriteLine(
                $"Pending standard orders: " +
                $"{orders.PendingStandardOrders}");
        }

        // TC16 - Standard Order FIFO Processing
        private static void TestStandardOrderFIFO()
        {
            ProductManager products =
                new ProductManager();

            OrderManager orders =
                new OrderManager(products);

            Assert(
                products.RegisterProduct("TEST001", "Test Product"),
                "Product registration failed.");

            string[] expectedOrderIDs =
            {
                "TESTORD001",
                "TESTORD002",
                "TESTORD003"
            };

            foreach (string id in expectedOrderIDs)
            {
                bool registered = orders.RegisterOrder(
                    id,
                    "Test Customer",
                    "Test Address",
                    "TEST001",
                    1,
                    OrderPriority.Standard);

                Assert(
                    registered,
                    $"Registration failed for {id}.");
            }

            Console.WriteLine(
                "Expected: TESTORD001, TESTORD002, TESTORD003");

            for (int i = 0; i < expectedOrderIDs.Length; i++)
            {
                bool processed =
                    orders.ProcessStandardOrder(out Order order);

                Assert(
                    processed,
                    "Standard order processing failed.");

                Console.WriteLine(
                    $"Processed: {order.OrderID}");

                Assert(
                    order.OrderID == expectedOrderIDs[i],
                    "Incorrect FIFO processing sequence.");

                Assert(
                    order.Status == OrderStatus.Processed,
                    "Incorrect processed order status.");
            }

            Assert(
                orders.PendingStandardOrders == 0,
                "Standard queue should be empty.");
        }

        // TC39 - Stack Overflow
        private static void TestStackOverflow()
        {
            CustomStack<int> stack =
                new CustomStack<int>(2);

            stack.Push(10);
            stack.Push(20);

            Console.WriteLine("Stack capacity: 2");
            Console.WriteLine("Inserted: 10, 20");
            Console.WriteLine("Attempting to push: 30");

            ExpectInvalidOperation(
                () => stack.Push(30));

            Assert(
                stack.Count == 2,
                "Stack count changed after overflow.");

            Assert(
                stack.Peek() == 20,
                "Top element changed after overflow.");

            Console.WriteLine(
                $"Final stack count: {stack.Count}");
        }

        // TC40 - Queue Overflow
        private static void TestQueueOverflow()
        {
            CustomQueue<int> queue =
                new CustomQueue<int>(2);

            queue.Enqueue(10);
            queue.Enqueue(20);

            Console.WriteLine("Queue capacity: 2");
            Console.WriteLine("Inserted: 10, 20");
            Console.WriteLine("Attempting to enqueue: 30");

            ExpectInvalidOperation(
                () => queue.Enqueue(30));

            Assert(
                queue.Count == 2,
                "Queue count changed after overflow.");

            Assert(
                queue.Peek() == 10,
                "Front element changed after overflow.");

            Console.WriteLine(
                $"Final queue count: {queue.Count}");
        }

        // TC41 - Priority Queue Overflow
        private static void TestPriorityQueueOverflow()
        {
            CustomPriorityQueue<string> queue =
                new CustomPriorityQueue<string>(2);

            queue.Enqueue("Order A", 2);
            queue.Enqueue("Order B", 1);

            Console.WriteLine("Priority queue capacity: 2");

            Console.WriteLine(
                "Inserted: Order A (2), Order B (1)");

            Console.WriteLine(
                "Attempting to enqueue: Order C (3)");

            ExpectInvalidOperation(
                () => queue.Enqueue("Order C", 3));

            Assert(
                queue.Count == 2,
                "Priority queue count changed after overflow.");

            Assert(
                queue.Peek() == "Order B",
                "Highest-priority element was changed.");

            Console.WriteLine(
                $"Final priority queue count: {queue.Count}");
        }

        // TC42 - Circular Queue Wraparound
        private static void TestCircularQueue()
        {
            CustomQueue<int> queue =
                new CustomQueue<int>(3);

            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);

            Assert(
                queue.Dequeue() == 10,
                "Incorrect initial dequeue.");

            Assert(
                queue.Dequeue() == 20,
                "Incorrect second dequeue.");

            // Reuse the previously occupied array positions.
            queue.Enqueue(40);
            queue.Enqueue(50);

            int first = queue.Dequeue();
            int second = queue.Dequeue();
            int third = queue.Dequeue();

            Console.WriteLine("Queue capacity: 3");

            Console.WriteLine(
                "Initial elements: 10, 20, 30");

            Console.WriteLine("Removed: 10, 20");
            Console.WriteLine("Inserted again: 40, 50");

            Console.WriteLine(
                "Expected sequence: 30, 40, 50");

            Console.WriteLine(
                $"Actual sequence: {first}, {second}, {third}");

            Assert(
                first == 30 &&
                second == 40 &&
                third == 50,
                "Circular queue sequence is incorrect.");

            Assert(
                queue.Count == 0,
                "Queue should be empty.");
        }

        // TC43 - Hash Collision Handling
        private static void TestHashCollision()
        {
            // A single bucket forces all keys to collide.
            CustomMap<string, string> map =
                new CustomMap<string, string>(1);

            Assert(
                map.Add("KEY001", "Wireless Mouse"),
                "First key insertion failed.");

            Assert(
                map.Add("KEY002", "Keyboard"),
                "Second key insertion failed.");

            Assert(
                map.Add("KEY003", "Flash Drive"),
                "Third key insertion failed.");

            Console.WriteLine("Hash table bucket count: 1");
            Console.WriteLine("Forced collision: 3 different keys");

            Assert(
                map.TryGetValue("KEY001", out string value1)
                && value1 == "Wireless Mouse",
                "KEY001 retrieval failed.");

            Assert(
                map.TryGetValue("KEY002", out string value2)
                && value2 == "Keyboard",
                "KEY002 retrieval failed.");

            Assert(
                map.TryGetValue("KEY003", out string value3)
                && value3 == "Flash Drive",
                "KEY003 retrieval failed.");

            Console.WriteLine($"KEY001: {value1}");
            Console.WriteLine($"KEY002: {value2}");
            Console.WriteLine($"KEY003: {value3}");

            Assert(
                map.Count == 3,
                "Incorrect map record count.");

            Console.WriteLine(
                "All colliding keys were successfully retrieved.");
        }

        // TC44 - Recursive Search
        private static void TestRecursiveSearch()
        {
            CustomSet<string> set =
                new CustomSet<string>();

            set.Add("SKU001");
            set.Add("SKU002");
            set.Add("SKU003");

            bool existing =
                set.ContainsRecursive("SKU003");

            bool missing =
                set.ContainsRecursive("SKU999");

            CustomSet<string> emptySet =
                new CustomSet<string>();

            bool emptySearch =
                emptySet.ContainsRecursive("SKU001");

            Console.WriteLine(
                $"Search existing SKU003: {existing}");

            Console.WriteLine(
                $"Search missing SKU999: {missing}");

            Console.WriteLine(
                $"Search empty set: {emptySearch}");

            Assert(
                existing,
                "Existing element was not found.");

            Assert(
                !missing,
                "Missing element returned an incorrect result.");

            Assert(
                !emptySearch,
                "Empty set search returned an incorrect result.");
        }

        // BT01 - Stack Underflow
        private static void TestStackUnderflow()
        {
            CustomStack<int> stack =
                new CustomStack<int>(2);

            Console.WriteLine(
                "Attempting to pop from an empty stack.");

            ExpectInvalidOperation(
                () => { stack.Pop(); });

            Assert(
                stack.Count == 0,
                "Empty stack count is incorrect.");
        }

        // BT02 - Queue Underflow
        private static void TestQueueUnderflow()
        {
            CustomQueue<int> queue =
                new CustomQueue<int>(2);

            Console.WriteLine(
                "Attempting to dequeue from an empty queue.");

            ExpectInvalidOperation(
                () => { queue.Dequeue(); });

            Assert(
                queue.Count == 0,
                "Empty queue count is incorrect.");
        }

        // BT03 - Priority Queue Underflow
        private static void TestPriorityQueueUnderflow()
        {
            CustomPriorityQueue<int> queue =
                new CustomPriorityQueue<int>(2);

            Console.WriteLine(
                "Attempting to dequeue from an empty priority queue.");

            ExpectInvalidOperation(
                () => { queue.Dequeue(); });

            Assert(
                queue.Count == 0,
                "Empty priority queue count is incorrect.");
        }

        // BT04 - Set Uniqueness
        private static void TestSetUniqueness()
        {
            CustomSet<string> set =
                new CustomSet<string>();

            Assert(
                set.Add("SKU001"),
                "Initial insertion failed.");

            bool duplicate =
                set.Add("SKU001");

            Assert(
                !duplicate,
                "Duplicate set element was accepted.");

            Assert(
                set.Count == 1,
                "Set contains duplicate elements.");

            Console.WriteLine(
                $"Duplicate accepted: {duplicate}");

            Console.WriteLine(
                $"Unique element count: {set.Count}");
        }

        // BT05 - Stable Equal-Priority Processing
        private static void TestEqualPriority()
        {
            CustomPriorityQueue<string> queue =
                new CustomPriorityQueue<string>(4);

            queue.Enqueue("Order A", 2);
            queue.Enqueue("Order B", 1);
            queue.Enqueue("Order C", 1);
            queue.Enqueue("Order D", 3);

            string first = queue.Dequeue();
            string second = queue.Dequeue();
            string third = queue.Dequeue();
            string fourth = queue.Dequeue();

            Console.WriteLine(
                "Expected: Order B, Order C, Order A, Order D");

            Console.WriteLine(
                $"Actual: {first}, {second}, {third}, {fourth}");

            Assert(
                first == "Order B" &&
                second == "Order C" &&
                third == "Order A" &&
                fourth == "Order D",
                "Incorrect priority or equal-priority FIFO behavior.");
        }

        // Displays the overall automated testing results.
        private static void DisplaySummary()
        {
            int total = passed + failed;

            double passingRate =
                total == 0
                ? 0
                : (double)passed / total * 100;

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(new string('=', 65));
            Console.WriteLine("AUTOMATED TESTING SUMMARY");
            Console.WriteLine(new string('=', 65));

            Console.ResetColor();

            Console.WriteLine($"Total Test Cases : {total}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Passed           : {passed}");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Failed           : {failed}");

            Console.ResetColor();

            Console.WriteLine(
                $"Passing Rate     : {passingRate:F2}%");

            Console.WriteLine(new string('=', 65));

            if (failed == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine(
                    "ALL AUTOMATED TESTS PASSED.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(
                    "SOME TESTS REQUIRE FURTHER DEBUGGING.");
            }

            Console.ResetColor();
        }
    }
}
# E-Commerce Order Fulfillment and Warehouse Logistics Management System

## Project Overview

The E-Commerce Order Fulfillment and Warehouse Logistics Management System is a C# console-based application developed as a Major Course Output (MCO) for Data Structures and Algorithms.

The system demonstrates the practical application of custom Abstract Data Types (ADTs), object-oriented programming, persistent text file storage, and algorithmic performance evaluation.

## System Features

- Product registration and information retrieval
- Customer order registration
- Standard order processing using FIFO
- Priority-based order processing
- Warehouse package loading and dispatching using LIFO
- Customer order information retrieval
- Duplicate record prevention
- Set union, intersection, and difference operations
- Automatic data saving and restoration
- Iterative and recursive linear search
- Algorithmic performance evaluation
- Automated boundary and regression testing

## Custom Data Structures

| Data Structure | System Application |
|---|---|
| Stack | Warehouse package loading and dispatching |
| Queue | Standard customer order processing |
| Priority Queue | Priority-based order fulfillment |
| Set | Product uniqueness and set operations |
| Map | Product and order information retrieval |

The custom data structures are implemented using arrays and linked nodes without relying on built-in C# collection classes.

## Development Environment

- Programming Language: C#
- IDE: Visual Studio 2026
- Framework: .NET 10.0
- Application Type: Console Application
- Storage Method: Text File-Based Persistent Storage
- Profiling Tool: System.Diagnostics.Stopwatch

## Project Structure

- DataStructures - Custom ADT implementations
- Models - Product, Order, and Package entities
- Services - Business logic and system operations
- Utilities - Input validation, file handling, and performance analysis
- ECommerceWarehouseSystem.Tests - Automated testing utility
- Program.cs - Main application interface

## How to Run the System

1. Clone or download the repository.
2. Open ECommerceWarehouseSystem.slnx using Visual Studio.
3. Set ECommerceWarehouseSystem as the Startup Project.
4. Build the solution using Ctrl + Shift + B.
5. Press Ctrl + F5 to run the application.
6. Select the desired operation from the Main Menu.

## How to Run Automated Testing

1. Set ECommerceWarehouseSystem.Tests as the Startup Project.
2. Build the solution.
3. Press Ctrl + F5.
4. Review the individual test results and overall testing summary.

## Testing and Debugging Results

| Assessment | Result |
|---|---|
| Original Test Cases | 46 |
| Passed Original Test Cases | 46 |
| Original Test Case Passing Rate | 100% |
| Automated Test Cases | 13 |
| Passed Automated Tests | 13 |
| Failed Automated Tests | 0 |
| Additional Unique Automated Tests | 5 |
| Identified Programming Defects | 4 |
| Resolved Programming Defects | 4 |
| Defect Resolution Rate | 100% |
| Persistence Verification | 4 of 4 Verified |
| Performance Profiling Runs | 3 |

All 46 original test cases met their expected results under the recorded testing conditions. All four identified programming defects were resolved, and the four persistence-related test cases were verified through application restart procedures.

The automated testing utility successfully passed all 13 tests, including five additional boundary and regression test cases.

## Algorithmic Complexity

| Algorithm | Worst-Case Time | Auxiliary Space |
|---|---|---|
| Iterative Linear Search | O(n) | O(1) |
| Recursive Linear Search | O(n) | O(n) |

Recursive auxiliary space assumes conventional call-stack usage without tail-call optimization.

## Persistent Data Storage

The application automatically saves successful system operations in warehouse_data.txt.

Storage Location:

`%LOCALAPPDATA%\ECommerceWarehouseSystem\Data`

Previously saved records are restored during application startup.

## System Limitations

- Console-based user interface
- Single-user execution
- Unencrypted local text file storage
- Fixed-capacity stack and queue implementations
- Product updating, deletion, order updating, and cancellation are outside the implemented scope

## Project Documentation

- Algorithmic Analysis Technical Report
- Debugging and Testing Log
- Supporting Testing and Debugging Evidence
- Algorithmic Performance Profiling Results

## Academic Integrity

AI-assisted reference implementations, explanations, debugging guidance, testing utilities, and documentation preparation were used during project development. All materials must be reviewed and verified by the project team in accordance with the course's academic integrity requirements.
## Project Purpose

Developed for academic purposes as a Major Course Output in Data Structures and Algorithms.

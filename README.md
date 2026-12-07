# DSA221 – Traffic Flow Management and Traffic Light Simulation

## 1. General Information

| Item              | Value                                      |
|-------------------|--------------------------------------------|
| Student Name      | Tergel.U (Тэргэл.У)                        |
| Student Code      | B25FA1201                                  |
| Variant           | **C**                                      |
| Language          | C#                                         |
| Program Type      | Console Application                        |
| Required Structures | Circular Queue, Binary Search Tree, Linked List |
| Mandatory Extra   | №9 Statistics & Report                     |
| Additional Extra  | №1 Smart Traffic Light                     |

## 2. How to Run

```bash
dotnet build
dotnet run
```

Or open the folder in Visual Studio Code / Visual Studio and press F5.

**Recommended test:**
- Choose option 1 (default seed=42, 100 steps)
- Or option 3 for Smart Lights demo

Same seed + same settings always produce the same result.

## 3. Data Structures

### CircularQueue&lt;T&gt;
- **Where used:** One queue for each of the 4 directions (car waiting lines).
- **Why chosen:** Perfect FIFO structure. Circular array gives O(1) Enqueue and Dequeue.
- **Operations:** Enqueue, Dequeue, Peek, IsEmpty, IsFull, Count, Clear, ToArray.

### BinarySearchTree&lt;T&gt;
- **Where used:** Inside Statistics – stores every passed car ordered by wait time.
- **Why chosen:** Allows fast Min / Max wait time and sorted report.
- **Operations:** Insert, Contains, Remove, Min, Max, InOrder, ToSortedArray, Clear.

### LinkedList&lt;T&gt;
- **Where used:** Inside Statistics – keeps history of recently passed cars.
- **Why chosen:** Dynamic size, easy AddLast + RemoveFirst for sliding window.
- **Operations:** AddFirst, AddLast, RemoveFirst, Remove, Contains, Clear, ToArray, ForEach.

## 4. Big-O Table

| Structure          | Operation          | Time Complexity      |
|--------------------|--------------------|----------------------|
| CircularQueue      | Enqueue            | O(1)                 |
| CircularQueue      | Dequeue            | O(1)                 |
| CircularQueue      | Peek               | O(1)                 |
| CircularQueue      | Clear              | O(n)                 |
| BinarySearchTree   | Insert             | O(h) ≈ O(log n) avg  |
| BinarySearchTree   | Search / Contains  | O(h) ≈ O(log n) avg  |
| BinarySearchTree   | Remove             | O(h) ≈ O(log n) avg  |
| BinarySearchTree   | Min / Max          | O(h)                 |
| BinarySearchTree   | InOrder traversal  | O(n)                 |
| LinkedList         | AddFirst           | O(1)                 |
| LinkedList         | AddLast            | O(n)                 |
| LinkedList         | RemoveFirst        | O(1)                 |
| LinkedList         | Remove (by value)  | O(n)                 |
| LinkedList         | Contains           | O(n)                 |

## 5. Extra Features

### №9 Statistics & Report (Mandatory) ★★
- Total passed cars
- Average wait time (overall + per direction)
- Busiest direction
- Longest / Shortest wait (using BST)
- Recent history (using LinkedList)

### №1 Smart Traffic Light ★★
- When enabled, green duration automatically increases or decreases
  according to the current queue lengths of NS vs EW.
- Range limited between MinGreen (5) and MaxGreen (20).

## 6. Tests

`Tests.RunAll()` is executed automatically when the program starts.

Each structure has 5–8 tests including:
- Empty structure operations
- Full queue
- Boundary remove
- Correct order / sorted property
- Clear

## 7. AI Usage Note

- Tool: Grok (xAI)
- Used for: reading the project requirements, designing structure layout, and generating initial code skeletons.
- Example prompts:
  1. “Implement Circular Array Queue, BST and LinkedList without using built-in collections”
  2. “Create step-based 4-way traffic light simulation with seed”
  3. “Add statistics report using BST for wait times and LinkedList for history”
  4. “Add smart green duration adjustment based on queue length”

## 8. Known Limitations

- Console only (no GUI) – allowed by the assignment.
- Ordinary BST (not balanced). Fine for the size of this simulation.
- One car passes per green step by default (can be changed via `CarsPerStep`).

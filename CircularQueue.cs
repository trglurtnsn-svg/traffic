using System;

/// <summary>
/// Circular Array based Queue (Variant C requirement).
/// Used for car queues of each direction (North, East, South, West).
/// All operations are O(1) except Clear and ToArray.
/// </summary>
public class CircularQueue<T>
{
    private T[] buffer;
    private int front;
    private int rear;
    private int count;
    private int capacity;

    public CircularQueue(int capacity = 300)
    {
        if (capacity <= 0) throw new ArgumentException("Capacity must be > 0");
        this.capacity = capacity;
        buffer = new T[capacity];
        front = 0;
        rear = -1;
        count = 0;
    }

    public int Count => count;
    public int Capacity => capacity;
    public bool IsEmpty => count == 0;
    public bool IsFull => count == capacity;

    public void Enqueue(T item)
    {
        if (IsFull)
            throw new InvalidOperationException("Queue is full");
        rear = (rear + 1) % capacity;
        buffer[rear] = item;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue is empty");
        T item = buffer[front];
        buffer[front] = default;
        front = (front + 1) % capacity;
        count--;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue is empty");
        return buffer[front];
    }

    public void Clear()
    {
        for (int i = 0; i < capacity; i++)
            buffer[i] = default;
        front = 0;
        rear = -1;
        count = 0;
    }

    public T[] ToArray()
    {
        T[] result = new T[count];
        for (int i = 0; i < count; i++)
            result[i] = buffer[(front + i) % capacity];
        return result;
    }
}

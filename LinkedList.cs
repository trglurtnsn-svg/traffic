using System;

/// <summary>
/// Singly Linked List (Variant C requirement).
/// Used to store history of recently passed cars for the statistics report.
/// </summary>
public class ListNode<T>
{
    public T Value;
    public ListNode<T> Next;

    public ListNode(T value)
    {
        Value = value;
        Next = null;
    }
}

public class LinkedList<T>
{
    private ListNode<T> head;
    private int count;

    public LinkedList()
    {
        head = null;
        count = 0;
    }

    public int Count => count;
    public bool IsEmpty => count == 0;

    public void AddFirst(T value)
    {
        ListNode<T> node = new ListNode<T>(value);
        node.Next = head;
        head = node;
        count++;
    }

    public void AddLast(T value)
    {
        ListNode<T> node = new ListNode<T>(value);
        if (head == null)
        {
            head = node;
        }
        else
        {
            ListNode<T> current = head;
            while (current.Next != null)
                current = current.Next;
            current.Next = node;
        }
        count++;
    }

    public T RemoveFirst()
    {
        if (head == null)
            throw new InvalidOperationException("List is empty");
        T val = head.Value;
        head = head.Next;
        count--;
        return val;
    }

    public bool Remove(T value)
    {
        if (head == null) return false;

        if (Equals(head.Value, value))
        {
            head = head.Next;
            count--;
            return true;
        }

        ListNode<T> current = head;
        while (current.Next != null)
        {
            if (Equals(current.Next.Value, value))
            {
                current.Next = current.Next.Next;
                count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public bool Contains(T value)
    {
        ListNode<T> current = head;
        while (current != null)
        {
            if (Equals(current.Value, value))
                return true;
            current = current.Next;
        }
        return false;
    }

    public void Clear()
    {
        head = null;
        count = 0;
    }

    public T[] ToArray()
    {
        T[] arr = new T[count];
        ListNode<T> current = head;
        int i = 0;
        while (current != null)
        {
            arr[i++] = current.Value;
            current = current.Next;
        }
        return arr;
    }

    public void ForEach(Action<T> action)
    {
        ListNode<T> current = head;
        while (current != null)
        {
            action(current.Value);
            current = current.Next;
        }
    }
}

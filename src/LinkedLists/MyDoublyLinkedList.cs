using System.Text;

namespace LinkedLists;

/// <summary>
/// Represents a generic doubly linked list.
/// </summary>
/// <typeparam name="T">The type of elements stored in the linked list.</typeparam>
public class MyDoublyLinkedList<T>
{
    private int _count = 0;
    private Node<T>? _head = null;
    private Node<T>? _tail = null;

    public MyDoublyLinkedList(ICollection<T> collection)
    {
        foreach (T item in collection)
        {
            AddLast(item);
        }
        _count = collection.Count;
    }

    public MyDoublyLinkedList() { }

    public Node<T>? First => _head;
    public Node<T>? Last => _tail;
    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void AddFirst(T value)
    {
        // Create a new node with the given value and set its previous pointer to null
        // and next pointer to the current head
        Node<T> newNode = new(value, previous: null, next: _head);
        if (IsEmpty)
        {
            _tail = newNode;
        }
        else
        {
            _head?.Previous = newNode;
        }
        _head = newNode;
        _count++;
    }

    public void AddLast(T value)
    {
        // Add a new node with the given value at the end of the list.
        // Set its previous pointer to the current tail
        Node<T> newNode = new(value, previous: _tail, next: null);
        if (IsEmpty)
        {
            _head = newNode;
        }
        else
        {
            _tail?.Next = newNode;
        }
        _tail = newNode;
        _count++;
    }

    public Node<T>? Find(T value)
    {
        if (IsEmpty)
        {
            return null;
        }

        Node<T>? current = _head;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                return current;
            }
            current = current.Next;
        }
        return null;
    }

    public bool Contains(T value) => Find(value) is not null;

    public void AddAfter(Node<T> node, T value)
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The list is empty.");
        }

        if (node.Next is null)
        {
            AddLast(value);
            return;
        }

        Node<T> newNode = new(value, previous: node, next: node.Next);
        // Update the previous pointer of the node that was originally after the given node to point to the new node
        node.Next.Previous = newNode;
        // Update the next pointer of the given node to point to the new node
        node.Next = newNode;
        _count++;
    }

    public void AddBefore(Node<T> node, T value)
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The list is empty.");
        }

        if (node.Previous is null)
        {
            AddFirst(value);
            return;
        }

        Node<T> newNode = new(value, previous: node.Previous, next: node);
        // Update the next pointer of the node that was originally before the given node to point to
        node.Previous.Next = newNode;
        node.Previous = newNode;
    }

    public bool Remove(T value)
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The list is empty");
        }
        Node<T>? current = _head;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                // remove the first node if it's the head
                if (current.Previous is null)
                {
                    _head = current.Next;
                    _head?.Previous = null;
                }
                else if (current.Next is null) // remove the last node if it's the tail
                {
                    _tail = current.Previous;
                    _tail?.Next = null;
                }
                else // removing a node in the middle
                {
                    current.Previous.Next = current.Next;
                    current.Next.Previous = current.Previous;
                    // GC will take care of the removed node,
                    // so we don't need to set its previous and next pointers to null
                    current.Invalidate();
                }
                _count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public void RemoveFirst()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The list is empty");
        }

        // If the list has only one node, we need to set both head and tail to null
        if (_head!.Next is null)
        {
            _head.Invalidate();
            _head = null;
            _tail = null;
        }
        // Otherwise, we need to update the head pointer to point to the next node and set the previous pointer of the new head to null
        else
        {
            _head = _head.Next;
            _head.Previous?.Invalidate();
            _head.Previous = null;
        }
    }

    public void Clear()
    {
        Node<T>? current = _head;
        while (current is not null)
        {
            Node<T>? temp = current.Next;
            current = current.Next;
            temp?.Invalidate();
        }
        _head = null;
        _count = 0;
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        if (IsEmpty)
        {
            return "[]";
        }
        // if IsEmpty is false, it means head is not null
        Node<T>? current = _head;
        while (current is not null)
        {
            sb.Append(current.Value);
            if (current.Next is not null)
            {
                sb.Append(" <-> ");
            }
            current = current.Next;
        }
        return sb.ToString();
    }
}

public sealed class Node<T>(T value, Node<T>? previous = null, Node<T>? next = null)
{
    public T Value { get; set; } = value;
    public Node<T>? Previous { get; internal set; } = previous;
    public Node<T>? Next { get; internal set; } = next;

    internal void Invalidate()
    {
        Previous = null;
        Next = null;
    }
}
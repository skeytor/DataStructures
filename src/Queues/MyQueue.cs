using LinkedLists;

namespace Queues;

public class MyQueue<T>
{
    private readonly MyDoublyLinkedList<T> _items = new();
    //private readonly LinkedList<T> _items = []; // Alternative using built-in LinkedList<T>, which should be the default

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;
    
    public void Enqueue(T item) => _items.AddLast(item);
    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException();
        }
        T item = _items.First!.Value;
        _items.RemoveFirst();
        return item;
    }
    public bool TryDequeue(out T? item)
    {
        if (IsEmpty)
        {
            item = default;
            return false;
        }
        item = _items.First!.Value;
        _items.RemoveFirst();
        return true;
    }
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException();
        }
        return _items.First!.Value;
    }
    public bool TryPeek(out T? item)
    {
        if (IsEmpty)
        {
            item = default;
            return false;
        }
        item = _items.First!.Value;
        return true;
    }
    public bool Contains(T item) => _items.Contains(item);
}

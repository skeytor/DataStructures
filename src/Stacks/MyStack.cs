namespace Stacks;

public class MyStack<T>
{
    private readonly LinkedList<T> _items = [];

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;

    public void Push(T item) => _items.AddLast(item);

    public T Pop()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException();
        }
        T item = _items.Last!.Value;
        _items.RemoveLast();
        return item;
    }

    public bool TryPop(out T? item)
    {
        if (IsEmpty)
        {
            item = default;
            return false;
        }
        item = _items.Last!.Value;
        _items.RemoveLast();
        return true;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException();
        }
        return _items.Last!.Value;
    }

    public bool TryPeek(out T? item)
    {
        if (IsEmpty)
        {
            item = default;
            return false;
        }
        item = _items.Last!.Value;
        return true;
    }

    public bool Contains(T item) => _items.Contains(item);
}
using System.Text;

namespace Arrays;

/// <summary>
/// Represents a dynamically sized collection of elements of a specified type, providing indexed access and methods to
/// add, remove, and clear items.
/// </summary>
/// <remarks>MyDynamic<T> provides similar functionality to a resizable array. The collection automatically
/// increases its capacity as elements are added beyond the current limit. Elements can be accessed by index, and the
/// collection maintains the order of insertion. This type is not thread-safe.</remarks>
/// <typeparam name="T">The type of elements stored in the collection.</typeparam>
public class MyDynamicArray<T>
{
    private const int DefaultCapacity = 4;
    private static readonly T[] s_emptyArray = []; // Avoids unnecessary allocations for empty collections

    // Internal array to hold the elements
    private T[] _items;
    // Current number of elements in the array
    private int _size;
    // Total capacity of the array, i.e., how many elements it can hold before needing to resize
    private int _capacity;

    public MyDynamicArray(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _capacity = capacity;
        _items = new T[_capacity];
    }

    public MyDynamicArray() : this(DefaultCapacity) { }

    public MyDynamicArray(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);
        _items = s_emptyArray;

        foreach (T item in collection)
        {
            Add(item);
        }
    }

    // Indexer to access elements
    public T this[int index]
    {
        get
        {
            // Using unsigned comparison to check index bounds comes with a slight performance benefits
            // Without it, the check would require two comparisons (index < 0 || index >= _size)
            if ((uint)index >= (uint)_size)
            {
                throw new IndexOutOfRangeException(nameof(index));
            }
            return _items[index];
        }
        set
        {
            if ((uint)index >= (uint)_size)
            {
                throw new IndexOutOfRangeException(nameof(index));
            }
            _items[index] = value;
        }
    }

    public int Count => _size;

    /// <summary>
    /// Adds the specified item to the end of the collection.
    /// </summary>
    /// <param name="item">The item to add to the collection. Cannot be null.</param>
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_size == _capacity)
        {
            Resize();
        }
        _items[_size++] = item;
    }

    /// <summary>
    /// Removes the element at the specified index of the collection.
    /// </summary>
    /// <remarks>Subsequent elements are shifted to fill the vacated position. The size of the collection is
    /// decreased by one.</remarks>
    /// <param name="index">The zero-based index of the element to remove. Must be greater than or equal to 0 and less than the current size
    /// of the collection.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the specified index is less than 0 or greater than or equal to the number of elements in the
    /// collection.</exception>
    public void RemoveAt(int index)
    {
        if ((uint)index >= (uint)_size)
        {
            throw new IndexOutOfRangeException(nameof(index));
        }

        // Calculate how many elements need to be shifted to fill the gap left by the removed element
        int shiftCount = _size - index - 1;

        // If the element is not the last one, shift the subsequent elements to the left to fill the gap
        if (shiftCount > 0)
        {
            Array.Copy(_items, index + 1, _items, index, shiftCount);
        }
        _items[--_size] = default!;
    }

    /// <summary>
    /// Attempts to locate the specified item in the collection and returns the matching value if found.
    /// </summary>
    /// <param name="item">The item to search for in the collection. Cannot be null.</param>
    /// <param name="value">When this method returns, contains the value from the collection that matches the specified item, if found;
    /// otherwise, the default value for the type.</param>
    /// <returns>true if the item is found in the collection; otherwise, false.</returns>
    public bool TryFind(T item, out T? value)
    {
        ArgumentNullException.ThrowIfNull(item);
        for (int i = 0; i < _size; i++)
        {
            if (Equals(_items[i], item))
            {
                value = _items[i];
                return true;
            }
        }
        value = default;
        return false;
    }

    /// <summary>
    /// Removes all elements from the collection.
    /// </summary>
    /// <remarks>After calling this method, the collection will be empty and its count will be zero. The
    /// capacity of the collection is not changed by this operation.</remarks>

    public void Clear()
    {
        Array.Clear(_items, 0, _size);
        _size = 0;
    }

    /// Returns a string representation of the collection, showing the elements in a comma-separated format enclosed in square brackets.
    /// .e.g., [1, 2, 3] for a collection containing the integers 1, 2, and 3.
    public override string ToString()
    {
        StringBuilder result = new();
        result.Append('[');
        for (int i = 0; i < _size; i++)
        {
            result.Append(_items[i]);
            if (i < _size - 1)
            {
                result.Append(", ");
            }
        }
        result.Append(']');
        return result.ToString();
    }

    private void Resize()
    {
        // It doubles the capacity. In real-world scenarios,
        // you might want to consider a more sophisticated resizing strategy
        _capacity = _capacity == 0 ? DefaultCapacity : _capacity * 2;

        T[] newArray = new T[_capacity];
        Array.Copy(_items, newArray, _size);
        _items = newArray;
    }
}
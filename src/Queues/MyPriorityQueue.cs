using System.Text;

namespace Queues;

public class MyPriorityQueue<TElement, TPriority>
{
    // A dynamic list to hold the elements and their priorities in a heap structure.
    private readonly List<(TElement Element, TPriority Priority)> _heap;

    // An optional comparer used to order the heap
    private readonly IComparer<TPriority> _comparer;

    // The number of elements in the heap
    private int _size;

    public MyPriorityQueue()
    {
        _heap = [];
        _comparer = Comparer<TPriority>.Default;
        _size = 0;
    }

    public MyPriorityQueue(int initialCapacity, IComparer<TPriority>? comparer = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialCapacity);
        _heap = new List<(TElement, TPriority)>(initialCapacity);

        // If a comparer is provided, use it; otherwise, use the default comparer for TPriority.
        _comparer = comparer ?? Comparer<TPriority>.Default;
        _size = 0;
    }

    public MyPriorityQueue(IEnumerable<(TElement Element, TPriority Priority)> items) : this(items, comparer: null) { }

    public MyPriorityQueue(IEnumerable<(TElement Element, TPriority Priority)> items, IComparer<TPriority>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(items);

        // Fill up the heap with the initial items
        _heap = [.. items];
        _comparer = comparer ?? Comparer<TPriority>.Default;
        _size = _heap.Count;

        // Build the heap from the initial items
        for (int i = (_size / 2) - 1; i >= 0; i--)
        {
            Sink(i);
        }
    }

    public TElement Dequeue() => DequeueInternal().Element;

    // Top down node sink, 0(log(n)) time complexity
    public void Enqueue(TElement item, TPriority priority)
    {
        _heap.Add((item, priority));
        _size++;
        int lastIndex = _size - 1;
        Swim(lastIndex);
    }

    public bool TryDequeue(out TElement? element, out TPriority? priority)
    {
        if (_size == 0)
        {
            (element, priority) = (default, default);
            return false;
        }
        (element, priority) = DequeueInternal();
        return true;
    }

    public TElement Peek()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(_size);
        return _heap[0].Element;
    }

    public bool TryPeek(out TElement? element, out TPriority? priority)
    {
        if (_size == 0)
        {
            (element, priority) = (default, default);
            return false;
        }
        (element, priority) = _heap[0];
        return true;
    }

    public override string ToString()
    {
        StringBuilder sb = new();

        for (int i = 0; i < _size; i++)
        {
            sb.Append($"({ _heap[i].Element}, {_heap[i].Priority})");
            if (i < _size - 1)
            {
                sb.Append(", ");
            }
        }
        return sb.ToString();
    }

    private (TElement Element, TPriority Priority) DequeueInternal()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(_size);

        // Swap the root of the heap with the last element and remove the last element
        int lastIndex = _size - 1;
        int rootIndex = 0;
        var result = _heap[rootIndex];

        Swap(rootIndex, lastIndex);
        _heap.RemoveAt(lastIndex);
        _size--;

        Sink(rootIndex);

        return result;
    }

    // Bottom up node swim, 0(log(n)) time complexity
    private void Swim(int k)
    {
        int parentIndex = GetParentIndex(k);

        while (k > 0 && IsLess(k, parentIndex))
        {
            // Swap the current node with its parent and continue swimming up the heap
            Swap(k, parentIndex);
            k = parentIndex;

            // Grab the new parent index after the swap to continue swimming up
            parentIndex = GetParentIndex(k);
        }
    }

    private void Sink(int k)
    {
        int leftIndex, rightIndex, smallestIndex;

        while (true)
        {
            leftIndex = GetLeftChildIndex(k);
            rightIndex = GetRightChildIndex(k);
            // Assume left child is the smallest node of the two children
            smallestIndex = leftIndex;
            
            // Find which one is smaller, left or right child
            // If the right child exists and is smaller, set smallest to be right child
            if (rightIndex < _size && IsLess(rightIndex, leftIndex))
            {
                smallestIndex = rightIndex;
            }

            // Stop if we're outside the bounds of the heap
            // or stop early if we cannot sink k anymore
            if (leftIndex >= _size || IsLess(k, smallestIndex))
            {
                break;
            }

            // Swap the current node with the smallest child and continue sinking down the heap
            Swap(k, smallestIndex);

            // Move down to the smallest index to continue sinking
            k = smallestIndex;
        }
    }

    private void Swap(int i, int j) => (_heap[i], _heap[j]) = (_heap[j], _heap[i]);

    private static int GetLeftChildIndex(int parentIndex) => (2 * parentIndex) + 1;

    private static int GetRightChildIndex(int parentIndex) => (2 * parentIndex) + 2;

    private static int GetParentIndex(int childIndex) => (childIndex - 1) / 2;

    private bool IsLess(int i, int j) => _comparer.Compare(_heap[i].Priority, _heap[j].Priority) < 0;

}

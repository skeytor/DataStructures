namespace Trees;

public sealed class MyBinarySearchTree<T>(IComparer<T>? comparer = null)
{
    // Comparer to determine the order of the elements in the tree.
    private readonly IComparer<T> _comparer = comparer ?? Comparer<T>.Default;

    // The root node of the binary search tree.
    private Node<T>? _root = null;

    // The number of elements in the binary search tree.
    private int _count = 0;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public bool Add(T item)
    {
        if (Contains(item))
        {
            return false;
        }
        // first element added becomes the root of the tree, then subsequent elements are added as left or right children
        // eventhough the method returns a new node, it is actually modifying the existing tree structure recursively
        _root = Add(_root, item);
        _count++;
        return true;
    }

    public bool Contains(T item) => Contains(_root, item);

    private bool Contains(Node<T>? node, T item)
    {
        // Base case: reached a leaf node without finding the item
        if (node is null)
        {
            return false;
        }

        int cmp = _comparer.Compare(item, node.Value);

        // Base case: found the item
        if (cmp is 0)
        {
            return true;
        }

        if (cmp < 0)
        {
            return Contains(node.Left, item);
        }
        else
        {
            return Contains(node.Right, item);
        }
    }

    private Node<T>? Add(Node<T>? node, T item)
    {
        // Base case: found a leaf node
        if (node is null)
        {
            node = new Node<T>(item, Left: null, Right: null);
        }
        else
        {
            int cmp = _comparer.Compare(item, node.Value);

            // Place lower values in the left subtree
            if (cmp < 0)
            {
                node.Left = Add(node.Left, item);
            }
            // Place higher values in the right subtree
            else if (cmp > 0)
            {
                node.Right = Add(node.Right, item);
            }
        }

        return node;
    }
}

public sealed record Node<T>(T Value, Node<T>? Left = null, Node<T>? Right = null)
{
    public T Value { get; internal set; } = Value;
    public Node<T>? Left { get; internal set; } = Left;
    public Node<T>? Right { get; internal set; } = Right;

    internal void Invalidate()
    {
        Value = default!;
        Left = null;
        Right = null;
    }
}
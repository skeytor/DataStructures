namespace Queues;

public sealed class MyUnionFind
{
    private readonly int[] _parent;
    private readonly int[] _size;
    private int _totalComponents;

    public int Count => _parent.Length;
    public int TotalComponents => _totalComponents;

    public MyUnionFind(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        _parent = new int[size];
        _size = new int[size];
        _totalComponents = size;

        // Initialize each element to be its own parent (self-rooted) = 0, 1, 2, ..., size-1
        for (int i = 0; i < size; i++)
        {
            _parent[i] = i;
            _size[i] = 1; // Initialize size of each tree to 1 (only itself)
        }
    }

    // Find the representative (root) of the set that element p belongs to, takes amortized constant time
    public int Find(int p)
    {
        // Find the root of the component/set (p);
        int root = p;
        while (root != _parent[root])
        {
            root = _parent[root];
        }

        // Compress the path leading back to the root (path compression)
        while (p != root)
        {
            int next = _parent[p]; // Store the next node in the path
            _parent[p] = root; // Point p directly to the root
            p = next; // Move to the next node in the path
        }
        return root;
    }

    public bool Connected(int p, int q) => Find(p) == Find(q);

    public void Union(int p, int q)
    {
        int rootP = Find(p);
        int rootQ = Find(q);

        if (rootP == rootQ)
        {
            return; // Already in the same set
        }

        // Union by size: attach smaller tree to larger tree
        if (_size[rootP] < _size[rootQ])
        {
            _parent[rootP] = rootQ; // Make rootQ the new root
            _size[rootQ] += _size[rootP]; // Update size of the new root
        }
        else
        {
            _parent[rootQ] = rootP; // Make rootP the new root
            _size[rootP] += _size[rootQ]; // Update size of the new root
        }

        _totalComponents--; // Decrease the total number of components/sets because we just merged two sets into one
    }

    public int GetSize(int p) => _size[Find(p)];
}

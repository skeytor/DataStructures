
using Queues;

//MyPriorityQueue<string, int> pq = new([("A", 4), ("B", 5), ("C", 1), ("D", 0)]);

//Console.WriteLine(pq);

MyUnionFind uf = new(10);

uf.Union(0, 1);
uf.Union(1, 2);
uf.Union(2, 3);
uf.Union(3, 4);
uf.Union(4, 5);
uf.Union(5, 6);
uf.Union(6, 7);

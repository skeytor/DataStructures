using LinkedLists;

MyDoublyLinkedList<string> words = new(["Hello", "World", "Doubly", "Linked", "List"]);
words.AddFirst("Welcome");
words.AddFirst("To");

Console.WriteLine($"Words in the list: {words}");
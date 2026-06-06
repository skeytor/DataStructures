using Arrays;

MyDynamicArray<int> myArray = new([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
myArray.Add(11);
myArray.Add(12);

Console.WriteLine(myArray);

myArray.RemoveAt(3);
Console.WriteLine(myArray);
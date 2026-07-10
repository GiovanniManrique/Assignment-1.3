using System;

int[] numbers1 = new int[3];

numbers1[0] = 10;
numbers1[1] = 20;
numbers1[2] = 30;

int[] numbers2 = { 5, 2, 8, 1 };

string[] names = new string[] { "John", "Mary", "David" };

Console.WriteLine("First array:");
for (int i = 0; i < numbers1.Length; i++)
{
    Console.Write(numbers1[i] + " ");
}

Console.WriteLine();
Console.WriteLine("Length of first array: " + numbers1.Length);
Console.WriteLine("Rank of first array: " + numbers1.Rank);

Console.WriteLine();

Console.WriteLine("Second array before sorting:");
for (int i = 0; i < numbers2.Length; i++)
{
    Console.Write(numbers2[i] + " ");
}

Array.Sort(numbers2);

Console.WriteLine();
Console.WriteLine("Second array after sorting:");
for (int i = 0; i < numbers2.Length; i++)
{
    Console.Write(numbers2[i] + " ");
}

Array.Reverse(numbers2);

Console.WriteLine();
Console.WriteLine("Second array after reversing:");
for (int i = 0; i < numbers2.Length; i++)
{
    Console.Write(numbers2[i] + " ");
}

Console.WriteLine();
Console.WriteLine("Index of 8: " + Array.IndexOf(numbers2, 8));

Console.WriteLine();

Console.WriteLine("Names array:");
for (int i = 0; i < names.Length; i++)
{
    Console.Write(names[i] + " ");
}
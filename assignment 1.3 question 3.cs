using System;

int n = 3;
int[] numbers = new int[n];

numbers[0] = 2;
numbers[1] = 5;
numbers[2] = 7;

Console.WriteLine("Input the number of elements to store in the array : " + n);
Console.WriteLine("Input " + n + " number of elements in the array :");

for (int i = 0; i < n; i++)
{
    Console.WriteLine("element - " + i + " : " + numbers[i]);
}

Console.WriteLine("The values store into the array are:");

for (int i = 0; i < n; i++)
{
    Console.Write(numbers[i] + " ");
}

Console.WriteLine();
Console.WriteLine("The values store into the array in reverse are :");

for (int i = n - 1; i >= 0; i--)
{
    Console.Write(numbers[i] + " ");
}
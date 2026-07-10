using System;

TriangleArea(10, 5);
SquareArea(4);
RectangleArea(8, 3);

void TriangleArea(double baseValue, double height)
{
    double area = 0.5 * baseValue * height;
    Console.WriteLine("Area of Triangle: " + area);
}

void SquareArea(double side)
{
    double area = side * side;
    Console.WriteLine("Area of Square: " + area);
}

void RectangleArea(double length, double width)
{
    double area = length * width;
    Console.WriteLine("Area of Rectangle: " + area);
} 
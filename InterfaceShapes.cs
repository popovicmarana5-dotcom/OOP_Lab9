using System;

namespace OOPLab9
{
    public class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double radius) => Radius = radius;
        public double GetArea() => Math.PI * Radius * Radius;
        public override string ToString() => $"Коло (R = {Radius}), Площа = {GetArea():F2}";
    }

    public class Square : IShape
    {
        public double Side { get; set; }
        public Square(double side) => Side = side;
        public double GetArea() => Side * Side;
        public override string ToString() => $"Квадрат (a = {Side}), Площа = {GetArea():F2}";
    }

    public class Triangle : IShape
    {
        public double BaseSide { get; set; }
        public double Height { get; set; }
        public Triangle(double baseSide, double height) { BaseSide = baseSide; Height = height; }
        public double GetArea() => 0.5 * BaseSide * Height;
        public override string ToString() => $"Трикутник (a = {BaseSide}, h = {Height}), Площа = {GetArea():F2}";
    }
}

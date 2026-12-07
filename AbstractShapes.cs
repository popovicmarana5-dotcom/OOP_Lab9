using System;

namespace OOPLab9
{
    public abstract class ShapeBase
    {
        public abstract string Name { get; }
        public abstract double GetArea();
        public void PrintInfo() => Console.WriteLine($"{Name}: Площа = {GetArea():F2}");
    }

    public class AbstractCircle : ShapeBase
    {
        public double Radius { get; set; }
        public override string Name => $"Коло (R = {Radius})";
        public AbstractCircle(double radius) => Radius = radius;
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    public class AbstractSquare : ShapeBase
    {
        public double Side { get; set; }
        public override string Name => $"Квадрат (a = {Side})";
        public AbstractSquare(double side) => Side = side;
        public override double GetArea() => Side * Side;
    }

    public class AbstractTriangle : ShapeBase
    {
        public double BaseSide { get; set; }
        public double Height { get; set; }
        public override string Name => $"Трикутник (a = {BaseSide}, h = {Height})";
        public AbstractTriangle(double baseSide, double height) { BaseSide = baseSide; Height = height; }
        public override double GetArea() => 0.5 * BaseSide * Height;
    }
}

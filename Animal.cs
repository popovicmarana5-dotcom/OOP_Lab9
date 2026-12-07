using System;
using System.Collections.Generic;

namespace OOPLab9
{
    public class Animal : IComparable<Animal>
    {
        public string Name { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }

        public Animal(string name, double weight, double height)
        {
            Name = name;
            Weight = weight;
            Height = height;
        }

        public int CompareTo(Animal? other)
        {
            if (other == null) return 1;
            return Weight.CompareTo(other.Weight);
        }

        public override string ToString() => $"{Name,-12} | Вага: {Weight,6:F1} кг | Зріст: {Height,5:F1} см";
    }

    public class AnimalWeightAndHeightComparer : IComparer<Animal>
    {
        public int Compare(Animal? x, Animal? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;

            int weightComparison = x.Weight.CompareTo(y.Weight);
            return weightComparison != 0 ? weightComparison : x.Height.CompareTo(y.Height);
        }
    }
}

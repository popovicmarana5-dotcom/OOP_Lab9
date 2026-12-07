using System;
using System.Text;

namespace OOPLab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n================ МЕНЮ ================");
                Console.WriteLine("1. Завдання 1: Інтерфейс IShape та абстрактний клас ShapeBase");
                Console.WriteLine("2. Завдання 2: Тварини (IComparable, IComparer, IEnumerable)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт меню: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DemoShapes();
                        break;
                    case "2":
                        DemoAnimals();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void DemoShapes()
        {
            Console.WriteLine("--- 1.1. Реалізація через інтерфейс IShape ---");
            IShape[] interfaceShapes = new IShape[]
            {
                new Circle(5),
                new Square(4),
                new Triangle(6, 3)
            };

            foreach (var shape in interfaceShapes)
            {
                Console.WriteLine(shape);
            }

            Console.WriteLine("\n--- 1.2. Реалізація через абстрактний базовий клас ShapeBase ---");
            ShapeBase[] abstractShapes = new ShapeBase[]
            {
                new AbstractCircle(5),
                new AbstractSquare(4),
                new AbstractTriangle(6, 3)
            };

            foreach (var shape in abstractShapes)
            {
                shape.PrintInfo();
            }
        }

        static void DemoAnimals()
        {
            Animal[] animalsArray = new Animal[]
            {
                new Animal("Лев", 190.0, 120.0),
                new Animal("Кіт", 4.5, 25.0),
                new Animal("Слон", 5400.0, 320.0),
                new Animal("Пінгвін", 30.0, 95.0),
                new Animal("Собака", 30.0, 65.0)
            };

            Zoo zoo = new Zoo(animalsArray);

            Console.WriteLine("--- Початковий список тварин (перебір через IEnumerable / foreach) ---");
            foreach (var animal in zoo)
            {
                Console.WriteLine(animal);
            }

            Console.WriteLine("\n--- 2.1 & 2.3. Сортування за вагою (IComparable + IEnumerable) ---");
            zoo.SortByWeight();
            foreach (var animal in zoo)
            {
                Console.WriteLine(animal);
            }

            Console.WriteLine("\n--- 2.2. Сортування за вагою та зростом (IComparer) ---");
            zoo.SortByWeightAndHeight();
            foreach (var animal in zoo)
            {
                Console.WriteLine(animal);
            }
        }
    }
}
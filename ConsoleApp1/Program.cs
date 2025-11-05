using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

//Напишите структуру ТОЧКИ, у которых можно будет смотреть инфу
//и подсчитывать расстояние между 2 точками и выводить его. 
// (Разница по ОСИ X и Y)

//struct Point
//{
//    public int X, Y;

//    public Point(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    public void Print()
//    {
//        Console.WriteLine($"({X}, {Y})");
//    }

//    // вывода информации о точке
//    public void PrintInfo()
//    {
//        Console.WriteLine($"Координаты точки: X = {X}, Y = {Y}");
//    }

//    // вычисления расстояния между двумя точками
//    public static double CalculateDistance(Point p1, Point p2)
//    {
//        int deltaX = p2.X - p1.X;
//        int deltaY = p2.Y - p1.Y;
//        double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

//        Console.WriteLine($"Разница по оси X {deltaX}");
//        Console.WriteLine($"Разница по оси Y {deltaY}");
//        Console.WriteLine($"Расстояние между точками {distance:F2}");

//        return distance;
//    }

//    // вычисления расстояния до другой точки
//    public double DistanceTo(Point other)
//    {
//        int deltaX = other.X - this.X;
//        int deltaY = other.Y - this.Y;
//        double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

//        Console.WriteLine($"Разница по оси X {deltaX}");
//        Console.WriteLine($"Разница по оси Y {deltaY}");
//        Console.WriteLine($"Расстояние между точками {distance:F2}");

//        return distance;
//    }
//}

//class Program
//{
//    public static void Main()
//    {
//        Point p1 = new Point(5, 3);
//        Point p2 = new Point(8, 7);

//        Console.WriteLine("первая точка");
//        p1.PrintInfo();

//        Console.WriteLine("\nвторая точка");
//        p2.PrintInfo();

//        Console.WriteLine("\nрасчет расстояния статическим методом");
//        Point.CalculateDistance(p1, p2);

//        Console.WriteLine("\nрасчет расстояния методом экземпляра");
//        p1.DistanceTo(p2);
//    }
//}


//-----------------------------------------------------------------------

//напиши перечисление видов транспорта и через IMoveble просмотрите, 
// какой тип выбран у класса Transport и напишите ConsoleWriteLine 
// с сообщениями. Велосипед едет и тп и тд.

//enum TransportType
//{
//    Bicycle,
//    Car,
//    Train,
//    Plane,
//    Boat
//}

//interface IMoveble
//{
//    void Move();
//}

//class Transport : IMoveble
//{
//    public TransportType Type { get; set; }

//    public Transport(TransportType type)
//    {
//        Type = type;
//    }

//    public void Move()
//    {
//        switch (Type)
//        {
//            case TransportType.Bicycle:
//                Console.WriteLine("Велосипед едет");
//                break;
//            case TransportType.Car:
//                Console.WriteLine("Машина мчится");
//                break;
//            case TransportType.Train:
//                Console.WriteLine("Поезд херачит по рельсам");
//                break;
//            case TransportType.Plane:
//                Console.WriteLine("Самолёт летит");
//                break;
//            case TransportType.Boat:
//                Console.WriteLine("Лодка плывёт");
//                break;
//            default:
//                Console.WriteLine("Транспорт движется... каким-то образом");
//                break;
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Transport t1 = new Transport(TransportType.Bicycle);
//        Transport t2 = new Transport(TransportType.Car);
//        Transport t3 = new Transport(TransportType.Plane);

//        Transport[] transports = { t1, t2, t3 };

//        foreach (var transport in transports)
//        {
//            if (transport is IMoveble mover)
//            {
//                mover.Move(); // Выводим сообщение
//            }
//        }

//        Console.WriteLine("\nвызов ");
//        t1.Move();
//        t2.Move();
//    }
//}


//-----------------------------------------------------------------------

//Создайте класс ClassOfHero, который в зависимости от выбранного
// перечисления, говорит шаблонные фразы "Я представитель N класса и я
// атакую ... (меч, лук и тп) "

enum HeroClass
{
    Warrior,    
    Archer,     
    Mage,       
    Rogue       
}

class ClassOfHero
{
    public HeroClass Class { get; set; }

    public ClassOfHero(HeroClass heroClass)
    {
        Class = heroClass;
    }

    public void IntroduceAndAttack()
    {
        string className = "";
        string weapon = "";

        switch (Class)
        {
            case HeroClass.Warrior:
                className = "Воин";
                weapon = "мечом";
                break;
            case HeroClass.Archer:
                className = "Лучник";
                weapon = "луком";
                break;
            case HeroClass.Mage:
                className = "Маг";
                weapon = "огненным шаром";
                break;
            case HeroClass.Rogue:
                className = "Разбойник";
                weapon = "кинжалом из тени";
                break;
        }

        Console.WriteLine($"я представитель класса {className} и я атакую {weapon}!");
    }
}

class Program
{
    static void Main()
    {
        ClassOfHero hero1 = new ClassOfHero(HeroClass.Warrior);
        ClassOfHero hero2 = new ClassOfHero(HeroClass.Archer);
        ClassOfHero hero3 = new ClassOfHero(HeroClass.Mage);
        ClassOfHero hero4 = new ClassOfHero(HeroClass.Rogue);

        hero1.IntroduceAndAttack();
        hero2.IntroduceAndAttack();
        hero3.IntroduceAndAttack();
        hero4.IntroduceAndAttack();

        Console.WriteLine("\nгерой ");
        Random rand = new Random();
        HeroClass randomClass = (HeroClass)rand.Next(0, 4);
        ClassOfHero randomHero = new ClassOfHero(randomClass);
        randomHero.IntroduceAndAttack();
    }
}
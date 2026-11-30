using System.Text.Json;

namespace ConsoleApp2;
/*
public class Program_struct_record_etc
{
    public static void Main(string[] args)
    {
        Point p1 = new Point();
        p1.x = 100;
        Point p2;
        p2.x = 10; // для использования полей структуры необязательно вызывать конструктор
        Console.WriteLine(p1.x + p2.x);
        p2 = new Point { x = 100, y = 10 }; // // использование инициализатора для полей

        PointF pf;
        //pf.X = 100.0; // пока не вызвали конструктор для структуры со свойствами обратиться к ним нельзя
        pf = new PointF();
        pf.X = 100;
        pf = new PointF { X = 100, Y = 10, Z = -1 }; // использование инициализатора для свойств
        Console.WriteLine(pf.X + pf.Y);

        Point p3 = new Point { x = 1, y = 1, z = 1, Group = new() };
        Point p4 = new Point { x = 1, y = 1, z = 1, Group = p3.Group };
        PointClass p5 = new PointClass() { x = 1, y = 1, z = 1 };
        PointClass p6 = new PointClass() { x = 1, y = 1, z = 1 };
        // метод Equals аналог операции == для структур идет сравнение значений
        // для классов сравниваются ссылки
        Console.WriteLine($"Сравнение структур {p3.Equals(p4)}");
        Console.WriteLine($"Сравнение классов {p5.Equals(p6)}");

        Human h = new Human();
        Console.WriteLine(h.Name);
        
        // Структуры используются в случаях когда нужно создавать 
        // много кратко-живущих объектов
        // например при рисовании графики всегда используются 
        // объекты с координатами. Значимые типы данных быстро удаляются
        // со стека, поэтому не засоряют память + они работают быстрее, поскольку
        // ссылочные переменные имеют дополнительную нагрузку на управление памятью в куче
        
    }
}

// структуры - ключевое слово struct, значимый тип данных
public struct Point
{
    public int x;
    public int y;
    public int z;

    public Group Group;
}

public class Group
{
}

public struct PointF
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }
}

public class PointClass
{
    public int x;
    public int y;
    public int z;
    
    public Group Group;
}

public struct Human
{
// вместо set можно использовать init - для случаев, когда
// свойство должно быть только для чтения. init позволяет задать значение
// из конструктора, из инициализатора (фигурные скобки при создании объекта) или
// может быть значение по умолчанию
    public string Name { get; init; } 

    public Human()
    {
        Name = "Не указан";
    }
}*/


// Кортежи (англ tuple)
// кортежи позволяют манипулировать несколькими значениями
// без создания отдельного типа данных
// кортеж - значимый тип данных, описывается как набор типов/значений в круглых скобках
/*public class Program_struct_record_etc
{
    public static void Main(string[] args)
    {
        int a = 1;
        int b = 2;
        (a, b) = (b, a); // использование кортежей для операции SWAP
        Console.WriteLine(a);
        Console.WriteLine(b);

        (int, int, string) value; // создание переменной-кортежа
        value = (100, 200, "ахаха"); // назначение значения
        Console.WriteLine(value); // для кортежа автоматически генерируется метод ToString, который выводит значения

        value.Item1 = 10000; // можно обратиться к конкретному элементу кортежа
        
        // можно создать кортеж с именованными полями
        (string name, int age) human = ("Алена", 20);
        Console.WriteLine(human.name); // вместо Item1 есть имя поля
        Console.WriteLine(human.age);
        Console.WriteLine(human);

        var date = GetDate();
        Console.WriteLine(date);

        // недостаток кортежей - поля не сериализуются, поэтому
        // сериализация кортежа вернет пустой json
        string str = JsonSerializer.Serialize(date);
        Console.WriteLine(str);
    }

    // метод возвращает кортеж
    public static (int, int, string) GetDate()
    {
        return (DateTime.Now.Day,
                DateTime.Now.Month,
                "ахаха");
    }
}
*/

// записи (record) - ссылочный тип данных
// record - некая смесь между классами и структурами
// в первую очередь используется для создания иммутабельных объектов
// отличается возможностью краткого объявления

// пример краткого объявления
public record PointF(double X, double Y, double Z);

public record Table
{
    public string Title { get; set; }
}

// записи поддерживают наследование
public record TableWithLegs(int LegCount) : Table;

// с c# 10 записи можно объявить с ключевым словом struct, чтобы значение хранилось на стеке
public record struct Circle(double Radius);

public class Program_struct_record_etc
{
    public static void Main(string[] args)
    {
        PointF f = new(100, 200, 300);
        Console.WriteLine(f); // у записи тоже есть проработанный toString
        // PointF f1;
        // f1.X = 10; // мы обязаны вызвать конструктор!
        // сериализация в json работает нормально, поскольку создаются свойства, а не поля
        string str = JsonSerializer.Serialize(f);
        Console.WriteLine(str);

        //f.X = 200; // нельзя перезаписать значение свойства (оно объявлено как init)
        
        Table t = new();
        t.Title = "Новый стол"; // здесь обычное свойство, поэтому оно доступно для перезаписи
        
        // записи сравниваются по значению как структуры
        PointF f2 = new(100, 200, 300);
        Console.WriteLine(f == f2); // в отличие от структуры записи можно сравнивать сразу через ==

        // создание унаследованной записи
        // наследумые свойства задаются через инициализатор
        TableWithLegs table = new TableWithLegs(4)
        {
            Title = "Белый стол"
        };
        
    }
}
using System;

interface IFigure
{
    void MoveHorizontal(int x);
    void MoveVertical(int y);
    void ChangeColor(string color);
    bool IsVisible();
}

abstract class Figure : IFigure
{
    protected string color;
    protected bool visible;
    protected int x;
    protected int y;

    public Figure(string color, bool visible, int x, int y)
    {
        this.color = color;
        this.visible = visible;
        this.x = x;
        this.y = y;
    }

    public void MoveHorizontal(int x)
    {
        this.x += x;
    }

    public void MoveVertical(int y)
    {
        this.y += y;
    }

    public void ChangeColor(string color)
    {
        this.color = color;
    }

    public bool IsVisible()
    {
        return visible;
    }

    public void Show()
    {
        Console.WriteLine("Цвет: " + color);
        Console.WriteLine("Видимость: " + visible);
        Console.WriteLine("Координаты: " + x + ", " + y);
    }

    public abstract double Area();
}

class Point : Figure
{
    public Point(string color, bool visible, int x, int y)
        : base(color, visible, x, y)
    {
    }

    public override double Area()
    {
        return 0;
    }
}

class Circle : Point
{
    private double radius;

    public Circle(string color, bool visible, int x, int y, double radius)
        : base(color, visible, x, y)
    {
        this.radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }

    public new void Show()
    {
        base.Show();
        Console.WriteLine("Радиус: " + radius);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(string color, bool visible, int x, int y, double width, double height)
        : base(color, visible, x, y)
    {
        this.width = width;
        this.height = height;
    }

    public override double Area()
    {
        return width * height;
    }

    public new void Show()
    {
        base.Show();
        Console.WriteLine("Ширина: " + width);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Program
{
    static void Main()
    {

        Point point = new Point("Красный", true, 2, 3);
        Circle circle = new Circle("Синий", true, 5, 6, 4);
        Rectangle rectangle = new Rectangle("Зеленый", true, 1, 2, 5, 8);

        Console.WriteLine("\nТочка:");
        point.Show();
        point.MoveHorizontal(3);
        point.MoveVertical(2);
        point.ChangeColor("Желтый");
        point.Show();

        Console.WriteLine("\nОкружность:");
        circle.Show();
        circle.MoveHorizontal(2);
        circle.ChangeColor("Черный");
        circle.Show();

        Console.WriteLine("\nПрямоугольник:");
        rectangle.Show();
        rectangle.MoveVertical(4);
        rectangle.ChangeColor("Белый");
        rectangle.Show();
    }
}

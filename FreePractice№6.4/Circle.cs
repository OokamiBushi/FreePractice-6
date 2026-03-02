class Circle : IDrawable
{
    public int Radius { get; set; }

    public void Draw()
    {
        Console.WriteLine($"Рисуем круг с радиусом {Radius}");
    }
    public Circle(int radius)
    {
        Radius = radius;
    }
}
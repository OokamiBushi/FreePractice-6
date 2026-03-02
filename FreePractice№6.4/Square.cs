class Square : IDrawable
{
    public int SideLength { get; set; }

    public void Draw()
    {
        Console.WriteLine($"Рисуем квадрат со стороной {SideLength}");
    }
    public Square(int sideLength)
    {
        SideLength = sideLength;
    }
}
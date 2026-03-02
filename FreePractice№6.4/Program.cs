List<IDrawable> iDrawable = new List<IDrawable>() { new Circle(10), new Square(10) };
foreach (var iDr in iDrawable)
{
    iDr.Draw();
}
abstract class MusicalInstrument//музыкальный инструмент
{
    string Name { get; set; }

    public abstract void PlaySound();
    void ShowInfo()
    {
        Console.WriteLine($"Инструмент: {Name}");
    }
}

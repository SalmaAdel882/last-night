namespace THE_LAST_NIGHT.Systems;

/// <summary>Remembers the best score, even after the game is closed.</summary>
public sealed class ScoreManager
{
    private readonly string _file = Path.Combine(AppContext.BaseDirectory, "bestscore.txt");

    public int Best { get; private set; }

    public ScoreManager()
    {
        try
        {
            if (File.Exists(_file) && int.TryParse(File.ReadAllText(_file), out int saved))
                Best = saved;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not read the best score: {ex.Message}");
        }
    }

    public void Submit(int score)
    {
        if (score <= Best) return;
        Best = score;

        try
        {
            File.WriteAllText(_file, Best.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save the best score: {ex.Message}");
        }
    }
}

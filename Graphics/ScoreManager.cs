using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace Graphics;

public class ScoreManager
{
    private const string ScoresFileName = "highscores.json";
    private Dictionary<string, int> highScores;

    public ScoreManager()
    {
        highScores = LoadScores();
    }

    private Dictionary<string, int> LoadScores()
    {
        try
        {
            if (File.Exists(ScoresFileName))
            {
                string json = File.ReadAllText(ScoresFileName);
                return JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки рекордов: {ex.Message}");
        }
        return new Dictionary<string, int>();
    }

    private void SaveScores()
    {
        try
        {
            string json = JsonSerializer.Serialize(highScores, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ScoresFileName, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения рекордов: {ex.Message}");
        }
    }

    public int GetHighScore(string playerName)
    {
        return highScores.GetValueOrDefault(playerName, 0);
    }

    public bool UpdateHighScore(string playerName, int score)
    {
        if (!highScores.ContainsKey(playerName) || score > highScores[playerName])
        {
            highScores[playerName] = score;
            SaveScores();
            return true; // Рекорд обновлён
        }
        return false; // Рекорд не побит
    }

    public List<KeyValuePair<string, int>> GetTopScores(int topCount = 10)
    {
        return highScores
            .OrderByDescending(x => x.Value)
            .Take(topCount)
            .ToList();
    }

    public void DisplayAllScores()
    {
        Console.WriteLine("\n=== ТАБЛИЦА РЕКОРДОВ ===");
        var topScores = GetTopScores(10);
        foreach (var score in topScores)
        {
            Console.WriteLine($"{score.Key}: {score.Value} очков");
        }
    }
}
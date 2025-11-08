using System;

public class Entry
{
    // Member variables
    public string Prompt { get; set; }
    public string Response { get; set; }
    public string Date { get; set; }
    public string Mood { get; set; }  // Creative feature: record mood

    // Constructor
    public Entry(string prompt, string response, string date, string mood = "")
    {
        Prompt = prompt;
        Response = response;
        Date = date;
        Mood = mood;
    }

    // Display entry to screen
    public override string ToString()
    {
        string display = $"Date: {Date}\nPrompt: {Prompt}\nResponse: {Response}";
        if (!string.IsNullOrEmpty(Mood))
        {
            display += $"\nMood: {Mood}";
        }
        return display + "\n";
    }

    // Convert entry to string for saving
    public string ToFileString()
    {
        return $"{Date}|{Prompt}|{Response}|{Mood}";
    }

    // Create entry from saved string
    public static Entry FromFileString(string line)
    {
        var parts = line.Split('|');
        string mood = parts.Length > 3 ? parts[3] : "";
        return new Entry(parts[1], parts[2], parts[0], mood);
    }
}

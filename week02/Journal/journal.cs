using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{
    // Member variable: list of entries
    private List<Entry> _entries = new List<Entry>();

    // Add a new entry
    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    // Display all entries
    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("No journal entries yet.\n");
            return;
        }

        foreach (var entry in _entries)
        {
            Console.WriteLine(entry.ToString());
        }
    }

    // Save journal to file
    public void SaveToFile(string filename)
    {
        using (StreamWriter sw = new StreamWriter(filename))
        {
            foreach (var entry in _entries)
            {
                sw.WriteLine(entry.ToFileString());
            }
        }
        Console.WriteLine("Journal saved successfully!\n");
    }

    // Load journal from file
    public void LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found!\n");
            return;
        }

        _entries.Clear();
        var lines = File.ReadAllLines(filename);
        foreach (var line in lines)
        {
            _entries.Add(Entry.FromFileString(line));
        }
        Console.WriteLine("Journal loaded successfully!\n");
    }
}

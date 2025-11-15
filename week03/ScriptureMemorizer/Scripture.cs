using System;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random = new Random();

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = text.Split(" ")
                     .Select(word => new Word(word))
                     .ToList();
    }

    public void HideRandomWords(int count)
    {
        var availableWords = _words.Where(w => !w.IsHidden()).ToList();

        if (availableWords.Count == 0)
            return;

        for (int i = 0; i < count; i++)
        {
            if (availableWords.Count == 0)
                break;

            int index = _random.Next(availableWords.Count);
            availableWords[index].Hide();
            availableWords.RemoveAt(index);
        }
    }

    public bool AllWordsHidden()
    {
        return _words.All(w => w.IsHidden());
    }

    public string GetDisplayText()
    {
        string scriptureText = string.Join(" ",
            _words.Select(w => w.GetDisplayText()));

        return $"{_reference.GetDisplayText()}\n{scriptureText}";
    }
}

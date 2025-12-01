using System;
using System.IO;
using System.Collections.Generic;

namespace EternalQuest
{
    public class GoalManager
    {
        private List<Goal> _goals;
        private int _score;

        public GoalManager()
        {
            _goals = new List<Goal>();
            _score = 0;
        }

        public void AddGoal(Goal g) => _goals.Add(g);

        public IReadOnlyList<Goal> GetGoals() => _goals.AsReadOnly();

        public int GetScore() => _score;

        public void ShowGoals()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("No goals created yet.");
                return;
            }

            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void RecordEvent(int goalIndex)
        {
            if (goalIndex < 0 || goalIndex >= _goals.Count)
            {
                Console.WriteLine("Invalid goal selection.");
                return;
            }

            Goal g = _goals[goalIndex];
            int awarded = g.RecordEvent();
            _score += awarded;
            Console.WriteLine($"You earned {awarded} points! Total score: {_score}");
        }

        // Save to a simple text format:
        // First line: SCORE|<score>
        // Then one goal per line, serialized with type info
        public void Save(string filepath)
        {
            using (StreamWriter sw = new StreamWriter(filepath))
            {
                sw.WriteLine($"SCORE|{_score}");
                foreach (var g in _goals)
                {
                    switch (g)
                    {
                        case SimpleGoal sg:
                            sw.WriteLine(sg.Serialize());
                            break;
                        case EternalGoal eg:
                            sw.WriteLine(eg.Serialize());
                            break;
                        case ChecklistGoal cg:
                            sw.WriteLine(cg.Serialize());
                            break;
                        default:
                            // ignore unknown
                            break;
                    }
                }
            }
            Console.WriteLine($"Saved to {filepath}");
        }

        public void Load(string filepath)
        {
            if (!File.Exists(filepath))
            {
                Console.WriteLine("Save file not found.");
                return;
            }

            _goals.Clear();
            string[] lines = File.ReadAllLines(filepath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');

                if (parts[0] == "SCORE")
                {
                    _score = int.Parse(parts[1]);
                    continue;
                }

                switch (parts[0])
                {
                    case "Simple":
                        _goals.Add(SimpleGoal.Deserialize(parts));
                        break;
                    case "Eternal":
                        _goals.Add(EternalGoal.Deserialize(parts));
                        break;
                    case "Checklist":
                        _goals.Add(ChecklistGoal.Deserialize(parts));
                        break;
                    default:
                        // unknown line
                        break;
                }
            }
            Console.WriteLine($"Loaded from {filepath}. Current score: {_score}");
        }
    }
}

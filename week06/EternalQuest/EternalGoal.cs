using System;

namespace EternalQuest
{
    public class EternalGoal : Goal
    {
        public EternalGoal(string title, string description, int points)
            : base(title, description, points)
        {
        }

        // Every time recorded, award points. Never completes.
        public override int RecordEvent()
        {
            return GetPoints();
        }

        public override string GetDetailsString()
        {
            return $"[ ] {GetTitle()} ({GetDescription()}) (Eternal)";
        }

        // serialization helpers
        public string Serialize()
        {
            return $"Eternal|{GetTitle()}|{GetDescription()}|{GetPoints()}";
        }

        public static EternalGoal Deserialize(string[] parts)
        {
            // parts: type, title, description, points
            return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
        }
    }
}

using System;

namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _timesCompleted;
        private int _requiredTimes;
        private int _bonusPoints;

        public ChecklistGoal(string title, string description, int pointsPerEvent, int requiredTimes, int bonusPoints)
            : base(title, description, pointsPerEvent)
        {
            _timesCompleted = 0;
            _requiredTimes = requiredTimes;
            _bonusPoints = bonusPoints;
        }

        public override int RecordEvent()
        {
            if (_timesCompleted >= _requiredTimes)
            {
                Console.WriteLine("This checklist goal is already completed.");
                return 0;
            }

            _timesCompleted++;
            int awarded = GetPoints();
            if (_timesCompleted >= _requiredTimes)
            {
                // give bonus on completion
                awarded += _bonusPoints;
            }
            return awarded;
        }

        public override string GetDetailsString()
        {
            string status = _timesCompleted >= _requiredTimes ? "X" : " ";
            return $"[{status}] {GetTitle()} ({GetDescription()}) -- Completed {_timesCompleted}/{_requiredTimes}";
        }

        protected override string _GetCompletedMarker() => _timesCompleted >= _requiredTimes ? "X" : " ";

        public override bool IsComplete() => _timesCompleted >= _requiredTimes;

        // serialization helper
        public string Serialize()
        {
            // Checklist|title|description|pointsPerEvent|requiredTimes|bonusPoints|timesCompleted
            return $"Checklist|{GetTitle()}|{GetDescription()}|{GetPoints()}|{_requiredTimes}|{_bonusPoints}|{_timesCompleted}";
        }

        public static ChecklistGoal Deserialize(string[] parts)
        {
            // parts: type, title, description, pointsPerEvent, requiredTimes, bonusPoints, timesCompleted
            var g = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]));
            g._timesCompleted = int.Parse(parts[6]);
            return g;
        }
    }
}

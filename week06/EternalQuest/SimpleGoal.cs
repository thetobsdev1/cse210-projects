using System;

namespace EternalQuest
{
    public class SimpleGoal : Goal
    {
        private bool _isComplete;

        public SimpleGoal(string title, string description, int points)
            : base(title, description, points)
        {
            _isComplete = false; // good default
        }

        // If already completed, awarding 0. Otherwise award points and mark complete.
        public override int RecordEvent()
        {
            if (_isComplete)
            {
                Console.WriteLine("This goal is already completed.");
                return 0;
            }

            _isComplete = true;
            return GetPoints();
        }

        public override string GetDetailsString()
        {
            return $"[{ (_isComplete ? "X" : " ") }] {GetTitle()} ({GetDescription()})";
        }

        protected override string _GetCompletedMarker() => _isComplete ? "X" : " ";

        public override bool IsComplete() => _isComplete;

        // serialization helper for saving state
        public string Serialize()
        {
            return $"Simple|{GetTitle()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
        }

        public static SimpleGoal Deserialize(string[] parts)
        {
            // parts: type, title, description, points, isComplete
            var g = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));
            g._isComplete = bool.Parse(parts[4]);
            return g;
        }
    }
}

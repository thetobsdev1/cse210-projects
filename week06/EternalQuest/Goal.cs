using System;

namespace EternalQuest
{
    public abstract class Goal
    {
        private string _title;
        private string _description;
        private int _points;

        public Goal(string title, string description, int points)
        {
            _title = title;
            _description = description;
            _points = points;
        }

        public string GetTitle() => _title;
        public string GetDescription() => _description;
        public int GetPoints() => _points;
        public void SetTitle(string title) => _title = title;
        public void SetDescription(string description) => _description = description;
        public void SetPoints(int points) => _points = points;

        // Must be implemented by derived classes. Returns points awarded for recording the event.
        public abstract int RecordEvent();

        // Default details string — derived classes can override if they need more info
        public virtual string GetDetailsString()
        {
            // Shows completed/incomplete for classes that use it; override if more info needed
            return $"[{ (_GetCompletedMarker()) }] {GetTitle()} ({GetDescription()})";
        }

        // Hook for classes to provide completed marker if applicable
        protected virtual string _GetCompletedMarker()
        {
            // default: not applicable (use space)
            return " ";
        }

        // A marker to show if the goal is complete (default false, overridden by types that can be complete)
        public virtual bool IsComplete() => false;
    }
}

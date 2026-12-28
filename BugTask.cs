using System;

namespace Task_And_Project_tracker
{
    public class BugTask : TaskItem
    {
        public string StepsToReproduce { get; set; }

        public BugTask(int id, string title, DateTime dueDate, Priority priority, string assignee, string stepsToReproduce)
            : base(id, title, dueDate, priority, assignee)
        {
            StepsToReproduce = stepsToReproduce;
        }

        public override string GetSummary()
        {
            return "[BUG] " + base.GetSummary() + " | Steps: " + StepsToReproduce;
        }
    }
}
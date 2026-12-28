using System;
using Task_And_Project_tracker;

namespace Task_And_Project_tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();

            manager.AddTask(new TaskItem(manager.GetNextId(), "Write sort routine", new DateTime(2027, 1, 5), Priority.High, "Asha"));
            manager.AddTask(new BugTask(manager.GetNextId(), "Menu closes early", new DateTime(2027, 1, 4), Priority.High, "Ben", "Enter a letter in the menu"));
            manager.AddTask(new TaskItem(manager.GetNextId(), "Plan report layout", new DateTime(2027, 1, 15), Priority.Low));

            manager.UpdateStatus(1, WorkStatus.InProgress);
            manager.UpdateTask(3, "Design report layout", new DateTime(2027, 1, 12), Priority.Medium, "Chloe");

            foreach (TaskItem task in manager.GetAll())
            {
                Console.WriteLine(task.GetSummary());
            }

            try
            {
                manager.UpdateStatus(99, WorkStatus.Done);
            }
            catch (InvalidTaskException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
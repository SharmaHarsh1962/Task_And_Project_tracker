using System;
using Task_And_Project_tracker;

namespace Task_And_Project_tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime today = new DateTime(2027, 1, 10);

            TaskItem task1 = new TaskItem(1, "Write sort routine", new DateTime(2027, 1, 5), Priority.High, "Asha");
            TaskItem task2 = new TaskItem(2, "Plan report layout", new DateTime(2027, 1, 15), Priority.Low);

            Console.WriteLine(task1.GetSummary());
            Console.WriteLine(task2.GetSummary());
            Console.WriteLine("Task 1 overdue? " + task1.IsOverdue(today));

            task1.UpdateStatus(WorkStatus.Done);
            Console.WriteLine("Task 1 overdue after Done? " + task1.IsOverdue(today));

            try
            {
                task1.Title = "";
            }
            catch (InvalidTaskException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            try
            {
                task1.Assignee = "";
            }
            catch (InvalidTaskException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
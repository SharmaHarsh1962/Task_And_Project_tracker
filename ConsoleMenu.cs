using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Task_And_Project_tracker
{
    public class ConsoleMenu
    {
        private TaskManager _manager;

        public ConsoleMenu(TaskManager manager)
        {
            _manager = manager;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Task & Project Tracker ===");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. Add bug");
                Console.WriteLine("3. View all tasks");
                Console.WriteLine("4. Update task details");
                Console.WriteLine("5. Update task status");
                Console.WriteLine("0. Exit");

                int choice = ReadNumber("Choose an option: ", 0, 5);

                try
                {
                    switch (choice)
                    {
                        case 1: AddTask(); break;
                        case 2: AddBug(); break;
                        case 3: ViewTasks(); break;
                        case 4: UpdateTask(); break;
                        case 5: UpdateStatus(); break;
                        case 0: running = false; break;
                    }
                }
                catch (InvalidTaskException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (IOException ex)                              
                {
                    Console.WriteLine("File error: " + ex.Message);
                }                                                   
            }

            Console.WriteLine("Goodbye!");
        }

        private void AddTask()
        {
            string title = ReadText("Title: ");
            DateTime dueDate = ReadDate("Due date (yyyy-MM-dd): ");
            Priority priority = ReadPriority();
            string assignee = ReadText("Assignee (press Enter to leave unassigned): ");

            TaskItem task;
            if (assignee == "")
                task = new TaskItem(_manager.GetNextId(), title, dueDate, priority);
            else
                task = new TaskItem(_manager.GetNextId(), title, dueDate, priority, assignee);

            _manager.AddTask(task);
            Console.WriteLine("Task added with ID " + task.Id + ".");
        }

        private void AddBug()
        {
            string title = ReadText("Title: ");
            DateTime dueDate = ReadDate("Due date (yyyy-MM-dd): ");
            Priority priority = ReadPriority();
            string assignee = ReadText("Assignee: ");
            string steps = ReadText("Steps to reproduce: ");

            BugTask bug = new BugTask(_manager.GetNextId(), title, dueDate, priority, assignee, steps);
            _manager.AddTask(bug);
            Console.WriteLine("Bug added with ID " + bug.Id + ".");
        }

        private void ViewTasks()
        {
            List<TaskItem> tasks = _manager.GetAll();

            if (tasks.Count == 0)
            {
                Console.WriteLine("There are no tasks yet.");
                return;
            }

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine(task.GetSummary());
            }
        }

        private void UpdateTask()
        {
            int id = ReadNumber("Task ID: ", 1, int.MaxValue);
            Console.WriteLine("Current: " + _manager.FindById(id).GetSummary());

            string title = ReadText("New title: ");
            DateTime dueDate = ReadDate("New due date (yyyy-MM-dd): ");
            Priority priority = ReadPriority();
            string assignee = ReadText("New assignee: ");

            _manager.UpdateTask(id, title, dueDate, priority, assignee);
            Console.WriteLine("Task updated.");
        }

        private void UpdateStatus()
        {
            int id = ReadNumber("Task ID: ", 1, int.MaxValue);
            Console.WriteLine("Current: " + _manager.FindById(id).GetSummary());

            int number = ReadNumber("Status (1 = To Do, 2 = In Progress, 3 = Done): ", 1, 3);
            _manager.UpdateStatus(id, (WorkStatus)(number - 1));
            Console.WriteLine("Status updated.");
        }

        private string ReadText(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            return input.Trim();
        }

        private int ReadNumber(string message, int min, int max)
        {
            while (true)
            {
                string input = ReadText(message);
                if (int.TryParse(input, out int number) && number >= min && number <= max)
                    return number;
                Console.WriteLine("Please enter a valid number.");
            }
        }

        private DateTime ReadDate(string message)
        {
            while (true)
            {
                string input = ReadText(message);
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Please enter a real date, such as 2027-01-08.");
            }
        }

        private Priority ReadPriority()
        {
            int number = ReadNumber("Priority (1 = Low, 2 = Medium, 3 = High): ", 1, 3);
            return (Priority)(number - 1);
        }
    }
}
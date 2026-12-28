using System;
using Task_And_Project_tracker;

namespace Task_And_Project_tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();
            ConsoleMenu menu = new ConsoleMenu(manager);
            menu.Run();
        }
    }
}
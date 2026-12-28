namespace Task_And_Project_tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonRepository<TaskItem> repository = new JsonRepository<TaskItem>("tasks.json");
            FileLogger logger = new FileLogger("log.txt");
            TaskManager manager = new TaskManager(repository, logger);
            ConsoleMenu menu = new ConsoleMenu(manager);
            menu.Run();
        }
    }
}
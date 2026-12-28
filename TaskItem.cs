using System;
using System.Text.Json.Serialization;                

namespace Task_And_Project_tracker
{
    [JsonDerivedType(typeof(TaskItem), "task")]      
    [JsonDerivedType(typeof(BugTask), "bug")]        
    public class TaskItem : WorkItem
    {
        private string _assignee = "";

        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }

        [JsonInclude]                               
        public WorkStatus Status { get; private set; }

        public string Assignee
        {
            get { return _assignee; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidTaskException("Assignee cannot be empty.");
                _assignee = value.Trim();
            }
        }

        [JsonConstructor]                            
        public TaskItem(int id, string title, DateTime dueDate, Priority priority, string assignee)
            : base(id, title)
        {
            DueDate = dueDate;
            Priority = priority;
            Assignee = assignee;
            Status = WorkStatus.ToDo;
        }

        public TaskItem(int id, string title, DateTime dueDate, Priority priority)
            : this(id, title, dueDate, priority, "Unassigned")
        {
        }

        public void UpdateStatus(WorkStatus newStatus)
        {
            Status = newStatus;
        }

        public bool IsOverdue(DateTime today)
        {
            return Status != WorkStatus.Done && DueDate.Date < today.Date;
        }

        public override string GetSummary()
        {
            return $"T-{Id} | {Title} | {DueDate:yyyy-MM-dd} | {Priority} | {Assignee} | {Status}";
        }
    }
}
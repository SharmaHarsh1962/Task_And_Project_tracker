using System;

namespace Task_And_Project_tracker
{
    public abstract class WorkItem
    {
        private string _title = "";

        public int Id { get;  }
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidTaskException("Title cannot be empty.");
                }
                _title = value.Trim();

            }
        }

        protected WorkItem(int id, string title)
        {
            if (id <= 0)
                throw new InvalidTaskException("Id must be greater than zero.");
            Id = id;
            Title = title;
        }
        public abstract string GetSummary();
    }
}
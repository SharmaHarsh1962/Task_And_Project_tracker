using System;
using System.Collections.Generic;

namespace Task_And_Project_tracker
{
    public class TaskManager
    {
        private List<TaskItem> _tasks = new List<TaskItem>();

        public int GetNextId()
        {
            int highestId = 0;
            foreach (TaskItem task in _tasks)
            {
                if (task.Id > highestId)
                    highestId = task.Id;
            }
            return highestId + 1;
        }

        public void AddTask(TaskItem newTask)
        {
            foreach (TaskItem task in _tasks)
            {
                if (task.Id == newTask.Id)
                    throw new InvalidTaskException("Task ID " + newTask.Id + " already exists.");
            }
            _tasks.Add(newTask);
        }

        public TaskItem FindById(int id)
        {
            foreach (TaskItem task in _tasks)
            {
                if (task.Id == id)
                    return task;
            }
            throw new InvalidTaskException("Task ID " + id + " was not found.");
        }

        public void UpdateTask(int id, string title, DateTime dueDate, Priority priority, string assignee)
        {
            TaskItem task = FindById(id);
            task.Title = title;
            task.DueDate = dueDate;
            task.Priority = priority;
            task.Assignee = assignee;
        }

        public void UpdateStatus(int id, WorkStatus newStatus)
        {
            TaskItem task = FindById(id);
            task.UpdateStatus(newStatus);
        }

        public List<TaskItem> GetAll()
        {
            return new List<TaskItem>(_tasks);
        }
    }
}
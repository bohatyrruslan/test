using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskPlannerSystem
{
    public class TaskManager
    {
        private List<Task> tasks;
        private int nextId;
        private HashSet<string> categories;

        public TaskManager()
        {
            tasks = new List<Task>();
            nextId = 1;
            categories = new HashSet<string>();
            InitializeDefaultCategories();
        }

        private void InitializeDefaultCategories()
        {
            categories.Add("Навчання");
            categories.Add("Робота");
            categories.Add("Дім");
            categories.Add("Здоров'я");
            categories.Add("Інше");
        }

        public void AddTask(Task task)
        {
            task.Id = nextId++;
            tasks.Add(task);
            categories.Add(task.Category);
        }

        public bool UpdateTask(Task updatedTask)
        {
            var task = tasks.FirstOrDefault(t => t.Id == updatedTask.Id);
            if (task != null)
            {
                task.Title = updatedTask.Title;
                task.Description = updatedTask.Description;
                task.DueDate = updatedTask.DueDate;
                task.Priority = updatedTask.Priority;
                task.Category = updatedTask.Category;
                task.IsCompleted = updatedTask.IsCompleted;
                categories.Add(updatedTask.Category);
                return true;
            }
            return false;
        }

        public bool DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                return true;
            }
            return false;
        }

        public List<Task> GetAllTasks()
        {
            return tasks.OrderBy(t => t.DueDate).ToList();
        }

        public List<Task> GetTasksByCategory(string category)
        {
            return tasks.Where(t => t.Category == category)
                       .OrderBy(t => t.DueDate)
                       .ToList();
        }

        public List<Task> GetTasksByPriority(string priority)
        {
            return tasks.Where(t => t.Priority == priority)
                       .OrderBy(t => t.DueDate)
                       .ToList();
        }

        public List<Task> GetUpcomingTasks(int days)
        {
            return tasks.Where(t => t.DueDate <= DateTime.Now.AddDays(days) && !t.IsCompleted)
                       .OrderBy(t => t.DueDate)
                       .ToList();
        }

        public List<string> GetAllCategories()
        {
            return categories.ToList();
        }

        public bool AddCategory(string category)
        {
            if (!string.IsNullOrWhiteSpace(category) && !categories.Contains(category))
            {
                categories.Add(category);
                return true;
            }
            return false;
        }

        public Task GetTaskById(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public void MarkAsCompleted(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
            }
        }
    }
}
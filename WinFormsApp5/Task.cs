using System;

namespace TaskPlannerSystem
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public Task(int id, string title, string description, DateTime dueDate,
                   string priority, string category, bool isCompleted = false)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Category = category;
            IsCompleted = isCompleted;
        }
    }
}
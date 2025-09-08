using System;
using System.Windows.Forms;

namespace TaskPlannerSystem
{
    public partial class UpcomingTasksForm : Form
    {
        private TaskManager taskManager;

        public UpcomingTasksForm(TaskManager manager) 
        {
            InitializeComponent();
            taskManager = manager; 
            LoadUpcomingTasks(); 
        }

        private void LoadUpcomingTasks() 
        {
            listViewUpcomingTasks.Items.Clear();
            var tasks = taskManager.GetUpcomingTasks(7); 

            if (listViewUpcomingTasks.Columns.Count == 0)
            {
                listViewUpcomingTasks.Columns.Add("Назва", 150);
                listViewUpcomingTasks.Columns.Add("Дата", 80);
                listViewUpcomingTasks.Columns.Add("Пріоритет", 80);
                listViewUpcomingTasks.Columns.Add("Категорія", 90);
            }

            foreach (var task in tasks)
            {
                var item = new ListViewItem(task.Title);
                item.SubItems.Add(task.DueDate.ToShortDateString());
                item.SubItems.Add(task.Priority);
                item.SubItems.Add(task.Category);
                listViewUpcomingTasks.Items.Add(item);
            }

            labelTaskCount.Text = $"Знайдено завдань: {tasks.Count}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
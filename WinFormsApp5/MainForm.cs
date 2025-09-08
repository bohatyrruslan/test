using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TaskPlannerSystem
{
    public partial class MainForm : Form
    {
        private TaskManager taskManager;
        private Task selectedTask;
        private string currentSortColumn = "DueDate";
        private bool sortAscending = true;

        public MainForm()
        {
            InitializeComponent();
            taskManager = new TaskManager();
            InitializeData(); 
            LoadTasks();
            LoadCategories();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Font = new Font("Segoe UI", 9F);
            this.Text = "Планування завдань";
            this.DoubleBuffered = true;

            StyleButton(btnAddTask, Color.FromArgb(46, 204, 113));
            StyleButton(btnEditTask, Color.FromArgb(52, 152, 219));
            StyleButton(btnDeleteTask, Color.FromArgb(231, 76, 60));
            StyleButton(btnMarkCompleted, Color.FromArgb(155, 89, 182));
            StyleButton(btnUpcomingTasks, Color.FromArgb(26, 188, 156));

            StyleSortButton(btnSortTitle);
            StyleSortButton(btnSortDate);
            StyleSortButton(btnSortPriority);
            StyleSortButton(btnSortStatus);

            groupBoxTaskDetails.BackColor = Color.White;
            groupBoxTaskDetails.ForeColor = Color.FromArgb(52, 73, 94);
            groupBoxTaskDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            listViewTasks.BackColor = Color.White;
            listViewTasks.ForeColor = Color.FromArgb(52, 73, 94);
            listViewTasks.BorderStyle = BorderStyle.FixedSingle;
            listViewTasks.FullRowSelect = true;
            listViewTasks.GridLines = true;
            listViewTasks.View = View.Details;
            listViewTasks.Columns[0].Width = 0; 
            listViewTasks.Columns[1].Width = 150;
            listViewTasks.Columns[2].Width = 90;
            listViewTasks.Columns[3].Width = 80;
            listViewTasks.Columns[4].Width = 90;
            listViewTasks.Columns[5].Width = 70;
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleSortButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(100, 149, 237); 
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void InitializeData()
        {
            taskManager.AddTask(new Task(0, "Приклад завдання 1", "Опис завдання 1", DateTime.Now.AddDays(2), "Високий", "Робота"));
            taskManager.AddTask(new Task(0, "Приклад завдання 2", "Опис завдання 2", DateTime.Now.AddDays(5), "Середній", "Навчання"));
            taskManager.AddTask(new Task(0, "Приклад завдання 3", "Опис завдання 3", DateTime.Now.AddDays(1), "Низький", "Дім", true));
            taskManager.AddTask(new Task(0, "Купити продукти", "Хліб, молоко, яйця", DateTime.Now.AddDays(0), "Високий", "Дім"));
        }

        private void LoadTasks()
        {
            listViewTasks.Items.Clear();
            List<Task> tasksToDisplay;

            if (comboBoxCategoryFilter.SelectedItem == null || (string)comboBoxCategoryFilter.SelectedItem == "Всі категорії")
            {
                tasksToDisplay = taskManager.GetAllTasks();
            }
            else
            {
                tasksToDisplay = taskManager.GetTasksByCategory((string)comboBoxCategoryFilter.SelectedItem);
            }

            switch (currentSortColumn)
            {
                case "Title":
                    tasksToDisplay = sortAscending ? tasksToDisplay.OrderBy(t => t.Title).ToList() : tasksToDisplay.OrderByDescending(t => t.Title).ToList();
                    break;
                case "DueDate":
                    tasksToDisplay = sortAscending ? tasksToDisplay.OrderBy(t => t.DueDate).ToList() : tasksToDisplay.OrderByDescending(t => t.DueDate).ToList();
                    break;
                case "Priority":
                    tasksToDisplay = sortAscending ? tasksToDisplay.OrderBy(t => GetPriorityOrder(t.Priority)).ToList() : tasksToDisplay.OrderByDescending(t => GetPriorityOrder(t.Priority)).ToList();
                    break;
                case "IsCompleted":
                    tasksToDisplay = sortAscending ? tasksToDisplay.OrderBy(t => t.IsCompleted).ToList() : tasksToDisplay.OrderByDescending(t => t.IsCompleted).ToList();
                    break;
            }

            foreach (var task in tasksToDisplay)
            {
                var item = new ListViewItem(task.Id.ToString());
                item.SubItems.Add(task.Title);
                item.SubItems.Add(task.DueDate.ToString("dd.MM.yyyy"));
                item.SubItems.Add(task.Priority);
                item.SubItems.Add(task.Category);
                item.SubItems.Add(task.IsCompleted ? "Виконано" : "Не виконано");
                item.Tag = task; 
                listViewTasks.Items.Add(item);

                if (task.IsCompleted)
                {
                    item.ForeColor = Color.Gray;
                    item.Font = new Font(listViewTasks.Font, FontStyle.Strikeout);
                }
                else if (task.DueDate.Date < DateTime.Today.Date) 
                {
                    item.ForeColor = Color.Red;
                }
            }
            ClearTaskDetails();
        }

        private int GetPriorityOrder(string priority)
        {
            switch (priority)
            {
                case "Високий": return 1;
                case "Середній": return 2;
                case "Низький": return 3;
                default: return 4;
            }
        }


        private void LoadCategories()
        {
            comboBoxCategoryFilter.Items.Clear();
            comboBoxCategoryFilter.Items.Add("Всі категорії");
            var categories = taskManager.GetAllCategories().OrderBy(c => c).ToList();
            foreach (var category in categories)
            {
                comboBoxCategoryFilter.Items.Add(category);
            }
            comboBoxCategoryFilter.SelectedIndex = 0;
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            using (var form = new TaskForm(taskManager))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    taskManager.AddTask(form.Task);
                    LoadTasks();
                    LoadCategories();
                }
            }
        }

        private void btnEditTask_Click(object sender, EventArgs e)
        {
            if (selectedTask != null)
            {
                using (var form = new TaskForm(selectedTask, taskManager))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        taskManager.UpdateTask(form.Task);
                        LoadTasks();
                        LoadCategories();
                    }
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть завдання для редагування.", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (selectedTask != null)
            {
                if (MessageBox.Show($"Ви впевнені, що хочете видалити завдання \"{selectedTask.Title}\"?", "Підтвердження видалення",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    taskManager.DeleteTask(selectedTask.Id);
                    LoadTasks();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть завдання для видалення.", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            if (selectedTask != null)
            {
                taskManager.MarkAsCompleted(selectedTask.Id);
                LoadTasks();
                LoadCategories();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть завдання, щоб відзначити його як виконане.", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void listViewTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedItems.Count > 0)
            {
                selectedTask = (Task)listViewTasks.SelectedItems[0].Tag;
                DisplayTaskDetails();
            }
            else
            {
                selectedTask = null;
                ClearTaskDetails();
            }
        }

        private void ClearTaskDetails()
        {
            textBoxTitle.Text = "";
            textBoxDescription.Text = "";
            labelDueDate.Text = "";
            labelPriority.Text = "";
            labelCategory.Text = "";
            labelStatus.Text = "";
        }

        private void DisplayTaskDetails()
        {
            if (selectedTask != null)
            {
                textBoxTitle.Text = selectedTask.Title;
                textBoxDescription.Text = selectedTask.Description;
                labelDueDate.Text = selectedTask.DueDate.ToString("dd.MM.yyyy");
                labelPriority.Text = selectedTask.Priority;
                labelCategory.Text = selectedTask.Category;
                labelStatus.Text = selectedTask.IsCompleted ? "Виконано" : "Не виконано";
            }
        }

        private void btnUpcomingTasks_Click(object sender, EventArgs e)
        {
            using (var form = new UpcomingTasksForm(taskManager))
            {
                form.ShowDialog();
            }
        }

        private void btnSortTitle_Click(object sender, EventArgs e)
        {
            currentSortColumn = "Title";
            sortAscending = !sortAscending;
            LoadTasks();
        }

        private void btnSortDate_Click(object sender, EventArgs e)
        {
            currentSortColumn = "DueDate";
            sortAscending = !sortAscending;
            LoadTasks();
        }

        private void btnSortPriority_Click(object sender, EventArgs e)
        {
            currentSortColumn = "Priority";
            sortAscending = !sortAscending;
            LoadTasks();
        }

        private void btnSortStatus_Click(object sender, EventArgs e)
        {
            currentSortColumn = "IsCompleted";
            sortAscending = !sortAscending;
            LoadTasks();
        }

        private void comboBoxCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
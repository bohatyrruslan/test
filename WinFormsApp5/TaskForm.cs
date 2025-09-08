using System;
using System.Linq;
using System.Windows.Forms;

namespace TaskPlannerSystem
{
    public partial class TaskForm : Form
    {
        public Task Task { get; private set; }
        private TaskManager taskManager; 

        public TaskForm(TaskManager manager)
        {
            InitializeComponent();
            taskManager = manager;
            Task = new Task(0, "", "", DateTime.Now.AddDays(1), "Середній", "Інше");
            InitializeForm();
        }

        public TaskForm(Task taskToEdit, TaskManager manager)
        {
            InitializeComponent();
            taskManager = manager;
            Task = taskToEdit;
            InitializeForm();
        }

        private void InitializeForm()
        {
            dateTimePickerDueDate.MinDate = DateTime.Today; 
            comboBoxPriority.Items.AddRange(new string[] { "Високий", "Середній", "Низький" });

            LoadCategoriesIntoComboBox();

            if (Task.Id > 0) 
            {
                Text = "Редагувати завдання";
                textBoxTitle.Text = Task.Title;
                textBoxDescription.Text = Task.Description;
                dateTimePickerDueDate.Value = Task.DueDate;
                comboBoxPriority.SelectedItem = Task.Priority;

                if (comboBoxCategory.Items.Contains(Task.Category))
                {
                    comboBoxCategory.SelectedItem = Task.Category;
                }
                else
                {
                    comboBoxCategory.Items.Add(Task.Category);
                    comboBoxCategory.SelectedItem = Task.Category;
                }

                checkBoxCompleted.Checked = Task.IsCompleted;
            }
            else
            {
                Text = "Додати нове завдання";
                comboBoxPriority.SelectedIndex = 1; 
                if (comboBoxCategory.Items.Contains("Інше"))
                {
                    comboBoxCategory.SelectedItem = "Інше";
                }
                else if (comboBoxCategory.Items.Count > 0)
                {
                    comboBoxCategory.SelectedIndex = 0;
                }
            }
        }

        private void LoadCategoriesIntoComboBox()
        {
            comboBoxCategory.Items.Clear();
            var allCategories = taskManager.GetAllCategories();
            foreach (var category in allCategories.OrderBy(c => c)) 
            {
                comboBoxCategory.Items.Add(category);
            }
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву завдання", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBoxCategory.Text)) 
            {
                MessageBox.Show("Будь ласка, введіть або виберіть категорію", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Task.Title = textBoxTitle.Text;
            Task.Description = textBoxDescription.Text;
            Task.DueDate = dateTimePickerDueDate.Value;
            Task.Priority = comboBoxPriority.SelectedItem.ToString();

            string selectedCategory = comboBoxCategory.Text;
            Task.Category = selectedCategory;

            taskManager.AddCategory(selectedCategory);

            Task.IsCompleted = checkBoxCompleted.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
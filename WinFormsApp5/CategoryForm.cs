using System;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace TaskPlannerSystem
{
    public partial class CategoryForm : Form
    {
        private CategoryManager categoryManager;
        private TaskManager taskManager;
        public bool CategoriesChanged { get; private set; }

        public CategoryForm(CategoryManager categoryManager, TaskManager taskManager)
        {
            InitializeComponent();
            this.categoryManager = categoryManager;
            this.taskManager = taskManager;
            CategoriesChanged = false;
            LoadCategories();
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Font = new Font("Segoe UI", 9F);

            StyleButton(btnAdd, Color.FromArgb(46, 204, 113));
            StyleButton(btnRename, Color.FromArgb(52, 152, 219));
            StyleButton(btnDelete, Color.FromArgb(231, 76, 60));
            StyleButton(btnClose, Color.FromArgb(149, 165, 166));

            listBoxCategories.BackColor = Color.White;
            listBoxCategories.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            var originalColor = backColor;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(originalColor, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
        }

        private void LoadCategories()
        {
            listBoxCategories.BeginUpdate();
            listBoxCategories.Items.Clear();

            foreach (var category in categoryManager.GetAllCategories())
            {
                listBoxCategories.Items.Add(category);
            }

            listBoxCategories.EndUpdate();
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = listBoxCategories.SelectedIndex >= 0;
            string selectedCategory = listBoxCategories.SelectedItem?.ToString();

            btnRename.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection && !selectedCategory?.Equals("Інше", StringComparison.OrdinalIgnoreCase) == true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string input = ShowInputDialog("Додати категорію", "Введіть назву нової категорії:");

            if (!string.IsNullOrWhiteSpace(input))
            {
                if (categoryManager.AddCategory(input))
                {
                    LoadCategories();
                    CategoriesChanged = true;

                    for (int i = 0; i < listBoxCategories.Items.Count; i++)
                    {
                        if (listBoxCategories.Items[i].ToString().Equals(input.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            listBoxCategories.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Категорія з такою назвою вже існує!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            if (listBoxCategories.SelectedItem == null)
                return;

            string oldName = listBoxCategories.SelectedItem.ToString();

            if (oldName.Equals("Інше", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Не можна перейменувати категорію 'Інше'!", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newName = ShowInputDialog("Перейменувати категорію",
                $"Введіть нову назву для категорії '{oldName}':", oldName);

            if (!string.IsNullOrWhiteSpace(newName) && !newName.Equals(oldName))
            {
                if (categoryManager.RenameCategory(oldName, newName))
                {
                    var tasks = taskManager.GetAllTasks();
                    foreach (var task in tasks.Where(t => t.Category.Equals(oldName, StringComparison.OrdinalIgnoreCase)))
                    {
                        task.Category = newName.Trim();
                        taskManager.UpdateTask(task);
                    }

                    LoadCategories();
                    CategoriesChanged = true;

                    for (int i = 0; i < listBoxCategories.Items.Count; i++)
                    {
                        if (listBoxCategories.Items[i].ToString().Equals(newName.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            listBoxCategories.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Не вдалося перейменувати категорію. Можливо, категорія з такою назвою вже існує.",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxCategories.SelectedItem == null)
                return;

            string categoryName = listBoxCategories.SelectedItem.ToString();

            if (categoryName.Equals("Інше", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Не можна видалити категорію 'Інше'!", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tasksWithCategory = taskManager.GetTasksByCategory(categoryName);
            if (tasksWithCategory.Count > 0)
            {
                var result = MessageBox.Show(
                    $"У категорії '{categoryName}' є {tasksWithCategory.Count} завдань.\n" +
                    "Якщо ви видалите категорію, всі завдання будуть переміщені в категорію 'Інше'.\n\n" +
                    "Продовжити видалення?",
                    "Підтвердження видалення",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                foreach (var task in tasksWithCategory)
                {
                    task.Category = "Інше";
                    taskManager.UpdateTask(task);
                }
            }
            else
            {
                var result = MessageBox.Show($"Видалити категорію '{categoryName}'?",
                    "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            if (categoryManager.RemoveCategory(categoryName))
            {
                LoadCategories();
                CategoriesChanged = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void listBoxCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private string ShowInputDialog(string title, string prompt, string defaultValue = "")
        {
            Form inputForm = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(240, 240, 240),
                Font = new Font("Segoe UI", 9F)
            };

            Label lblPrompt = new Label()
            {
                Text = prompt,
                Left = 15,
                Top = 15,
                Width = 350,
                Height = 20,
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            TextBox txtInput = new TextBox()
            {
                Text = defaultValue,
                Left = 15,
                Top = 40,
                Width = 350,
                Height = 23
            };

            Button btnOK = new Button()
            {
                Text = "OK",
                Left = 210,
                Top = 75,
                Width = 75,
                Height = 30,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.FlatAppearance.BorderSize = 0;

            Button btnCancel = new Button()
            {
                Text = "Скасувати",
                Left = 290,
                Top = 75,
                Width = 75,
                Height = 30,
                DialogResult = DialogResult.Cancel,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            inputForm.Controls.Add(lblPrompt);
            inputForm.Controls.Add(txtInput);
            inputForm.Controls.Add(btnOK);
            inputForm.Controls.Add(btnCancel);
            inputForm.AcceptButton = btnOK;
            inputForm.CancelButton = btnCancel;

            txtInput.SelectAll();
            txtInput.Focus();

            return inputForm.ShowDialog() == DialogResult.OK ? txtInput.Text : string.Empty;
        }
    }
}
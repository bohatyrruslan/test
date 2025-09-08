namespace TaskPlannerSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            listViewTasks = new ListView();
            columnHeaderId = new ColumnHeader();
            columnHeaderTitle = new ColumnHeader();
            columnHeaderDueDate = new ColumnHeader();
            columnHeaderPriority = new ColumnHeader();
            columnHeaderCategory = new ColumnHeader();
            columnHeaderCompleted = new ColumnHeader();
            btnAddTask = new Button();
            btnEditTask = new Button();
            btnDeleteTask = new Button();
            btnMarkCompleted = new Button();
            groupBoxTaskDetails = new GroupBox();
            labelStatus = new Label();
            label6 = new Label();
            labelCategory = new Label();
            label5 = new Label();
            labelPriority = new Label();
            label4 = new Label();
            labelDueDate = new Label();
            label3 = new Label();
            textBoxDescription = new TextBox();
            label2 = new Label();
            textBoxTitle = new TextBox();
            label1 = new Label();
            comboBoxCategoryFilter = new ComboBox();
            label7 = new Label();
            btnUpcomingTasks = new Button();
            btnSortTitle = new Button();
            btnSortDate = new Button();
            btnSortPriority = new Button();
            btnSortStatus = new Button();
            labelSortBy = new Label();
            groupBoxTaskDetails.SuspendLayout();
            SuspendLayout();
            // 
            // listViewTasks
            // 
            listViewTasks.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderTitle, columnHeaderDueDate, columnHeaderPriority, columnHeaderCategory, columnHeaderCompleted });
            listViewTasks.FullRowSelect = true;
            listViewTasks.GridLines = true;
            listViewTasks.Location = new Point(14, 45);
            listViewTasks.Margin = new Padding(4, 3, 4, 3);
            listViewTasks.MultiSelect = false;
            listViewTasks.Name = "listViewTasks";
            listViewTasks.Size = new Size(699, 288);
            listViewTasks.TabIndex = 0;
            listViewTasks.UseCompatibleStateImageBehavior = false;
            listViewTasks.View = View.Details;
            listViewTasks.SelectedIndexChanged += listViewTasks_SelectedIndexChanged;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "ID";
            columnHeaderId.Width = 40;
            // 
            // columnHeaderTitle
            // 
            columnHeaderTitle.Text = "Назва";
            columnHeaderTitle.Width = 150;
            // 
            // columnHeaderDueDate
            // 
            columnHeaderDueDate.Text = "Термін";
            columnHeaderDueDate.Width = 80;
            // 
            // columnHeaderPriority
            // 
            columnHeaderPriority.Text = "Пріоритет";
            columnHeaderPriority.Width = 80;
            // 
            // columnHeaderCategory
            // 
            columnHeaderCategory.Text = "Категорія";
            columnHeaderCategory.Width = 100;
            // 
            // columnHeaderCompleted
            // 
            columnHeaderCompleted.Text = "Виконано?";
            columnHeaderCompleted.Width = 80;
            // 
            // btnAddTask
            // 
            btnAddTask.Location = new Point(13, 340);
            btnAddTask.Margin = new Padding(4, 3, 4, 3);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(117, 35);
            btnAddTask.TabIndex = 1;
            btnAddTask.Text = "Додати";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // btnEditTask
            // 
            btnEditTask.Location = new Point(138, 340);
            btnEditTask.Margin = new Padding(4, 3, 4, 3);
            btnEditTask.Name = "btnEditTask";
            btnEditTask.Size = new Size(117, 35);
            btnEditTask.TabIndex = 2;
            btnEditTask.Text = "Редагувати";
            btnEditTask.UseVisualStyleBackColor = true;
            btnEditTask.Click += btnEditTask_Click;
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.Location = new Point(261, 340);
            btnDeleteTask.Margin = new Padding(4, 3, 4, 3);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(117, 35);
            btnDeleteTask.TabIndex = 3;
            btnDeleteTask.Text = "Видалити";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // btnMarkCompleted
            // 
            btnMarkCompleted.Location = new Point(385, 340);
            btnMarkCompleted.Margin = new Padding(4, 3, 4, 3);
            btnMarkCompleted.Name = "btnMarkCompleted";
            btnMarkCompleted.Size = new Size(161, 35);
            btnMarkCompleted.TabIndex = 4;
            btnMarkCompleted.Text = "Позначити виконаним";
            btnMarkCompleted.UseVisualStyleBackColor = true;
            btnMarkCompleted.Click += btnMarkCompleted_Click;
            // 
            // groupBoxTaskDetails
            // 
            groupBoxTaskDetails.Controls.Add(labelStatus);
            groupBoxTaskDetails.Controls.Add(label6);
            groupBoxTaskDetails.Controls.Add(labelCategory);
            groupBoxTaskDetails.Controls.Add(label5);
            groupBoxTaskDetails.Controls.Add(labelPriority);
            groupBoxTaskDetails.Controls.Add(label4);
            groupBoxTaskDetails.Controls.Add(labelDueDate);
            groupBoxTaskDetails.Controls.Add(label3);
            groupBoxTaskDetails.Controls.Add(textBoxDescription);
            groupBoxTaskDetails.Controls.Add(label2);
            groupBoxTaskDetails.Controls.Add(textBoxTitle);
            groupBoxTaskDetails.Controls.Add(label1);
            groupBoxTaskDetails.Location = new Point(14, 430);
            groupBoxTaskDetails.Margin = new Padding(4, 3, 4, 3);
            groupBoxTaskDetails.Name = "groupBoxTaskDetails";
            groupBoxTaskDetails.Padding = new Padding(4, 3, 4, 3);
            groupBoxTaskDetails.Size = new Size(700, 231);
            groupBoxTaskDetails.TabIndex = 5;
            groupBoxTaskDetails.TabStop = false;
            groupBoxTaskDetails.Text = "Деталі завдання";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(117, 196);
            labelStatus.Margin = new Padding(4, 0, 4, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(78, 15);
            labelStatus.TabIndex = 11;
            labelStatus.Text = "Не виконано";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 196);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 10;
            label6.Text = "Статус:";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(117, 173);
            labelCategory.Margin = new Padding(4, 0, 4, 0);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(38, 15);
            labelCategory.TabIndex = 9;
            labelCategory.Text = "label5";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 173);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 8;
            label5.Text = "Категорія:";
            // 
            // labelPriority
            // 
            labelPriority.AutoSize = true;
            labelPriority.Location = new Point(117, 150);
            labelPriority.Margin = new Padding(4, 0, 4, 0);
            labelPriority.Name = "labelPriority";
            labelPriority.Size = new Size(38, 15);
            labelPriority.TabIndex = 7;
            labelPriority.Text = "label4";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 150);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 6;
            label4.Text = "Пріоритет:";
            // 
            // labelDueDate
            // 
            labelDueDate.AutoSize = true;
            labelDueDate.Location = new Point(117, 127);
            labelDueDate.Margin = new Padding(4, 0, 4, 0);
            labelDueDate.Name = "labelDueDate";
            labelDueDate.Size = new Size(38, 15);
            labelDueDate.TabIndex = 5;
            labelDueDate.Text = "label3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 127);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 4;
            label3.Text = "Термін:";
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(117, 58);
            textBoxDescription.Margin = new Padding(4, 3, 4, 3);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.ReadOnly = true;
            textBoxDescription.ScrollBars = ScrollBars.Vertical;
            textBoxDescription.Size = new Size(571, 57);
            textBoxDescription.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 2;
            label2.Text = "Опис:";
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(117, 23);
            textBoxTitle.Margin = new Padding(4, 3, 4, 3);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.ReadOnly = true;
            textBoxTitle.Size = new Size(571, 23);
            textBoxTitle.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 23);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Назва:";
            // 
            // comboBoxCategoryFilter
            // 
            comboBoxCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategoryFilter.FormattingEnabled = true;
            comboBoxCategoryFilter.Location = new Point(133, 14);
            comboBoxCategoryFilter.Margin = new Padding(4, 3, 4, 3);
            comboBoxCategoryFilter.Name = "comboBoxCategoryFilter";
            comboBoxCategoryFilter.Size = new Size(174, 23);
            comboBoxCategoryFilter.TabIndex = 6;
            comboBoxCategoryFilter.SelectedIndexChanged += comboBoxCategoryFilter_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 17);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(115, 15);
            label7.TabIndex = 7;
            label7.Text = "Фільтр по категорії:";
            // 
            // btnUpcomingTasks
            // 
            btnUpcomingTasks.Location = new Point(553, 340);
            btnUpcomingTasks.Margin = new Padding(4, 3, 4, 3);
            btnUpcomingTasks.Name = "btnUpcomingTasks";
            btnUpcomingTasks.Size = new Size(161, 35);
            btnUpcomingTasks.TabIndex = 8;
            btnUpcomingTasks.Text = "Майбутні завдання";
            btnUpcomingTasks.UseVisualStyleBackColor = true;
            btnUpcomingTasks.Click += btnUpcomingTasks_Click;
            // 
            // btnSortTitle
            // 
            btnSortTitle.Location = new Point(100, 381);
            btnSortTitle.Margin = new Padding(4, 3, 4, 3);
            btnSortTitle.Name = "btnSortTitle";
            btnSortTitle.Size = new Size(117, 35);
            btnSortTitle.TabIndex = 9;
            btnSortTitle.Text = "По назві";
            btnSortTitle.UseVisualStyleBackColor = true;
            btnSortTitle.Click += btnSortTitle_Click;
            // 
            // btnSortDate
            // 
            btnSortDate.Location = new Point(225, 381);
            btnSortDate.Margin = new Padding(4, 3, 4, 3);
            btnSortDate.Name = "btnSortDate";
            btnSortDate.Size = new Size(117, 35);
            btnSortDate.TabIndex = 10;
            btnSortDate.Text = "По терміну";
            btnSortDate.UseVisualStyleBackColor = true;
            btnSortDate.Click += btnSortDate_Click;
            // 
            // btnSortPriority
            // 
            btnSortPriority.Location = new Point(350, 381);
            btnSortPriority.Margin = new Padding(4, 3, 4, 3);
            btnSortPriority.Name = "btnSortPriority";
            btnSortPriority.Size = new Size(117, 35);
            btnSortPriority.TabIndex = 11;
            btnSortPriority.Text = "По пріоритету";
            btnSortPriority.UseVisualStyleBackColor = true;
            btnSortPriority.Click += btnSortPriority_Click;
            // 
            // btnSortStatus
            // 
            btnSortStatus.Location = new Point(475, 381);
            btnSortStatus.Margin = new Padding(4, 3, 4, 3);
            btnSortStatus.Name = "btnSortStatus";
            btnSortStatus.Size = new Size(117, 35);
            btnSortStatus.TabIndex = 12;
            btnSortStatus.Text = "По статусу";
            btnSortStatus.UseVisualStyleBackColor = true;
            btnSortStatus.Click += btnSortStatus_Click;
            // 
            // labelSortBy
            // 
            labelSortBy.AutoSize = true;
            labelSortBy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSortBy.ForeColor = Color.FromArgb(52, 73, 94);
            labelSortBy.Location = new Point(14, 390);
            labelSortBy.Margin = new Padding(4, 0, 4, 0);
            labelSortBy.Name = "labelSortBy";
            labelSortBy.Size = new Size(76, 15);
            labelSortBy.TabIndex = 13;
            labelSortBy.Text = "Сортування:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(728, 673);
            Controls.Add(labelSortBy);
            Controls.Add(btnSortStatus);
            Controls.Add(btnSortPriority);
            Controls.Add(btnSortDate);
            Controls.Add(btnSortTitle);
            Controls.Add(btnUpcomingTasks);
            Controls.Add(label7);
            Controls.Add(comboBoxCategoryFilter);
            Controls.Add(groupBoxTaskDetails);
            Controls.Add(btnMarkCompleted);
            Controls.Add(btnDeleteTask);
            Controls.Add(btnEditTask);
            Controls.Add(btnAddTask);
            Controls.Add(listViewTasks);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Планування завдань";
            Load += MainForm_Load;
            groupBoxTaskDetails.ResumeLayout(false);
            groupBoxTaskDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listViewTasks;
        private System.Windows.Forms.ColumnHeader columnHeaderId;
        private System.Windows.Forms.ColumnHeader columnHeaderTitle;
        private System.Windows.Forms.ColumnHeader columnHeaderDueDate;
        private System.Windows.Forms.ColumnHeader columnHeaderPriority;
        private System.Windows.Forms.ColumnHeader columnHeaderCategory;
        private System.Windows.Forms.ColumnHeader columnHeaderCompleted;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnEditTask;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnMarkCompleted;
        private System.Windows.Forms.GroupBox groupBoxTaskDetails;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelDueDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxCategoryFilter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnUpcomingTasks;
        private System.Windows.Forms.Button btnSortTitle;
        private System.Windows.Forms.Button btnSortDate;
        private System.Windows.Forms.Button btnSortPriority;
        private System.Windows.Forms.Button btnSortStatus;
        private System.Windows.Forms.Label labelSortBy;
    }
}
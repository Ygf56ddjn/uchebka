namespace TaskManager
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

        private void InitializeComponent()
        {
            dgvTasks = new DataGridView();
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            cmbDayOfWeek = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            cmbFilterComplexity = new ComboBox();
            lblFilter = new Label();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDayOfWeek = new Label();
            groupBoxInput = new GroupBox();
            lblAssignedTo = new Label();
            txtAssignedTo = new TextBox();
            groupBoxFilter = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            groupBoxInput.SuspendLayout();
            groupBoxFilter.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.BackgroundColor = Color.White;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Location = new Point(12, 180);
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowTemplate.Height = 35;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(982, 420);
            dgvTasks.TabIndex = 0;
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(120, 35);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Введите название задачи";
            txtTitle.Size = new Size(320, 29);
            txtTitle.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 12F);
            txtDescription.Location = new Point(120, 75);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Введите описание";
            txtDescription.Size = new Size(380, 29);
            txtDescription.TabIndex = 2;
            // 
            // cmbDayOfWeek
            // 
            cmbDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDayOfWeek.Font = new Font("Segoe UI", 12F);
            cmbDayOfWeek.FormattingEnabled = true;
            cmbDayOfWeek.Items.AddRange(new object[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" });
            cmbDayOfWeek.Location = new Point(120, 112);
            cmbDayOfWeek.Name = "cmbDayOfWeek";
            cmbDayOfWeek.Size = new Size(150, 29);
            cmbDayOfWeek.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gainsboro;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(640, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Gainsboro;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 11F);
            btnEdit.Location = new Point(640, 80);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 35);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Gainsboro;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11F);
            btnDelete.Location = new Point(640, 125);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 35);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Gainsboro;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F);
            btnRefresh.Location = new Point(15, 73);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbFilterComplexity
            // 
            cmbFilterComplexity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterComplexity.Font = new Font("Segoe UI", 11F);
            cmbFilterComplexity.FormattingEnabled = true;
            cmbFilterComplexity.Items.AddRange(new object[] { "Все", "1", "2", "3", "4", "5" });
            cmbFilterComplexity.Location = new Point(140, 31);
            cmbFilterComplexity.Name = "cmbFilterComplexity";
            cmbFilterComplexity.Size = new Size(100, 28);
            cmbFilterComplexity.TabIndex = 11;
            cmbFilterComplexity.SelectedIndexChanged += cmbFilterComplexity_SelectedIndexChanged;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 11F);
            lblFilter.Location = new Point(15, 38);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(88, 20);
            lblFilter.TabIndex = 12;
            lblFilter.Text = "Сложность:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F);
            lblTitle.Location = new Point(15, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(81, 21);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "Название:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 12F);
            lblDescription.Location = new Point(15, 78);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(84, 21);
            lblDescription.TabIndex = 14;
            lblDescription.Text = "Описание:";
            // 
            // lblDayOfWeek
            // 
            lblDayOfWeek.AutoSize = true;
            lblDayOfWeek.Font = new Font("Segoe UI", 12F);
            lblDayOfWeek.Location = new Point(15, 115);
            lblDayOfWeek.Name = "lblDayOfWeek";
            lblDayOfWeek.Size = new Size(104, 21);
            lblDayOfWeek.TabIndex = 3;
            lblDayOfWeek.Text = "День недели:";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(lblTitle);
            groupBoxInput.Controls.Add(txtTitle);
            groupBoxInput.Controls.Add(lblDescription);
            groupBoxInput.Controls.Add(txtDescription);
            groupBoxInput.Controls.Add(lblDayOfWeek);
            groupBoxInput.Controls.Add(cmbDayOfWeek);
            groupBoxInput.Controls.Add(lblAssignedTo);
            groupBoxInput.Controls.Add(txtAssignedTo);
            groupBoxInput.Controls.Add(btnAdd);
            groupBoxInput.Controls.Add(btnEdit);
            groupBoxInput.Controls.Add(btnDelete);
            groupBoxInput.Font = new Font("Segoe UI", 10F);
            groupBoxInput.Location = new Point(12, 12);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(770, 160);
            groupBoxInput.TabIndex = 15;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Добавление / Редактирование задачи";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Font = new Font("Segoe UI", 12F);
            lblAssignedTo.Location = new Point(300, 115);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(89, 21);
            lblAssignedTo.TabIndex = 5;
            lblAssignedTo.Text = "Назначить:";
            // 
            // txtAssignedTo
            // 
            txtAssignedTo.Font = new Font("Segoe UI", 12F);
            txtAssignedTo.Location = new Point(399, 112);
            txtAssignedTo.Name = "txtAssignedTo";
            txtAssignedTo.PlaceholderText = "Кому назначить";
            txtAssignedTo.Size = new Size(200, 29);
            txtAssignedTo.TabIndex = 6;
            // 
            // groupBoxFilter
            // 
            groupBoxFilter.Controls.Add(lblFilter);
            groupBoxFilter.Controls.Add(cmbFilterComplexity);
            groupBoxFilter.Controls.Add(btnRefresh);
            groupBoxFilter.Font = new Font("Segoe UI", 10F);
            groupBoxFilter.Location = new Point(790, 12);
            groupBoxFilter.Name = "groupBoxFilter";
            groupBoxFilter.Size = new Size(260, 160);
            groupBoxFilter.TabIndex = 16;
            groupBoxFilter.TabStop = false;
            groupBoxFilter.Text = "Фильтрация";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 612);
            Controls.Add(groupBoxFilter);
            Controls.Add(groupBoxInput);
            Controls.Add(dgvTasks);
            MinimumSize = new Size(1078, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Менеджер задач";
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxFilter.ResumeLayout(false);
            groupBoxFilter.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.ComboBox cmbDayOfWeek;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbFilterComplexity;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDayOfWeek;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.GroupBox groupBoxFilter;
        private System.Windows.Forms.Label lblAssignedTo;
        private System.Windows.Forms.TextBox txtAssignedTo;
    }
}
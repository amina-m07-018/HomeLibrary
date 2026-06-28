namespace Практика___Домашняя_библиотека
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            kkjjk = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            cmbFilter = new ComboBox();
            dataGridView1 = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colGenre = new DataGridViewTextBoxColumn();
            colYear = new DataGridViewTextBoxColumn();
            colRead = new DataGridViewCheckBoxColumn();
            groupBox1 = new GroupBox();
            chkRead = new CheckBox();
            txtYear = new TextBox();
            cmbGenre = new ComboBox();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label222 = new Label();
            label111 = new Label();
            labei = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            lblCount = new Label();
            label4 = new Label();
            lblReadCount = new Label();
            lblUnreadCount = new Label();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // kkjjk
            // 
            kkjjk.AutoSize = true;
            kkjjk.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            kkjjk.Location = new Point(59, 74);
            kkjjk.Name = "kkjjk";
            kkjjk.Size = new Size(87, 30);
            kkjjk.TabIndex = 0;
            kkjjk.Text = "Поиск:";
            kkjjk.Click += kkjjk_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.LightSteelBlue;
            txtSearch.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            txtSearch.ForeColor = Color.Black;
            txtSearch.Location = new Point(156, 73);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(343, 32);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Введите название или автора";
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            label1.Location = new Point(639, 74);
            label1.Name = "label1";
            label1.Size = new Size(99, 30);
            label1.TabIndex = 2;
            label1.Text = "Фильтр:";
            // 
            // cmbFilter
            // 
            cmbFilter.BackColor = Color.LightSteelBlue;
            cmbFilter.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(744, 71);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(315, 33);
            cmbFilter.TabIndex = 3;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.LightSteelBlue;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colTitle, colAuthor, colGenre, colYear, colRead });
            dataGridView1.Location = new Point(39, 120);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1269, 354);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colID
            // 
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Название";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            // 
            // colAuthor
            // 
            colAuthor.HeaderText = "Автор";
            colAuthor.MinimumWidth = 6;
            colAuthor.Name = "colAuthor";
            // 
            // colGenre
            // 
            colGenre.HeaderText = "Жанр";
            colGenre.MinimumWidth = 6;
            colGenre.Name = "colGenre";
            // 
            // colYear
            // 
            colYear.HeaderText = "Год";
            colYear.MinimumWidth = 6;
            colYear.Name = "colYear";
            // 
            // colRead
            // 
            colRead.HeaderText = "Прочитано";
            colRead.MinimumWidth = 6;
            colRead.Name = "colRead";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightSteelBlue;
            groupBox1.Controls.Add(chkRead);
            groupBox1.Controls.Add(txtYear);
            groupBox1.Controls.Add(cmbGenre);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label222);
            groupBox1.Controls.Add(label111);
            groupBox1.Controls.Add(labei);
            groupBox1.Font = new Font("Segoe UI", 11.8F, FontStyle.Bold);
            groupBox1.Location = new Point(34, 504);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(486, 242);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Данные книги";
            // 
            // chkRead
            // 
            chkRead.AutoSize = true;
            chkRead.BackColor = Color.BlanchedAlmond;
            chkRead.Location = new Point(167, 192);
            chkRead.Name = "chkRead";
            chkRead.Size = new Size(61, 32);
            chkRead.TabIndex = 9;
            chkRead.Text = "Да";
            chkRead.UseVisualStyleBackColor = false;
            // 
            // txtYear
            // 
            txtYear.BackColor = Color.BlanchedAlmond;
            txtYear.Location = new Point(167, 154);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(298, 34);
            txtYear.TabIndex = 8;
            // 
            // cmbGenre
            // 
            cmbGenre.BackColor = Color.BlanchedAlmond;
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(167, 115);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(298, 36);
            cmbGenre.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = Color.BlanchedAlmond;
            txtAuthor.Location = new Point(167, 76);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(298, 34);
            txtAuthor.TabIndex = 6;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.BlanchedAlmond;
            txtTitle.Location = new Point(167, 35);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(298, 34);
            txtTitle.TabIndex = 5;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 192);
            label3.Name = "label3";
            label3.Size = new Size(125, 28);
            label3.TabIndex = 4;
            label3.Text = "Прочитано:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 152);
            label2.Name = "label2";
            label2.Size = new Size(137, 28);
            label2.TabIndex = 3;
            label2.Text = "Год издания:";
            // 
            // label222
            // 
            label222.AutoSize = true;
            label222.Location = new Point(22, 118);
            label222.Name = "label222";
            label222.Size = new Size(72, 28);
            label222.TabIndex = 2;
            label222.Text = "Жанр:";
            // 
            // label111
            // 
            label111.AutoSize = true;
            label111.Location = new Point(22, 79);
            label111.Name = "label111";
            label111.Size = new Size(76, 28);
            label111.TabIndex = 1;
            label111.Text = "Автор:";
            // 
            // labei
            // 
            labei.AutoSize = true;
            labei.Location = new Point(22, 38);
            labei.Name = "labei";
            labei.Size = new Size(112, 28);
            labei.TabIndex = 0;
            labei.Text = "Название:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightSteelBlue;
            btnAdd.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            btnAdd.Location = new Point(538, 504);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(186, 74);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightSteelBlue;
            btnDelete.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            btnDelete.Location = new Point(740, 504);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(186, 74);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.LightSteelBlue;
            btnEdit.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            btnEdit.Location = new Point(940, 504);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(186, 74);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LightSteelBlue;
            btnSave.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            btnSave.Location = new Point(1144, 504);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(159, 74);
            btnSave.TabIndex = 9;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            lblCount.Location = new Point(38, 58);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(151, 30);
            lblCount.TabIndex = 10;
            lblCount.Text = "Всего книг: 0";
            lblCount.Click += lblCount_Click;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(1326, 60);
            label4.TabIndex = 11;
            label4.Text = "📚 Домашняя библиотека";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblReadCount
            // 
            lblReadCount.AutoSize = true;
            lblReadCount.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            lblReadCount.Location = new Point(254, 58);
            lblReadCount.Name = "lblReadCount";
            lblReadCount.Size = new Size(157, 30);
            lblReadCount.TabIndex = 12;
            lblReadCount.Text = "Прочитано: 0";
            // 
            // lblUnreadCount
            // 
            lblUnreadCount.AutoSize = true;
            lblUnreadCount.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
            lblUnreadCount.Location = new Point(466, 58);
            lblUnreadCount.Name = "lblUnreadCount";
            lblUnreadCount.Size = new Size(194, 30);
            lblUnreadCount.TabIndex = 13;
            lblUnreadCount.Text = "Не прочитано: 0 ";
            lblUnreadCount.Click += label6_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblCount);
            groupBox2.Controls.Add(lblUnreadCount);
            groupBox2.Controls.Add(lblReadCount);
            groupBox2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            groupBox2.Location = new Point(548, 621);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(709, 125);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Статистика";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BlanchedAlmond;
            ClientSize = new Size(1326, 769);
            Controls.Add(groupBox2);
            Controls.Add(label4);
            Controls.Add(btnSave);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(cmbFilter);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(kkjjk);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Домашняя библиотека";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label kkjjk;
        private TextBox txtSearch;
        private Label label1;
        private ComboBox cmbFilter;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colGenre;
        private DataGridViewTextBoxColumn colYear;
        private DataGridViewCheckBoxColumn colRead;
        private GroupBox groupBox1;
        private Label label111;
        private Label labei;
        private Label label2;
        private Label label222;
        private TextBox txtYear;
        private ComboBox cmbGenre;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private Label label3;
        private CheckBox chkRead;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnSave;
        private Label lblCount;
        private Label label4;
        private Label lblReadCount;
        private Label lblUnreadCount;
        private GroupBox groupBox2;
    }
}

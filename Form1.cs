using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace Практика___Домашняя_библиотека
{
    public struct Book
    {
        public int ID;
        public string Title;
        public string Author;
        public string Genre;
        public int Year;
        public bool IsRead;
    }
    public partial class Form1 : Form
    {

        List<Book> books = new List<Book>();

        int nextId = 1;

        string filePath = "books.txt";

        int selectedIndex = -1;

        public Form1()
        {
            InitializeComponent();

            txtSearch.Text = "Введите название или автора";
            txtSearch.ForeColor = Color.Gray;

            this.FormClosing += Form1_FormClosing;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Введите название или автора")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if
                (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Введите название или автора";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void Form1_FormClosing(object sender,
    FormClosingEventArgs e)
        {
            SaveBooks();
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();

            foreach (Book b in books)
            {
                dataGridView1.Rows.Add(
                    b.ID,
                    b.Title,
                    b.Author,
                    b.Genre,
                    b.Year,
                    b.IsRead
                );
            }

            lblCount.Text = "Всего книг: " + books.Count;

            int readCount = books.Count(b => b.IsRead);
            int unreadCount = books.Count(b => !b.IsRead);

            lblReadCount.Text = "Прочитано: " + readCount;
            lblUnreadCount.Text = "Не прочитано: " + unreadCount;
        }
        private void SaveBooks()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (Book b in books)
                {
                    sw.WriteLine(
                        $"{b.ID};{b.Title};{b.Author};{b.Genre};{b.Year};{b.IsRead}"
                    );
                }
            }
        }
        private void LoadBooks()
        {
            if (!File.Exists(filePath))
                return;

            books.Clear();

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(';');

                Book book = new Book();

                book.ID = int.Parse(parts[0]);
                book.Title = parts[1];
                book.Author = parts[2];
                book.Genre = parts[3];
                book.Year = int.Parse(parts[4]);
                book.IsRead = bool.Parse(parts[5]);

                books.Add(book);
            }

            if (books.Count > 0)
            {
                nextId = books.Max(b => b.ID) + 1;
            }

            RefreshGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Font = new Font("Segoe UI", 12);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);


            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbGenre.Items.Add("Роман");
            cmbGenre.Items.Add("Фантастика");
            cmbGenre.Items.Add("Детектив");
            cmbGenre.Items.Add("Классика");
            cmbGenre.Items.Add("Фэнтези");
            cmbGenre.Items.Add("Сказка");
            cmbGenre.Items.Add("Научная литература");

            cmbFilter.Items.Add("Все книги");
            cmbFilter.Items.Add("Прочитанные");
            cmbFilter.Items.Add("Не прочитанные");

            cmbFilter.SelectedIndex = 0;

            btnSave.Enabled = false;

            LoadBooks();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" ||
                txtAuthor.Text == "" ||
                cmbGenre.Text == "" ||
                txtYear.Text == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            Book book = new Book();

            book.ID = nextId++;
            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.Genre = cmbGenre.Text;

            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Введите корректный год!");
                return;
            }
            book.Year = year;

            book.IsRead = chkRead.Checked;

            books.Add(book);

            RefreshGrid();

            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            cmbGenre.SelectedIndex = -1;
            chkRead.Checked = false;

            MessageBox.Show("Книга успешно добавлена!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Удалить выбранную книгу?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int index = dataGridView1.CurrentRow.Index;

                    if (index >= 0 && index < books.Count)
                    {
                        books.RemoveAt(index);
                        RefreshGrid();
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedIndex = e.RowIndex;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0)
            {
                MessageBox.Show("Выберите книгу!");
                return;
            }

            Book book = books[selectedIndex];

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            cmbGenre.Text = book.Genre;
            txtYear.Text = book.Year.ToString();
            chkRead.Checked = book.IsRead;

            btnSave.Enabled = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            dataGridView1.Rows.Clear();

            foreach (Book b in books)
            {
                if (b.Title.ToLower().Contains(search)
                    || b.Author.ToLower().Contains(search))
                {
                    dataGridView1.Rows.Add(
                        b.ID,
                        b.Title,
                        b.Author,
                        b.Genre,
                        b.Year,
                        b.IsRead
                    );
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0)
            {
                MessageBox.Show("Выберите книгу!");
                return;
            }

            Book book = books[selectedIndex];

            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.Genre = cmbGenre.Text;

            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Введите корректный год!");
                return;
            }

            book.Year = year;
            book.IsRead = chkRead.Checked;

            books[selectedIndex] = book;

            RefreshGrid();

            SaveBooks();

            MessageBox.Show("Данные сохранены!");

            selectedIndex = -1;

            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            cmbGenre.SelectedIndex = -1;
            chkRead.Checked = false;

            btnSave.Enabled = false;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            foreach (Book b in books)
            {
                bool show = false;

                if (cmbFilter.Text == "Все книги")
                    show = true;

                if (cmbFilter.Text == "Прочитанные" && b.IsRead)
                    show = true;

                if (cmbFilter.Text == "Не прочитанные" && !b.IsRead)
                    show = true;

                if (show)
                {
                    dataGridView1.Rows.Add(
                        b.ID,
                        b.Title,
                        b.Author,
                        b.Genre,
                        b.Year,
                        b.IsRead
                    );
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void lblCount_Click(object sender, EventArgs e)
        {

        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void kkjjk_Click(object sender, EventArgs e)
        {

        }
    }
}

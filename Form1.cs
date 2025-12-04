using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace VPproject_3
{
    public partial class Form1 : Form
    {
        public class Book
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public string Genre { get; set; }

            public Book(int id, string title, string author, string isbn, string genre)
            {
                Id = id;
                Title = title;
                Author = author;
                ISBN = isbn;
                Genre = genre;
            }
        }

        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LibraryDB.mdf;Integrated Security=True";
        BindingList<Book> books = new BindingList<Book>();
        Book selectedBook = null;

        public Form1()
        {
            InitializeComponent();
            LoadBooksFromDatabase();
            SetupGrid();
        }

        void LoadBooksFromDatabase()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM [Table]", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new Book(
                        (int)reader["Id"],
                        reader["Title"].ToString(),
                        reader["Author"].ToString(),
                        reader["ISBN"].ToString(),
                        reader["Genre"].ToString()
                    ));
                }
            }

            if (books.Count == 0)
            {
                books.Add(new Book(1, "The Great Gatsby", "F. Scott Fitzgerald", "978-0-7432-7356-5", "Classic Fiction"));
                books.Add(new Book(2, "1984", "George Orwell", "978-0-452-28423-4", "Dystopian"));
                books.Add(new Book(3, "To Kill a Mockingbird", "Harper Lee", "978-0-06-112008-4", "Classic Fiction"));
                books.Add(new Book(4, "Harry Potter and the Sorcerer's Stone", "J.K. Rowling", "978-0-439-70818-8", "Fantasy"));
                books.Add(new Book(5, "The Hobbit", "J.R.R. Tolkien", "978-0-547-92822-7", "Fantasy"));
                SaveAllBooksToDatabase();
            }
        }

        void SetupGrid()
        {
            dataGrid.DataSource = books;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.SelectionChanged += dataGrid_SelectionChanged;
        }

        void SaveAllBooksToDatabase()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand clear = new SqlCommand("DELETE FROM [Table]", conn);
                clear.ExecuteNonQuery();

                foreach (Book book in books)
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO [Table] (Id, Title, Author, ISBN, Genre) VALUES (@id, @title, @author, @isbn, @genre)", conn);
                    cmd.Parameters.AddWithValue("@id", book.Id);
                    cmd.Parameters.AddWithValue("@title", book.Title);
                    cmd.Parameters.AddWithValue("@author", book.Author);
                    cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                    cmd.Parameters.AddWithValue("@genre", book.Genre);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TxtBoxTtl.Text == "" || TxtBoxAthr.Text == "" || TxtBoxISBN.Text == "" || TxtBoxGenre.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            int newId = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
            books.Add(new Book(newId, TxtBoxTtl.Text, TxtBoxAthr.Text, TxtBoxISBN.Text, TxtBoxGenre.Text));

            SaveAllBooksToDatabase();
            MessageBox.Show("Book added!");

            TxtBoxTtl.Text = "";
            TxtBoxAthr.Text = "";
            TxtBoxISBN.Text = "";
            TxtBoxGenre.Text = "";
        }

        private void btnUpdt_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Select a book first!");
                return;
            }

            if (TxtBoxTtl.Text == "" || TxtBoxAthr.Text == "" || TxtBoxISBN.Text == "" || TxtBoxGenre.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            selectedBook.Title = TxtBoxTtl.Text;
            selectedBook.Author = TxtBoxAthr.Text;
            selectedBook.ISBN = TxtBoxISBN.Text;
            selectedBook.Genre = TxtBoxGenre.Text;

            SaveAllBooksToDatabase();
            dataGrid.Refresh();
            MessageBox.Show("Book updated!");

            TxtBoxTtl.Text = "";
            TxtBoxAthr.Text = "";
            TxtBoxISBN.Text = "";
            TxtBoxGenre.Text = "";
            selectedBook = null;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Select a book first!");
                return;
            }

            if (MessageBox.Show("Delete this book?", "Are you sure?", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                books.Remove(selectedBook);
                SaveAllBooksToDatabase();
                MessageBox.Show("Book deleted!");

                TxtBoxTtl.Text = "";
                TxtBoxAthr.Text = "";
                TxtBoxISBN.Text = "";
                TxtBoxGenre.Text = "";
                selectedBook = null;
            }
        }

        private void btnClr_Click(object sender, EventArgs e)
        {
            TxtBoxTtl.Text = "";
            TxtBoxAthr.Text = "";
            TxtBoxISBN.Text = "";
            TxtBoxGenre.Text = "";
            txtBoxSrch.Text = "";
            selectedBook = null;
        }

        private void btnSrch_Click(object sender, EventArgs e)
        {
            if (txtBoxSrch.Text == "")
            {
                dataGrid.DataSource = books;
                return;
            }

            string search = txtBoxSrch.Text;
            var results = books.Where(b => b.Title.Contains(search) || b.Author.Contains(search) || b.ISBN.Contains(search) || b.Genre.Contains(search)).ToList();
            dataGrid.DataSource = results;

            if (results.Count == 0)
            {
                MessageBox.Show("No books found!");
            }
        }

        private void dataGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGrid.SelectedRows.Count > 0)
            {
                selectedBook = (Book)dataGrid.SelectedRows[0].DataBoundItem;
                TxtBoxTtl.Text = selectedBook.Title;
                TxtBoxAthr.Text = selectedBook.Author;
                TxtBoxISBN.Text = selectedBook.ISBN;
                TxtBoxGenre.Text = selectedBook.Genre;
            }
        }
    }
}
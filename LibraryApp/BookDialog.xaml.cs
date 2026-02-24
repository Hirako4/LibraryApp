using LibraryApp.Data;
using LibraryApp.Models;
using System;
using System.Linq;
using System.Windows;

namespace LibraryApp
{
    public partial class BookDialog : Window
    {
        private readonly LibraryContext _context;
        private readonly Book _bookToEdit;

        public BookDialog(LibraryContext context, Book? book)
        {
            InitializeComponent();
            _context = context;
            _bookToEdit = book;

            CmbAuthors.ItemsSource = _context.Authors.ToList();
            CmbAuthors.DisplayMemberPath = "LastName";
            CmbAuthors.SelectedValuePath = "Id";

            CmbGenres.ItemsSource = _context.Genres.ToList();
            CmbGenres.DisplayMemberPath = "Name";
            CmbGenres.SelectedValuePath = "Id";

            if (_bookToEdit != null)
            {
                Title = "Редактирование книги";
                TxtTitle.Text = _bookToEdit.Title;
                TxtYear.Text = _bookToEdit.PublishYear.ToString();
                TxtISBN.Text = _bookToEdit.ISBN;
                TxtQty.Text = _bookToEdit.QuantityInStock.ToString();
                CmbAuthors.SelectedValue = _bookToEdit.AuthorId;
                CmbGenres.SelectedValue = _bookToEdit.GenreId;
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtTitle.Text))
                {
                    MessageBox.Show("Введите название книги.");
                    return;
                }

                if (CmbAuthors.SelectedValue == null || CmbGenres.SelectedValue == null)
                {
                    MessageBox.Show("Выберите автора и жанр.");
                    return;
                }

                if (_bookToEdit == null)
                {
                    var newBook = new Book
                    {
                        Title = TxtTitle.Text,
                        PublishYear = int.Parse(TxtYear.Text),
                        ISBN = TxtISBN.Text,
                        QuantityInStock = int.Parse(TxtQty.Text),
                        AuthorId = (int)CmbAuthors.SelectedValue,
                        GenreId = (int)CmbGenres.SelectedValue
                    };
                    _context.Books.Add(newBook);
                }
                else
                {
                    _bookToEdit.Title = TxtTitle.Text;
                    _bookToEdit.PublishYear = int.Parse(TxtYear.Text);
                    _bookToEdit.ISBN = TxtISBN.Text;
                    _bookToEdit.QuantityInStock = int.Parse(TxtQty.Text);
                    _bookToEdit.AuthorId = (int)CmbAuthors.SelectedValue;
                    _bookToEdit.GenreId = (int)CmbGenres.SelectedValue;
                }

                _context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
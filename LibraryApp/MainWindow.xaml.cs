using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context;
        private List<Book> _allBooks;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadComboBoxes();
        }

        private void LoadData()
        {
            _allBooks = _context.Books
                                .Include(b => b.Author)
                                .Include(b => b.Genre)
                                .ToList();
            DgBooks.ItemsSource = _allBooks;
        }

        private void LoadComboBoxes()
        {
            var authors = _context.Authors.ToList();
            var genres = _context.Genres.ToList();

            CmbAuthors.ItemsSource = authors;
            CmbAuthors.DisplayMemberPath = "LastName";
            CmbAuthors.SelectedValuePath = "Id";
            CmbAuthors.SelectedIndex = -1;

            CmbGenres.ItemsSource = genres;
            CmbGenres.DisplayMemberPath = "Name";
            CmbGenres.SelectedValuePath = "Id";
            CmbGenres.SelectedIndex = -1;
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            var selectedAuthorId = CmbAuthors.SelectedValue as int?;
            var selectedGenreId = CmbGenres.SelectedValue as int?;

            var query = _context.Books.Include(b => b.Author).Include(b => b.Genre).AsQueryable();

            if (selectedAuthorId.HasValue)
                query = query.Where(b => b.AuthorId == selectedAuthorId.Value);

            if (selectedGenreId.HasValue)
                query = query.Where(b => b.GenreId == selectedGenreId.Value);

            DgBooks.ItemsSource = query.ToList();
        }

        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            CmbAuthors.SelectedIndex = -1;
            CmbGenres.SelectedIndex = -1;
            LoadData();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new BookDialog(_context, null);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
                LoadComboBoxes();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is Book selectedBook)
            {
                var dialog = new BookDialog(_context, selectedBook);
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования.");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is Book selectedBook)
            {
                var result = MessageBox.Show($"Удалить книгу \"{selectedBook.Title}\"?",
                                             "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(selectedBook);
                    _context.SaveChanges();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления.");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using RK02.Models;

namespace RK02
{
    public partial class MoviesWindow : Window
    {
        private FakeDatabase _db;
        private User _currentUser;
        private List<Movie> _allMovies;
        private List<Movie> _filteredMovies;

        public MoviesWindow(User user)
        {
            InitializeComponent();
            _db = FakeDatabase.GetContext();
            _currentUser = user;
            _allMovies = _db.Movies?.ToList() ?? new List<Movie>();
            _filteredMovies = new List<Movie>(_allMovies);

            InitializeUI();
            
            // Используем событие Loaded для гарантии, что все элементы XAML инициализированы
            this.Loaded += MoviesWindow_Loaded;
        }

        private void MoviesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMovies();
        }

        private void InitializeUI()
        {
            if (_currentUser == null)
            {
                UserInfoTextBlock.Text = "Гость";
                FilterPanel.Visibility = Visibility.Collapsed;
                AdminPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                UserInfoTextBlock.Text = _currentUser.FullName;
                FilterPanel.Visibility = Visibility.Visible;

                bool isAdmin = _currentUser.Role != null && _currentUser.Role.Name == "Admin";
                if (isAdmin)
                {
                    AdminPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    AdminPanel.Visibility = Visibility.Collapsed;
                }

                GenreComboBox.Items.Clear();
                GenreComboBox.Items.Add(new ComboBoxItem { Content = "Все жанры", IsSelected = true });
                if (_db.Genres != null)
                {
                    foreach (var genre in _db.Genres)
                    {
                        GenreComboBox.Items.Add(new ComboBoxItem { Content = genre.Name, Tag = genre });
                    }
                }
            }

        }

        private void LoadMovies()
        {
            if (MoviesDataGrid != null)
            {
                MoviesDataGrid.ItemsSource = null;
                MoviesDataGrid.ItemsSource = _filteredMovies;
            }
        }

        private void ApplyFilters()
        {
            if (_currentUser == null)
            {
                _filteredMovies = _allMovies != null ? new List<Movie>(_allMovies) : new List<Movie>();
            }
            else
            {
                if (_allMovies == null)
                {
                    _filteredMovies = new List<Movie>();
                    LoadMovies();
                    return;
                }

                string searchText = SearchTextBox?.Text?.ToLower() ?? "";
                var filtered = _allMovies.Where(m =>
                    string.IsNullOrEmpty(searchText) ||
                    m.Title.ToLower().Contains(searchText) ||
                    m.Genre?.Name.ToLower().Contains(searchText) == true
                ).ToList();

                if (GenreComboBox?.SelectedItem is ComboBoxItem selectedGenre && selectedGenre.Tag != null)
                {
                    var genre = selectedGenre.Tag as Genre;
                    filtered = filtered.Where(m => m.GenreId == genre.Id).ToList();
                }

                if (SortComboBox?.SelectedItem is ComboBoxItem selectedSort)
                {
                    string sortType = selectedSort.Content.ToString();
                    if (sortType == "По рейтингу (возр.)")
                    {
                        filtered = filtered.OrderBy(m => m.Rating).ToList();
                    }
                    else if (sortType == "По рейтингу (убыв.)")
                    {
                        filtered = filtered.OrderByDescending(m => m.Rating).ToList();
                    }
                }

                _filteredMovies = filtered;
            }

            LoadMovies();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void GenreComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddMovieButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddMovieWindow(_db);
            if (dialog.ShowDialog() == true)
            {
                _allMovies = _db.Movies?.ToList() ?? new List<Movie>();
                ApplyFilters();
            }
        }

        private void DeleteMovieButton_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesDataGrid == null)
                return;

            if (MoviesDataGrid.SelectedItem is Movie selectedMovie)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить фильм '{selectedMovie.Title}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _db.Remove(selectedMovie);
                    _db.SaveChanges();
                    _allMovies = _db.Movies?.ToList() ?? new List<Movie>();
                    ApplyFilters();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите фильм для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
    public class RatingToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double rating)
            {
                return rating > 8.9;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}


using System.Linq;
using System.Windows;
using RK02.Models;

namespace RK02
{
    public partial class AddMovieWindow : Window
    {
        private FakeDatabase _db;

        public AddMovieWindow(FakeDatabase db)
        {
            InitializeComponent();
            _db = db;

            GenreComboBox.ItemsSource = _db.Genres;
            if (GenreComboBox.Items.Count > 0)
            {
                GenreComboBox.SelectedIndex = 0;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название фильма.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1900 || year > 2100)
            {
                MessageBox.Show("Пожалуйста, введите корректный год (1900-2100).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GenreComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите жанр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(RatingTextBox.Text.Replace('.', ','), out double rating) || rating < 0 || rating > 10)
            {
                MessageBox.Show("Пожалуйста, введите корректный рейтинг (0-10).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var genre = GenreComboBox.SelectedItem as Genre;
            var newMovie = new Movie
            {
                Title = TitleTextBox.Text.Trim(),
                Year = year,
                GenreId = genre.Id,
                Rating = rating,
                Genre = genre
            };

            _db.Add(newMovie);
            _db.SaveChanges();

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}


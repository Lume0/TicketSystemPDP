using Microsoft.Win32;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using TicketSystem.AdminWpf.Models;

namespace TicketSystem.AdminWpf.Views
{
    public partial class AddEventWindow : Window
    {
        public EventModel EventModel { get; private set; } = new();

        private string _posterPath = "";

        public AddEventWindow()
        {
            InitializeComponent();

            EventDatePicker.SelectedDate = DateTime.Now;
            VenueTypeComboBox.SelectedIndex = 0;
        }

        private void SelectPosterButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите афишу мероприятия"
            };

            if (dialog.ShowDialog() == true)
            {
                _posterPath = dialog.FileName;
                PosterImageTextBox.Text = _posterPath;
                PosterPreviewImage.Source = new BitmapImage(new Uri(_posterPath));
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название мероприятия");
                return;
            }

            if (!decimal.TryParse(
                    PriceTextBox.Text.Replace(".", ","),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out decimal price))
            {
                MessageBox.Show("Некорректная цена");
                return;
            }

            if (!int.TryParse(TotalTicketsTextBox.Text, out int totalTickets))
            {
                MessageBox.Show("Некорректное количество билетов");
                return;
            }

            string posterFileName = "";

            if (!string.IsNullOrWhiteSpace(_posterPath))
            {
                string projectRoot = System.IO.Path.GetFullPath(
                    System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        @"..\..\..\..\TicketSystem.Web"));

                string postersFolder = System.IO.Path.Combine(
                    projectRoot,
                    "wwwroot",
                    "images",
                    "posters");

                System.IO.Directory.CreateDirectory(postersFolder);

                posterFileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(_posterPath);

                string destinationPath = System.IO.Path.Combine(postersFolder, posterFileName);

                System.IO.File.Copy(_posterPath, destinationPath, true);
            }

            string venueType = ((ComboBoxItem)VenueTypeComboBox.SelectedItem)?.Content?.ToString() ?? "";

            EventModel = new EventModel
            {
                Title = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                EventDate = EventDatePicker.SelectedDate ?? DateTime.Now,
                Place = venueType,
                VenueType = venueType,
                TicketPrice = price,
                TotalTickets = totalTickets,
                PosterImage = string.IsNullOrWhiteSpace(posterFileName)
                    ? null
                    : "/images/posters/" + posterFileName
            };

            DialogResult = true;
            Close();
        }
    }
}
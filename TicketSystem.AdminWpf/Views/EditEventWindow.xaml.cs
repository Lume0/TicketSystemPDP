using Microsoft.Win32;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using TicketSystem.AdminWpf.Models;

namespace TicketSystem.AdminWpf.Views
{
    public partial class EditEventWindow : Window
    {
        public EventModel EventModel { get; private set; }

        private readonly int _eventId;

        private string _posterPath = "";

        private string? _oldPosterImage;

        public EditEventWindow(EventModel eventModel)
        {
            InitializeComponent();

            _eventId = eventModel.Id;
            _oldPosterImage = eventModel.PosterImage;

            TitleTextBox.Text = eventModel.Title;
            DescriptionTextBox.Text = eventModel.Description;
            EventDatePicker.SelectedDate = eventModel.EventDate;
            PriceTextBox.Text = eventModel.TicketPrice.ToString();
            TotalTicketsTextBox.Text = eventModel.TotalTickets.ToString();
            PosterImageTextBox.Text = eventModel.PosterImage ?? "";

            string savedVenue = !string.IsNullOrWhiteSpace(eventModel.VenueType)
                ? eventModel.VenueType
                : eventModel.Place;

            VenueTypeComboBox.SelectedItem = VenueTypeComboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == savedVenue);

            if (VenueTypeComboBox.SelectedItem == null)
            {
                VenueTypeComboBox.SelectedIndex = 0;
            }

            if (!string.IsNullOrWhiteSpace(eventModel.PosterImage))
            {
                try
                {
                    string projectRoot = System.IO.Path.GetFullPath(
                        System.IO.Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            @"..\..\..\..\TicketSystem.Web"));

                    string imagePath = System.IO.Path.Combine(
                        projectRoot,
                        "wwwroot",
                        eventModel.PosterImage.TrimStart('/').Replace("/", "\\"));

                    if (System.IO.File.Exists(imagePath))
                    {
                        PosterPreviewImage.Source = new BitmapImage(new Uri(imagePath));
                    }
                }
                catch
                {
                }
            }

            EventModel = eventModel;
        }

        private void SelectPosterButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите новую афишу мероприятия"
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

            string? posterImage = _oldPosterImage;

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

                string posterFileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(_posterPath);

                string destinationPath = System.IO.Path.Combine(postersFolder, posterFileName);

                System.IO.File.Copy(_posterPath, destinationPath, true);

                posterImage = "/images/posters/" + posterFileName;
            }

            string venueType = ((ComboBoxItem)VenueTypeComboBox.SelectedItem)?.Content?.ToString() ?? "";

            EventModel = new EventModel
            {
                Id = _eventId,
                Title = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                EventDate = EventDatePicker.SelectedDate ?? DateTime.Now,
                Place = venueType,
                VenueType = venueType,
                TicketPrice = price,
                TotalTickets = totalTickets,
                PosterImage = posterImage
            };

            DialogResult = true;
            Close();
        }
    }
}
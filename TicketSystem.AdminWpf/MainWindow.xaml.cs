using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TicketSystem.AdminWpf.Models;
using TicketSystem.AdminWpf.Services;
using TicketSystem.AdminWpf.Views;

namespace TicketSystem.AdminWpf
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;

        private List<EventModel> _events = new();

        private List<OrderModel> _orders = new();

        private List<EventSeatModel> _seats = new();

        private readonly List<int> _selectedSeatIds = new();

        public MainWindow()
        {
            InitializeComponent();

            _apiService = new ApiService();

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDashboard();
            await LoadEvents();
            await LoadOrders();

            StatusFilterComboBox.SelectedIndex = 0;
        }

        private async Task LoadDashboard()
        {
            var dashboard = await _apiService.GetDashboard();

            EventsCountText.Text = dashboard.EventsCount.ToString();
            OrdersCountText.Text = dashboard.OrdersCount.ToString();
            RevenueText.Text = $"{dashboard.TotalRevenue} ₽";
        }

        private async Task LoadEvents()
        {
            _events = await _apiService.GetEvents();

            EventsDataGrid.ItemsSource = _events;

            var concertEvents = _events
                .Where(e => e.VenueType == "Концертный зал")
                .ToList();

            SeatEventsComboBox.ItemsSource = concertEvents;

            if (concertEvents.Count > 0 && SeatEventsComboBox.SelectedItem == null)
            {
                SeatEventsComboBox.SelectedIndex = 0;
            }
        }

        private async Task LoadOrders()
        {
            _orders = await _apiService.GetOrders();

            OrdersDataGrid.ItemsSource = _orders;
        }

        private async Task LoadSeats()
        {
            if (SeatEventsComboBox.SelectedItem is not EventModel selectedEvent)
                return;

            _selectedSeatIds.Clear();

            _seats = await _apiService.GetSeatsByEvent(selectedEvent.Id);

            DrawSeatMap();
        }

        private void DrawSeatMap()
        {
            SeatMapPanel.Children.Clear();

            var rows = _seats
                .GroupBy(s => s.RowNumber)
                .OrderBy(g => g.Key)
                .ToList();

            foreach (var row in rows)
            {
                StackPanel rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 4, 0, 4)
                };

                Button rowButton = new Button
                {
                    Content = $"Ряд {row.Key}",
                    Width = 70,
                    Height = 30,
                    Margin = new Thickness(0, 0, 10, 0),
                    Tag = row.Key,
                    Background = new SolidColorBrush(Color.FromRgb(214, 203, 195)),
                    Foreground = new SolidColorBrush(Color.FromRgb(0, 50, 60)),
                    FontWeight = FontWeights.Bold
                };

                rowButton.Click += RowButton_Click;

                rowPanel.Children.Add(rowButton);

                foreach (var seat in row.OrderBy(s => s.SeatNumber))
                {
                    Button seatButton = new Button
                    {
                        Content = seat.SeatNumber.ToString(),
                        Width = 32,
                        Height = 32,
                        Margin = new Thickness(2),
                        Tag = seat.Id,
                        FontSize = 11,
                        FontWeight = FontWeights.Bold,
                        Background = GetSeatBrush(seat),
                        Foreground = Brushes.White
                    };

                    if (seat.Status == "Продано")
                    {
                        seatButton.IsEnabled = false;
                    }

                    seatButton.Click += SeatButton_Click;

                    rowPanel.Children.Add(seatButton);
                }

                SeatMapPanel.Children.Add(rowPanel);
            }
        }

        private Brush GetSeatBrush(EventSeatModel seat)
        {
            if (_selectedSeatIds.Contains(seat.Id))
                return new SolidColorBrush(Color.FromRgb(115, 22, 55));

            if (seat.Status == "Заблокировано")
                return new SolidColorBrush(Color.FromRgb(153, 153, 153));

            if (seat.Status == "Продано")
                return new SolidColorBrush(Color.FromRgb(17, 17, 17));

            return new SolidColorBrush(Color.FromRgb(0, 50, 60));
        }

        private void SeatButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            int seatId = (int)button.Tag;

            var seat = _seats.FirstOrDefault(s => s.Id == seatId);

            if (seat == null)
                return;

            if (seat.Status == "Продано")
                return;

            if (_selectedSeatIds.Contains(seatId))
                _selectedSeatIds.Remove(seatId);
            else
                _selectedSeatIds.Add(seatId);

            DrawSeatMap();
        }

        private void RowButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            int rowNumber = (int)button.Tag;

            var rowSeats = _seats
                .Where(s => s.RowNumber == rowNumber && s.Status != "Продано")
                .Select(s => s.Id)
                .ToList();

            bool allSelected = rowSeats.All(id => _selectedSeatIds.Contains(id));

            if (allSelected)
            {
                foreach (var id in rowSeats)
                    _selectedSeatIds.Remove(id);
            }
            else
            {
                foreach (var id in rowSeats)
                {
                    if (!_selectedSeatIds.Contains(id))
                        _selectedSeatIds.Add(id);
                }
            }

            DrawSeatMap();
        }

        private async void BlockSelectedSeatsButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSeatIds.Count == 0)
            {
                MessageBox.Show("Выберите места для блокировки");
                return;
            }

            var result = await _apiService.BlockSeats(_selectedSeatIds);

            if (result)
            {
                MessageBox.Show("Выбранные места заблокированы");
                await LoadSeats();
            }
            else
            {
                MessageBox.Show("Ошибка блокировки");
            }
        }

        private async void UnblockSelectedSeatsButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSeatIds.Count == 0)
            {
                MessageBox.Show("Выберите места для разблокировки");
                return;
            }

            var result = await _apiService.UnblockSeats(_selectedSeatIds);

            if (result)
            {
                MessageBox.Show("Выбранные места разблокированы");
                await LoadSeats();
            }
            else
            {
                MessageBox.Show("Ошибка разблокировки");
            }
        }

        private void ClearSeatSelectionButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedSeatIds.Clear();
            DrawSeatMap();
        }

        private async void SeatEventsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadSeats();
        }

        private async void RefreshSeatsButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadSeats();
        }

        private async void RefreshEventsButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadEvents();
            await LoadDashboard();
        }

        private async void RefreshOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadOrders();
            await LoadDashboard();
        }

        private async void AddEventButton_Click(object sender, RoutedEventArgs e)
        {
            AddEventWindow window = new AddEventWindow();

            if (window.ShowDialog() == true)
            {
                var result = await _apiService.AddEvent(window.EventModel);

                if (result)
                {
                    MessageBox.Show("Мероприятие добавлено");

                    await LoadEvents();
                    await LoadDashboard();
                }
                else
                {
                    MessageBox.Show("Ошибка добавления");
                }
            }
        }

        private async void EditEventButton_Click(object sender, RoutedEventArgs e)
        {
            if (EventsDataGrid.SelectedItem is not EventModel selectedEvent)
            {
                MessageBox.Show("Выберите мероприятие");
                return;
            }

            EditEventWindow window = new EditEventWindow(selectedEvent);

            if (window.ShowDialog() == true)
            {
                var result = await _apiService.UpdateEvent(window.EventModel);

                if (result)
                {
                    MessageBox.Show("Изменения сохранены");

                    await LoadEvents();
                    await LoadSeats();
                }
                else
                {
                    MessageBox.Show("Ошибка редактирования");
                }
            }
        }

        private async void DeleteEventButton_Click(object sender, RoutedEventArgs e)
        {
            if (EventsDataGrid.SelectedItem is not EventModel selectedEvent)
            {
                MessageBox.Show("Выберите мероприятие");
                return;
            }

            var confirm = MessageBox.Show(
                "Удалить мероприятие?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (confirm != MessageBoxResult.Yes)
                return;

            var result = await _apiService.DeleteEvent(selectedEvent.Id);

            if (result)
            {
                MessageBox.Show("Удалено");

                await LoadEvents();
                await LoadDashboard();
            }
            else
            {
                MessageBox.Show("Ошибка удаления");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var search = SearchTextBox.Text.ToLower();

            var filtered = _events
                .Where(e => e.Title.ToLower().Contains(search))
                .ToList();

            EventsDataGrid.ItemsSource = filtered;
        }

        private void FilterOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusFilterComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            var status = selectedItem.Content?.ToString();

            if (status == "Все")
            {
                OrdersDataGrid.ItemsSource = _orders;
                return;
            }

            var filtered = _orders
                .Where(o => o.Status == status)
                .ToList();

            OrdersDataGrid.ItemsSource = filtered;
        }
    }
}
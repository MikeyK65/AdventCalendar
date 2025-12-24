using System;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;
using Plugin.Maui.Audio;

namespace MKAdvent
{
    public partial class MainPage : ContentPage
    {
        const int TotalDays = 24; // Set to 25 for 25 doors
        const int Columns = 6;
        const int Rows = 4;
        List<Button> doorButtons = new();
        
        // Audio player for sound effects
        private readonly IAudioManager? _audioManager;

        public MainPage()
        {
            InitializeComponent();
            _audioManager = AudioManager.Current;
            BuildCalendarGrid();
        }

        void BuildCalendarGrid()
        {
            CalendarGrid.RowDefinitions.Clear();
            CalendarGrid.ColumnDefinitions.Clear();
            for (int r = 0; r < Rows; r++)
                CalendarGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int c = 0; c < Columns; c++)
                CalendarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            CalendarGrid.Children.Clear();
            doorButtons.Clear();
            int day = 1;
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (day > TotalDays) break;
                    var btn = new Button
                    {
                        Text = day.ToString(),
                        FontSize = 24,
                        BackgroundColor = Colors.Red,
                        TextColor = Colors.White,
                        CornerRadius = 20,
                        Margin = new Thickness(2),
                        AutomationId = $"Door{day}"
                    };
                    btn.Clicked += OnDoorClicked;
                    CalendarGrid.Add(btn, c, r);
                    doorButtons.Add(btn);
                    day++;
                }
            }
            UpdateDoorStates();
        }

        void UpdateDoorStates()
        {
            var today = DateTime.Now.Day;
            for (int i = 0; i < doorButtons.Count; i++)
            {
                int doorDay = i + 1;
                bool unlocked = doorDay <= today;
                doorButtons[i].IsEnabled = unlocked;

                // Keep the box red and the number white.
                // For locked doors show a lighter red background but keep the text white.
                doorButtons[i].BackgroundColor = unlocked ? Colors.Red : Colors.Red.WithAlpha(0.35f);
                doorButtons[i].TextColor = Colors.White;
            }
        }

        async void OnDoorClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                await PlayFestiveAnimation(btn);
                await DisplayAlertAsync($"Day {btn.Text}", "🎄 Surprise! (Content coming soon)", "OK");
            }
        }

        async Task PlayFestiveAnimation(Button btn)
        {
            await btn.ScaleToAsync(1.2, 100, Easing.CubicIn);
            await btn.RotateToAsync(15, 80);
            await btn.RotateToAsync(-15, 80);
            await btn.RotateToAsync(0, 80);
            await btn.ScaleToAsync(1.0, 100, Easing.CubicOut);
            await PlayJingleAsync();
        }

        async Task PlayJingleAsync()
        {
            try
            {
                if (_audioManager != null)
                {
                    var audioStream = await FileSystem.OpenAppPackageFileAsync("festive-jingle-bells-451857.mp3");
                    var audioPlayer = _audioManager.CreatePlayer(audioStream);
                    audioPlayer.Play();
                }
            }
            catch (Exception ex)
            {
                // Failed to play sound - continue silently
                System.Diagnostics.Debug.WriteLine($"Audio playback error: {ex.Message}");
            }
        }
    }
}

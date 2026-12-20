using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace prnaseleniepch
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private event PropertyChangedEventHandler? _propertyChanged;

        event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged
        {
            add => _propertyChanged += value;
            remove => _propertyChanged -= value;
        }

        private void OnPropertyChanged(
    [CallerMemberName] string? propertyName = null)
        {
            _propertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        // Название области
        private string _regionName = "";

        public string RegionName
        {
            get => _regionName;
            set
            {
                if (_regionName == value) return;

                _regionName = value;
                OnPropertyChanged();
                CalculateForecast();
            }
        }

        // Численность населения
        private string _populationText = "";

        public string PopulationText
        {
            get => _populationText;
            set
            {
                if (_populationText == value) return;

                _populationText = value;
                OnPropertyChanged();
                CalculateForecast();
            }
        }

        // Процент прироста
        private double _growth = 0;

        public double Growth
        {
            get => _growth;
            set
            {
                if (_growth == value) return;

                _growth = value;
                OnPropertyChanged();
               
                CalculateForecast();
            }
        }

       

        // Прогноз на 1 год
        private bool _year1Selected = true;

        public bool Year1Selected
        {
            get => _year1Selected;
            set
            {
                if (_year1Selected == value) return;

                _year1Selected = value;
                OnPropertyChanged();

                if (value)
                {
                    Year3Selected = false;
                    Year5Selected = false;
                }

                CalculateForecast();
            }
        }

        // Прогноз на 3 года
        private bool _year3Selected = false;

        public bool Year3Selected
        {
            get => _year3Selected;
            set
            {
                if (_year3Selected == value) return;

                _year3Selected = value;
                OnPropertyChanged();

                if (value)
                {
                    Year1Selected = false;
                    Year5Selected = false;
                }

                CalculateForecast();
            }
        }

        // Прогноз на 5 лет
        private bool _year5Selected = false;

        public bool Year5Selected
        {
            get => _year5Selected;
            set
            {
                if (_year5Selected == value) return;

                _year5Selected = value;
                OnPropertyChanged();

                if (value)
                {
                    Year1Selected = false;
                    Year3Selected = false;
                }

                CalculateForecast();
            }
        }

        // Результат расчёта
        private string _result = "Введите исходные данные для прогноза.";

        public string Result
        {
            get => _result;
            set
            {
                if (_result == value) return;

                _result = value;
                OnPropertyChanged();
            }
        }

        // Конструктор главного окна
        public MainWindow()
        {
            InitializeComponent();

            // Подключение Binding
            DataContext = this;

            CalculateForecast();
        }

        // Автоматический расчёт населения
        private void CalculateForecast()
        {
            string region = RegionName;
            string populationText = PopulationText;

            if (string.IsNullOrWhiteSpace(region) || string.IsNullOrWhiteSpace(populationText))
            {
                Result = "Введите название области и численность населения.";
                return;
            }

            if (!double.TryParse(populationText, NumberStyles.Float, CultureInfo.CurrentCulture, out double population) || !double.IsFinite(population))
            {
                Result = "Ошибка: введите корректное числовое значение.";
                return;
            }

            if (population <= 0)
            {
                Result = "Ошибка: население должно быть больше нуля.";
                return;
            }

            int years;

            if (Year1Selected)
            {
                years = 1;
            }
            else if (Year3Selected)
            {
                years = 3;
            }
            else if (Year5Selected)
            {
                years = 5;
            }
            else
            {
                Result = "Выберите срок прогноза.";
                return;
            }

            double growth = Growth;

            if (growth < -10 || growth > 20)
            {
                Result = "Ошибка: прирост должен быть от -10% до 20%.";
                return;
            }

            // Формула расчёта
            double forecast = population * Math.Pow(1 + growth / 100, years);

            if (!double.IsFinite(forecast))
            {
                Result = "Ошибка: невозможно выполнить расчёт.";
                return;
            }

            // Вывод результата
            Result =
                $"Область: {region}\n" +
                $"Текущее население: {population:F2} тыс. чел.\n" +
                $"Годовой прирост: {growth:F1}%\n" +
                $"Срок прогноза: {years} лет\n\n" +
                $"Прогноз численности населения: " +
                $"{forecast:F2} тыс. чел.";
        }

        // Очистка полей
        private void ClearButton_Click(object? sender, RoutedEventArgs e)
        {
            RegionName = "";
            PopulationText = "";
            Growth = 0;
            Year1Selected = true;

            Result = "Введите исходные данные для прогноза.";
        }

        // Настройки ширины окна

        private void SettingsMenuItem_Click(
            object? sender,
            RoutedEventArgs e)
        {
            // Создаём отдельное окно настроек
            var settingsWindow = new SettingsWindow(Width);

            // Получаем выбранную ширину
            settingsWindow.WidthSelected += newWidth =>
            {
                Width = newWidth;
            };

            // Открываем диалоговое окно
            settingsWindow.ShowDialog(this);
        }

        // Выход из программы
        private void ExitMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        // О программе
        private void AboutMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog(this);
        }

        // Справка
        private void HelpMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            ShowInfoWindow(
                "Справка",
                "Инструкция по использованию:\n\n" +
                "1. Введите название области.\n" +
                "2. Введите текущее население.\n" +
                "3. Выберите процент прироста.\n" +
                "4. Выберите срок прогноза.\n\n" +
                "Результат расчёта отображается автоматически " +
                "при изменении исходных данных.");
        }

        // Информационное окно
        private void ShowInfoWindow(string title, string message)
        {
            var window = new Window
            {
                Title = title,
                Width = 380,
                Height = 280,

                WindowStartupLocation = WindowStartupLocation.CenterOwner,

                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(20),
                    Spacing = 15,

                    Children =
                    {
                        new TextBlock
                        {
                            Text = message,
                            FontSize = 15,
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },

                        new Button
                        {
                            Content = "Закрыть",

                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,

                            Width = 100
                        }
                    }
                }
            };

            var panel = (StackPanel)window.Content!;
            var closeButton = (Button)panel.Children[1];

            closeButton.Click += (_, _) => window.Close();

            window.ShowDialog(this);
        }
    }
}
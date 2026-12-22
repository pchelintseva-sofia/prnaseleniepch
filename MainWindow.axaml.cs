
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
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

        // Текущий цвет окна
        private string _selectedColor = "Голубой";

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            _propertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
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

                UpdateMenuSelection();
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

                UpdateMenuSelection();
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

                UpdateMenuSelection();
                CalculateForecast();
            }
        }

        // Результат расчёта
        private string _result =
            "Введите исходные данные для прогноза.";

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

            DataContext = this;

            ApplyWindowColor("Голубой");

            UpdateMenuSelection();

            CalculateForecast();
        }

        // Обновление отметки выбранного периода
        private void UpdateMenuSelection()
        {
            if (Year1MenuItem == null ||
                Year3MenuItem == null ||
                Year5MenuItem == null)
                return;

            Year1MenuItem.IsChecked = Year1Selected;
            Year3MenuItem.IsChecked = Year3Selected;
            Year5MenuItem.IsChecked = Year5Selected;
        }

        // Выбор прогноза на 1 год
        private void Year1MenuItem_Click(
            object? sender,
            RoutedEventArgs e)
        {
            Year1Selected = true;
        }

        // Выбор прогноза на 3 года
        private void Year3MenuItem_Click(
            object? sender,
            RoutedEventArgs e)
        {
            Year3Selected = true;
        }

        // Выбор прогноза на 5 лет
        private void Year5MenuItem_Click(
            object? sender,
            RoutedEventArgs e)
        {
            Year5Selected = true;
        }

        // Автоматический расчёт населения
        private void CalculateForecast()
        {
            string region = RegionName;
            string populationText = PopulationText;

            if (string.IsNullOrWhiteSpace(region) ||
                string.IsNullOrWhiteSpace(populationText))
            {
                Result =
                    "Введите название области и численность населения.";
                return;
            }

            if (!double.TryParse(
                populationText,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double population) ||
                !double.IsFinite(population))
            {
                Result =
                    "Ошибка: введите корректное числовое значение.";
                return;
            }

            if (population <= 0)
            {
                Result =
                    "Ошибка: население должно быть больше нуля.";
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
                Result =
                    "Выберите срок прогноза в меню «Расчёт населения».";
                return;
            }

            double growth = Growth;

            if (growth < -10 || growth > 20)
            {
                Result =
                    "Ошибка: прирост должен быть от -10% до 20%.";
                return;
            }

            // Формула прогноза
            double forecast =
                population * Math.Pow(1 + growth / 100, years);

            if (!double.IsFinite(forecast))
            {
                Result =
                    "Ошибка: невозможно выполнить расчёт.";
                return;
            }

            // Правильное склонение слова "год"
            string period = years switch
            {
                1 => "через 1 год",
                3 => "через 3 года",
                5 => "через 5 лет",
                _ => $"через {years} лет"
            };

            // Вывод результата
            Result =
                $"Область: {region}\n" +
                $"Текущее население: {population:F2} тыс. чел.\n" +
                $"Годовой прирост: {growth:F1}%\n" +
                $"Срок прогноза: {period}\n\n" +
                $"Прогноз численности населения: " +
                $"{forecast:F2} тыс. чел.";
        }

        // Очистка полей
        private void ClearButton_Click(
            object? sender,
            RoutedEventArgs e)
        {
            RegionName = "";
            PopulationText = "";
            Growth = 0;

            Year1Selected = true;

            Result =
                "Введите исходные данные для прогноза.";
        }

        // Применение цвета главного окна
        private void ApplyWindowColor(string color)
        {
            _selectedColor = color;

            switch (color)
            {
                case "Белый":
                    Background = Brushes.White;
                    break;

                case "Голубой":
                    Background = Brushes.LightBlue;
                    break;

                case "Зелёный":
                    Background = Brushes.LightGreen;
                    break;

                case "Розовый":
                    Background = Brushes.LightPink;
                    break;

                case "Серый":
                    Background = Brushes.LightGray;
                    break;

                case "Тёмный":
                    Background = Brushes.DarkSlateGray;
                    break;

                default:
                    Background = Brushes.White;
                    break;
            }
        }

        // Открытие настроек
        private void SettingsMenuItem_Click(
            object? sender,
            RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(
                Width,
                _selectedColor);

            settingsWindow.WidthSelected += newWidth =>
            {
                Width = newWidth;
            };

            settingsWindow.ColorSelected += color =>
            {
                ApplyWindowColor(color);
            };

            settingsWindow.ShowDialog(this);
        }
    }
}

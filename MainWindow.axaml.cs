using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace prnaseleniepch
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            GrowthSlider.ValueChanged += GrowthSlider_ValueChanged;


        }

        // Отображение выбранного процента прироста
        private void GrowthSlider_ValueChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            GrowthValueText.Text = $"Выбранный прирост: {GrowthSlider.Value:F1}%";
        }

        // Расчёт прогноза населения
        private void CalculateButton_Click(object? sender, RoutedEventArgs e)
        {
            string region = InputRegion.Text ?? "";
            string populationText = InputPopulation.Text ?? "";

            // Проверка названия области
            if (string.IsNullOrWhiteSpace(region))
            {
                ResultText.Text = "Ошибка: введите название области.";
                return;
            }

            // Проверка заполнения населения
            if (string.IsNullOrWhiteSpace(populationText))
            {
                ResultText.Text = "Ошибка: введите численность населения.";
                return;
            }

            // Проверка правильности числа
            if (!double.TryParse( populationText, NumberStyles.Float, CultureInfo.CurrentCulture, out double population) || !double.IsFinite(population))
            {
                ResultText.Text = "Ошибка: введите корректное числовое значение.";
                return;
            }

            // Проверка положительности населения
            if (population <= 0)
            {
                ResultText.Text = "Ошибка: население должно быть больше нуля.";
                return;
            }

            // Получение выбранного срока прогноза
            int years;

            if (Year1Radio.IsChecked == true)
            {
                years = 1;
            }
            else if (Year3Radio.IsChecked == true)
            {
                years = 3;
            }
            else if (Year5Radio.IsChecked == true)
            {
                years = 5;
            }
            else
            {
                ResultText.Text = "Ошибка: выберите срок прогноза.";
                return;
            }

            // Получение процента прироста
            double growth = GrowthSlider.Value;

            // Проверка допустимого диапазона прироста
            if (growth < -10 || growth > 20)
            {
                ResultText.Text = "Ошибка: прирост должен быть от -10% до 20%.";
                return;
            }

            // Расчёт численности населения
            double forecast = population * Math.Pow(1 + growth / 100, years);

            // Проверка результата
            if (!double.IsFinite(forecast))
            {
                ResultText.Text = "Ошибка: невозможно выполнить расчёт.";
                return;
            }

            // Вывод результата
            ResultText.Text = $"Область: {region}\n" + $"Текущее население: {population:F2} тыс. чел.\n" + $"Годовой прирост: {growth:F1}%\n" + 
                $"Срок прогноза: {years} лет\n\n" + $"Прогноз численности населения: " + $"{forecast:F2} тыс. чел.";
        }

        // Очистка полей
        private void ClearButton_Click(object? sender, RoutedEventArgs e)
        {
            InputRegion.Clear();
            InputPopulation.Clear();

            GrowthSlider.Value = 0;

            Year1Radio.IsChecked = true;

            ResultText.Text = "Здесь будет результат прогноза.";
        }
        // Выход из программы
        // Открытие параметров программы
        private void SettingsMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            ShowInfoWindow(
                "Параметры программы",
                "Здесь будут находиться параметры программы.");
        }
        private void ExitMenuItem_Click(
            object? sender, RoutedEventArgs e)
        {
            Close();
        }

        // Открытие окна "О программе"
        private void AboutMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog(this);
        }

// Открытие справки
private void HelpMenuItem_Click(
    object? sender,
    RoutedEventArgs e)
{
    ShowInfoWindow(
        "Справка",
        "Инструкция по использованию:\n\n" +
        "1. Введите название области.\n" +
        "2. Введите текущее население.\n" +
        "3. Выберите процент прироста.\n" +
        "4. Выберите срок прогноза.\n" +
        "5. Нажмите кнопку «Рассчитать».");
}

// Создание информационного окна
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

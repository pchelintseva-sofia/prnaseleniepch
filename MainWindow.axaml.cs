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

        // Расчёт населения через 1 год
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
            if (!double.TryParse(populationText, NumberStyles.Float, CultureInfo.CurrentCulture, out double population) || !double.IsFinite(population))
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

            // На втором этапе доступен только прогноз на 1 год
            if (Year3Radio.IsChecked == true || Year5Radio.IsChecked == true)
            {
                ResultText.Text = "На данном этапе доступен прогноз только через 1 год.";
                return;
            }

            // Расчёт прогноза
            double growth = GrowthSlider.Value;

            double forecast = population * (1 + growth / 100);

            // Вывод результата
            ResultText.Text = $"Область: {region}\n" + $"Текущее население: {population:F2} тыс. чел.\n" + $"Годовой прирост: {growth:F1}%\n" + $"Прогноз через 1 год: {forecast:F2} тыс. чел.";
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
    }
}

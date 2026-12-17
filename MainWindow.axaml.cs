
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
    }
}

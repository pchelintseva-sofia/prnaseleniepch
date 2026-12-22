
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace prnaseleniepch
{
    public partial class SettingsWindow : Window
    {
        public event Action<double>? WidthSelected;
        public event Action<string>? ColorSelected;

        private readonly string _currentColor;

        public SettingsWindow(
            double currentWidth,
            string currentColor = "Голубой")
        {
            InitializeComponent();

            _currentColor = currentColor;

            // Установка текущей ширины
            foreach (CheckBox checkBox in WidthOptionsPanel.Children)
            {
                string number = checkBox.Content!
                    .ToString()!
                    .Split(' ')[0];

                checkBox.IsChecked =
                    number == ((int)currentWidth).ToString();

                checkBox.PropertyChanged += (_, e) =>
                {
                    if (e.Property == CheckBox.IsCheckedProperty &&
                        checkBox.IsChecked == true)
                    {
                        WidthCheckBox_Checked(
                            checkBox,
                            new RoutedEventArgs());
                    }
                };
            }

            // Установка текущего цвета
            foreach (CheckBox checkBox in ColorOptionsPanel.Children)
            {
                checkBox.IsChecked =
                    checkBox.Content?.ToString() == _currentColor;

                checkBox.PropertyChanged += (_, e) =>
                {
                    if (e.Property == CheckBox.IsCheckedProperty &&
                        checkBox.IsChecked == true)
                    {
                        ColorCheckBox_Checked(
                            checkBox,
                            new RoutedEventArgs());
                    }
                };
            }
        }

        // Разрешаем выбрать только одну ширину
        private void WidthCheckBox_Checked(
            object? sender,
            RoutedEventArgs e)
        {
            if (sender is not CheckBox selected)
                return;

            foreach (CheckBox checkBox in WidthOptionsPanel.Children)
            {
                if (checkBox != selected)
                {
                    checkBox.IsChecked = false;
                }
            }
        }

        // Разрешаем выбрать только один цвет
        private void ColorCheckBox_Checked(
            object? sender,
            RoutedEventArgs e)
        {
            if (sender is not CheckBox selected)
                return;

            foreach (CheckBox checkBox in ColorOptionsPanel.Children)
            {
                if (checkBox != selected)
                {
                    checkBox.IsChecked = false;
                }
            }
        }

        // Применение настроек
        private void ApplyButton_Click(
            object? sender,
            RoutedEventArgs e)
        {
            // Получение ширины
            foreach (CheckBox checkBox in WidthOptionsPanel.Children)
            {
                if (checkBox.IsChecked == true)
                {
                    string number = checkBox.Content!
                        .ToString()!
                        .Split(' ')[0];

                    if (double.TryParse(
                        number,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double newWidth))
                    {
                        WidthSelected?.Invoke(newWidth);
                    }

                    break;
                }
            }

            // Получение цвета
            foreach (CheckBox checkBox in ColorOptionsPanel.Children)
            {
                if (checkBox.IsChecked == true)
                {
                    string selectedColor =
                        checkBox.Content!.ToString()!;

                    ColorSelected?.Invoke(selectedColor);
                    break;
                }
            }

            // Закрытие окна настроек
            Close();
        }
    }
}

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using System;

namespace prnaseleniepch
{
    public partial class SettingsWindow : Window
    {
        public event Action<double>? WidthSelected;

        public SettingsWindow(double currentWidth)
        {
            InitializeComponent();

            // Устанавливаем текущую ширину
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
                        WidthCheckBox_Checked(checkBox, new RoutedEventArgs());
                    }
                };
            }
        }

        // Разрешаем выбрать только одну ширину
        private void WidthCheckBox_Checked(object? sender, RoutedEventArgs e)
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

        // Применение настроек
        private async void ApplyButton_Click(
            object? sender,
            RoutedEventArgs e)
        {
            CheckBox? selected = null;

            foreach (CheckBox checkBox in WidthOptionsPanel.Children)
            {
                if (checkBox.IsChecked == true)
                {
                    selected = checkBox;
                    break;
                }
            }

            if (selected == null)
                return;

            string number = selected.Content!
                .ToString()!
                .Split(' ')[0];

            if (!double.TryParse(number, out double newWidth))
                return;

            // Окно подтверждения
            var confirmWindow = new Window
            {
                Title = "Подтверждение",
                Width = 360,
                Height = 190,
                CanResize = false,

                WindowStartupLocation =
                    WindowStartupLocation.CenterOwner,

                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 18,

                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Подтверждение изменения",
                            FontSize = 19,
                            FontWeight = Avalonia.Media.FontWeight.Bold,
                            HorizontalAlignment =
                                HorizontalAlignment.Center
                        },

                        new TextBlock
                        {
                            Text = $"Вы действительно хотите установить ширину окна {newWidth} пикселей?",
                            TextWrapping =
                                Avalonia.Media.TextWrapping.Wrap,
                            TextAlignment =
                                Avalonia.Media.TextAlignment.Center,
                            HorizontalAlignment =
                                HorizontalAlignment.Center
                        },

                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment =
                                HorizontalAlignment.Center,
                            Spacing = 15,

                            Children =
                            {
                                new Button
                                {
                                    Content = "Да",
                                    Width = 100
                                },

                                new Button
                                {
                                    Content = "Отмена",
                                    Width = 100
                                }
                            }
                        }
                    }
                }
            };

            // Получаем кнопки
            var panel = (StackPanel)confirmWindow.Content!;
            var buttonsPanel = (StackPanel)panel.Children[2];

            var yesButton = (Button)buttonsPanel.Children[0];
            var noButton = (Button)buttonsPanel.Children[1];

            yesButton.Click += (_, _) =>
            {
                confirmWindow.Close(true);
            };

            noButton.Click += (_, _) =>
            {
                confirmWindow.Close(false);
            };

            // Показываем модальное окно
            bool confirmed =
                await confirmWindow.ShowDialog<bool>(this);

            if (confirmed)
            {
                WidthSelected?.Invoke(newWidth);
                Close();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LAB1

/// <summary>
/// Логика взаимодействия для MainWindow.xaml
/// </summary>
{
    public partial class MainWindow : Window
    {
        private readonly Class1 _calculator = new Class1();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TimeSpan.TryParseExact(timeInput.Text, @"hh\:mm\:ss", null, out TimeSpan inputTime))
                {
                    MessageBox.Show("Пожалуйста, введите время в формате чч:мм:сс");
                    return;
                }

                if (inputTime < TimeSpan.Zero || inputTime >= TimeSpan.FromDays(1))
                {
                    MessageBox.Show("Время должно быть в диапазоне от 00:00:00 до 23:59:59");
                    return;
                }

                int minutesToMidnight = _calculator.CalculateMinutesToMidnight(inputTime);
                minutesToMidnightTextBox.Text = minutesToMidnight.ToString();

                TimeSpan newTime = _calculator.AddMinutes(inputTime, 100);
                addedTimeTextBox.Text = newTime.ToString(@"hh\:mm\:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0) && e.Text != ":")
            {
                e.Handled = true;
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
    }
}


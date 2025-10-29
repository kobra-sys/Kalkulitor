using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace BMI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalcButton_Click(object sender, RoutedEventArgs e)
        {
            // Pobierz i waliduj
            if (!double.TryParse(HeightTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double heightCm) ||
                !double.TryParse(WeightTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double weightKg))
            {
                MessageBox.Show("Podaj poprawne liczby dla wzrostu i masy (np. 175 i 70).", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (heightCm <= 0 || weightKg <= 0)
            {
                MessageBox.Show("Wzrost i masa muszą być większe od zera.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double heightM = heightCm / 100.0;
            double bmi = weightKg / (heightM * heightM);
            string bmiStr = bmi.ToString("0.00", CultureInfo.InvariantCulture);
            BmiValueText.Text = $"BMI: {bmiStr}";

            // Interpretacja i kolor tła
            string category;
            SolidColorBrush bg;

            if (bmi < 18.5)
            {
                category = "Niedowaga";
                bg = new SolidColorBrush(Color.FromRgb(173, 216, 230)); // jasnoniebieski
            }
            else if (bmi < 25.0)
            {
                category = "Norma";
                bg = new SolidColorBrush(Color.FromRgb(152, 251, 152)); // jasna zieleń
            }
            else if (bmi < 30.0)
            {
                category = "Nadwaga";
                bg = new SolidColorBrush(Color.FromRgb(255, 228, 181)); // jasna pomarańcz
            }
            else
            {
                category = "Otyłość";
                bg = new SolidColorBrush(Color.FromRgb(255, 160, 122)); // łososiowy
            }

            BmiCategoryText.Text = category;
            ResultBorder.Background = bg;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            HeightTextBox.Text = "";
            WeightTextBox.Text = "";
            BmiValueText.Text = "—";
            BmiCategoryText.Text = "Brak interpretacji";
            ResultBorder.Background = Brushes.White;
        }
    }
}
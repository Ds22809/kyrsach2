using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using MathNet.Symbolics;

namespace EngineeringCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



       

        private void CalculateComplex_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Complex c1 = ParseComplex(Complex1TextBox.Text);
                Complex c2 = ParseComplex(Complex2TextBox.Text);
                string op = ((ComboBoxItem)ComplexOperationComboBox.SelectedItem).Content.ToString().Split(' ')[0];

                Complex result;

                switch (op)
                {
                    case "+":
                        result = c1 + c2;
                        ComplexResultTextBox.Text = $"Результат: {result}";
                        break;
                    case "-":
                        result = c1 - c2;
                        ComplexResultTextBox.Text = $"Результат: {result}";
                        break;
                    case "*":
                        result = c1 * c2;
                        ComplexResultTextBox.Text = $"Результат: {result}";
                        break;
                    case "/":
                        if (c2 == Complex.Zero)
                        {
                            ComplexResultTextBox.Text = "Ошибка: деление на ноль.";
                            return;
                        }
                        result = c1 / c2;
                        ComplexResultTextBox.Text = $"Результат: {result}";
                        break;
                    case "abs":
                        ComplexResultTextBox.Text = $"Модуль: {c1.Magnitude}";
                        break;
                    case "arg":
                        ComplexResultTextBox.Text = $"Аргумент (радианы): {c1.Phase}";
                        break;
                    case "conj":
                        result = Complex.Conjugate(c1);
                        ComplexResultTextBox.Text = $"Сопряжённое: {result}";
                        break;
                    default:
                        ComplexResultTextBox.Text = "Неизвестная операция.";
                        break;
                }
            }
            catch (Exception ex)
            {
                ComplexResultTextBox.Text = "Ошибка: " + ex.Message;
            }
        }

        private Complex ParseComplex(string input)
        {
            input = input.Replace(" ", "").ToLower();

            if (string.IsNullOrEmpty(input))
                return Complex.Zero;

            if (!input.Contains("i"))
            {
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double real))
                    return new Complex(real, 0);
                else
                    throw new Exception("Некорректный формат комплексного числа.");
            }

            input = input.Replace("i", "");

            int plusIndex = input.LastIndexOf('+');
            int minusIndex = input.LastIndexOf('-', 1);

            int splitIndex = Math.Max(plusIndex, minusIndex);

            if (splitIndex <= 0)
            {
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double imag))
                    return new Complex(0, imag);
                else
                    throw new Exception("Некорректный формат комплексного числа.");
            }

            string realPart = input.Substring(0, splitIndex);
            string imagPart = input.Substring(splitIndex);

            if (!double.TryParse(realPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double realVal))
                throw new Exception("Некорректная реальная часть.");

            if (!double.TryParse(imagPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double imagVal))
                throw new Exception("Некорректная мнимая часть.");

            return new Complex(realVal, imagVal);
        }

        private void ClearComplex_Click(object sender, RoutedEventArgs e)
        {
            Complex1TextBox.Clear();
            Complex2TextBox.Clear();
            ComplexResultTextBox.Clear();
            ComplexOperationComboBox.SelectedIndex = 0;
        }

        private void ConvertBase_Click(object sender, RoutedEventArgs e)
        {
            string numberStr = NumberTextBox.Text.Trim();
            if (string.IsNullOrEmpty(numberStr))
            {
                ConversionResultTextBox.Text = "Введите число.";
                return;
            }

            if (!int.TryParse(((ComboBoxItem)FromBaseComboBox.SelectedItem).Content.ToString(), out int fromBase) ||
                !int.TryParse(((ComboBoxItem)ToBaseComboBox.SelectedItem).Content.ToString(), out int toBase))
            {
                ConversionResultTextBox.Text = "Неверно выбраны системы счисления.";
                return;
            }

            try
            {
                int number = Convert.ToInt32(numberStr, fromBase);
                string result = Convert.ToString(number, toBase).ToUpper();
                ConversionResultTextBox.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                ConversionResultTextBox.Text = "Ошибка: " + ex.Message;
            }
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Инженерный калькулятор\n" +
                "Поддержка арифметики, тригонометрии, комплексных чисел и систем счисления.\n" +
                "Версия 1.0\nАвтор: Ваше имя",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
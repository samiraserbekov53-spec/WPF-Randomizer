using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.IO;

namespace GenerationNumber
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random rnd = new Random();
        private int generationCount = 0;
        private bool saveStatistic = true;

        public MainWindow()
        {
            InitializeComponent();
            SaveStatisticStaticCheckBox.IsChecked = saveStatistic;
            SaveStatisticCheckBox.IsChecked = saveStatistic;
            FontSizeComboBox.SelectionChanged += FontSizeComboBox_SelectionChanged;
        }
        private void AddSettingCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            AdvancedSettingsPanel.Visibility = Visibility.Visible;
            SaveStatisticStaticCheckBox.Visibility = Visibility.Collapsed;
        }
        private void AddSettingCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            AdvancedSettingsPanel.Visibility = Visibility.Collapsed;
            SaveStatisticStaticCheckBox.Visibility = Visibility.Visible;
        }
        private void SaveStatisticStaticCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            saveStatistic = true;
            SaveStatisticCheckBox.IsChecked = true;
        }
        private void SaveStatisticStaticCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            saveStatistic = false;
            SaveStatisticCheckBox.IsChecked = false;
        }
        private void SaveStatisticCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            saveStatistic = true;
            SaveStatisticStaticCheckBox.IsChecked = true;
        }
        private void SaveStatisticCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            saveStatistic = false;
            SaveStatisticStaticCheckBox.IsChecked = false;
        }
        private void FontSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontSizeComboBox.SelectedItem is ComboBoxItem item && double.TryParse(item.Content.ToString(), out double fontSize))
            {
                ResultBigLabel.FontSize = fontSize;
                ResultListTextBox.FontSize = fontSize * 0.6;
            }
        }
        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedType = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                int count = int.Parse((CountComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1");
                if (count < 1) count = 1;
                List<string> results = new List<string>();
                if (selectedType == "Сторона монеты")
                {
                    for (int i = 0; i < count; i++)
                        results.Add(rnd.Next(2) == 0 ? "Орел" : "Решка");
                }
                else if (selectedType == "Игральный кубик")
                {
                    for (int i = 0; i < count; i++)
                        results.Add(rnd.Next(1, 7).ToString());
                }
                else
                {
                    if (!int.TryParse(MinNumberBox.Text, out int minValue))
                        throw new Exception("Неверное значение 'от'");
                    if (!int.TryParse(MaxNumberBox.Text, out int maxValue))
                        throw new Exception("Неверное значение 'до'");
                    if (minValue >= maxValue)
                        throw new Exception("Нижняя граница должна быть меньше верхней");
                    bool excludeDup = ExcludeDuplicatesCheckBox.IsChecked == true;
                    int rangeSize = maxValue - minValue + 1;
                    if (excludeDup && count > rangeSize)
                    {
                        MessageBox.Show($"Невозможно сгенерировать {count} уникальных чисел в диапазоне [{minValue}, {maxValue}]. Будет сгенерировано {rangeSize} чисел.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        count = rangeSize;
                    }
                    List<int> numbers = new List<int>();
                    if (excludeDup)
                    {
                        HashSet<int> uniqueSet = new HashSet<int>();
                        while (uniqueSet.Count < count)
                            uniqueSet.Add(rnd.Next(minValue, maxValue + 1));
                        numbers = uniqueSet.ToList();
                    }
                    else
                    {
                        for (int i = 0; i < count; i++)
                            numbers.Add(rnd.Next(minValue, maxValue + 1));
                    }
                    string sortOrder = (SortingComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                    if (sortOrder == "по возрастанию") numbers.Sort();
                    else if (sortOrder == "по убыванию") numbers.Sort((a, b) => b.CompareTo(a));
                    else if (sortOrder == "случайно") numbers = numbers.OrderBy(x => rnd.Next()).ToList();
                    results = numbers.Select(n => n.ToString()).ToList();
                }
                if (results.Count == 1)
                {
                    ResultBigLabel.Content = results[0];
                    ResultListTextBox.Text = "";
                }
                else
                {
                    string separator = GetSeparator();
                    ResultListTextBox.Text = string.Join(separator, results);
                    ResultBigLabel.Content = results.Count;
                    ResultBigLabel.Content = "✔";
                }
                generationCount++;
                GenerationCounter.Content = generationCount.ToString();
                if (saveStatistic) SaveStatistics(selectedType, count, results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string GetSeparator()
        {
            string sep = (SeparatorComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (sep)
            {
                case "запятая": return ", ";
                case "точка с запятой": return "; ";
                case "новая строка": return Environment.NewLine;
                default: return " ";
            }
        }
        private void SaveStatistics(string type, int count, List<string> results)
        {
            try
            {
                string logFile = "generation_stat.txt";
                string line = $"===========================================\n{DateTime.Now:yyyy-MM-dd HH:mm:ss}\nТип: {type}\nКоличество: {count}\nРезультат: {string.Join(", ", results)}\n===========================================";
                if (type == "Случайное число") line += $" | Диапазон: [{MinNumberBox.Text}..{MaxNumberBox.Text}] | Уникальные: {ExcludeDuplicatesCheckBox.IsChecked}";
                File.AppendAllText(logFile, line + Environment.NewLine);
            }
            catch
            {
            
            }
        }

        private void ResetButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            generationCount = 0;
            GenerationCounter.Content = "0";
            ResultBigLabel.Content = "0";
            ResultListTextBox.Text = "";
        }
    }
}

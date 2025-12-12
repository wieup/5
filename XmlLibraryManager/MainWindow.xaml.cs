using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml.Linq;

namespace XmlDateManager
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Date> dates;
        private ObservableCollection<Date> filteredDates;
        private string currentFilePath = "dates.xml";

        public MainWindow()
        {
            InitializeComponent();
            dates = new ObservableCollection<Date>();
            filteredDates = new ObservableCollection<Date>();
            listViewDates.ItemsSource = filteredDates;

            // Устанавливаем сегодняшнюю дату по умолчанию
            var today = DateTime.Now;
            txtDay.Text = today.Day.ToString();
            txtMonth.Text = today.Month.ToString();
            txtYear.Text = today.Year.ToString();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadXmlFile();
        }

        // 1. СОЗДАНИЕ XML ФАЙЛА С ПОМОЩЬЮ LINQ (основное задание)
        private void BtnCreateXml_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Тестовые даты
                var testDates = new[]
                {
                    new Date(1, 1, 2024),
                    new Date(8, 3, 2024),
                    new Date(1, 5, 2024),
                    new Date(9, 5, 2024),
                    new Date(12, 6, 2024)
                };

                // LINQ-ЗАПРОС ДЛЯ СОЗДАНИЯ XML ✅
                XElement xml = new XElement("Dates",
                    from date in testDates
                    select date.ToXElement()
                );

                xml.Save(currentFilePath);
                MessageBox.Show($"XML файл создан: {currentFilePath}", "Успех");

                LoadXmlFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // 2. ЗАГРУЗКА XML
        private void BtnLoadXml_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "XML файлы (*.xml)|*.xml",
                    InitialDirectory = Directory.GetCurrentDirectory()
                };

                if (dialog.ShowDialog() == true)
                {
                    currentFilePath = dialog.FileName;
                    LoadXmlFile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void LoadXmlFile()
        {
            try
            {
                if (!File.Exists(currentFilePath))
                {
                    dates.Clear();
                    filteredDates.Clear();
                    return;
                }

                // LINQ запрос для загрузки
                XDocument xmlDoc = XDocument.Load(currentFilePath);
                var loadedDates = from dateElement in xmlDoc.Descendants("Date")
                                  select new Date(dateElement);

                dates.Clear();
                foreach (var date in loadedDates)
                {
                    dates.Add(date);
                }

                ApplyFilter();
                MessageBox.Show($"Загружено {dates.Count} дат", "Информация");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        // 3. СОХРАНЕНИЕ XML
        private void BtnSaveXml_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "XML файлы (*.xml)|*.xml",
                    FileName = currentFilePath
                };

                if (dialog.ShowDialog() == true)
                {
                    currentFilePath = dialog.FileName;

                    // LINQ запрос для сохранения
                    XElement xml = new XElement("Dates",
                        from date in dates
                        select date.ToXElement()
                    );

                    xml.Save(currentFilePath);
                    MessageBox.Show($"XML файл сохранен: {currentFilePath}", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // 4. ДОБАВЛЕНИЕ ДАТЫ
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                Date newDate = new Date(
                    int.Parse(txtDay.Text),
                    int.Parse(txtMonth.Text),
                    int.Parse(txtYear.Text)
                );

                dates.Add(newDate);
                ApplyFilter();
                ClearForm();
                MessageBox.Show("Дата добавлена", "Успех");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Некорректная дата: {ex.Message}", "Ошибка");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // 5. ОБНОВЛЕНИЕ ДАТЫ
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (listViewDates.SelectedItem is Date selectedDate)
                {
                    if (!ValidateInput()) return;

                    // Создаем новую дату с проверкой
                    Date updatedDate = new Date(
                        int.Parse(txtDay.Text),
                        int.Parse(txtMonth.Text),
                        int.Parse(txtYear.Text)
                    );

                    // Обновляем свойства выбранной даты
                    selectedDate.Day = updatedDate.Day;
                    selectedDate.Month = updatedDate.Month;
                    selectedDate.Year = updatedDate.Year;

                    ApplyFilter();
                    ClearForm();
                    MessageBox.Show("Дата обновлена", "Успех");
                }
                else
                {
                    MessageBox.Show("Выберите дату для обновления", "Ошибка");
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Некорректная дата: {ex.Message}", "Ошибка");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // 6. УДАЛЕНИЕ ДАТЫ
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (listViewDates.SelectedItem is Date selectedDate)
                {
                    MessageBoxResult result = MessageBox.Show(
                        $"Удалить дату: {selectedDate}?",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        dates.Remove(selectedDate);
                        ApplyFilter();
                        ClearForm();
                        MessageBox.Show("Дата удалена", "Успех");
                    }
                }
                else
                {
                    MessageBox.Show("Выберите дату для удаления", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // 7. ПОИСК
        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                filteredDates.Clear();
                foreach (var date in dates)
                {
                    filteredDates.Add(date);
                }
            }
            else
            {
                // LINQ для поиска
                var searchResults = from date in dates
                                    where date.Day.ToString().Contains(searchText) ||
                                          date.Month.ToString().Contains(searchText) ||
                                          date.Year.ToString().Contains(searchText) ||
                                          date.ToString().Contains(searchText)
                                    select date;

                filteredDates.Clear();
                foreach (var date in searchResults)
                {
                    filteredDates.Add(date);
                }
            }
        }

        // 8. ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        private void ListViewDates_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (listViewDates.SelectedItem is Date selectedDate)
            {
                txtDay.Text = selectedDate.Day.ToString();
                txtMonth.Text = selectedDate.Month.ToString();
                txtYear.Text = selectedDate.Year.ToString();

                btnUpdate.IsEnabled = true;
                btnDelete.IsEnabled = true;
            }
        }

        private void ClearForm()
        {
            // Устанавливаем сегодняшнюю дату по умолчанию
            var today = DateTime.Now;
            txtDay.Text = today.Day.ToString();
            txtMonth.Text = today.Month.ToString();
            txtYear.Text = today.Year.ToString();

            listViewDates.SelectedItem = null;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;
        }

        private bool ValidateInput()
        {
            // Проверка дня
            if (string.IsNullOrWhiteSpace(txtDay.Text))
            {
                MessageBox.Show("Введите день", "Ошибка");
                txtDay.Focus();
                return false;
            }

            // Проверка месяца
            if (string.IsNullOrWhiteSpace(txtMonth.Text))
            {
                MessageBox.Show("Введите месяц", "Ошибка");
                txtMonth.Focus();
                return false;
            }

            // Проверка года
            if (string.IsNullOrWhiteSpace(txtYear.Text))
            {
                MessageBox.Show("Введите год", "Ошибка");
                txtYear.Focus();
                return false;
            }

            // Проверка, что введены числа
            if (!int.TryParse(txtDay.Text, out int day))
            {
                MessageBox.Show("День должен быть числом", "Ошибка");
                txtDay.Focus();
                return false;
            }

            if (!int.TryParse(txtMonth.Text, out int month))
            {
                MessageBox.Show("Месяц должен быть числом", "Ошибка");
                txtMonth.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом", "Ошибка");
                txtYear.Focus();
                return false;
            }

            // Дополнительные проверки (можно убрать, т.к. они есть в классе Date)
            if (day < 1 || day > 31)
            {
                MessageBox.Show("День должен быть от 1 до 31", "Ошибка");
                txtDay.Focus();
                return false;
            }

            if (month < 1 || month > 12)
            {
                MessageBox.Show("Месяц должен быть от 1 до 12", "Ошибка");
                txtMonth.Focus();
                return false;
            }

            if (year < 1900 || year > 2100)
            {
                MessageBox.Show("Год должен быть от 1900 до 2100", "Ошибка");
                txtYear.Focus();
                return false;
            }

            return true;
        }
    }
}
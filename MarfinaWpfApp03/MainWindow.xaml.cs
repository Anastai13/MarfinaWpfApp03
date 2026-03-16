using MarfinaLibrary.Models;
using MarfinaLibrary.Repositories;
using MarfinaLibrary.Services;
using MarfinaWpfApp03.ViewModels;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace MarfinaWpfApp03
{
    public partial class MainWindow : Window
    {
        private PartnerViewModel _viewModel;
        private readonly SalesRepository _salesRepository = new SalesRepository();

        public MainWindow()
        {
            InitializeComponent();
            
            // СОЗДАЕМ ViewModel
            _viewModel = new PartnerViewModel();

            // УСТАНАВЛИВАЕМ DataContext
            DataContext = _viewModel;
        }

        // Обработчик добавления партнера
        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var editWindow = new PartnerEditWindow();
                editWindow.Owner = this;

                if (editWindow.ShowDialog() == true)
                {
                    // Обновляем список после добавления
                    _ = _viewModel.RefreshPartnersAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик редактирования партнера
        private void EditPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_viewModel.SelectedPartner == null)
                {
                    MessageBox.Show("Выберите партнера для редактирования",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var editWindow = new PartnerEditWindow(_viewModel.SelectedPartner.Id);
                editWindow.Owner = this;

                if (editWindow.ShowDialog() == true)
                {
                    // Обновляем список после редактирования
                    _ = _viewModel.RefreshPartnersAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик удаления партнера
        private async void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_viewModel.SelectedPartner == null)
                {
                    MessageBox.Show("Выберите партнера для удаления",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                await _viewModel.DeletePartnerAsync(_viewModel.SelectedPartner.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении партнера: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async void SalesGrid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
        {
            if (e.Row.Item is SalesDisplayModel row)
            {
                var sale = new SalesHistory
                {
                    
                    PartnerId = _viewModel.SelectedPartner.Id,
                    Quantity = row.Quantity,
                    SaleDate = row.SaleDate,
                    TotalAmount = row.TotalAmount
                };

                await _salesRepository.UpdateSaleAsync(sale);
            }
        }
        private string GenerateReport()
        {
            var partners = _viewModel.Partners; // Получаем список партнеров из ViewModel

            // Строим строку отчета
            var report = "Отчет о партнерах\n\n";
            foreach (var partner in partners)
            {
                report += $"Наименование: {partner.Name}\n";
                report += $"Тип: {partner.TypeName}\n";
                report += $"Рейтинг: {partner.Rating}\n";
                report += $"Телефон: {partner.Phone}\n";
                report += $"Email: {partner.Email}\n";
                report += $"Директор: {partner.DirectorName}\n";
                report += "----------------------\n";
            }

            return report; // Возвращаем строку отчета
        }
        private void CreateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Генерация отчета
                var reportContent = GenerateReport();

                // Получаем путь к папке, где лежит проект 
                string projectDirectory = AppDomain.CurrentDomain.BaseDirectory;

                // Формируем путь к файлу отчета
                string filePath = Path.Combine(projectDirectory, "report.txt");

                // Сохраняем отчет в текстовый файл
                System.IO.File.WriteAllText(filePath, reportContent);

                // Открываем файл с отчетом 
                System.Diagnostics.Process.Start("notepad.exe", filePath);

                // Подтверждение
                MessageBox.Show($"Отчет успешно сохранен по пути: {filePath}",
                                 "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}",
                                 "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


    }
}
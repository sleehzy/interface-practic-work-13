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

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Добавить в поле логин вывод надписи «Login» при запуске
            LoginTextBox.Text = "Login";

            // 2. Установить значение по умолчанию «Администратор» в выпадающем списке
            //    (первый элемент ComboBox имеет индекс 0)
            PositionComboBox.SelectedIndex = 0;

            // 3. Обработчики кнопок (можно по желанию)
            RegisterButton.Click += RegisterButton_Click;
            CancelButton.Click += CancelButton_Click;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            var selectedItem = (System.Windows.Controls.ComboBoxItem)PositionComboBox.SelectedItem;
            string position = selectedItem?.Content.ToString();

            MessageBox.Show($"Регистрация прошла успешно!\nЛогин: {login}\nДолжность: {position}",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Очистка полей (или закрытие окна)
            LoginTextBox.Text = "Login";
            PositionComboBox.SelectedIndex = 0;
        }
    }
}


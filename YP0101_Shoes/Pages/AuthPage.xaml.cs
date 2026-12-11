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

namespace YP0101_Shoes.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void entrBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userLoginTB.Text) || string.IsNullOrWhiteSpace(userPasswordPB.Password))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string login = userLoginTB.Text;
            string password = userPasswordPB.Password;

            //поиск пользователя в БД по логину и последующая проверка соответствия пароля
            var user = Core.Context.User.FirstOrDefault(u => u.Login == login);
            if (user != null)
            {
                if (password != user.Password)
                {
                    MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    userPasswordPB.Focus();
                    return;
                }

                //только при успешной проверке обоих полей пользователь отмечается вошедшим и видит сообщение-приветствие
                User.currentUser = user;
                MessageBox.Show($"Добро пожаловать, {user.FirstName}!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new ShoesCatalogPage());
            }
            else
            {
                MessageBox.Show("Такого пользователя не существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                userLoginTB.Text = "";
                userLoginTB.Focus();
                userPasswordPB.Password = "";
                return;
            }
        }

        private void showAsGuestBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ShoesCatalogPage());
        }
    }
}

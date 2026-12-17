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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private string currentMode;

        public OrdersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var orders = Core.Context.Order.ToList();
            ordersList.ItemsSource = orders;

            if (User.currentUser.RoleID == 1) addOrderBtn.Visibility = Visibility.Visible;
        }

        private void addOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            currentMode = "добавление";

            //объявление нового окна редактирования с передачей ID (в данном случае 0, т.к. добавляем новое), изменяемой сущности - заказ и режима - добавление
            var win = new AdminEditWindow(0, "заказы", currentMode);
            win.ShowDialog();

            if (win.isChanged)
                LoadData();
        }

        /*        private void editOrderBtn_Click(object sender, RoutedEventArgs e)
                {
                    currentMode = "редактирование";

                    var btn = sender as Button;
                    if (btn == null) return;

                    Order order = btn.DataContext as Order;
                    if (order == null) return;

                    int id = order.ID;

                    //объявление нового окна редактирования с передачей ID, изменяемой сущности - заказ и режима - редактирование
                    var win = new AdminEditWindow(id, "заказы", currentMode);
                    win.ShowDialog();

                    if (win.isChanged)
                        LoadData();
                }*/

        private void ordersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (User.currentUser.RoleID != 1)
            {
                MessageBox.Show("Вы не обладаете правами для редактирования заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            currentMode = "редактирование";

            Order order = ordersList.SelectedItem as Order;
            if (order == null) return;

            int id = order.ID;

            //объявление нового окна редактирования с передачей ID, изменяемой сущности - заказ и режима - редактирование
            var win = new AdminEditWindow(id, "заказы", currentMode);
            win.ShowDialog();

            if (win.isChanged)
                LoadData();
        }

        private void delOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            //получение объекта из контекста кнопки и приведение его к типу данных Заказ
            Order order = btn.DataContext as Order;
            if (order == null) return;

            //проверка существования заказа "из кнопки" в БДшке и удаление найденного заказа
            var realOrder = Core.Context.Order.FirstOrDefault(o => o.ID == order.ID);
            if (realOrder != null)
            {
                MessageBoxResult res = MessageBox.Show("Вы действительно хотите удалить выбранный заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    var orderProduct = Core.Context.OrderProduct.Where(op => op.OrderID == realOrder.ID).ToList();
                    foreach (var op in orderProduct)
                    {
                        Core.Context.OrderProduct.Remove(op);
                    }

                    Core.Context.Order.Remove(realOrder);
                    Core.Context.SaveChanges();

                    LoadData();
                    MessageBox.Show("Заказ успешно удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        //управление видимостью в соответсвии с ролью текущего пользователя при загрузке кнопки
        private void AdminBtn_Loaded(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (User.currentUser == null || User.currentUser.RoleID != 1)
                btn.Visibility = Visibility.Collapsed;
            else
                btn.Visibility = Visibility.Visible;
        }

        private void backToProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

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
    /// Логика взаимодействия для ShoesCatalogPage.xaml
    /// </summary>
    public partial class ShoesCatalogPage : Page
    {
        public ShoesCatalogPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var materials = Core.Context.Product.ToList();
            shoesList.ItemsSource = materials;

            if (User.currentUser == null)
            {
                sortPanel.Visibility = Visibility.Collapsed;
                loginBtn.Visibility = Visibility.Visible;
                logoutBtn.Visibility = Visibility.Collapsed;
                goToOrdersBtn.Visibility = Visibility.Collapsed;
                addProductBtn.Visibility = Visibility.Collapsed;
                userFIOTBl.Visibility = Visibility.Collapsed;
            }
            else
            {
                loginBtn.Visibility = Visibility.Collapsed;
                logoutBtn.Visibility = Visibility.Visible;

                sortPanel.Visibility = Visibility.Collapsed;
                goToOrdersBtn.Visibility = Visibility.Collapsed;
                addProductBtn.Visibility = Visibility.Collapsed;

                userFIOTBl.Visibility = Visibility.Visible;
                userFIOTBl.Text = User.currentUser.LastName + " " + User.currentUser.FirstName + " " + User.currentUser.FatherName;

                if (User.currentUser.RoleID != 3)
                {
                    goToOrdersBtn.Visibility = Visibility.Visible;

                    //программное добавление в список существующих в БДшке производителей нового - "Все производители"
                    var suppliers = Core.Context.Supplier.ToList();
                    suppliers.Insert(0, new Supplier { ID = 0, Name = "Все поставщики" });
                    supplierCB.ItemsSource = suppliers;

                    sortPanel.Visibility = Visibility.Visible;
                    stockQuantityCB.SelectedIndex = 0;
                    supplierCB.SelectedIndex = 0;

                    if (User.currentUser.RoleID == 1) addProductBtn.Visibility = Visibility.Visible;
                }
            }

            foreach (var m in materials)
            {
                if (string.IsNullOrWhiteSpace(m.ImagePath))
                {
                    m.ImagePath = "/Images/picture.png";
                }
            }
        }

        private void ApplyFilters()
        {
            var shoes = Core.Context.Product.ToList();
            var sortedShoes = shoes;

            if (!string.IsNullOrWhiteSpace(searchTB.Text))
            {
                string search = searchTB.Text.Trim().ToLower();
                sortedShoes = sortedShoes.Where(sb => sb.Name.Trim().ToLower().Contains(search) || sb.ProductCategory.Name.Trim().ToLower().Contains(search) || sb.Manufacturer.Name.Trim().ToLower().Contains(search) || sb.Supplier.Name.Trim().ToLower().Contains(search) || sb.Description.Trim().ToLower().Contains(search)).ToList();
            }

            if (stockQuantityCB.SelectedIndex == 1)
                sortedShoes = sortedShoes.OrderBy(sb => sb.StockQuantity).ToList();

            if (stockQuantityCB.SelectedIndex == 2)
                sortedShoes = sortedShoes.OrderByDescending(sb => sb.StockQuantity).ToList();

            if (supplierCB.SelectedItem != null && supplierCB.SelectedItem is Supplier supplier && supplier.ID != 0)
                sortedShoes = sortedShoes.Where(st => st.SupplierID == supplier.ID).ToList();

            shoesList.ItemsSource = sortedShoes;
        }

        private void searchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void stockQuantityCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void priceCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void manufacturerCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void actualDiscountCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void loginBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void logoutBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult res = MessageBox.Show("Вы дейстиветльно хотите выйти из аккаунта?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                User.currentUser = null;
                NavigationService.Navigate(new AuthPage());
            }
            else return;
        }

        private void goToOrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }

        /*private void editProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            Product product = btn.DataContext as Product;
            if (product == null) return;

            int id = product.ID;

            //объявление нового окна редактирования с передачей ID, изменяемой сущности - товар и режима - редактирование
            var win = new AdminEditWindow(id, "товары", "редактирование");
            win.ShowDialog();

            if (win.isChanged)
                LoadData();
        }*/

        private void shoesList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (User.currentUser.RoleID != 1)
            {
                MessageBox.Show("Вы не обладаете правами для редактирования товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Product product = shoesList.SelectedItem as Product;
            if (product == null) return;

            int id = product.ID;

            //объявление нового окна редактирования с передачей ID, изменяемой сущности - товар и режима - редактирование
            var win = new AdminEditWindow(id, "товары", "редактирование");
            win.ShowDialog();

            if (win.isChanged)
                LoadData();
        }

        private void addProductBtn_Click(object sender, RoutedEventArgs e)
        {
            //объявление нового окна редактирования с передачей изменяемой сущности - товар и режима - добавление
            var win = new AdminEditWindow(0, "товары", "добавление");
            win.ShowDialog();

            if (win.isChanged)
                LoadData();
        }

        private void delProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            //получение объекта из контекста кнопки и приведение его к типу данных Товар
            Product product = btn.DataContext as Product;
            if (product == null) return;

            //проверка существования товара "из кнопки" в БДшке и удаление найденного товара
            var realProduct = Core.Context.Product.FirstOrDefault(p => p.ID == product.ID);
            if (realProduct != null)
            {
                MessageBoxResult res = MessageBox.Show("Вы действительно хотите удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    var orderProduct = Core.Context.OrderProduct.Where(op => op.ProductID == realProduct.ID).ToList();
                    if (orderProduct.Count > 0)
                    {
                        MessageBox.Show("Этот товар нельзя удалить, поскольку он есть в существующем заказе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    else
                    {
                        Core.Context.ProductSize.RemoveRange(Core.Context.ProductSize.Where(ps => ps.ProductID == realProduct.ID).ToList());

                        Core.Context.Product.Remove(realProduct);
                        Core.Context.SaveChanges();

                        LoadData();
                        MessageBox.Show("Товар успешно удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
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

        //подключение и использование созданной библиотеки
        private void testLibraryBtn_Click(object sender, RoutedEventArgs e)
        {
            WSUniversalLib.Calculation calculation = new WSUniversalLib.Calculation();

            int result = calculation.GetQuantityForOrder(1, 1, 15, 200, 10);
            if (result == -1)
                MessageBox.Show("При расчёте произошла ошибка. Проверьте входные данные.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                MessageBox.Show("Библиотека успешно подключена и работает!\n\nКоличество товара: 15\nЦена: 3691\nСкидка: 10%\nКатегория: 1\nПоставщик: 1\n\nРезультат расчёта: " + result, "Проверка библиотеки", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Shapes;

namespace YP0101_Shoes.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminEditWindow.xaml
    /// </summary>
    public partial class AdminEditWindow : Window
    {
        private int ID;
        private string mode;
        private string item;

        private bool isSaved = false;
        public bool isChanged { get; private set; } = false;

        public AdminEditWindow(int id, string i, string m)
        {
            InitializeComponent();
            this.Closing += AdminEditWindow_Closing;

            ID = id;
            mode = m;
            item = i;

            LoadData();
        }

        private void AdminEditWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (isSaved) return;

            MessageBoxResult res = MessageBox.Show("Вы действительно хотите закрыть окно редактирования?\nВведённые изменения не сохранятся.", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void LoadData()
        {
            if (item == "товары")
            {
                productsPanel.Visibility = Visibility.Visible;
                ordersPanel.Visibility = Visibility.Collapsed;

                supplierCB.ItemsSource = Core.Context.Supplier.ToList();
                categoryCB.ItemsSource = Core.Context.ProductCategory.ToList();

                if (mode == "редактирование")
                {
                    titleTBl.Text = "Редактирование товара";
                    productIDpanel.Visibility = Visibility.Visible;

                    var product = Core.Context.Product.FirstOrDefault(p => p.ID == ID);
                    if (product != null)
                    {
                        productIDTBl.Text = product.ID.ToString();
                        productArticleTB.Text = product.Article;
                        nameTB.Text = product.Name;
                        descriptionTB.Text = product.Description;
                        measureTB.Text = product.Measure;
                        priceTB.Text = product.Price.ToString();
                        discountTB.Text = product.Discount.ToString();

                        //создаём новое Bitmap-изображение с помощью ссылки из БДшки и присваиваем источнику изображения
                        imagePathTBl.Text = product.ImagePath;
                        productImg.Source = new BitmapImage(new Uri(product.ImagePath, UriKind.RelativeOrAbsolute));

                        supplierCB.SelectedValue = product.SupplierID;
                        manufacturerTB.Text = product.Manufacturer.Name;
                        categoryCB.SelectedValue = product.CategoryID;
                        sizeRowTB.Text = product.SizeRow.ToString();
                        stockQuantityTB.Text = product.StockQuantity.ToString();
                    }
                }

                else if (mode == "добавление")
                {
                    titleTBl.Text = "Добавление товара";
                    productIDpanel.Visibility = Visibility.Collapsed;

                    imagePathTBl.Text = "/Images/picture.png";
                    productImg.Source = new BitmapImage(new Uri("/Images/picture.png", UriKind.Relative));
                }

                else return;
            }

            else if (item == "заказы")
            {
                productsPanel.Visibility = Visibility.Collapsed;
                ordersPanel.Visibility = Visibility.Visible;

                statusCB.ItemsSource = Core.Context.Status.ToList();

                if (mode == "редактирование")
                {
                    titleTBl.Text = "Редактирование заказа";
                    orderIDpanel.Visibility = Visibility.Visible;

                    var order = Core.Context.Order.FirstOrDefault(o => o.ID == ID);
                    if (order != null)
                    {
                        orderIDTBl.Text = order.ID.ToString();
                        orderArticleTB.Text = order.Article;
                        orderDateDP.SelectedDate = order.OrderDate;
                        deliveryDateDP.SelectedDate = order.DeliveryDate;
                        pickupPointTB.Text = order.PickupPoint.Address;
                        statusCB.SelectedValue = order.StatusID;
                    }
                }

                else if (mode == "добавление")
                {
                    titleTBl.Text = "Добавление заказа";
                    orderIDpanel.Visibility = Visibility.Collapsed;

                    orderDateDP.SelectedDate = DateTime.Now;
                }

                else return;
            }

            else return;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (item == "товары")
            {
                if (string.IsNullOrWhiteSpace(productArticleTB.Text))
                {
                    MessageBox.Show("Введите артикул товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    productArticleTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(nameTB.Text))
                {
                    MessageBox.Show("Введите наименование товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    nameTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(descriptionTB.Text))
                {
                    MessageBox.Show("Введите описание товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    descriptionTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(measureTB.Text))
                {
                    MessageBox.Show("Введите единицу измерения товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    measureTB.Focus();
                    return;
                }

                if (!decimal.TryParse(priceTB.Text, out decimal price) || price <= 0 || price > 30000)
                {
                    MessageBox.Show("Введите неотрицательную цену товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    priceTB.Focus();
                    return;
                }

                if (!int.TryParse(discountTB.Text, out int discount) || discount <= 0 || discount > 100)
                {
                    MessageBox.Show("Введите неотрицательную скидку на товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    discountTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(sizeRowTB.Text))
                {
                    MessageBox.Show("Введите размерный ряд товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    sizeRowTB.Focus();
                    return;
                }

                if (!int.TryParse(stockQuantityTB.Text, out int stockQuantity) || stockQuantity < 0 || stockQuantity > 100000)
                {
                    MessageBox.Show("Введите неотрицательное количество товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    stockQuantityTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(manufacturerTB.Text))
                {
                    MessageBox.Show("Введите производителя товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    manufacturerTB.Focus();
                    return;
                }

                if (categoryCB.SelectedValue == null)
                {
                    MessageBox.Show("Выберите категорию товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (supplierCB.SelectedValue == null)
                {
                    MessageBox.Show("Выберите поставщика.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                //выбираем первого совпадающего по наименованию производителя и проверяем наличие в БДшке
                var prodManufacturer = Core.Context.Manufacturer.FirstOrDefault(m => m.Name == manufacturerTB.Text);
                if (prodManufacturer == null)
                {
                    MessageBox.Show("Такого производителя нет в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    manufacturerTB.Focus();
                    return;
                }

                var sizes = sizeRowTB.Text.Split(',').Select(s => double.Parse(s.Trim())).Distinct().ToList();
                var productSizes = Core.Context.Size.Where(s => sizes.Contains(s.Value)).ToList();
                if (productSizes.Count != sizes.Count)
                {
                    MessageBox.Show("Некоторые указанные размеры отсутствуют в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    sizeRowTB.Focus();
                    return;
                }

                Product product;
                if (mode == "редактирование")
                {
                    product = Core.Context.Product.FirstOrDefault(p => p.ID == ID);
                    if (product == null) return;

                    Core.Context.ProductSize.RemoveRange(Core.Context.ProductSize.Where(ps => ps.ProductID == ID).ToList());
                }
                else if (mode == "добавление")
                {
                    product = new Product();
                    Core.Context.Product.Add(product);
                }
                else return;

                product.Article = productArticleTB.Text;
                product.Name = nameTB.Text;
                product.Description = descriptionTB.Text;
                product.Measure = measureTB.Text;
                product.Price = price;
                product.Discount = discount;
                product.ImagePath = imagePathTBl.Text;
                product.SupplierID = Convert.ToInt32(supplierCB.SelectedValue);
                product.ManufacturerID = prodManufacturer.ID;
                product.CategoryID = Convert.ToInt32(categoryCB.SelectedValue);
                product.SizeRow = sizeRowTB.Text;

                Core.Context.SaveChanges();

                int quantityPerSize = stockQuantity / productSizes.Count;
                int remainder = stockQuantity % productSizes.Count;

                for (int i = 0; i < productSizes.Count; i++)
                {
                    Core.Context.ProductSize.Add(new ProductSize
                    {
                        ProductID = product.ID,
                        SizeID = productSizes[i].ID,
                        StockQuantity = quantityPerSize + (i < remainder ? 1 : 0)
                    });
                }

                Core.Context.SaveChanges();
            }

            else if (item == "заказы")
            {
                if (string.IsNullOrWhiteSpace(orderArticleTB.Text))
                {
                    MessageBox.Show("Введите артикул заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    manufacturerTB.Focus();
                    return;
                }

                if (!orderDateDP.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!deliveryDateDP.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите планируемую дату доставки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (deliveryDateDP.SelectedDate.Value < orderDateDP.SelectedDate.Value)
                {
                    MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (statusCB.SelectedValue == null)
                {
                    MessageBox.Show("Выберите статус заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                //выбираем первый совпадающий по адресу ПВЗ и проверяем наличие в БДшке
                var pickupPoint = Core.Context.PickupPoint.FirstOrDefault(m => m.Address == pickupPointTB.Text);
                if (pickupPoint == null)
                {
                    MessageBox.Show("ПВЗ с таким адресом не существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    pickupPointTB.Focus();
                    return;
                }

                if (mode == "редактирование")
                {
                    var order = Core.Context.Order.FirstOrDefault(o => o.ID == ID);
                    if (order != null)
                    {
                        //изменяем только те поля, которые предусмотрены в интерфейсе согласно заданию, остальные поля в БД nullable
                        order.Article = orderArticleTB.Text;
                        order.OrderDate = orderDateDP.SelectedDate.Value;
                        order.DeliveryDate = deliveryDateDP.SelectedDate.Value;
                        order.PickupPointID = pickupPoint.ID;
                        order.StatusID = Convert.ToInt32(statusCB.SelectedValue);
                        order.UserID = User.currentUser.ID;
                    }
                    Core.Context.SaveChanges();
                }

                else if (mode == "добавление")
                {
                    //заполняем только те поля, которые предусмотрены в интерфейсе согласно заданию, остальные поля в БД nullable
                    var order = new Order
                    {
                        Article = orderArticleTB.Text,
                        OrderDate = orderDateDP.SelectedDate.Value,
                        DeliveryDate = deliveryDateDP.SelectedDate.Value,
                        PickupPointID = pickupPoint.ID,
                        StatusID = Convert.ToInt32(statusCB.SelectedValue),
                        UserID = User.currentUser.ID,
                    };
                    Core.Context.Order.Add(order);
                    Core.Context.SaveChanges();
                }

                else return;
            }

            else return;

            isChanged = true;
            MessageBox.Show(item == "заказы" ? "Заказ успешно сохранён!" : "Товар успешно сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            isSaved = true;
            Close();
        }

        private void selectImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                string imagesFolder = System.IO.Path.GetFullPath(@"..\..\Images\");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = System.IO.Path.GetExtension(dialog.FileName);
                string fileName = Guid.NewGuid().ToString() + extension;
                string destinationPath = System.IO.Path.Combine(imagesFolder, fileName);

                File.Copy(dialog.FileName, destinationPath);

                imagePathTBl.Text = destinationPath;
                productImg.Source = new BitmapImage(new Uri(destinationPath, UriKind.Absolute));
            }
        }
    }
}

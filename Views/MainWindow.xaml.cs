
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Data.Entity;
using StroyMaterials.Data;
using StroyMaterials.Models;

namespace StroyMaterials.Views
{
    public partial class MainWindow : Window
    {
        private readonly string _role;

        public MainWindow(string fullName, string role)
        {
            InitializeComponent();

            _role = role ?? "";

            UserLabel.Text = fullName + " (" + RoleTitle(_role) + ")";

            bool admin = _role == "Admin";
            bool canFilter = _role == "Admin" || _role == "Manager";

            AddButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;

            SearchBox.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            ManufacturerFilter.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            SortBox.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;

            OrdersButton.Visibility = (_role == "Admin" || _role == "Manager") ? Visibility.Visible : Visibility.Collapsed;

            Loaded += (s, e) =>
            {
                using (var db = new StoreContext())
                {
                    ManufacturerFilter.Items.Clear();
                    ManufacturerFilter.Items.Add("Все производители");
                    foreach (var item in db.Manufacturers.OrderBy(x => x.Name).Select(x => x.Name).Distinct().ToList())
                        ManufacturerFilter.Items.Add(item);
                    ManufacturerFilter.SelectedIndex = 0;
                }
                LoadProducts();
            };
        }

        private string RoleTitle(string role)
        {
            if (role == "Admin") return "Администратор";
            if (role == "Manager") return "Менеджер";
            if (role == "Client") return "Клиент";

            return "Гость";
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = new StoreContext())
                {
                    var query = db.Products
                        .AsNoTracking()
                        .Include(x => x.Category)
                        .Include(x => x.Manufacturer)
                        .Include(x => x.Supplier)
                        .Include(x => x.Unit)
                        .AsQueryable();

                    bool canFilter = _role == "Admin" || _role == "Manager";

                    if (canFilter && !string.IsNullOrWhiteSpace(SearchBox.Text))
                    {
                        string search = SearchBox.Text.Trim().ToLower();

                        query = query.Where(x =>
                            x.Name.ToLower().Contains(search) ||
                            x.Article.ToLower().Contains(search) ||
                            (x.Description != null && x.Description.ToLower().Contains(search)) ||
                            x.Category.Name.ToLower().Contains(search) ||
                            x.Manufacturer.Name.ToLower().Contains(search) ||
                            x.Supplier.Name.ToLower().Contains(search));
                    }

                    if (canFilter)
                    {
                        string selectedDirectory = ManufacturerFilter.SelectedItem as string;
                        if (!string.IsNullOrWhiteSpace(selectedDirectory) && selectedDirectory != "Все производители")
                            query = query.Where(x => x.Manufacturer.Name == selectedDirectory);

                        string sort = (SortBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

                        if (sort == "Цена: по возрастанию")
                            query = query.OrderBy(x => x.Price);
                        else if (sort == "Цена: по убыванию")
                            query = query.OrderByDescending(x => x.Price);
                        else if (sort == "Количество: по возрастанию")
                            query = query.OrderBy(x => x.StockQuantity);
                        else if (sort == "Количество: по убыванию")
                            query = query.OrderByDescending(x => x.StockQuantity);
                        else if (sort == "Скидка: по возрастанию")
                            query = query.OrderBy(x => x.DiscountPercent);
                        else if (sort == "Скидка: по убыванию")
                            query = query.OrderByDescending(x => x.DiscountPercent);
                    }

                    var products = query.ToList();

                    ProductsGrid.ItemsSource = products;
                    ProductsCount.Text = "Найдено товаров: " + products.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить товары из базы данных.\n\n" +
                    ex.GetBaseException().Message,
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            if (IsLoaded)
                LoadProducts();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (_role != "Admin")
                return;

            var window = new ProductEditWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void Edit_Click(object sender, MouseButtonEventArgs e)
        {
            if (_role != "Admin" || ProductsGrid.SelectedItem == null)
                return;

            var product = ProductsGrid.SelectedItem as Product;

            if (product == null)
                return;

            var window = new ProductEditWindow(product.ProductId);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_role != "Admin")
                return;

            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            var product = ProductsGrid.SelectedItem as Product;

            if (product == null)
                return;

            if (MessageBox.Show(
                "Удалить товар «" + product.Name + "»?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                using (var db = new StoreContext())
                {
                    if (db.OrderItems.Any(x => x.ProductId == product.ProductId))
                    {
                        MessageBox.Show(
                            "Нельзя удалить товар, который присутствует в заказах.");

                        return;
                    }

                    var entity = db.Products.Find(product.ProductId);

                    if (entity != null)
                    {
                        db.Products.Remove(entity);
                        db.SaveChanges();
                    }
                }

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message,
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            var window = new OrdersWindow(_role);
            window.Owner = this;
            window.ShowDialog();

            LoadProducts();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            if (button == null || button.Tag == null)
                return;

            int productId = Convert.ToInt32(button.Tag);

            using (var db = new StoreContext())
            {
                var product = db.Products.Find(productId);

                if (product == null)
                {
                    MessageBox.Show("Товар не найден.");
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show("Товара нет в наличии.");
                    return;
                }

                var window = new PurchaseWindow(productId);
                window.Owner = this;

                if (window.ShowDialog() != true)
                    return;

                product = db.Products.Find(productId);

                if (product == null || product.StockQuantity < window.Quantity)
                {
                    MessageBox.Show("Недостаточно товара на складе.");
                    return;
                }

                var status = db.OrderStatuses
                    .OrderBy(x => x.OrderStatusId)
                    .FirstOrDefault();

                if (status == null)
                {
                    MessageBox.Show("В базе данных отсутствуют статусы заказов.");
                    return;
                }

                var pickup = db.PickupPoints.Find(window.PickupPointId);

                if (pickup == null)
                {
                    MessageBox.Show("Пункт выдачи не найден.");
                    return;
                }

                decimal finalPrice = product.Price *
                    (100m - product.DiscountPercent) / 100m;

                var order = new CustomerOrder
                {
                    OrderCode = "ORD-" +
                        Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper(),

                    CustomerName = window.CustomerName,
                    CustomerPhone = window.CustomerPhone,
                    PickupCode = new Random().Next(1000, 10000),
                    OrderDate = DateTime.Now,
                    PickupPointId = window.PickupPointId,
                    OrderStatusId = status.OrderStatusId
                };

                var item = new OrderItem
                {
                    CustomerOrder = order,
                    ProductId = product.ProductId,
                    Quantity = window.Quantity,
                    UnitPrice = finalPrice
                };

                product.StockQuantity -= window.Quantity;

                db.CustomerOrders.Add(order);
                db.OrderItems.Add(item);

                try
                {
                    db.SaveChanges();

                    MessageBox.Show(
                        "Заказ успешно оформлен!\n\n" +
                        "Номер заказа: " + order.OrderCode + "\n" +
                        "Код получения: " + order.PickupCode,
                        "Заказ оформлен",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.GetBaseException().Message,
                        "Ошибка оформления заказа",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }

            LoadProducts();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class ImagePathConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            string fileName = value == null
                ? ""
                : Path.GetFileName(value.ToString());

            string resources = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources");

            string imagePath = Path.Combine(resources, fileName);

            if (string.IsNullOrWhiteSpace(fileName) || !File.Exists(imagePath))
            {
                imagePath = Path.Combine(resources, "picture.png");

                if (!File.Exists(imagePath))
                    return null;
            }

            try
            {
                var image = new BitmapImage();

                image.BeginInit();
                image.UriSource = new Uri(imagePath, UriKind.Absolute);
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();

                return image;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class UnitNameConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value == null)
                return "Не указана";

            var property = value.GetType().GetProperty("Name")
                ?? value.GetType().GetProperty("UnitName");

            if (property == null)
                return value.ToString();

            var result = property.GetValue(value, null);

            return result == null ? "Не указана" : result.ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DiscountedPriceConverter : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (values == null ||
                values.Length < 2 ||
                values[0] == DependencyProperty.UnsetValue ||
                values[1] == DependencyProperty.UnsetValue)
                return "";

            decimal price;
            decimal discount;

            if (!decimal.TryParse(
                System.Convert.ToString(values[0], CultureInfo.InvariantCulture),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out price))
                return "";

            if (!decimal.TryParse(
                System.Convert.ToString(values[1], CultureInfo.InvariantCulture),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out discount))
                return "";

            decimal finalPrice = price * (100m - discount) / 100m;

            return finalPrice.ToString("N2", culture) + " руб.";
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

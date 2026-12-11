using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using StroyMaterials.Data;
using StroyMaterials.Models;

namespace StroyMaterials.Views
{
    public class ProductEditWindow : Window
    {
        private readonly StoreContext db;
        private readonly int? productId;

        private TextBox articleBox;
        private TextBox nameBox;
        private TextBox descriptionBox;
        private TextBox imageBox;
        private TextBox priceBox;
        private TextBox quantityBox;
        private TextBox discountBox;

        private ComboBox categoryBox;
        private ComboBox manufacturerBox;
        private ComboBox supplierBox;
        private ComboBox unitBox;

        private List<Category> categories;
        private List<Manufacturer> manufacturers;
        private List<Supplier> suppliers;
        private List<Unit> units;

        public ProductEditWindow()
        {
            db = new StoreContext();
            InitializeWindow();
        }

        public ProductEditWindow(int id)
        {
            db = new StoreContext();
            productId = id;
            InitializeWindow();
        }

        private void InitializeWindow()
        {
            Title = productId.HasValue ? "Редактирование товара" : "Добавление товара";
            Width = 650;
            Height = 750;
            MinWidth = 600;
            MinHeight = 650;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Brushes.White;

            LoadDirectories();

            var mainPanel = new StackPanel
            {
                Margin = new Thickness(25)
            };

            mainPanel.Children.Add(new TextBlock
            {
                Text = productId.HasValue ? "Редактирование товара" : "Добавление нового товара",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            });

            articleBox = AddTextField(mainPanel, "Артикул");
            nameBox = AddTextField(mainPanel, "Название товара");
            descriptionBox = AddTextField(mainPanel, "Описание", 70);
            imageBox = AddTextField(mainPanel, "Путь к изображению");
            categoryBox = AddComboBox(mainPanel, "Категория", categories);
            manufacturerBox = AddComboBox(mainPanel, "Производитель", manufacturers);
            supplierBox = AddComboBox(mainPanel, "Поставщик", suppliers);
            unitBox = AddComboBox(mainPanel, "Единица измерения", units);
            priceBox = AddTextField(mainPanel, "Цена");
            quantityBox = AddTextField(mainPanel, "Количество на складе");
            discountBox = AddTextField(mainPanel, "Скидка (%)");

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };

            var saveButton = new Button
            {
                Content = "Сохранить",
                Width = 120,
                Height = 35,
                Margin = new Thickness(0, 0, 10, 0)
            };

            saveButton.Click += Save_Click;

            var backButton = new Button
            {
                Content = "Назад",
                Width = 100,
                Height = 35
            };

            backButton.Click += (s, e) => Close();

            buttons.Children.Add(saveButton);
            buttons.Children.Add(backButton);
            mainPanel.Children.Add(buttons);

            Content = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = mainPanel
            };

            if (productId.HasValue)
                LoadProduct();
            else
                discountBox.Text = "0";
        }

        private void LoadDirectories()
        {
            categories = db.Categories.ToList();
            manufacturers = db.Manufacturers.ToList();
            suppliers = db.Suppliers.ToList();
            units = db.Units.ToList();
        }

        private TextBox AddTextField(Panel panel, string title, double height = 30)
        {
            panel.Children.Add(new TextBlock
            {
                Text = title,
                Margin = new Thickness(0, 5, 0, 4),
                FontWeight = FontWeights.SemiBold
            });

            var box = new TextBox
            {
                Height = height,
                Padding = new Thickness(7),
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = height > 30
            };

            panel.Children.Add(box);
            return box;
        }

        private ComboBox AddComboBox<T>(Panel panel, string title, List<T> items)
        {
            panel.Children.Add(new TextBlock
            {
                Text = title,
                Margin = new Thickness(0, 5, 0, 4),
                FontWeight = FontWeights.SemiBold
            });

            var combo = new ComboBox
            {
                Height = 32,
                Padding = new Thickness(5),
                ItemsSource = items
            };

            if (items.Count > 0)
            {
                string displayProperty = FindProperty(
                    typeof(T),
                    "Name",
                    "CategoryName",
                    "ManufacturerName",
                    "SupplierName",
                    "UnitName"
                );

                if (displayProperty != null)
                    combo.DisplayMemberPath = displayProperty;
            }

            panel.Children.Add(combo);
            return combo;
        }

        private string FindProperty(Type type, params string[] names)
        {
            foreach (var name in names)
            {
                var property = type.GetProperty(name);

                if (property != null)
                    return name;
            }

            return null;
        }

        private object GetValue(object obj, params string[] names)
        {
            foreach (var name in names)
            {
                var property = obj.GetType().GetProperty(name);

                if (property != null)
                    return property.GetValue(obj);
            }

            return null;
        }

        private int GetId(object obj)
        {
            return Convert.ToInt32(GetValue(
                obj,
                "CategoryId",
                "CategoryID",
                "ManufacturerId",
                "ManufacturerID",
                "SupplierId",
                "SupplierID",
                "UnitId",
                "UnitID",
                "Id",
                "ID"));
        }

        private void SelectItem(ComboBox combo, int id)
        {
            foreach (var item in combo.Items)
            {
                if (GetId(item) == id)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        private void LoadProduct()
        {
            var product = db.Products.FirstOrDefault(x => x.ProductId == productId.Value);

            if (product == null)
            {
                MessageBox.Show("Товар не найден.");
                Close();
                return;
            }

            articleBox.Text = product.Article;
            nameBox.Text = product.Name;
            descriptionBox.Text = product.Description;
            imageBox.Text = product.ImagePath;
            priceBox.Text = product.Price.ToString();
            quantityBox.Text = product.StockQuantity.ToString();
            discountBox.Text = product.DiscountPercent.ToString();

            SelectItem(categoryBox, product.CategoryId);
            SelectItem(manufacturerBox, product.ManufacturerId);
            SelectItem(supplierBox, product.SupplierId);
            SelectItem(unitBox, product.UnitId);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(articleBox.Text) ||
                string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Заполните артикул и название товара.");
                return;
            }

            if (categoryBox.SelectedItem == null ||
                manufacturerBox.SelectedItem == null ||
                supplierBox.SelectedItem == null ||
                unitBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию, производителя, поставщика и единицу измерения.");
                return;
            }

            decimal price;
            int quantity;
            decimal discount;

            if (!decimal.TryParse(priceBox.Text.Replace('.', ','), out price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            if (!int.TryParse(quantityBox.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            if (!decimal.TryParse(discountBox.Text.Replace('.', ','), out discount) ||
                discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100.");
                return;
            }

            try
            {
                Product product;

                if (productId.HasValue)
                {
                    product = db.Products.FirstOrDefault(x => x.ProductId == productId.Value);

                    if (product == null)
                    {
                        MessageBox.Show("Товар не найден.");
                        return;
                    }
                }
                else
                {
                    product = new Product();
                    db.Products.Add(product);
                }

                product.Article = articleBox.Text.Trim();
                product.Name = nameBox.Text.Trim();
                product.Description = descriptionBox.Text.Trim();
                product.ImagePath = imageBox.Text.Trim();
                product.Price = price;
                product.StockQuantity = quantity;
                product.DiscountPercent = discount;

                product.CategoryId = GetId(categoryBox.SelectedItem);
                product.ManufacturerId = GetId(manufacturerBox.SelectedItem);
                product.SupplierId = GetId(supplierBox.SelectedItem);
                product.UnitId = GetId(unitBox.SelectedItem);

                db.SaveChanges();

                MessageBox.Show("Товар успешно сохранён.");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения товара:\n" + ex.GetBaseException().Message);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            db.Dispose();
            base.OnClosed(e);
        }
    }
}
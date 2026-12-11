
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using StroyMaterials.Data;
using StroyMaterials.Models;

namespace StroyMaterials.Views
{
    public class PurchaseWindow : Window
    {
        private readonly StoreContext db;
        private readonly int productId;

        private TextBlock productInfo;
        private TextBox nameBox;
        private TextBox phoneBox;
        private TextBox quantityBox;
        private ComboBox pickupBox;

        public string CustomerName { get; private set; }
        public string CustomerPhone { get; private set; }
        public int Quantity { get; private set; }
        public int PickupPointId { get; private set; }

        public PurchaseWindow(int id)
        {
            db = new StoreContext();
            productId = id;

            Title = "Оформление заказа";
            Width = 440;
            Height = 570;
            MinWidth = 440;
            MinHeight = 570;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Brushes.White;
            FontFamily = new FontFamily("Calibri");

            BuildInterface();
            LoadData();
        }

        private void BuildInterface()
        {
            Grid mainGrid = new Grid();
            mainGrid.Margin = new Thickness(22);

            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            TextBlock title = new TextBlock
            {
                Text = "Оформление заказа",
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                Margin = new Thickness(0, 0, 0, 18)
            };

            Grid.SetRow(title, 0);
            mainGrid.Children.Add(title);

            productInfo = new TextBlock
            {
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245)),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 15)
            };

            Grid.SetRow(productInfo, 1);
            mainGrid.Children.Add(productInfo);

            nameBox = AddField(mainGrid, 2, "ФИО покупателя");

            phoneBox = AddField(mainGrid, 3, "Номер телефона");

            quantityBox = AddField(mainGrid, 4, "Количество товара");
            quantityBox.Text = "1";

            TextBlock pickupLabel = new TextBlock
            {
                Text = "Пункт выдачи",
                FontSize = 14,
                Margin = new Thickness(0, 12, 0, 5)
            };

            Grid.SetRow(pickupLabel, 5);
            mainGrid.Children.Add(pickupLabel);

            pickupBox = new ComboBox
            {
                Height = 36,
                FontSize = 14,
                Padding = new Thickness(6),
                DisplayMemberPath = "Address",
                SelectedValuePath = "PickupPointId"
            };

            Grid.SetRow(pickupBox, 6);
            mainGrid.Children.Add(pickupBox);

            TextBlock note = new TextBlock
            {
                Text = "После оформления сохраните номер заказа и код получения.",
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.Gray,
                FontSize = 12,
                Margin = new Thickness(0, 15, 0, 10)
            };

            Grid.SetRow(note, 7);
            mainGrid.Children.Add(note);

            Button confirmButton = new Button
            {
                Content = "Подтвердить заказ",
                Height = 42,
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Background = Brushes.DarkSlateBlue,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            confirmButton.Click += Confirm_Click;

            Grid.SetRow(confirmButton, 9);
            mainGrid.Children.Add(confirmButton);

            Content = mainGrid;
        }

        private TextBox AddField(Grid grid, int row, string label)
        {
            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 8)
            };

            TextBlock text = new TextBlock
            {
                Text = label,
                FontSize = 14,
                Margin = new Thickness(0, 5, 0, 5)
            };

            TextBox box = new TextBox
            {
                Height = 36,
                FontSize = 14,
                Padding = new Thickness(7),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            panel.Children.Add(text);
            panel.Children.Add(box);

            Grid.SetRow(panel, row);
            grid.Children.Add(panel);

            return box;
        }

        private void LoadData()
        {
            var product = db.Products.Find(productId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден.");
                Close();
                return;
            }

            decimal price = product.Price *
                (100m - product.DiscountPercent) / 100m;

            productInfo.Text =
                "Товар: " + product.Name + "\n" +
                "Цена: " + price.ToString("N2") + " руб.\n" +
                "В наличии: " + product.StockQuantity + " шт.";

            pickupBox.ItemsSource = db.PickupPoints
                .OrderBy(x => x.Address)
                .ToList();

            if (pickupBox.Items.Count > 0)
                pickupBox.SelectedIndex = 0;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            int quantity;

            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Введите ФИО покупателя.");
                nameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                MessageBox.Show("Введите номер телефона.");
                phoneBox.Focus();
                return;
            }

            string phone = phoneBox.Text.Trim();

            if (phone.Length < 5 || phone.Length > 30)
            {
                MessageBox.Show("Введите корректный номер телефона.");
                phoneBox.Focus();
                return;
            }

            if (!phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' '))
            {
                MessageBox.Show("Номер телефона содержит недопустимые символы.");
                phoneBox.Focus();
                return;
            }

            if (!int.TryParse(quantityBox.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество товара.");
                quantityBox.Focus();
                return;
            }

            if (pickupBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи.");
                return;
            }

            CustomerName = nameBox.Text.Trim();
            CustomerPhone = phone;
            Quantity = quantity;
            PickupPointId = (int)pickupBox.SelectedValue;

            DialogResult = true;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            db.Dispose();
            base.OnClosed(e);
        }
    }
}


using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using System.Collections.Generic;
using StroyMaterials.Data;
using StroyMaterials.Models;

namespace StroyMaterials.Views
{
    public class OrdersWindow : Window
    {
        private readonly StoreContext db;
        private readonly string userRole;

        private DataGrid ordersGrid;
        private DataGrid itemsGrid;
        private ComboBox statusBox;
        private TextBox orderCodeBox;
        private TextBox phoneBox;
        private TextBlock infoText;

        private CustomerOrder selectedOrder;
        private List<OrderStatus> statuses;

        public OrdersWindow(string role)
        {
            db = new StoreContext();
            userRole = role ?? "";

            Title = "Заказы";
            Width = 1100;
            Height = 700;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = System.Windows.Media.Brushes.White;

            BuildInterface();

            if (IsAdmin())
                LoadAllOrders();
        }

        private bool IsAdmin()
        {
            return userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                || userRole.Equals("Администратор", StringComparison.OrdinalIgnoreCase);
        }

        private void BuildInterface()
        {
            Grid main = new Grid();
            main.Margin = new Thickness(15);

            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(2, GridUnitType.Star) });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DockPanel titlePanel = new DockPanel
            {
                Margin = new Thickness(0, 0, 0, 15),
                LastChildFill = false
            };

            Button backButton = new Button
            {
                Content = "Назад",
                Width = 100,
                Height = 34,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            backButton.Click += (s, e) => Close();
            DockPanel.SetDock(backButton, Dock.Right);
            titlePanel.Children.Add(backButton);

            TextBlock title = new TextBlock
            {
                Text = IsAdmin() ? "Управление заказами" : "Мои заказы",
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };

            titlePanel.Children.Add(title);
            Grid.SetRow(titlePanel, 0);
            main.Children.Add(titlePanel);

            if (IsAdmin())
                BuildAdminControls(main);
            else
                BuildGuestControls(main);

            ordersGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                SelectionMode = DataGridSelectionMode.Single,
                Margin = new Thickness(0, 10, 0, 10)
            };

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Номер заказа",
                Binding = new System.Windows.Data.Binding("OrderCode"),
                Width = 130
            });

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Покупатель",
                Binding = new System.Windows.Data.Binding("CustomerName"),
                Width = 180
            });

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Телефон",
                Binding = new System.Windows.Data.Binding("CustomerPhone"),
                Width = 130
            });

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Дата заказа",
                Binding = new System.Windows.Data.Binding("OrderDate")
                {
                    StringFormat = "dd.MM.yyyy HH:mm"
                },
                Width = 140
            });

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Пункт выдачи",
                Binding = new System.Windows.Data.Binding("PickupAddress"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });

            ordersGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Статус",
                Binding = new System.Windows.Data.Binding("StatusName"),
                Width = 150
            });

            ordersGrid.SelectionChanged += OrdersGrid_SelectionChanged;

            Grid.SetRow(ordersGrid, 2);
            main.Children.Add(ordersGrid);

            TextBlock itemsTitle = new TextBlock
            {
                Text = "Состав заказа",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 5, 0, 5)
            };

            Grid.SetRow(itemsTitle, 3);
            main.Children.Add(itemsTitle);

            itemsGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                Margin = new Thickness(0, 5, 0, 10)
            };

            itemsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Товар",
                Binding = new System.Windows.Data.Binding("ProductName"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });

            itemsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Количество",
                Binding = new System.Windows.Data.Binding("Quantity"),
                Width = 120
            });

            itemsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Цена",
                Binding = new System.Windows.Data.Binding("UnitPrice")
                {
                    StringFormat = "N2"
                },
                Width = 130
            });

            itemsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Сумма",
                Binding = new System.Windows.Data.Binding("Total")
                {
                    StringFormat = "N2"
                },
                Width = 130
            });

            Grid.SetRow(itemsGrid, 4);
            main.Children.Add(itemsGrid);

            infoText = new TextBlock
            {
                Text = "",
                FontSize = 14,
                Margin = new Thickness(0, 5, 0, 5)
            };

            Grid.SetRow(infoText, 5);
            main.Children.Add(infoText);

            Content = main;
        }

        private void BuildAdminControls(Grid main)
        {
            StackPanel panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 5)
            };

            Button refreshButton = new Button
            {
                Content = "Обновить",
                Width = 110,
                Height = 32,
                Margin = new Thickness(0, 0, 10, 0)
            };

            refreshButton.Click += (s, e) => LoadAllOrders();

            statusBox = new ComboBox
            {
                Width = 190,
                Height = 32,
                Margin = new Thickness(0, 0, 10, 0),
                DisplayMemberPath = "Name",
                SelectedValuePath = "OrderStatusId"
            };

            Button changeStatusButton = new Button
            {
                Content = "Изменить статус",
                Width = 145,
                Height = 32,
                Margin = new Thickness(0, 0, 10, 0)
            };

            changeStatusButton.Click += ChangeStatus_Click;

            Button deleteButton = new Button
            {
                Content = "Удалить заказ",
                Width = 130,
                Height = 32
            };

            deleteButton.Click += DeleteOrder_Click;

            panel.Children.Add(refreshButton);
            panel.Children.Add(statusBox);
            panel.Children.Add(changeStatusButton);
            panel.Children.Add(deleteButton);

            Grid.SetRow(panel, 1);
            main.Children.Add(panel);

            try
            {
                statuses = db.OrderStatuses.ToList();
                statusBox.ItemsSource = statuses;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить статусы: " + ex.GetBaseException().Message);
            }
        }

        private void BuildGuestControls(Grid main)
        {
            StackPanel panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 5)
            };

            orderCodeBox = new TextBox
            {
                Width = 180,
                Height = 32,
                Margin = new Thickness(0, 0, 10, 0),
                Padding = new Thickness(5),
                ToolTip = "Номер заказа"
            };

            phoneBox = new TextBox
            {
                Width = 180,
                Height = 32,
                Margin = new Thickness(0, 0, 10, 0),
                Padding = new Thickness(5),
                ToolTip = "Телефон"
            };

            Button searchButton = new Button
            {
                Content = "Найти заказ",
                Width = 120,
                Height = 32
            };

            searchButton.Click += SearchGuestOrder_Click;

            panel.Children.Add(orderCodeBox);
            panel.Children.Add(phoneBox);
            panel.Children.Add(searchButton);

            Grid.SetRow(panel, 1);
            main.Children.Add(panel);
        }

        private void LoadAllOrders()
        {
            try
            {
                var orders = db.CustomerOrders
                    .Include(x => x.OrderStatus)
                    .Include(x => x.PickupPoint)
                    .OrderByDescending(x => x.OrderDate)
                    .ToList()
                    .Select(x => new OrderRow
                    {
                        CustomerOrderId = x.CustomerOrderId,
                        OrderCode = x.OrderCode,
                        CustomerName = x.CustomerName,
                        CustomerPhone = x.CustomerPhone,
                        OrderDate = x.OrderDate,
                        PickupAddress = x.PickupPoint == null ? "" : x.PickupPoint.Address,
                        StatusName = x.OrderStatus == null ? "" : x.OrderStatus.Name
                    })
                    .ToList();

                ordersGrid.ItemsSource = orders;
                itemsGrid.ItemsSource = null;
                selectedOrder = null;
                infoText.Text = "Всего заказов: " + orders.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.GetBaseException().Message);
            }
        }

        private void SearchGuestOrder_Click(object sender, RoutedEventArgs e)
        {
            string code = orderCodeBox.Text.Trim();
            string phone = phoneBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите номер заказа и телефон.");
                return;
            }

            try
            {
                var order = db.CustomerOrders
                    .Include(x => x.OrderStatus)
                    .Include(x => x.PickupPoint)
                    .FirstOrDefault(x =>
                        x.OrderCode == code &&
                        x.CustomerPhone == phone);

                if (order == null)
                {
                    ordersGrid.ItemsSource = null;
                    itemsGrid.ItemsSource = null;
                    selectedOrder = null;
                    infoText.Text = "Заказ не найден. Проверьте номер заказа и телефон.";
                    return;
                }

                selectedOrder = order;

                ordersGrid.ItemsSource = new List<OrderRow>
                {
                    new OrderRow
                    {
                        CustomerOrderId = order.CustomerOrderId,
                        OrderCode = order.OrderCode,
                        CustomerName = order.CustomerName,
                        CustomerPhone = order.CustomerPhone,
                        OrderDate = order.OrderDate,
                        PickupAddress = order.PickupPoint == null ? "" : order.PickupPoint.Address,
                        StatusName = order.OrderStatus == null ? "" : order.OrderStatus.Name
                    }
                };

                LoadOrderItems(order.CustomerOrderId);
                infoText.Text = "Заказ найден.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска заказа: " + ex.GetBaseException().Message);
            }
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ordersGrid.SelectedItem is OrderRow row)
            {
                selectedOrder = db.CustomerOrders
                    .Include(x => x.OrderItems.Select(i => i.Product))
                    .FirstOrDefault(x => x.CustomerOrderId == row.CustomerOrderId);

                if (selectedOrder != null)
                    LoadOrderItems(selectedOrder.CustomerOrderId);
            }
        }

        private void LoadOrderItems(int orderId)
        {
            try
            {
                var items = db.OrderItems
                    .Include(x => x.Product)
                    .Where(x => x.CustomerOrderId == orderId)
                    .ToList()
                    .Select(x => new OrderItemRow
                    {
                        ProductName = x.Product == null ? "Товар" : x.Product.Name,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice,
                        Total = x.Quantity * x.UnitPrice
                    })
                    .ToList();

                itemsGrid.ItemsSource = items;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава заказа: " + ex.GetBaseException().Message);
            }
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin())
                return;

            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            if (statusBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите новый статус.");
                return;
            }

            try
            {
                int statusId = (int)statusBox.SelectedValue;

                var order = db.CustomerOrders.Find(selectedOrder.CustomerOrderId);

                if (order == null)
                    return;

                order.OrderStatusId = statusId;
                db.SaveChanges();

                MessageBox.Show("Статус заказа изменён.");
                LoadAllOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса: " + ex.GetBaseException().Message);
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin())
                return;

            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранный заказ?",
                "Удаление заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var order = db.CustomerOrders
                    .Include(x => x.OrderItems)
                    .FirstOrDefault(x => x.CustomerOrderId == selectedOrder.CustomerOrderId);

                if (order == null)
                    return;

                db.OrderItems.RemoveRange(order.OrderItems.ToList());
                db.CustomerOrders.Remove(order);
                db.SaveChanges();

                selectedOrder = null;

                MessageBox.Show("Заказ удалён.");
                LoadAllOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления заказа: " + ex.GetBaseException().Message);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            db.Dispose();
            base.OnClosed(e);
        }

        private class OrderRow
        {
            public int CustomerOrderId { get; set; }
            public string OrderCode { get; set; }
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public DateTime? OrderDate { get; set; }
            public string PickupAddress { get; set; }
            public string StatusName { get; set; }
        }

        private class OrderItemRow
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Total { get; set; }
        }
    }
}

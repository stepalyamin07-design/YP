using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;
using System.Data.Entity;
using StroyMaterials.Data;
using StroyMaterials.Models;
namespace StroyMaterials.Views
{
 public partial class OrdersWindow : Window
 {
  private readonly string _role;
  public OrdersWindow(string role){InitializeComponent();_role=role;if(role!="Admin"){foreach(var b in ((System.Windows.Controls.Panel)((System.Windows.Controls.DockPanel)Content).Children[1]).Children.OfType<Button>())if(b.Content.ToString()!="Обновить")b.Visibility=Visibility.Collapsed;}Loaded+=(s,e)=>LoadOrders();}
  private void LoadOrders(){using(var db=new StoreContext()){OrdersGrid.ItemsSource=db.Orders.Include("PickupPoint").Include("Status").OrderByDescending(x=>x.OrderDate).ToList();}}
  private void Refresh_Click(object s,RoutedEventArgs e){LoadOrders();}
  private void Add_Click(object s,RoutedEventArgs e)
  {
   if(_role!="Admin")return;
   var code=Interaction.InputBox("Введите номер заказа:","Новый заказ","");
   if(string.IsNullOrWhiteSpace(code))return;
   var customer=Interaction.InputBox("ФИО клиента:","Новый заказ","");
   if(string.IsNullOrWhiteSpace(customer))return;
   using(var db=new StoreContext())
   {
    if(db.Orders.Any(x=>x.OrderCode==code)){MessageBox.Show("Такой номер заказа уже существует.");return;}
    var point=db.PickupPoints.OrderBy(x=>x.PickupPointId).FirstOrDefault();var status=db.OrderStatuses.FirstOrDefault(x=>x.Name.Contains("Новый"))??db.OrderStatuses.FirstOrDefault();
    if(point==null||status==null){MessageBox.Show("Сначала добавьте пункты выдачи и статусы.");return;}
    db.Orders.Add(new CustomerOrder{OrderCode=code,CustomerName=customer,PickupCode=new Random().Next(100,999),OrderDate=DateTime.Now,PickupPointId=point.PickupPointId,OrderStatusId=status.OrderStatusId});
    db.SaveChanges();
   }LoadOrders();
  }
  private void Edit_Click(object s,RoutedEventArgs e)
  {
   if(_role!="Admin"||OrdersGrid.SelectedItem==null)return;
   var selected=(CustomerOrder)OrdersGrid.SelectedItem;
   using(var db=new StoreContext())
   {
    var o=db.Orders.Find(selected.CustomerOrderId);if(o==null)return;
    var customer=Interaction.InputBox("ФИО клиента:","Редактирование заказа",o.CustomerName);
    if(string.IsNullOrWhiteSpace(customer))return;
    var code=Interaction.InputBox("Код получения:","Редактирование заказа",o.PickupCode.ToString());
    int pickupCode;if(!int.TryParse(code,out pickupCode)||pickupCode<0){MessageBox.Show("Код получения должен быть числом.");return;}
    var date=Interaction.InputBox("Дата заказа (ГГГГ-ММ-ДД):","Редактирование заказа",o.OrderDate.ToString("yyyy-MM-dd"));
    DateTime parsed;if(!DateTime.TryParse(date,out parsed)){MessageBox.Show("Неверная дата.");return;}
    o.CustomerName=customer;o.PickupCode=pickupCode;o.OrderDate=parsed;
    db.SaveChanges();
   }LoadOrders();
  }
  private void Status_Click(object s,RoutedEventArgs e)
  {
   if(_role!="Admin"||OrdersGrid.SelectedItem==null)return;
   var o=(CustomerOrder)OrdersGrid.SelectedItem;
   using(var db=new StoreContext())
   {
    var statuses=db.OrderStatuses.OrderBy(x=>x.OrderStatusId).ToList();
    var names=string.Join(Environment.NewLine,statuses.Select((x,i)=>(i+1)+". "+x.Name));
    var answer=Interaction.InputBox("Введите номер нового статуса:"+Environment.NewLine+names,"Изменение статуса","1");
    int n;if(!int.TryParse(answer,out n)||n<1||n>statuses.Count)return;
    var entity=db.Orders.Find(o.CustomerOrderId);entity.OrderStatusId=statuses[n-1].OrderStatusId;
    if(statuses[n-1].Name.IndexOf("выдан",StringComparison.OrdinalIgnoreCase)>=0)entity.IssueDate=DateTime.Now;
    db.SaveChanges();
   }LoadOrders();
  }
  private void Delete_Click(object s,RoutedEventArgs e)
  {
   if(_role!="Admin"||OrdersGrid.SelectedItem==null)return;
   var o=(CustomerOrder)OrdersGrid.SelectedItem;
   if(MessageBox.Show("Удалить заказ №"+o.OrderCode+"?","Подтверждение",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
   using(var db=new StoreContext()){var entity=db.Orders.Find(o.CustomerOrderId);if(entity!=null){db.Orders.Remove(entity);db.SaveChanges();}}
   LoadOrders();
  }
 }
}

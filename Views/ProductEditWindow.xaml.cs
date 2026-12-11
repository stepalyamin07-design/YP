using System;
using System.Linq;
using System.Windows;
using StroyMaterials.Data;
using StroyMaterials.Models;
namespace StroyMaterials.Views
{
 public partial class ProductEditWindow : Window
 {
  private readonly int? _id;
  public ProductEditWindow(int? id=null)
  {
   InitializeComponent(); _id=id;
   using(var db=new StoreContext())
   {
    CategoryBox.ItemsSource=db.Categories.OrderBy(x=>x.Name).ToList();
    ManufacturerBox.ItemsSource=db.Manufacturers.OrderBy(x=>x.Name).ToList();
    SupplierBox.ItemsSource=db.Suppliers.OrderBy(x=>x.Name).ToList();
    UnitBox.ItemsSource=db.Units.OrderBy(x=>x.Name).ToList();
    if(id.HasValue)
    {
     var p=db.Products.Find(id.Value);
     if(p!=null){ArticleBox.Text=p.Article;NameBox.Text=p.Name;CategoryBox.SelectedValue=p.CategoryId;ManufacturerBox.SelectedValue=p.ManufacturerId;SupplierBox.SelectedValue=p.SupplierId;UnitBox.SelectedValue=p.UnitId;PriceBox.Text=p.Price.ToString();StockBox.Text=p.StockQuantity.ToString();DiscountBox.Text=p.DiscountPercent.ToString();DescriptionBox.Text=p.Description;}
    }
   }
  }
  private void Save_Click(object sender,RoutedEventArgs e)
  {
   decimal price,discount; int stock;
   if(string.IsNullOrWhiteSpace(ArticleBox.Text)||string.IsNullOrWhiteSpace(NameBox.Text)||CategoryBox.SelectedValue==null||ManufacturerBox.SelectedValue==null||SupplierBox.SelectedValue==null||UnitBox.SelectedValue==null||!decimal.TryParse(PriceBox.Text,out price)||price<0||!int.TryParse(StockBox.Text,out stock)||stock<0||!decimal.TryParse(DiscountBox.Text,out discount)||discount<0||discount>100)
   {MessageBox.Show("Заполните обязательные поля. Цена и остаток не могут быть отрицательными, скидка должна быть от 0 до 100%.");return;}
   using(var db=new StoreContext())
   {
    var duplicate=db.Products.Any(x=>x.Article==ArticleBox.Text.Trim()&&(!_id.HasValue||x.ProductId!=_id.Value));
    if(duplicate){MessageBox.Show("Товар с таким артикулом уже существует.");return;}
    Product p=_id.HasValue?db.Products.Find(_id.Value):new Product();
    if(p==null)return;
    p.Article=ArticleBox.Text.Trim();p.Name=NameBox.Text.Trim();p.CategoryId=(int)CategoryBox.SelectedValue;p.ManufacturerId=(int)ManufacturerBox.SelectedValue;p.SupplierId=(int)SupplierBox.SelectedValue;p.UnitId=(int)UnitBox.SelectedValue;p.Price=price;p.StockQuantity=stock;p.DiscountPercent=discount;p.Description=DescriptionBox.Text;
    if(!_id.HasValue)db.Products.Add(p);
    db.SaveChanges();
   }
   DialogResult=true;
  }
 }
}

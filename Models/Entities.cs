
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterials.Models
{
    [Table("Users")]
    public class AppUser
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Login { get; set; }

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required, MaxLength(30)]
        public string Role { get; set; }

        [Required, MaxLength(200)]
        public string FullName { get; set; }
    }

    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
            = new HashSet<Product>();
    }

    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
            = new HashSet<Product>();
    }

    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
            = new HashSet<Product>();
    }

    public class Unit
    {
        [Key]
        public int UnitId { get; set; }

        [Required, MaxLength(30)]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
            = new HashSet<Product>();
    }

    public class PickupPoint
    {
        [Key]
        public int PickupPointId { get; set; }

        [Required, MaxLength(300)]
        public string Address { get; set; }

        public virtual ICollection<CustomerOrder> Orders { get; set; }
            = new HashSet<CustomerOrder>();
    }

    public class OrderStatus
    {
        [Key]
        public int OrderStatusId { get; set; }

        [Required, MaxLength(60)]
        public string Name { get; set; }

        public virtual ICollection<CustomerOrder> Orders { get; set; }
            = new HashSet<CustomerOrder>();
    }

    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(50)]
        public string Article { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ImagePath { get; set; }

        public int CategoryId { get; set; }

        public int ManufacturerId { get; set; }

        public int SupplierId { get; set; }

        public int UnitId { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public decimal DiscountPercent { get; set; }

        [NotMapped]
        public bool IsHighDiscount
        {
            get { return DiscountPercent > 12m; }
        }

        public virtual Category Category { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }

        public virtual Supplier Supplier { get; set; }

        public virtual Unit Unit { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new HashSet<OrderItem>();
    }

    [Table("Orders")]
    public class CustomerOrder
    {
        [Key]
        public int CustomerOrderId { get; set; }

        [Required, MaxLength(50)]
        public string OrderCode { get; set; }

        [MaxLength(200)]
        public string CustomerName { get; set; }

        [MaxLength(30)]
        public string CustomerPhone { get; set; }

        public int PickupCode { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? IssueDate { get; set; }

        public int PickupPointId { get; set; }

        public int OrderStatusId { get; set; }

        public virtual PickupPoint PickupPoint { get; set; }

        public virtual OrderStatus OrderStatus { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new HashSet<OrderItem>();
    }

    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int CustomerOrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public virtual CustomerOrder CustomerOrder { get; set; }

        public virtual Product Product { get; set; }
    }
}

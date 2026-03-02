using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    abstract class User
    {
        public int Id;
        public string Name;
        public string Email;
        private string _password; 

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public User(int id, string name, string email, string password)
        {
            Id = id;
            Name = name;
            Email = email;
            _password = password;
        }

        public void Login()
        {
            if (Email.Contains("@") && Password.Length >= 6)
                Console.WriteLine("Login successful.");
            else
                Console.WriteLine("Invalid email or password.");
        }

        public void Logout()
        {
            Console.WriteLine("Logout successful.");
        }

        public abstract void ShowDashboard();
    }

    class Admin : User
    {
        public Admin(int id, string name, string email, string password)
            : base(id, name, email, password) { }

        public override void ShowDashboard()
        {
            Console.WriteLine($"Admin Dashboard: {Name}");
        }
    }

    class Customer : User
    {
        public Customer(int id, string name, string email, string password)
            : base(id, name, email, password) { }

        public override void ShowDashboard()
        {
            Console.WriteLine($"Customer Dashboard: {Name}");
        }
    }

    // --------------------------- Product & Category ---------------------------
    partial class Product
    {
        public int Id;
        public string Name;
        public int Price;
        public int Stock;
        public string Category;

        public Product(int id, string name, int price, int stock, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }
    }

    partial class Product
    {
        public void DisplayInfo()
        {
            Console.WriteLine($"Product ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Stock: {Stock}");
            Console.WriteLine($"Category: {Category}");
        }
    }

    class Category
    {
        public int Id;
        public string Name;
        public List<Product> Products = new List<Product>();

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void DisplayProducts()
        {
            Console.WriteLine($"Category: {Name}");
            foreach (var p in Products)
                Console.WriteLine($"- {p.Name} | Price: {p.Price} | Stock: {p.Stock}");
        }
    }

    // --------------------------- Shopping Cart ---------------------------
    class ShoppingCart
    {
        public Customer Customer;
        public List<(Product product, int quantity)> Items = new List<(Product, int)>();

        public ShoppingCart(Customer customer)
        {
            Customer = customer;
        }

        public void AddProduct(Product product, int quantity)
        {
            Items.Add((product, quantity));
        }

        public void RemoveProduct(Product product)
        {
            Items.RemoveAll(i => i.product == product);
        }

        public void CalculateTotal()
        {
            int total = Items.Sum(i => i.product.Price * i.quantity);
            Console.WriteLine($"Total Price: {total}");
        }
    }

    // --------------------------- Order ---------------------------
    class Order
    {
        public int OrderID;
        public Customer Customer;
        public List<(Product product, int quantity)> OrderItems = new List<(Product, int)>();
        public OrderStatus Status;

        public Order(int orderId, Customer customer)
        {
            OrderID = orderId;
            Customer = customer;
            Status = OrderStatus.Pending;
        }

        public void PlaceOrder()
        {
            Console.WriteLine($"Order placed for {Customer.Name} with Order ID: {OrderID}");
        }

        public void CancelOrder()
        {
            Status = OrderStatus.Cancelled;
            Console.WriteLine($"Order with Order ID: {OrderID} has been cancelled.");
        }

        public void PrintInvoice()
        {
            Console.WriteLine($"Order ID: {OrderID}");
            Console.WriteLine($"Customer Name: {Customer.Name}");
            Console.WriteLine($"Order Status: {Status}");
            foreach (var item in OrderItems)
                Console.WriteLine($"- {item.product.Name} x {item.quantity} = {item.product.Price * item.quantity}");
        }
    }

    enum OrderStatus
    {
        Pending,
        Shipped,
        Delivered,
        Cancelled
    }

    // --------------------------- Payment ---------------------------
    abstract class Payment
    {
        public abstract void Pay();
    }

    class CreditCardPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment made using Credit Card.");
        }
    }

    class CashPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment made using Cash.");
        }
    }

    class PaypalPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment made using PayPal.");
        }
    }
}

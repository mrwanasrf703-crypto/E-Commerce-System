namespace ConsoleApp19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --------------------------- إنشاء Users ---------------------------
            Admin admin = new Admin(1, "AdminUser", "admin@gmail.com", "admin123");
            Customer customer = new Customer(2, "Ali", "ali@gmail.com", "ali1234");

            admin.ShowDashboard();
            customer.ShowDashboard();

            admin.Login();
            customer.Login();

            Console.WriteLine();

            // --------------------------- إنشاء Categories ---------------------------
            Category electronics = new Category(1, "Electronics");
            Category clothing = new Category(2, "Clothing");

            // --------------------------- إنشاء Products ---------------------------
            Product p1 = new Product(101, "Laptop", 1500, 10, "Electronics");
            Product p2 = new Product(102, "Smartphone", 800, 20, "Electronics");
            Product p3 = new Product(201, "T-Shirt", 30, 50, "Clothing");

            electronics.Products.Add(p1);
            electronics.Products.Add(p2);
            clothing.Products.Add(p3);

            // --------------------------- عرض المنتجات ---------------------------
            electronics.DisplayProducts();
            clothing.DisplayProducts();

            Console.WriteLine();

            // --------------------------- ShoppingCart ---------------------------
            ShoppingCart cart = new ShoppingCart(customer);
            cart.AddProduct(p1, 1);
            cart.AddProduct(p3, 2);

            cart.CalculateTotal();


            Console.WriteLine();

            // --------------------------- إنشاء Order ---------------------------
            Order order = new Order(1001, customer);
            order.OrderItems.Add((p1, 1));
            order.OrderItems.Add((p3, 2));

            order.PlaceOrder();
            order.PrintInvoice();

            Console.WriteLine();

            // --------------------------- تجربة الدفع ---------------------------
            Payment payment1 = new CreditCardPayment();
            payment1.Pay();

            Payment payment2 = new PaypalPayment();
            payment2.Pay();

            Payment payment3 = new CashPayment();
            payment3.Pay();

            Console.WriteLine();

            // --------------------------- تجربة Logout ---------------------------
            admin.Logout();
            customer.Logout();
        }
    }
}

using System;
using System.Collections.Generic;

class Product
{
    public string Name;
    public double Price;

    public Product(string name, double price)
   
     {
        Name = name;
        Price = price;
       }
}

class OrderItem
{
    public Product Product;
    public int Quantity;

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public double GetSum()
    {
        return Product.Price * Quantity;
    }
}

interface IPayment
{
    void ProcessPayment(double amount);
}

class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Оплата картой: " + amount);
    }
}

class PayPalPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Оплата PayPal: " + amount);
    }
}

class BankTransferPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Банковский перевод: " + amount);
    }
}

interface IDelivery
{
    void DeliverOrder();
}

class CourierDelivery : IDelivery
{
    public void DeliverOrder()
    {
        Console.WriteLine("Курьер доставит заказ");
    }
}

class PostDelivery : IDelivery
{
    public void DeliverOrder()
    {
        Console.WriteLine("Доставка почтой");
    }
}

class PickUpPointDelivery : IDelivery
{
    public void DeliverOrder()
    {
        Console.WriteLine("Самовывоз");
    }
}

interface INotification
{
    void Send(string message);
}

class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Email: " + message);
    }
}

class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS: " + message);
    }
}

interface IDiscountRule
{
    double Apply(double total);
}

class PercentDiscount : IDiscountRule
{
    private double percent;

    public PercentDiscount(double percent)
    {
        this.percent = percent;
    }

    public double Apply(double total)
    {
        return total - total * percent;
    }
}

class FixedDiscount : IDiscountRule
{
    private double value;

    public FixedDiscount(double value)
    {
        this.value = value;
    }

    public double Apply(double total)
    {
        return total - value;
    }
}

class DiscountCalculator
{
    private List<IDiscountRule> rules = new List<IDiscountRule>();

    public void AddRule(IDiscountRule rule)
    {
        rules.Add(rule);
    }

    public double Calculate(double total)
    {
        for (int i = 0; i < rules.Count; i++)
            total = rules[i].Apply(total);

        return total;
    }
}

class Order
{
    private List<OrderItem> items = new List<OrderItem>();
    private IPayment payment;
    private IDelivery delivery;
    private INotification notification;
    private DiscountCalculator discountCalculator;

    public Order(IPayment payment, IDelivery delivery, INotification notification, DiscountCalculator discountCalculator)
    {
        this.payment = payment;
        this.delivery = delivery;
        this.notification = notification;
        this.discountCalculator = discountCalculator;
    }

    public void AddItem(Product product, int quantity)

    {
        items.Add(new OrderItem(product, quantity));
    }

    public double GetTotal()
    {
        double total = 0;

        for (int i = 0; i < items.Count; i++)
            total += items[i].GetSum();

        return total;
    }

    public void Checkout()
     {
        double total = GetTotal();
        total = discountCalculator.Calculate(total);

        payment.ProcessPayment(total);
        delivery.DeliverOrder();
        notification.Send("Заказ оформлен. Сумма: " + total);
    }
}

class Program
{
    static void Main() 


     {
        IPayment payment = new CreditCardPayment();
        IDelivery delivery = new CourierDelivery();
        INotification notification = new EmailNotification();

        DiscountCalculator discount = new DiscountCalculator();
        discount.AddRule(new PercentDiscount(0.1));
        discount.AddRule(new FixedDiscount(50));

        Order order = new Order(payment, delivery, notification, discount);

        order.AddItem(new Product("Телефон", 1000), 1);
        order.AddItem(new Product("Мышка", 100), 2);

        order.Checkout();
    }
}

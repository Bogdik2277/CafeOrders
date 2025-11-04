using System;

namespace PatternsDemo
{
    public interface IBeverage
    {
        string GetDescription();
        double Cost();
    }

    public class Espresso : IBeverage
    {
        public string GetDescription() => "Эспрессо";
        public double Cost() => 300;
    }

    public class Tea : IBeverage
    {
        public string GetDescription() => "Чай";
        public double Cost() => 200;
    }

    public class Latte : IBeverage
    {
        public string GetDescription() => "Латте";
        public double Cost() => 350;
    }

    public class Mocha : IBeverage
    {
        public string GetDescription() => "Мокко";
        public double Cost() => 380;
    }

    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;
        public BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }
        public virtual string GetDescription() => _beverage.GetDescription();
        public virtual double Cost() => _beverage.Cost();
    }

    public class Milk : BeverageDecorator
    {
        public Milk(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Молоко";
        public override double Cost() => _beverage.Cost() + 50;
    }

    public class Sugar : BeverageDecorator
    {
        public Sugar(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Сахар";
        public override double Cost() => _beverage.Cost() + 20;
    }

    public class WhippedCream : BeverageDecorator
    {
        public WhippedCream(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Взбитые сливки";
        public override double Cost() => _beverage.Cost() + 70;
    }

    public class Caramel : BeverageDecorator
    {
        public Caramel(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Карамель";
        public override double Cost() => _beverage.Cost() + 80;
    }

    public class Vanilla : BeverageDecorator
    {
        public Vanilla(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Ваниль";
        public override double Cost() => _beverage.Cost() + 60;
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }

    public class KaspiPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"[Kaspi Bank] Оплата {amount} тг успешно выполнена через Kaspi.");
        }
    }

    public class HalykPaymentService
    {
        public void MakeTransaction(double totalAmount)
        {
            Console.WriteLine($"[Halyk Bank] Транзакция на сумму {totalAmount} тг выполнена успешно.");
        }
    }

    public class HalykPaymentAdapter : IPaymentProcessor
    {
        private readonly HalykPaymentService _halykService;
        public HalykPaymentAdapter(HalykPaymentService halykService)
        {
            _halykService = halykService;
        }
        public void ProcessPayment(double amount)
        {
            _halykService.MakeTransaction(amount);
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("=== ДЕКОРАТОР ===");
            IBeverage beverage = new Latte();
            beverage = new Vanilla(beverage);
            beverage = new Milk(beverage);
            beverage = new Sugar(beverage);
            beverage = new Caramel(beverage);

            Console.WriteLine($"Ваш напиток: {beverage.GetDescription()}");
            Console.WriteLine($"Итоговая стоимость: {beverage.Cost()} тг");

            Console.WriteLine("\n=== АДАПТЕР ===");
            IPaymentProcessor kaspi = new KaspiPaymentProcessor();
            IPaymentProcessor halyk = new HalykPaymentAdapter(new HalykPaymentService());

            Console.WriteLine("Выберите способ оплаты (1 - Kaspi Bank, 2 - Halyk Bank): ");
            string? choice = Console.ReadLine();

            double amount = beverage.Cost();
            switch (choice)
            {
                case "1":
                    kaspi.ProcessPayment(amount);
                    break;
                case "2":
                    halyk.ProcessPayment(amount);
                    break;
                default:
                    Console.WriteLine("Неизвестный способ оплаты.");
                    break;
            }

            Console.WriteLine("\nРабота завершена успешно ✅");
        }
    }
}

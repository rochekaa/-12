using System;
using System.Collections.Generic;

public class Client
{
    public int id;
    public string name;
    public string phone;
    public string email;
    public string address;
    public DateTime regDate;
    public List<Order> orders = new List<Order>();

    public void AddOrder(Order order)
    {
        orders.Add(order);
    }

    public List<Order> GetOrderHistory()
    {
        return orders;
    }

    public void UpdateContact(string newPhone, string newEmail)
    {
        phone = newPhone;
        email = newEmail;
    }

    public double GetDiscount()
    {
        if (orders.Count >= 10) return 0.15;
        if (orders.Count >= 5) return 0.10;
        if (orders.Count >= 3) return 0.05;
        return 0.0;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Клиент: {name}, Телефон: {phone}, Заказов: {orders.Count}");
    }
}

public class Order
{
    public int orderNumber;
    public DateTime acceptDate;
    public DateTime giveDate;
    public string status;
    public double cost;
    public string notes;
    public Client client;
    public Employee employee;
    public List<Garment> garments = new List<Garment>();

    public void CalculateCost()
    {
        double total = 0;
        foreach (Garment garment in garments)
        {
            total += garment.GetPrice();
        }
        cost = total * (1 - client.GetDiscount());
    }

    public void ChangeStatus(string newStatus)
    {
        status = newStatus;
    }

    public void AddGarment(Garment garment)
    {
        garments.Add(garment);
    }

    public void PrintCheck()
    {
        Console.WriteLine($"Чек заказа {orderNumber}");
        Console.WriteLine($"Клиент: {client.name}");
        Console.WriteLine($"Стоимость: {cost} руб.");
        Console.WriteLine($"Статус: {status}");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Заказ №{orderNumber}, Статус: {status}, Стоимость: {cost} руб.");
    }
}

public class Garment
{
    public int id;
    public string type;
    public string material;
    public string color;
    public string size;
    public string condition;

    public string GetProcessType()
    {
        if (material == "Шелк") return "Щадящая";
        if (material == "Шерсть") return "Сухая";
        if (material == "Кожа") return "Специальная";
        return "Обычная";
    }

    public void CheckCondition()
    {
        Console.WriteLine($"Состояние: {condition}");
    }

    public int GetProcessTime()
    {
        if (type == "Пальто") return 120;
        if (type == "Костюм") return 90;
        if (type == "Платье") return 60;
        return 45;
    }

    public double GetPrice()
    {
        if (type == "Пальто") return 1500;
        if (type == "Костюм") return 1000;
        if (type == "Платье") return 800;
        return 500;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Изделие: {type}, Материал: {material}, Цвет: {color}");
    }
}

public class Employee
{
    public int id;
    public string name;
    public string position;
    public string phone;
    public double salary;
    public DateTime hireDate;

    public void TakeOrder(Order order)
    {
        order.employee = this;
        order.ChangeStatus("Принят");
    }

    public void ProcessGarment(Garment garment)
    {
        Console.WriteLine($"Обрабатывается: {garment.type}");
    }

    public void ChangeOrderStatus(Order order, string newStatus)
    {
        order.ChangeStatus(newStatus);
    }

    public double CalculateSalary()
    {
        return salary;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Сотрудник: {name}, Должность: {position}, Зарплата: {salary} руб.");
    }
}

public class Service
{
    public int id;
    public string name;
    public string description;
    public double price;
    public int time;
    public string category;

    public void AddService()
    {
        Console.WriteLine($"Услуга {name} добавлена");
    }

    public void UpdatePrice(double newPrice)
    {
        price = newPrice;
    }

    public int CalculateTime()
    {
        return time;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Услуга: {name}, Цена: {price} руб., Время: {time} мин");
    }
}

public class Equipment
{
    public int id;
    public string name;
    public string type;
    public string status;
    public DateTime lastService;
    public int resource;

    public void StartProcess()
    {
        Console.WriteLine($"Оборудование {name} запущено");
    }

    public void CheckStatus()
    {
        Console.WriteLine($"Статус оборудования: {status}");
    }

    public void PlanService()
    {
        lastService = DateTime.Now.AddDays(30);
        Console.WriteLine("Обслуживание запланировано");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Оборудование: {name}, Тип: {type}, Статус: {status}");
    }
}

public class Warehouse
{
    public int id;
    public string name;
    public double area;
    public int capacity;
    public string address;
    public List<Chemical> chemicals = new List<Chemical>();

    public void AddChemical(Chemical chemical)
    {
        chemicals.Add(chemical);
    }

    public bool CheckStock()
    {
        return chemicals.Count > 0;
    }

    public void UpdateStock()
    {
        Console.WriteLine("Остатки обновлены");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Склад: {name}, Адрес: {address}, Площадь: {area} м²");
    }
}

public class Chemical
{
    public int id;
    public string name;
    public string type;
    public double quantity;
    public string unit;
    public DateTime expiryDate;

    public void Use(double amount)
    {
        if (amount <= quantity)
        {
            quantity -= amount;
            Console.WriteLine($"Использовано {amount} {unit} {name}");
        }
    }

    public bool CheckExpiry()
    {
        return DateTime.Now <= expiryDate;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Химикат: {name}, Количество: {quantity} {unit}");
    }
}

class Program
{
    static void Main()
    {

        //клиент
        Client client1 = new Client();
        client1.id = 1;
        client1.name = "Иван Иванов";
        client1.phone = "89161234567";
        client1.email = "ivan@mail.ru";
        client1.address = "ул. Ленина, 1";
        client1.regDate = DateTime.Now;

        //сотрудник
        Employee employee1 = new Employee();
        employee1.id = 1;
        employee1.name = "Мария Петрова";
        employee1.position = "Оператор";
        employee1.phone = "89031112233";
        employee1.salary = 35000;
        employee1.hireDate = DateTime.Now;

        //изделие
        Garment garment1 = new Garment();
        garment1.id = 1;
        garment1.type = "Пальто";
        garment1.material = "Шерсть";
        garment1.color = "Черный";
        garment1.size = "48";
        garment1.condition = "Хорошее";

        Garment garment2 = new Garment();
        garment2.id = 2;
        garment2.type = "Платье";
        garment2.material = "Шелк";
        garment2.color = "Синее";
        garment2.size = "44";
        garment2.condition = "Отличное";

        //заказ
        Order order1 = new Order();
        order1.orderNumber = 1001;
        order1.acceptDate = DateTime.Now;
        order1.giveDate = DateTime.Now.AddDays(3);
        order1.status = "Новый";
        order1.client = client1;
        order1.employee = employee1;

        //добавляем, убираем
        order1.AddGarment(garment1);
        order1.AddGarment(garment2);
        client1.AddOrder(order1);
        employee1.TakeOrder(order1);
        order1.CalculateCost();

        //услуга
        Service service1 = new Service();
        service1.id = 1;
        service1.name = "Химическая чистка";
        service1.description = "Полная чистка изделия";
        service1.price = 1000;
        service1.time = 120;
        service1.category = "Основная";

        //оборудование
        Equipment equipment1 = new Equipment();
        equipment1.id = 1;
        equipment1.name = "Чистящая машина";
        equipment1.type = "Промышленная";
        equipment1.status = "Работает";
        equipment1.lastService = DateTime.Now.AddDays(-10);
        equipment1.resource = 5000;

        //склад
        Warehouse warehouse1 = new Warehouse();
        warehouse1.id = 1;
        warehouse1.name = "Основной склад";
        warehouse1.area = 50.5;
        warehouse1.capacity = 1000;
        warehouse1.address = "ул. Заводская, 15";

        //химикат
        Chemical chemical1 = new Chemical();
        chemical1.id = 1;
        chemical1.name = "Очиститель";
        chemical1.type = "Универсальный";
        chemical1.quantity = 100;
        chemical1.unit = "литр";
        chemical1.expiryDate = DateTime.Now.AddYears(1);

        warehouse1.AddChemical(chemical1);

      
        Console.WriteLine("Обьекты");
        client1.PrintInfo();
        employee1.PrintInfo();
        order1.PrintInfo();
        garment1.PrintInfo();
        garment2.PrintInfo();
        service1.PrintInfo();
        equipment1.PrintInfo();
        warehouse1.PrintInfo();
        chemical1.PrintInfo();
      
        Console.WriteLine("\nМетоды");
        Console.WriteLine($"Скидка клиента: {client1.GetDiscount() * 100}%");
        Console.WriteLine($"Тип обработки пальто: {garment1.GetProcessType()}");
        Console.WriteLine($"Тип обработки платья: {garment2.GetProcessType()}");
        garment1.CheckCondition();
        equipment1.StartProcess();
        equipment1.CheckStatus();
     

        
        Console.WriteLine("\nЧЕК");
        order1.PrintCheck();

        Console.WriteLine("\nХИмикаты");
        Console.WriteLine($"Химикат годен: {chemical1.CheckExpiry()}");
        chemical1.Use(5);
        chemical1.PrintInfo();
  

        Console.ReadLine(); // Чтобы консоль не закрывалась сразу
    }
}
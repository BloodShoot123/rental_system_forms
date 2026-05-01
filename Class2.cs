// Services.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public static class AuthService
{
    private static List<User> _users = new();
    private static User? _currentUser;

    public static User? CurrentUser => _currentUser;

    static AuthService()
    {
        // Демо менеджер
        _users.Add(new User
        {
            Email = "manager@rental.ru",
            PasswordHash = HashPassword("123"),
            FullName = "Менеджер Системы",
            IsManager = true
        });

        // Демо пользователь
        _users.Add(new User
        {
            Email = "user@mail.ru",
            PasswordHash = HashPassword("123"),
            FullName = "Иванов Иван Иванович",
            Passport = "4012345678",
            BirthDate = new DateTime(1990, 5, 15),
            Phone = "+79161234567",
            IsManager = false
        });
    }

    public static string HashPassword(string pwd) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(pwd)));

    public static bool Register(User u)
    {
        if (_users.Any(x => x.Email == u.Email)) return false;
        if ((DateTime.Today - u.BirthDate).Days < 18 * 365) return false;
        u.PasswordHash = HashPassword(u.PasswordHash);
        _users.Add(u);
        return true;
    }

    public static bool Login(string email, string pwd)
    {
        var u = _users.FirstOrDefault(x => x.Email == email && x.PasswordHash == HashPassword(pwd));
        if (u == null) return false;
        _currentUser = u;
        return true;
    }
}

public static class InventoryService
{
    private static List<Equipment> _equipment = new();
    private static List<EquipmentInstance> _instances = new();
    private static List<RentalOrder> _orders = new();
    private static int _nextOrderId = 1;

    static InventoryService()
    {
        // Инициализация данных - РАСШИРЕННЫЙ КАТАЛОГ
        var equipmentList = new List<Equipment>
        {
            // ПАЛАТКИ
            new Equipment
            {
                Id = 1,
                Name = "Палатка MSR Hubba Hubba NX 2",
                Category = "Палатка",
                Brand = "MSR",
                DailyRate = 1200,
                Deposit = 25000,
                WeightKg = 1.72,
                Description = "2-местная, 3-сезонная, сверхлегкая",
                Size = "220×130×105 см"
            },
            new Equipment
            {
                Id = 2,
                Name = "Палатка Big Agnes Copper Spur HV UL2",
                Category = "Палатка",
                Brand = "Big Agnes",
                DailyRate = 1500,
                Deposit = 30000,
                WeightKg = 1.27,
                Description = "2-местная, ультралегкая, с двумя входами",
                Size = "213×132×102 см"
            },
            new Equipment
            {
                Id = 3,
                Name = "Палатка Hilleberg Nallo 2 GT",
                Category = "Палатка",
                Brand = "Hilleberg",
                DailyRate = 1800,
                Deposit = 45000,
                WeightKg = 2.8,
                Description = "2-местная, 4-сезонная, для экстремальных условий",
                Size = "210×120×100 см"
            },
            new Equipment
            {
                Id = 4,
                Name = "Палатка Marmot Tungsten 3P",
                Category = "Палатка",
                Brand = "Marmot",
                DailyRate = 1000,
                Deposit = 22000,
                WeightKg = 2.6,
                Description = "3-местная, для семьи, с тамбуром",
                Size = "228×198×122 см"
            },
            
            // СПАЛЬНИКИ
            new Equipment
            {
                Id = 5,
                Name = "Спальник Marmot Never Summer 0",
                Category = "Спальник",
                Brand = "Marmot",
                DailyRate = 800,
                Deposit = 18000,
                WeightKg = 1.95,
                Description = "Температура комфорта: -5°C, экстремум: -18°C",
                Size = "87×63×35 см (в сложенном виде)"
            },
            new Equipment
            {
                Id = 6,
                Name = "Спальник The North Face Inferno -20",
                Category = "Спальник",
                Brand = "The North Face",
                DailyRate = 1200,
                Deposit = 28000,
                WeightKg = 2.1,
                Description = "Экстремальный, температура комфорта: -20°C",
                Size = "90×65×38 см"
            },
            new Equipment
            {
                Id = 7,
                Name = "Спальник Sea to Summit Spark SP III",
                Category = "Спальник",
                Brand = "Sea to Summit",
                DailyRate = 900,
                Deposit = 22000,
                WeightKg = 0.68,
                Description = "Ультралегкий, температура комфорта: +2°C",
                Size = "45×18 см (в упаковке)"
            },
            new Equipment
            {
                Id = 8,
                Name = "Спальник Exped DownMat Lite 300",
                Category = "Спальник",
                Brand = "Exped",
                DailyRate = 700,
                Deposit = 15000,
                WeightKg = 1.2,
                Description = "Летний, температура комфорта: +10°C",
                Size = "85×60×30 см"
            },
            
            // РЮКЗАКИ
            new Equipment
            {
                Id = 9,
                Name = "Рюкзак Osprey Atmos AG 65",
                Category = "Рюкзак",
                Brand = "Osprey",
                DailyRate = 600,
                Deposit = 15000,
                WeightKg = 1.96,
                Description = "65 литров, антигравитационная система",
                Size = "65 л"
            },
            new Equipment
            {
                Id = 10,
                Name = "Рюкзак Deuter Aircontact Lite 65+10",
                Category = "Рюкзак",
                Brand = "Deuter",
                DailyRate = 500,
                Deposit = 12000,
                WeightKg = 2.1,
                Description = "65-75 литров, система вентиляции спины",
                Size = "65-75 л"
            },
            new Equipment
            {
                Id = 11,
                Name = "Рюкзак Gregory Baltoro 65",
                Category = "Рюкзак",
                Brand = "Gregory",
                DailyRate = 650,
                Deposit = 16000,
                WeightKg = 2.0,
                Description = "65 литров, система распределения веса",
                Size = "65 л"
            },
            new Equipment
            {
                Id = 12,
                Name = "Рюкзак Arc'teryx Bora AR 63",
                Category = "Рюкзак",
                Brand = "Arc'teryx",
                DailyRate = 800,
                Deposit = 25000,
                WeightKg = 2.2,
                Description = "63 литра, для технического альпинизма",
                Size = "63 л"
            },
            
            // ГОРЕЛКИ И КУХНЯ
            new Equipment
            {
                Id = 13,
                Name = "Газовая горелка Jetboil Flash",
                Category = "Горелка",
                Brand = "Jetboil",
                DailyRate = 300,
                Deposit = 8000,
                WeightKg = 0.45,
                Description = "Интегрированная система для быстрого кипячения",
                Size = "18×12 см"
            },
            new Equipment
            {
                Id = 14,
                Name = "Газовая горелка MSR WhisperLite Universal",
                Category = "Горелка",
                Brand = "MSR",
                DailyRate = 350,
                Deposit = 10000,
                WeightKg = 0.41,
                Description = "Работает на бензине и газе, всесезонная",
                Size = "15×10 см"
            },
            new Equipment
            {
                Id = 15,
                Name = "Набор посуды Sea to Summit Alpha Light",
                Category = "Кухня",
                Brand = "Sea to Summit",
                DailyRate = 200,
                Deposit = 5000,
                WeightKg = 0.32,
                Description = "2 кастрюли, 2 миски, 2 кружки",
                Size = "15×15×10 см"
            },
            
            // МАТЫ И КОВРИКИ
            new Equipment
            {
                Id = 16,
                Name = "Надувной мат Therm-a-Rest NeoAir XTherm",
                Category = "Коврик",
                Brand = "Therm-a-Rest",
                DailyRate = 250,
                Deposit = 12000,
                WeightKg = 0.43,
                Description = "R-значение 6.9, для зимнего использования",
                Size = "52×183×6.3 см"
            },
            new Equipment
            {
                Id = 17,
                Name = "Самонадувающийся коврик Exped SynMat HL Duo",
                Category = "Коврик",
                Brand = "Exped",
                DailyRate = 400,
                Deposit = 15000,
                WeightKg = 1.1,
                Description = "Двухместный, толщина 7.5 см",
                Size = "132×198×7.5 см"
            },
            
            // ОДЕЖДА
            new Equipment
            {
                Id = 18,
                Name = "Пуховая куртка Arc'teryx Cerium LT",
                Category = "Одежда",
                Brand = "Arc'teryx",
                DailyRate = 500,
                Deposit = 25000,
                WeightKg = 0.3,
                Description = "850 fill power down, ультралегкая",
                Size = "L"
            },
            new Equipment
            {
                Id = 19,
                Name = "Мембранная куртка The North Face Apex Flex",
                Category = "Одежда",
                Brand = "The North Face",
                DailyRate = 400,
                Deposit = 18000,
                WeightKg = 0.45,
                Description = "Gore-Tex, всепогодная",
                Size = "M"
            },
            
            // ОБУВЬ
            new Equipment
            {
                Id = 20,
                Name = "Трекинговые ботинки Salomon Quest 4D 3 GTX",
                Category = "Обувь",
                Brand = "Salomon",
                DailyRate = 350,
                Deposit = 15000,
                WeightKg = 0.62,
                Description = "Gore-Tex, высокая поддержка голеностопа",
                Size = "42"
            },
            new Equipment
            {
                Id = 21,
                Name = "Альпинистские ботинки La Sportiva Nepal Cube",
                Category = "Обувь",
                Brand = "La Sportiva",
                DailyRate = 600,
                Deposit = 30000,
                WeightKg = 1.45,
                Description = "Для технического альпинизма, с шипами",
                Size = "43"
            },
            
            // СНЕЖНОЕ СНАРЯЖЕНИЕ
            new Equipment
            {
                Id = 22,
                Name = "Лавинный датчик BCA Tracker 3",
                Category = "Снаряжение",
                Brand = "BCA",
                DailyRate = 400,
                Deposit = 20000,
                WeightKg = 0.2,
                Description = "3-антенный, поиск до 50 м",
                Size = "12×7×3 см"
            },
            new Equipment
            {
                Id = 23,
                Name = "Снегоступы MSR Lightning Ascent",
                Category = "Снаряжение",
                Brand = "MSR",
                DailyRate = 300,
                Deposit = 15000,
                WeightKg = 1.8,
                Description = "Для глубокого снега, регулируемые",
                Size = "89 см"
            },
            
            // ВОДНОЕ СНАРЯЖЕНИЕ
            new Equipment
            {
                Id = 24,
                Name = "Спасательный жилет NRS Chinook",
                Category = "Снаряжение",
                Brand = "NRS",
                DailyRate = 200,
                Deposit = 8000,
                WeightKg = 0.9,
                Description = "USCG Type III, 15.5 lb плавучесть",
                Size = "L"
            },
            new Equipment
            {
                Id = 25,
                Name = "Непромокаемый мешок Sea to Summit Big River 35л",
                Category = "Снаряжение",
                Brand = "Sea to Summit",
                DailyRate = 150,
                Deposit = 5000,
                WeightKg = 0.25,
                Description = "Водонепроницаемый, для каякинга",
                Size = "35 л"
            },
            
            // НАВИГАЦИЯ
            new Equipment
            {
                Id = 26,
                Name = "GPS-навигатор Garmin GPSMAP 66i",
                Category = "Электроника",
                Brand = "Garmin",
                DailyRate = 500,
                Deposit = 35000,
                WeightKg = 0.36,
                Description = "С спутниковой связью, топокарты",
                Size = "16×7×4 см"
            },
            new Equipment
            {
                Id = 27,
                Name = "Солнечная панель Goal Zero Nomad 10",
                Category = "Электроника",
                Brand = "Goal Zero",
                DailyRate = 200,
                Deposit = 10000,
                WeightKg = 0.57,
                Description = "10W, USB выходы, водонепроницаемая",
                Size = "28×20×2 см"
            }
        };

        _equipment.AddRange(equipmentList);

        // Создаем экземпляры для каждого оборудования
        var random = new Random();
        foreach (var eq in _equipment)
        {
            // Создаем от 1 до 5 экземпляров для каждого товара
            int instanceCount = random.Next(1, 6);

            for (int i = 0; i < instanceCount; i++)
            {
                _instances.Add(new EquipmentInstance
                {
                    EquipmentId = eq.Id,
                    Status = InstanceStatus.Available
                });
            }
        }

        // Добавляем несколько забронированных экземпляров для демонстрации
        var bookedInstances = _instances.Take(5).ToList();
        var today = DateTime.Today;

        foreach (var inst in bookedInstances)
        {
            inst.Status = InstanceStatus.Rented;
            inst.BookedPeriods.Add((today.AddDays(-2), today.AddDays(5)));
        }

        // Добавляем несколько заказов для демонстрации
        _orders.Add(new RentalOrder
        {
            OrderId = _nextOrderId++,
            ClientEmail = "user@mail.ru",
            InstanceIds = bookedInstances.Take(3).Select(i => i.Id).ToList(),
            StartDate = today.AddDays(-2),
            EndDate = today.AddDays(5),
            Status = OrderStatus.Confirmed,
            TotalRentCost = 8500,
            TotalDeposit = 50000
        });
    }

    public static List<Equipment> GetEquipment() => _equipment;
    public static List<EquipmentInstance> GetInstances() => _instances;
    public static List<RentalOrder> GetOrders() => _orders;

    public static List<Equipment> FilterEquipment(string category = "", string brand = "", decimal? maxPrice = null, double? maxWeight = null)
    {
        var q = _equipment.AsQueryable();
        if (!string.IsNullOrEmpty(category)) q = q.Where(e => e.Category == category);
        if (!string.IsNullOrEmpty(brand)) q = q.Where(e => e.Brand == brand);
        if (maxPrice.HasValue) q = q.Where(e => e.DailyRate <= maxPrice.Value);
        if (maxWeight.HasValue) q = q.Where(e => e.WeightKg <= maxWeight.Value);
        return q.ToList();
    }

    public static List<EquipmentInstance> GetAvailableInstances(int eqId, DateTime start, DateTime end)
    {
        return _instances.Where(i => i.EquipmentId == eqId && i.Status == InstanceStatus.Available)
                         .Where(i => !i.BookedPeriods.Any(p => p.Start < end && p.End > start))
                         .ToList();
    }

    public static Equipment? GetEquipmentById(int id) => _equipment.FirstOrDefault(e => e.Id == id);
    public static EquipmentInstance? GetInstance(Guid id) => _instances.FirstOrDefault(i => i.Id == id);

    public static RentalOrder? GetOrderById(int id) => _orders.FirstOrDefault(o => o.OrderId == id);

    public static void BookInstances(List<Guid> ids, DateTime start, DateTime end, string clientEmail)
    {
        foreach (var id in ids)
        {
            var inst = GetInstance(id);
            if (inst != null)
            {
                inst.Status = InstanceStatus.Rented;
                inst.BookedPeriods.Add((start, end));
            }
        }

        var order = new RentalOrder
        {
            OrderId = _nextOrderId++,
            ClientEmail = clientEmail,
            InstanceIds = new List<Guid>(ids),
            StartDate = start,
            EndDate = end,
            Status = OrderStatus.Confirmed
        };

        order.CalculateTotals(); // Рассчитываем стоимость при создании заказа

        _orders.Add(order);
    }

    public static void ProcessReturn(int orderId, Dictionary<Guid, DamageType> condition, DateTime actualReturn)
    {
        var order = GetOrderById(orderId);
        if (order == null || order.Status != OrderStatus.Confirmed) return;

        order.ActualReturnDate = actualReturn;
        order.ReturnedCondition = new Dictionary<Guid, DamageType>(condition);
        order.Status = actualReturn > order.EndDate ? OrderStatus.Overdue : OrderStatus.Completed;

        foreach (var instId in order.InstanceIds)
        {
            var inst = GetInstance(instId);
            if (inst == null) continue;

            var damage = condition.GetValueOrDefault(instId, DamageType.None);
            inst.Status = damage switch
            {
                DamageType.None => InstanceStatus.Available,
                DamageType.Minor => InstanceStatus.UnderMaintenance,
                DamageType.Critical => InstanceStatus.WrittenOff,
                _ => InstanceStatus.Available
            };

            // Удаляем завершенный период бронирования
            inst.BookedPeriods.RemoveAll(p => p.Start == order.StartDate && p.End == order.EndDate);
        }
    }

    // Новый метод для получения всех категорий
    public static List<string> GetAllCategories()
    {
        return _equipment
            .Select(e => e.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
    }

    // Новый метод для получения всех брендов
    public static List<string> GetAllBrands()
    {
        return _equipment
            .Select(e => e.Brand)
            .Distinct()
            .OrderBy(b => b)
            .ToList();
    }
}
// Models.cs
using System;
using System.Collections.Generic;
using System.Linq;

public enum InstanceStatus { Available, Rented, UnderMaintenance, WrittenOff }
public enum OrderStatus { Pending, Confirmed, Completed, Overdue, Cancelled }
public enum DamageType { None, Minor, Critical }

public class User
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Passport { get; set; } = string.Empty; // серия + номер
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public bool IsManager { get; set; } // Теперь можно и читать, и записывать
}

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public decimal Deposit { get; set; }
    public double WeightKg { get; set; }
    public string Size { get; set; } = string.Empty;
    public string DisplayInfo
    {
        get
        {
            // Извлекаем основную характеристику
            string feature = !string.IsNullOrEmpty(Description) ? Description : Name;

            // Упрощаем: убираем бренд из feature если он уже есть
            if (feature.Contains(Brand))
            {
                feature = feature.Replace(Brand, "").Trim();
            }

            return $"{Category} {Brand} {feature}";
        }
    }

    // Переопределяем ToString для ListBox
    public override string ToString()
    {
        return DisplayInfo;
    }
}

public class EquipmentInstance
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int EquipmentId { get; set; }
    public InstanceStatus Status { get; set; } = InstanceStatus.Available;
    public List<(DateTime Start, DateTime End)> BookedPeriods { get; set; } = new();
}

// Models.cs — обновлённый класс RentalOrder
public class RentalOrder
{
    public int OrderId { get; set; }
    public string ClientEmail { get; set; } = string.Empty;
    public List<Guid> InstanceIds { get; set; } = new();
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public OrderStatus Status { get; set; }

    // Добавлено: общая стоимость аренды и залога
    public decimal TotalRentCost { get; set; }
    public decimal TotalDeposit { get; set; }

    public DateTime? ActualReturnDate { get; set; }
    public Dictionary<Guid, DamageType> ReturnedCondition { get; set; } = new();

    // Метод для расчёта стоимости на основе выбранных экземпляров и дат
    public void CalculateTotals()
    {
        var days = (EndDate - StartDate).Days;
        if (days <= 0) days = 1;

        TotalRentCost = 0m;
        TotalDeposit = 0m;

        foreach (var iid in InstanceIds)
        {
            var inst = InventoryService.GetInstance(iid);
            if (inst == null) continue;

            var eq = InventoryService.GetEquipmentById(inst.EquipmentId);
            if (eq == null) continue;

            TotalRentCost += eq.DailyRate * days;
            TotalDeposit += eq.Deposit;
        }
    }

    // Расчёт пени за просрочку (10% от стоимости аренды)
    public decimal CalculatePenalty()
    {
        if (ActualReturnDate.HasValue && ActualReturnDate.Value > EndDate)
        {
            return TotalRentCost * 0.1m; // 10% штраф
        }
        return 0m;
    }

    // Расчёт суммы удержания из залога
    public decimal CalculateDeductions()
    {
        var deductions = 0m;
        foreach (var (iid, damage) in ReturnedCondition)
        {
            var inst = InventoryService.GetInstance(iid);
            var eq = InventoryService.GetEquipmentById(inst?.EquipmentId ?? -1);
            if (eq == null) continue;

            deductions += damage switch
            {
                DamageType.Minor => eq.Deposit * 0.2m,   // 20% залога за незначительные повреждения
                DamageType.Critical => eq.Deposit,       // весь залог за критические
                _ => 0m
            };
        }
        return deductions;
    }

    // Расчёт итогового возврата залога
    public decimal CalculateRefund()
    {
        var penalty = CalculatePenalty();
        var deductions = CalculateDeductions();
        return Math.Max(0, TotalDeposit - deductions - penalty);
    }
}
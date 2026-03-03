using System;

namespace Domain.DTOs;

public class OrderStatistics
{

    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }

}

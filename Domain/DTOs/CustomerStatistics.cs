using System;

namespace Domain.DTOs;

public class CustomerStatistics
{

    public decimal Total { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int OrderCount { get; set; }


}

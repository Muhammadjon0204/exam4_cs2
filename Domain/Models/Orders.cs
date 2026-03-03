using System;

namespace Domain.Models;

public class Orders
{

    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }

}

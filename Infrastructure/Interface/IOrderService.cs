using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface IOrderService
{

    Task CreateOrder(Orders order);
    Task<Orders> GetOrdersById(int id);
    Task<List<Orders>> GetAllOrders();
    Task DeleteOrders(int id);
    Task UpdateOrders(Orders order);

}

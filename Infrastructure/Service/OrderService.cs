using System;
using Dapper;
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class OrderService : IOrderService
{
    private readonly DataContext _dataContext;
    public OrderService(DataContext context)
    {
        _dataContext = context;
    }
    public async Task CreateOrder(Orders order)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Insert into Orders(customer_id,amount,created_at) values (@customer_id,@amount,@created_at)";
        await db.ExecuteAsync(sql, order);
    }

    public async Task DeleteOrders(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Delete from orders where id = @id";
        await db.ExecuteAsync(sql, new { id });
    }

    public async Task<List<Orders>> GetAllOrders()
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from orders";
        var orders = await db.QueryAsync<Orders>(sql);
        return orders.ToList();
    }

    public async Task<Orders> GetOrdersById(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from orders";
        var order = await db.QuerySingleAsync<Orders>(sql, new { id });
        return order;
    }

    public async Task UpdateOrders(Orders order)
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"Update orders set 
                        CustomerId = @CustomerId ,
                        Amount = @Amount ,
                        CreatedAt = @CreatedAt
                        where id = @id";
        await db.ExecuteAsync(sql, order);
    }
}

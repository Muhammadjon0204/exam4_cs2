using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class OrderStatisticsService
{

    private readonly DataContext _dataContext;
    public OrderStatisticsService(DataContext context)
    {
        _dataContext = context;
    }
    public async Task<List<OrderStatistics>> GetOrderStatistics()
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"select o.id as OrderId , c.FullName as CustomerName , o.Amount , o.CreatedAt 
                   from customers c
                   join orders o on o.CustomerId = c.Id";
        var stat = await db.QueryAsync<OrderStatistics>(sql);
        return stat.ToList();
    }

}

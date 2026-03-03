using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class CustomerStatisticsService
{

    private readonly DataContext _dataContext;
    public CustomerStatisticsService(DataContext context)
    {
        _dataContext = context;
    }

    public async Task<decimal> GetTotalAmountOfOrders()
    {
        using var db = _dataContext.CreateConnection();
        string sql = "select sum(Amount) as Total from orders";
        var total = await db.QuerySingleAsync<decimal>(sql);
        return total;
    }

    public async Task<List<CustomerStatistics>> GetCustomersOrdersInfo()
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"select c.Id,c.FullName as CustomerName, Count(o.*) as OrderCount
                       from orders o
                       join customers c on o.CustomerId = c.Id
                       group by c.Id,c.FullName";
        var stat = await db.QueryAsync<CustomerStatistics>(sql);
        return stat.ToList();
    }

    public async Task<List<CustomerStatistics>> GetTop3Customers()
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"select c.FullName as CustomerName, Sum(o.Amount) as Total
                       from Customers c
                       join orders o on o.CustomerId = c.Id
                       group by c.FullName 
                       order by sum(o.Amount) desc
                       limit 3";
        var stat = await db.QueryAsync<CustomerStatistics>(sql);
        return stat.ToList();
    }

}

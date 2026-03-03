using System;
using Dapper;
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class CustomerService : ICustomerService
{
    private readonly DataContext _dataContext;
    public CustomerService(DataContext context)
    {
        _dataContext = context;
    }
    public async Task CreateCustomer(Customers customer)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Insert into Customers(fullname) values (@fullname)";
        await db.ExecuteAsync(sql, customer);
    }

    public async Task DeleteCustomers(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Delete from Customers where id = @id";
        await db.ExecuteAsync(sql, new { id });
    }

    public async Task<List<Customers>> GetAllCustomers()
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from Customers";
        var customers = await db.QueryAsync<Customers>(sql);
        return customers.ToList();
    }

    public async Task<Customers> GetCustomersById(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from Customers where id = @id";
        var customer = await db.QuerySingleAsync<Customers>(sql, new { id });
        return customer;
    }

    public async Task UpdateCustomers(Customers customer)
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"Update customers set 
                        fullname = @fullname ,
                        where id = @id";
        await db.ExecuteAsync(sql, customer);
    }
}

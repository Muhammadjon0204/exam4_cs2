using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface ICustomerService
{

    Task CreateCustomer(Customers customer);
    Task<Customers> GetCustomersById(int id);
    Task<List<Customers>> GetAllCustomers();
    Task DeleteCustomers(int id);
    Task UpdateCustomers(Customers customer);

}

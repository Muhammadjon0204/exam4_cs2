

using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Service;
using Npgsql.Replication.PgOutput.Messages;

var context = new DataContext();

CustomerService customerService = new CustomerService(context);
CustomerStatisticsService customerStatistics = new CustomerStatisticsService(context);
OrderService orderService = new OrderService(context);
OrderStatisticsService orderStatistic = new OrderStatisticsService(context);

var statsOrders = await customerStatistics.GetTotalAmountOfOrders();

System.Console.Write($"Total Amount of All Orders: {statsOrders}");

List<Customers> statCustomers = await customerService.GetAllCustomers();
foreach (var stat in statCustomers)
{
    System.Console.WriteLine($"Id: {stat.Id}");
    System.Console.WriteLine($"FullName: {stat.FullName}");
    System.Console.WriteLine("================================");
    System.Console.WriteLine();
}

System.Console.WriteLine();

var Cstat = await customerStatistics.GetCustomersOrdersInfo();
foreach (var cstat in Cstat)
{
    System.Console.WriteLine($"Customer Name: {cstat.CustomerName}");
    System.Console.WriteLine($"OrderCount: {cstat.OrderCount}");
    System.Console.WriteLine("========================================");
    System.Console.WriteLine();
}

System.Console.WriteLine("==========================================================================");
System.Console.WriteLine("==========================================================================");

var top3 = await customerStatistics.GetTop3Customers();
foreach (var cstat in top3)
{
    System.Console.WriteLine($"Customer Name: {cstat.CustomerName}");
    System.Console.WriteLine($"TotalAmount: {cstat.OrderCount}");
    System.Console.WriteLine("========================================");
    System.Console.WriteLine();
}


System.Console.WriteLine("=============================================");
System.Console.WriteLine("=============================================");
System.Console.WriteLine();
var Ostat = await orderStatistic.GetOrderStatistics();
foreach (var ostat in Ostat)
{
    System.Console.WriteLine($"OrderId: {ostat.OrderId}");
    System.Console.WriteLine($"C.Name: {ostat.CustomerName}");
    System.Console.WriteLine($"Amount: {ostat.Amount}");
    System.Console.WriteLine($"CreatedAt: {ostat.CreatedAt}");
}
System.Console.WriteLine();
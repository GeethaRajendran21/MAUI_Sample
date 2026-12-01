namespace MauiDataGridSample.Models;

public class OrderInfo
{
    public OrderInfo(string orderId, string customer, string customerId, string shipCountry, string shipCity)
    {
        OrderID = orderId;
        Customer = customer;
        CustomerID = customerId;
        ShipCountry = shipCountry;
        ShipCity = shipCity;
    }

    public string OrderID { get; }

    public string Customer { get; }

    public string CustomerID { get; }

    public string ShipCountry { get; }

    public string ShipCity { get; }
}

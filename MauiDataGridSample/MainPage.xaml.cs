using System.Collections.ObjectModel;
using System.ComponentModel;
using MauiDataGridSample.Models;
using Syncfusion.Maui.DataGrid;

namespace MauiDataGridSample;

public partial class MainPage : ContentPage
{
    private const string SortColumn = "Customer";

    private readonly ObservableCollection<OrderInfo> _orders = new();

    public MainPage()
    {
        InitializeComponent();
        OrdersGrid.ItemsSource = _orders;
        LoadSampleOrders();
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        var customer = CustomerEntry.Text?.Trim();
        if (string.IsNullOrEmpty(customer))
        {
            SetStatus("Enter a customer name before adding an order.", isError: true);
            return;
        }

        var nextId = _orders.Count == 0
            ? 1001
            : _orders.Max(o => int.Parse(o.OrderID)) + 1;

        var customerId = new string(customer.Where(char.IsLetter).Take(5).ToArray()).ToUpperInvariant();

        var order = new OrderInfo(nextId.ToString(), customer, customerId, "Germany", "Berlin");

        _orders.Add(order);
        OrdersGrid.SelectedRow = order;
        CustomerEntry.Text = string.Empty;
        SetStatus($"Added order {order.OrderID} for {order.Customer}.");
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (OrdersGrid.SelectedRow is not OrderInfo selected)
        {
            SetStatus("Select a row to delete.", isError: true);
            return;
        }

        _orders.Remove(selected);
        OrdersGrid.ClearSelection();
        SetStatus($"Deleted order {selected.OrderID}.");
    }

    private void OnSortClicked(object? sender, EventArgs e)
    {
        var current = OrdersGrid.SortColumnDescriptions
            .FirstOrDefault(d => d.ColumnName == SortColumn);

        var direction = current?.SortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;

        OrdersGrid.SortColumnDescriptions.Clear();
        OrdersGrid.SortColumnDescriptions.Add(new SortColumnDescription
        {
            ColumnName = SortColumn,
            SortDirection = direction
        });

        SetStatus($"Sorted by customer ({(direction == ListSortDirection.Ascending ? "A to Z" : "Z to A")}).");
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        OrdersGrid.SortColumnDescriptions.Clear();
        OrdersGrid.ClearSelection();
        _orders.Clear();
        LoadSampleOrders();
        SetStatus("Sample data reloaded.");
    }

    private void LoadSampleOrders()
    {
        _orders.Add(new OrderInfo("1001", "Maria Anders", "ALFKI", "Germany", "Berlin"));
        _orders.Add(new OrderInfo("1002", "Ana Trujillo", "ANATR", "Mexico", "Mexico D.F."));
        _orders.Add(new OrderInfo("1003", "Antonio Moreno", "ANTON", "Mexico", "Mexico D.F."));
        _orders.Add(new OrderInfo("1004", "Thomas Hardy", "AROUT", "UK", "London"));
        _orders.Add(new OrderInfo("1005", "Tim Adams", "BERGS", "Sweden", "London"));
        _orders.Add(new OrderInfo("1006", "Hanna Moos", "BLAUS", "Germany", "Mannheim"));
    }

    private void SetStatus(string message, bool isError = false)
    {
        StatusLabel.Text = message;
        StatusLabel.TextColor = isError ? Colors.Red : Colors.Gray;
    }
}

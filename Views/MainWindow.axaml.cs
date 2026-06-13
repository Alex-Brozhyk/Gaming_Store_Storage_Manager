using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class MainWindow : Window
{
    public static MainWindow? Current { get; private set; }

    public MainWindow()
    {
        InitializeComponent();
        Current = this;
        Opened += (_, _) => LoadAllData();
    }

    public void RefreshOrders()
    {
        var ordersView = this.FindControl<OrdersView>("OrdersViewControl");
        ordersView?.RefreshFromDb();
    }

    public void RefreshProducts()
    {
        var productsView = this.FindControl<ProductsView>("ProductsViewControl");
        productsView?.RefreshFromDb();
    }

    private void LoadAllData()
    {
        var db = DatabaseService.Instance;

        var products = db.GetProducts(includeInactive: true);
        var categories = db.GetCategoryNames().ToArray();

        var productRows = new ObservableCollection<ProductRow>(
            products.Select(p => new ProductRow
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountPercent = p.DiscountPercent,
                FinalPrice = p.FinalPrice,
                StockQuantity = p.StockQuantity,
                CategoryName = p.CategoryName,
                ManufacturerName = p.ManufacturerName,
                IsActive = p.IsActive,
                ProductType = (p as FinaleProject.Models.GenericProduct)?.ProductType ?? ""
            }));

        var productsView = this.FindControl<ProductsView>("ProductsViewControl");
        productsView?.LoadProducts(productRows, categories);

        var orders = db.GetOrders();
        var orderRows = new ObservableCollection<OrderRow>(
            orders.Select(o => new OrderRow
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Email = o.CustomerEmail,
                OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                Status = o.Status,
                Total = o.TotalAmount
            }));

        var ordersView = this.FindControl<OrdersView>("OrdersViewControl");
        ordersView?.LoadOrders(orderRows);

        var productOptions = new ObservableCollection<ProductOption>(
            products.Where(p => p.IsActive).Select(p => new ProductOption
            {
                Id = p.Id,
                Name = p.Name,
                FinalPrice = p.FinalPrice,
                StockQuantity = p.StockQuantity
            }));

        var createOrderView = this.FindControl<CreateOrderView>("CreateOrderViewControl");
        createOrderView?.LoadProducts(productOptions);
    }
}

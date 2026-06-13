using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MySqlConnector;
using FinaleProject.Models;

namespace FinaleProject.Services;

public class DatabaseService
{
    private static DatabaseService? _instance;
    public static DatabaseService Instance => _instance ??= new DatabaseService();

    private string _connectionString = "";
    private DatabaseService() { }

    public (bool Success, string Error) Initialize(string connectionString)
    {
        try
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            _connectionString = connectionString;
            return (true, "");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    public MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

    public ObservableCollection<Product> GetProducts(bool includeInactive = false)
    {
        var result = new ObservableCollection<Product>();
        using var conn = GetConnection();
        conn.Open();
        var sql = @"
            SELECT p.id, p.name, p.original_price, p.discount_percent,
                   p.final_price, p.stock_quantity, p.is_active, p.warranty_months,
                   p.product_type,
                   p.manufacturer_id, m.name AS manufacturer_name,
                   p.category_id, c.name AS category_name
            FROM products p
            LEFT JOIN manufacturers m ON p.manufacturer_id = m.id
            LEFT JOIN categories c ON p.category_id = c.id";
        if (!includeInactive) sql += " WHERE p.is_active = 1";
        sql += " ORDER BY p.name";

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new GenericProduct
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                Price = reader.GetDecimal("original_price"),
                DiscountPercent = reader.GetInt32("discount_percent"),
                FinalPrice = reader.GetDecimal("final_price"),
                StockQuantity = reader.GetInt32("stock_quantity"),
                IsActive = reader.GetBoolean("is_active"),
                WarrantyMonths = reader.GetInt32("warranty_months"),
                ProductType = reader.IsDBNull(reader.GetOrdinal("product_type")) ? "" : reader.GetString("product_type"),
                ManufacturerId = reader.IsDBNull(reader.GetOrdinal("manufacturer_id")) ? 0 : reader.GetInt32("manufacturer_id"),
                ManufacturerName = reader.IsDBNull(reader.GetOrdinal("manufacturer_name")) ? "" : reader.GetString("manufacturer_name"),
                CategoryId = reader.GetInt32("category_id"),
                CategoryName = reader.IsDBNull(reader.GetOrdinal("category_name")) ? "" : reader.GetString("category_name"),
            });
        }
        return result;
    }

    public List<string> GetCategoryNames()
    {
        var result = new List<string>();
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT name FROM categories ORDER BY name", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) result.Add(reader.GetString("name"));
        return result;
    }

    public List<Category> GetCategories()
    {
        var result = new List<Category>();
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, name, parent_category_id FROM categories ORDER BY name", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Category
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                ParentCategoryId = reader.IsDBNull(reader.GetOrdinal("parent_category_id")) ? null : reader.GetInt32("parent_category_id"),
            });
        }
        return result;
    }

    public List<Manufacturer> GetManufacturers()
    {
        var result = new List<Manufacturer>();
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, name, country, website FROM manufacturers ORDER BY name", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Manufacturer
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                Country = reader.IsDBNull(reader.GetOrdinal("country")) ? "" : reader.GetString("country"),
                Website = reader.IsDBNull(reader.GetOrdinal("website")) ? "" : reader.GetString("website"),
            });
        }
        return result;
    }

    public int GetOrCreateManufacturer(string name)
    {
        using var conn = GetConnection();
        conn.Open();
        using var checkCmd = new MySqlCommand("SELECT id FROM manufacturers WHERE name = @name LIMIT 1", conn);
        checkCmd.Parameters.AddWithValue("@name", name);
        var existing = checkCmd.ExecuteScalar();
        if (existing != null) return Convert.ToInt32(existing);

        using var insertCmd = new MySqlCommand("INSERT INTO manufacturers (name) VALUES (@name)", conn);
        insertCmd.Parameters.AddWithValue("@name", name);
        insertCmd.ExecuteNonQuery();
        return (int)insertCmd.LastInsertedId;
    }

    public int GetOrCreateCustomer(string fullName, string email, string phone)
    {
        using var conn = GetConnection();
        conn.Open();
        using var checkCmd = new MySqlCommand("SELECT id FROM customers WHERE email = @email LIMIT 1", conn);
        checkCmd.Parameters.AddWithValue("@email", email);
        var existing = checkCmd.ExecuteScalar();
        if (existing != null) return Convert.ToInt32(existing);

        using var insertCmd = new MySqlCommand("INSERT INTO customers (name, email, phone) VALUES (@name, @email, @phone)", conn);
        insertCmd.Parameters.AddWithValue("@name", fullName);
        insertCmd.Parameters.AddWithValue("@email", email);
        insertCmd.Parameters.AddWithValue("@phone", phone);
        insertCmd.ExecuteNonQuery();
        return (int)insertCmd.LastInsertedId;
    }

    public int AddProductAndGetId(string name, decimal price, int discountPercent,
        int stockQuantity, int warrantyMonths, int manufacturerId, int categoryId, string productType)
    {
        using var conn = GetConnection();
        conn.Open();
        var sql = @"INSERT INTO products
            (name, original_price, discount_percent, final_price, stock_quantity,
             warranty_months, manufacturer_id, category_id, is_active, product_type)
            VALUES (@name, @price, @discount,
             ROUND(@price * (1 - @discount / 100.0), 2),
             @stock, @warranty, @manufacturer, @category, 1, @productType)";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@price", price);
        cmd.Parameters.AddWithValue("@discount", discountPercent);
        cmd.Parameters.AddWithValue("@stock", stockQuantity);
        cmd.Parameters.AddWithValue("@warranty", warrantyMonths);
        cmd.Parameters.AddWithValue("@manufacturer", manufacturerId);
        cmd.Parameters.AddWithValue("@category", categoryId);
        cmd.Parameters.AddWithValue("@productType", productType);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void UpdateProduct(int productId, string name, decimal price, int discountPercent,
        int stockQuantity, int warrantyMonths, int manufacturerId, int categoryId)
    {
        using var conn = GetConnection();
        conn.Open();
        var sql = @"UPDATE products SET
            name = @name, original_price = @price, discount_percent = @discount,
            final_price = ROUND(@price * (1 - @discount / 100.0), 2),
            stock_quantity = @stock, warranty_months = @warranty,
            manufacturer_id = @manufacturer, category_id = @category
            WHERE id = @id";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@price", price);
        cmd.Parameters.AddWithValue("@discount", discountPercent);
        cmd.Parameters.AddWithValue("@stock", stockQuantity);
        cmd.Parameters.AddWithValue("@warranty", warrantyMonths);
        cmd.Parameters.AddWithValue("@manufacturer", manufacturerId);
        cmd.Parameters.AddWithValue("@category", categoryId);
        cmd.Parameters.AddWithValue("@id", productId);
        cmd.ExecuteNonQuery();
    }

    public void SetProductActive(int productId, bool isActive)
    {
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand("UPDATE products SET is_active = @active WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@active", isActive);
        cmd.Parameters.AddWithValue("@id", productId);
        cmd.ExecuteNonQuery();
    }

    public Dictionary<string, string> GetAllSpecs(int productId, string productType)
    {
        var result = new Dictionary<string, string>();
        if (!ProductSpecsConfig.Config.TryGetValue(productType, out var tableSpecs)) return result;

        using var conn = GetConnection();
        conn.Open();

        foreach (var tableSpec in tableSpecs)
        {
            try
            {
                using var cmd = new MySqlCommand(
                    "SELECT * FROM " + tableSpec.TableName + " WHERE product_id = @id", conn);
                cmd.Parameters.AddWithValue("@id", productId);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) continue;
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var col = reader.GetName(i);
                    if (col == "id" || col == "product_id") continue;
                    var val = reader.IsDBNull(i) ? "" : reader.GetValue(i).ToString() ?? "";
                    if (val == "True") val = "1";
                    else if (val == "False") val = "0";
                    result[col] = val;
                }
            }
            catch { }
        }
        return result;
    }

    public void SaveAllSpecs(int productId, string productType, Dictionary<string, string> allValues)
    {
        if (!ProductSpecsConfig.Config.TryGetValue(productType, out var tableSpecs)) return;

        using var conn = GetConnection();
        conn.Open();

        foreach (var tableSpec in tableSpecs)
        {
            var tableValues = new Dictionary<string, string>();
            foreach (var field in tableSpec.Fields)
            {
                if (allValues.TryGetValue(field.DbColumn, out var val))
                    tableValues[field.DbColumn] = val;
            }
            if (tableValues.Count == 0) continue;

            try
            {
                var keys = tableValues.Keys.ToList();
                var columns = string.Join(", ", keys.ConvertAll(k => "`" + k + "`"));
                var paramNames = string.Join(", ", keys.ConvertAll(k => "@p_" + k));
                var updatePart = string.Join(", ", keys.ConvertAll(k => "`" + k + "` = @p_" + k));
                var sql = "INSERT INTO " + tableSpec.TableName +
                          " (product_id, " + columns + ") VALUES (@productId, " + paramNames + ")" +
                          " ON DUPLICATE KEY UPDATE " + updatePart;

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@productId", productId);
                foreach (var key in keys)
                {
                    var val = tableValues[key];
                    cmd.Parameters.AddWithValue("@p_" + key,
                        string.IsNullOrEmpty(val) ? (object)DBNull.Value : val);
                }
                cmd.ExecuteNonQuery();
            }
            catch { }
        }
    }

    public ObservableCollection<Order> GetOrders(DateTime? from = null, DateTime? to = null)
    {
        var result = new ObservableCollection<Order>();
        using var conn = GetConnection();
        conn.Open();
        var sql = @"SELECT o.id, o.order_date, o.status, o.total_price,
                   c.id AS customer_id, c.name AS customer_name, c.email
            FROM orders o
            JOIN customers c ON o.customer_id = c.id
            WHERE 1=1";
        if (from.HasValue) sql += " AND o.order_date >= @from";
        if (to.HasValue)   sql += " AND o.order_date <= @to";
        sql += " ORDER BY o.order_date DESC";
        using var cmd = new MySqlCommand(sql, conn);
        if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value);
        if (to.HasValue)   cmd.Parameters.AddWithValue("@to", to.Value);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Order
            {
                Id = reader.GetInt32("id"),
                CustomerId = reader.GetInt32("customer_id"),
                CustomerName = reader.GetString("customer_name"),
                CustomerEmail = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                OrderDate = reader.GetDateTime("order_date"),
                Status = reader.GetString("status"),
                TotalAmount = reader.GetDecimal("total_price"),
            });
        }
        return result;
    }

    public List<StockMovement> GetStockMovements(DateTime? from, DateTime? to)
    {
        var result = new List<StockMovement>();
        using var conn = GetConnection();
        conn.Open();
        var sql = @"SELECT sm.id, sm.product_id, p.name AS product_name,
                   sm.movement_type, sm.quantity_change, sm.movement_date, sm.notes
            FROM stock_movements sm
            JOIN products p ON sm.product_id = p.id WHERE 1=1";
        if (from.HasValue) sql += " AND sm.movement_date >= @from";
        if (to.HasValue) sql += " AND sm.movement_date <= @to";
        sql += " ORDER BY sm.movement_date DESC";

        using var cmd = new MySqlCommand(sql, conn);
        if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value);
        if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new StockMovement
            {
                Id = reader.GetInt32("id"),
                ProductId = reader.GetInt32("product_id"),
                ProductName = reader.GetString("product_name"),
                MovementType = reader.GetString("movement_type"),
                Quantity = reader.GetInt32("quantity_change"),
                MovementDate = reader.GetDateTime("movement_date"),
                Note = reader.IsDBNull(reader.GetOrdinal("notes")) ? "" : reader.GetString("notes"),
            });
        }
        return result;
    }

    public List<FinaleProject.Views.OrderItemRow> GetOrderItems(int orderId)
    {
        var result = new List<FinaleProject.Views.OrderItemRow>();
        using var conn = GetConnection();
        conn.Open();
        var sql = @"SELECT oi.product_id, p.name AS product_name,
                   oi.price_at_purchase, oi.quantity
            FROM order_items oi
            JOIN products p ON oi.product_id = p.id
            WHERE oi.order_id = @orderId";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@orderId", orderId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new FinaleProject.Views.OrderItemRow
            {
                ProductId = reader.GetInt32("product_id"),
                ProductName = reader.GetString("product_name"),
                UnitPrice = reader.GetDecimal("price_at_purchase"),
                Quantity = reader.GetInt32("quantity"),
            });
        }
        return result;
    }

    public string GetCustomerPhone(int orderId)
    {
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand(@"
            SELECT c.phone FROM orders o
            JOIN customers c ON o.customer_id = c.id
            WHERE o.id = @orderId", conn);
        cmd.Parameters.AddWithValue("@orderId", orderId);
        var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? "—" : result.ToString() ?? "—";
    }


    public int GetWarrantyMonths(int productId)
    {
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand(
            "SELECT warranty_months FROM products WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", productId);
        var result = cmd.ExecuteScalar();
        return result == null ? 12 : Convert.ToInt32(result);
    }

}

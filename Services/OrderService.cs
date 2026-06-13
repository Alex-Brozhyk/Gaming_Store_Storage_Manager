using System;
using System.Collections.Generic;
using MySqlConnector;

namespace FinaleProject.Services;

public class OrderService
{
    private readonly DatabaseService _db = DatabaseService.Instance;

    private MySqlConnection GetConnection() => _db.GetConnection();

    public (bool Success, string Error) CreateOrder(
        string customerName, string customerEmail, string customerPhone,
        List<(int ProductId, string ProductName, decimal UnitPrice, int Quantity)> items)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return (false, "Введіть ім'я клієнта.");
        if (string.IsNullOrWhiteSpace(customerEmail))
            return (false, "Введіть email клієнта.");
        if (items.Count == 0)
            return (false, "Додайте хоча б один товар.");

        using var conn = GetConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            foreach (var item in items)
            {
                using var stockCmd = new MySqlCommand(
                    "SELECT stock_quantity FROM products WHERE id = @id FOR UPDATE", conn, transaction);
                stockCmd.Parameters.AddWithValue("@id", item.ProductId);
                var stock = Convert.ToInt32(stockCmd.ExecuteScalar());
                if (stock < item.Quantity)
                {
                    transaction.Rollback();
                    return (false, $"Недостатньо товару \"{item.ProductName}\" на складі. Доступно: {stock}.");
                }
            }

            int customerId = GetOrCreateCustomerInTransaction(
                conn, transaction, customerName, customerEmail, customerPhone);

            decimal total = 0;
            foreach (var item in items)
                total += item.UnitPrice * item.Quantity;

            using var orderCmd = new MySqlCommand(@"
                INSERT INTO orders (customer_id, order_date, status, total_price)
                VALUES (@customer, NOW(), 'pending', @total)", conn, transaction);
            orderCmd.Parameters.AddWithValue("@customer", customerId);
            orderCmd.Parameters.AddWithValue("@total", total);
            orderCmd.ExecuteNonQuery();
            int orderId = (int)orderCmd.LastInsertedId;

            foreach (var item in items)
            {
                using var itemCmd = new MySqlCommand(@"
                    INSERT INTO order_items (order_id, product_id, quantity, price_at_purchase)
                    VALUES (@order, @product, @qty, @price)", conn, transaction);
                itemCmd.Parameters.AddWithValue("@order", orderId);
                itemCmd.Parameters.AddWithValue("@product", item.ProductId);
                itemCmd.Parameters.AddWithValue("@qty", item.Quantity);
                itemCmd.Parameters.AddWithValue("@price", item.UnitPrice);
                itemCmd.ExecuteNonQuery();

                using var stockUpdateCmd = new MySqlCommand(@"
                    UPDATE products SET stock_quantity = stock_quantity - @qty
                    WHERE id = @id", conn, transaction);
                stockUpdateCmd.Parameters.AddWithValue("@qty", item.Quantity);
                stockUpdateCmd.Parameters.AddWithValue("@id", item.ProductId);
                stockUpdateCmd.ExecuteNonQuery();

                using var movementCmd = new MySqlCommand(@"
                    INSERT INTO stock_movements (product_id, movement_type, quantity_change, movement_date, notes, order_id)
                    VALUES (@product, 'sale', @qty, NOW(), @note, @orderId)", conn, transaction);
                movementCmd.Parameters.AddWithValue("@product", item.ProductId);
                movementCmd.Parameters.AddWithValue("@qty", item.Quantity);
                movementCmd.Parameters.AddWithValue("@note", $"Замовлення #{orderId}");
                movementCmd.Parameters.AddWithValue("@orderId", orderId);
                movementCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return (true, "");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            return (false, $"Помилка: {ex.Message}");
        }
    }

    private static int GetOrCreateCustomerInTransaction(
        MySqlConnection conn, MySqlTransaction transaction,
        string name, string email, string phone)
    {
        using var checkCmd = new MySqlCommand(
            "SELECT id FROM customers WHERE email = @email LIMIT 1", conn, transaction);
        checkCmd.Parameters.AddWithValue("@email", email);
        var existing = checkCmd.ExecuteScalar();
        if (existing != null) return Convert.ToInt32(existing);

        using var insertCmd = new MySqlCommand(
            "INSERT INTO customers (name, email, phone) VALUES (@name, @email, @phone)", conn, transaction);
        insertCmd.Parameters.AddWithValue("@name", name);
        insertCmd.Parameters.AddWithValue("@email", email);
        insertCmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
        insertCmd.ExecuteNonQuery();
        return (int)insertCmd.LastInsertedId;
    }

    public (bool Success, string Error) CancelOrder(int orderId)
    {
        using var conn = GetConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var itemsToReturn = new List<(int ProductId, int Quantity)>();
            using (var itemsCmd = new MySqlCommand(
                "SELECT product_id, quantity FROM order_items WHERE order_id = @id", conn, transaction))
            {
                itemsCmd.Parameters.AddWithValue("@id", orderId);
                using var reader = itemsCmd.ExecuteReader();
                while (reader.Read())
                    itemsToReturn.Add((reader.GetInt32("product_id"), reader.GetInt32("quantity")));
            }

            foreach (var (productId, quantity) in itemsToReturn)
            {
                using var restoreCmd = new MySqlCommand(@"
                    UPDATE products SET stock_quantity = stock_quantity + @qty
                    WHERE id = @id", conn, transaction);
                restoreCmd.Parameters.AddWithValue("@qty", quantity);
                restoreCmd.Parameters.AddWithValue("@id", productId);
                restoreCmd.ExecuteNonQuery();

                using var movementCmd = new MySqlCommand(@"
                    INSERT INTO stock_movements (product_id, movement_type, quantity_change, movement_date, notes, order_id)
                    VALUES (@product, 'return', @qty, NOW(), @note, @orderId)", conn, transaction);
                movementCmd.Parameters.AddWithValue("@product", productId);
                movementCmd.Parameters.AddWithValue("@qty", quantity);
                movementCmd.Parameters.AddWithValue("@note", $"Скасування замовлення #{orderId}");
                movementCmd.Parameters.AddWithValue("@orderId", orderId);
                movementCmd.ExecuteNonQuery();
            }

            using var cancelCmd = new MySqlCommand(
                "UPDATE orders SET status = 'cancelled' WHERE id = @id", conn, transaction);
            cancelCmd.Parameters.AddWithValue("@id", orderId);
            cancelCmd.ExecuteNonQuery();

            transaction.Commit();
            return (true, "");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            return (false, $"Помилка: {ex.Message}");
        }
    }
}

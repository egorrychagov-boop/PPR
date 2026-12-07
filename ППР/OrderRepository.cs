using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ППР;
using ППР.DNSRetailOrders.Models;

namespace DNSRetailOrders.Data
{
    public static class OrderRepository
    {
        public static void CreateOrder(int clientId, List<CartItem> items)
        {
            if (items == null || items.Count == 0)
                throw new Exception("Корзина пуста.");

            using (SqlConnection conn = Db.CreateConnection())
            {
                conn.Open();
                // Используем транзакцию, чтобы либо всё сохранилось, либо ничего
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string orderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

                        // 1. Создаем заголовок заказа
                        string insertOrderSql = @"
                            INSERT INTO Orders (OrderNumber, OrderDate, ClientId) 
                            OUTPUT INSERTED.OrderId 
                            VALUES (@Num, CAST(GETDATE() AS date), @ClientId)";

                        int orderId;
                        using (SqlCommand cmd = new SqlCommand(insertOrderSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Num", orderNumber);
                            cmd.Parameters.AddWithValue("@ClientId", clientId);
                            orderId = (int)cmd.ExecuteScalar();
                        }

                        // 2. Добавляем позиции и списываем остатки
                        foreach (CartItem item in items)
                        {
                            // Проверка остатка перед списанием (защита от гонки данных)
                            string checkSql = "SELECT Quantity FROM ProductItems WHERE ProductItemId = @Id";
                            using (SqlCommand cmd = new SqlCommand(checkSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", item.ProductItemId);
                                int currentStock = (int)cmd.ExecuteScalar();
                                if (currentStock < item.Quantity)
                                    throw new Exception("Товара '" + item.ProductName + "' (" + item.SizeValue + ") недостаточно на складе.");
                            }

                            // Вставка позиции
                            string insertItemSql = @"
                                INSERT INTO OrderItems (OrderId, ProductItemId, Quantity, UnitPrice) 
                                VALUES (@OrderId, @ProductItemId, @Qty, @Price)";
                            using (SqlCommand cmd = new SqlCommand(insertItemSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@OrderId", orderId);
                                cmd.Parameters.AddWithValue("@ProductItemId", item.ProductItemId);
                                cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@Price", item.UnitPrice);
                                cmd.ExecuteNonQuery();
                            }

                            // Списание остатка
                            string updateStockSql = "UPDATE ProductItems SET Quantity = Quantity - @Qty WHERE ProductItemId = @Id";
                            using (SqlCommand cmd = new SqlCommand(updateStockSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@Id", item.ProductItemId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        // 1. Получение списка всех заказов
        public static DataTable GetOrders()
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderNumber, o.OrderDate, 
                       c.LastName + ' ' + c.FirstName + ' ' + ISNULL(c.MiddleName, '') AS ClientName
                FROM Orders o
                JOIN Clients c ON c.ClientId = o.ClientId
                ORDER BY o.OrderDate DESC, o.OrderId DESC";
            return Db.ExecuteDataTable(sql);
        }

        // 2. Получение состава конкретного заказа
        public static DataTable GetOrderDetails(int orderId)
        {
            const string sql = @"
                SELECT oi.OrderItemId, pi.ProductItemId, p.ProductName, s.SizeValue, 
                       oi.Quantity, oi.UnitPrice, (oi.Quantity * oi.UnitPrice) AS TotalItemPrice
                FROM OrderItems oi
                JOIN ProductItems pi ON pi.ProductItemId = oi.ProductItemId
                JOIN Products p ON p.ProductId = pi.ProductId
                JOIN Sizes s ON s.SizeId = pi.SizeId
                WHERE oi.OrderId = @OrderId";
            return Db.ExecuteDataTable(sql, new SqlParameter("@OrderId", orderId));
        }
        public static void UpdateOrderDate(int orderId, System.DateTime newDate)
        {
            const string sql = "UPDATE Orders SET OrderDate = @Date WHERE OrderId = @Id";
            Db.ExecuteNonQuery(sql,
                new System.Data.SqlClient.SqlParameter("@Date", newDate.Date),
                new System.Data.SqlClient.SqlParameter("@Id", orderId));
        }
        // 3. Удаление заказа с возвратом остатков на склад (Транзакция!)
        public static void DeleteOrder(int orderId)
        {
            using (SqlConnection conn = Db.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Восстанавливаем остатки по каждой позиции удаляемого заказа
                        string restoreStockSql = @"
                            UPDATE pi SET pi.Quantity = pi.Quantity + oi.Quantity
                            FROM ProductItems pi
                            JOIN OrderItems oi ON oi.ProductItemId = pi.ProductItemId
                            WHERE oi.OrderId = @OrderId";
                        using (SqlCommand cmd = new SqlCommand(restoreStockSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        // Удаляем сам заказ (позиции удалятся каскадно благодаря ON DELETE CASCADE)
                        string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                        using (SqlCommand cmd = new SqlCommand(deleteOrderSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // 4. Удаление одной позиции из заказа (для Админа) с возвратом остатка
        public static void DeleteOrderItem(int orderItemId, int productItemId, int quantity)
        {
            using (SqlConnection conn = Db.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Возвращаем остаток
                        string restoreSql = "UPDATE ProductItems SET Quantity = Quantity + @Qty WHERE ProductItemId = @Id";
                        using (SqlCommand cmd = new SqlCommand(restoreSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Qty", quantity);
                            cmd.Parameters.AddWithValue("@Id", productItemId);
                            cmd.ExecuteNonQuery();
                        }

                        // Удаляем позицию
                        string deleteSql = "DELETE FROM OrderItems WHERE OrderItemId = @OrderItemId";
                        using (SqlCommand cmd = new SqlCommand(deleteSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@OrderItemId", orderItemId);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
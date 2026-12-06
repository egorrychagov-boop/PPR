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
    }
}
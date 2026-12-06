using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ППР;

namespace DNSRetailOrders.Data
{
    public static class ProductRepository
    {
        public static List<ProductRow> GetCatalog(string search, int? categoryId, string sortByPrice)
        {
            string sql = @"
                
                WITH MonthlyOrders AS (
                SELECT pi.ProductId, COUNT(*) AS Cnt
                FROM OrderItems oi
                JOIN Orders o ON o.OrderId = oi.OrderId
                JOIN ProductItems pi ON pi.ProductItemId = oi.ProductItemId
                WHERE o.OrderDate >= DATEFROMPARTS(YEAR(DATEADD(MONTH,-1,GETDATE())), MONTH(DATEADD(MONTH,-1,GETDATE())), 1)
                  AND o.OrderDate <= EOMONTH(DATEADD(MONTH,-1,GETDATE()))
                GROUP BY pi.ProductId
            ),
            Totals AS (
                SELECT ProductId, SUM(Quantity) AS TotalQty
                FROM ProductItems
                GROUP BY ProductId
            )
            SELECT p.ProductId, p.ProductName, p.Manufacturer, c.CategoryName, p.Composition, p.Price,
                   CAST(CAST(p.Price AS decimal(18,2)) * 
                        CASE WHEN mo.ProductId IS NULL THEN 0.75 ELSE 1.0 END AS decimal(18,2)) AS PriceWithDiscount,
                   ISNULL(t.TotalQty, 0) AS TotalQty,
                   p.ImageData,
                   CASE WHEN mo.ProductId IS NULL THEN 1 ELSE 0 END AS HasDiscount
            FROM Products p
            JOIN Categories c ON c.CategoryId = p.CategoryId
            LEFT JOIN MonthlyOrders mo ON mo.ProductId = p.ProductId
            LEFT JOIN Totals t ON t.ProductId = p.ProductId
            WHERE 1 = 1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND (p.ProductName LIKE @Search OR p.Description LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }

            if (categoryId.HasValue)
            {
                sql += " AND p.CategoryId = @CategoryId";
                parameters.Add(new SqlParameter("@CategoryId", categoryId.Value));
            }

            if (sortByPrice == "asc")
            {
                sql += " ORDER BY PriceWithDiscount ASC";
            }
            else if (sortByPrice == "desc")
            {
                sql += " ORDER BY PriceWithDiscount DESC";
            }
            else
            {
                sql += " ORDER BY p.ProductName";
            }

            DataTable table = Db.ExecuteDataTable(sql, parameters.ToArray());
            List<ProductRow> result = new List<ProductRow>();

            foreach (DataRow row in table.Rows)
            {
                ProductRow p = new ProductRow();
                p.ProductId = (int)row["ProductId"];
                p.ProductName = row["ProductName"].ToString();
                p.Manufacturer = row["Manufacturer"].ToString();
                p.CategoryName = row["CategoryName"].ToString();
                p.Composition = row["Composition"] == DBNull.Value ? "" : row["Composition"].ToString();
                p.Price = (decimal)row["Price"];
                p.PriceWithDiscount = (decimal)row["PriceWithDiscount"];
                p.TotalQuantity = (int)row["TotalQty"];
                p.ImageData = row["ImageData"] == DBNull.Value ? null : (byte[])row["ImageData"];
                p.HasDiscount = (int)row["HasDiscount"] == 1;
                result.Add(p);
            }
            return result;
        }

        public static DataTable GetCategories()
        {
            return Db.ExecuteDataTable("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        }

        public static DataTable GetAvailableSizes(int productId)
        {
            const string sql = @"
                SELECT pi.ProductItemId, s.SizeValue, pi.Quantity 
                FROM ProductItems pi
                JOIN Sizes s ON s.SizeId = pi.SizeId
                WHERE pi.ProductId = @ProductId AND pi.Quantity > 0";

            return Db.ExecuteDataTable(sql, new SqlParameter("@ProductId", productId));
        }
    }
}
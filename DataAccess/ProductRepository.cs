using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Models;
using Microsoft.Data.Sqlite;

namespace Application.DataAccess
{


    public class ProductRepository
    {
        public void Add(Product p)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string q = @"INSERT INTO Products 
                        (SubCategoryID, BrandID, ProductName, Description, Price, ImagePath)
                        VALUES (@sub, @brand, @name, @desc, @price, @img)";

                var cmd = new SqliteCommand(q, conn);
                cmd.Parameters.AddWithValue("@sub", p.SubCategoryID);
                cmd.Parameters.AddWithValue("@brand", p.BrandID);
                cmd.Parameters.AddWithValue("@name", p.ProductName);
                cmd.Parameters.AddWithValue("@desc", p.Description);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@img", p.ImagePath);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Product> GetAll()
        {
            List<Product> list = new List<Product>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Products", conn);
                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = r.GetInt32(0),
                        SubCategoryID = r.GetInt32(1),
                        BrandID = r.GetInt32(2),
                        ProductName = r.GetString(3),
                        Description = r.GetString(4),
                        Price = r.GetDouble(5),
                        ImagePath = r.GetString(6)
                    });
                }
            }

            return list;
        }
    }

}

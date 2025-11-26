using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Models;
using Microsoft.Data.Sqlite;

namespace Application.DataAccess
{

    public class CategoryRepository
    {
        public void Add(string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("INSERT INTO Categories (CategoryName) VALUES (@name)", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int id, string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("UPDATE Categories SET CategoryName=@name WHERE CategoryID=@id", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("DELETE FROM Categories WHERE CategoryID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Categories", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Category
                    {
                        CategoryID = reader.GetInt32(0),
                        CategoryName = reader.GetString(1)
                    });
                }
            }

            return list;
        }
    }

}

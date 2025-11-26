using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Models;
using Microsoft.Data.Sqlite;

namespace Application.DataAccess
{


    public class SubCategoryRepository
    {
        public void Add(int categoryId, string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand(
                   "INSERT INTO SubCategories (CategoryID, SubCategoryName) VALUES (@catId, @name)", conn);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public List<SubCategory> GetByCategory(int categoryId)
        {
            List<SubCategory> list = new List<SubCategory>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand(
                    "SELECT * FROM SubCategories WHERE CategoryID=@id", conn);
                cmd.Parameters.AddWithValue("@id", categoryId);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SubCategory
                    {
                        SubCategoryID = reader.GetInt32(0),
                        CategoryID = reader.GetInt32(1),
                        SubCategoryName = reader.GetString(2)
                    });
                }
            }

            return list;
        }
    }

}

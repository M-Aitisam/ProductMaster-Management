using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Models;
using Microsoft.Data.Sqlite;

namespace Application.DataAccess
{

    public class BrandRepository
    {
        public void Add(string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand(
                    "INSERT INTO Brands (BrandName) VALUES (@name)", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Brand> GetAll()
        {
            List<Brand> list = new List<Brand>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Brands", conn);
                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new Brand
                    {
                        BrandID = r.GetInt32(0),
                        BrandName = r.GetString(1)
                    });
                }
            }

            return list;
        }
    }

}

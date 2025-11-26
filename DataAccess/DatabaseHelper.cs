using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.IO;

namespace Application.DataAccess
{
    public class DatabaseHelper
    {
        private static string dbPath = "Database/products.db";
        private static string connString = $"Data Source={dbPath};";

        public static void Initialize()
        {
            // Create directory if it doesn't exist
            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // The database file will be created automatically when we open the connection
            using (var conn = new SqliteConnection(connString))
            {
                conn.Open();

                string queries = @"
            CREATE TABLE IF NOT EXISTS Categories (
                CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
                CategoryName TEXT
            );

            CREATE TABLE IF NOT EXISTS SubCategories (
                SubCategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
                CategoryID INTEGER,
                SubCategoryName TEXT
            );

            CREATE TABLE IF NOT EXISTS Brands (
                BrandID INTEGER PRIMARY KEY AUTOINCREMENT,
                BrandName TEXT
            );

            CREATE TABLE IF NOT EXISTS Products (
                ProductID INTEGER PRIMARY KEY AUTOINCREMENT,
                SubCategoryID INTEGER,
                BrandID INTEGER,
                ProductName TEXT,
                Description TEXT,
                Price REAL,
                ImagePath TEXT
            );

            CREATE TABLE IF NOT EXISTS ProductVariants (
                VariantID INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductID INTEGER,
                VariantName TEXT,
                VariantValue TEXT
            );
            ";

                SqliteCommand cmd = new SqliteCommand(queries, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connString);
        }
    }
}
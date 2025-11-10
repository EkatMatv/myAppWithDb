using System;
using Microsoft.Data.SqlClient;

namespace OnlineStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=OnlineStore;Trusted_Connection=true;";

            try
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                
                connection.Open();
                Console.WriteLine("Подключение к базе данных установлено!\n");

                string query = "SELECT Name, Price FROM Products";

                using SqlCommand command = new SqlCommand(query, connection);

                using SqlDataReader reader = command.ExecuteReader();
                        
                Console.WriteLine("Список товаров:");
                Console.WriteLine("------------------------------");
                Console.WriteLine("Наименование       Цена, руб.");
                Console.WriteLine("------------------------------");

                while (reader.Read())
                {
                    string? productName = reader["Name"].ToString();
                    decimal price = Convert.ToDecimal(reader["Price"]);

                    Console.WriteLine($"{productName, -18} {price, 7:F2}");
                }  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
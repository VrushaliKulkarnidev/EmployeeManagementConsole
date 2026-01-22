using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Display message asking user to enter name
            Console.WriteLine("Enter Name");

            // Read name entered from console and store in Name variable
            string Name = Console.ReadLine();

            // Display message asking user to enter email
            Console.WriteLine("Enter Email");

            // Read email entered from console and store in Email variable
            string Email = Console.ReadLine();

            // Connection string to connect console app with SQL Server
            // Server      : SQL Server instance name
            // Database    : Employee (database name)
            // Trusted_Connection=True means Windows Authentication
            string connectionString = "Your_Connection_String";
            try
            {
                // Create SQL connection object
                // 'using' ensures the connection is automatically closed and disposed
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // SQL INSERT query with parameters
                    // Data will be inserted into Employeetb table
                    string query =
                        "INSERT INTO Employeetb (Name, Email) VALUES (@Name, @Email)";

                    // Create SqlCommand object with query and connection
                    SqlCommand cmd = new SqlCommand(query, con);

                    // Assign values to SQL parameters to avoid SQL Injection
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Email", Email);

                    // Open database connection
                    con.Open();

                    // Execute INSERT query
                    // ExecuteNonQuery returns number of rows affected
                    int rows = cmd.ExecuteNonQuery();

                    // Close the database connection
                    con.Close();

                    // Display number of rows inserted
                    Console.WriteLine("Rows Inserted: " + rows);
                }
            }
            catch (SqlException ex)
            {
                // Display SQL related error message
                Console.WriteLine("SQL Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Display general error message
                Console.WriteLine("Error: " + ex.Message);
            }

            // Pause console so output remains visible
            Console.ReadLine();
        }
    }
}

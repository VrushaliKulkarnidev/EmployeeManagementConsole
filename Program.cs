using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EmployeeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Connection string to connect console app with SQL Server
            // Server      : SQL Server instance name
            // Database    : Employee (database name)
            // Trusted_Connection=True means Windows Authentication
            string connectionString = "Your_Connection_String";
            while(true)
            {
                Console.Clear();
                Console.WriteLine("Employee Management System");
                Console.WriteLine("1.Add Employee");
                Console.WriteLine("2.View Employee");
                Console.WriteLine("3.EXIT");
                Console.Write("Enter Your choice:");
                string choice= Console.ReadLine();
                switch(choice)
                {
                    case "1":
                        Console.Write("Enter Name:");
                        string name=Console.ReadLine();
                        Console.Write("Enter Email");
                        string email=Console.ReadLine();
                        Add(connectionString, name, email);
                        break;
                        case "2":
                        View(connectionString);
                        break;
                    case "3":
                        Console.WriteLine("Exiting application...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        Console.ReadLine();
                        break;
                }
            }
            //Add(connectionString, Name, Email);
           // View(connectionString, Name, Email);
           }
        public static void Add(string connectionString,string Name,string Email)
        {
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
                    //query → SQL instruction
                    //con → Active SQL Server connection 
                    //cmd → Object that sends the query to SQL Server

                    //Why not write SQL directly without SqlCommand?
                    //Because:
                    //❌ SQL Server cannot understand C# directly
                    //❌ C# cannot talk to SQL Server without a command object 
                    //So SqlCommand:
                    //✅ Converts your SQL into a form SQL Server understands 
                    //✅ Sends it securely over the connection

                    // Create SqlCommand object with query and connection
                    SqlCommand cmd = new SqlCommand(query, con);

                    // Assign values to SQL parameters to avoid SQL Injection
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Email", Email);

                    //Importance of SqlCommand.Parameters
                    //This is used to:
                    //Prevent SQL Injection 
                    //Handle special characters safely
                    //Improve performance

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
        public static void View(string connectionString)
        {
            try
            {
                // Create SQL connection object
                // 'using' ensures the connection is automatically closed and disposed
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // SQL INSERT query with parameters
                    // Data will be inserted into Employeetb table
                    string query =
                        "select *from Employeetb";
                    // Create SqlCommand object with query and connection
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    Console.WriteLine("Employee List:");
                    while (reader.Read()) 
                    {
                        int id = reader.GetInt32(0);
                        string name=reader.GetString(1);
                        string email=reader.GetString(2);
                        Console.WriteLine($"{id}|{name}|{email}");
                    }
                    reader.Close();
                    // Close the database connection
                    con.Close();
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

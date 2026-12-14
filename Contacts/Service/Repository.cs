using Contacts.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Contacts.Service
{
    internal class Srepository : IRepository
    {
        private string DBO_Connention = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Contacts;Integrated Security=True;";

        public DataTable Search(string Name)
        {
            string Query = "Select * From Person Where Name like @Parameter Or Family like @Parameter";
            DataTable DataT = new DataTable();
            SqlConnection Connection = new SqlConnection(DBO_Connention);
            SqlDataAdapter Adapter = new SqlDataAdapter(Query,Connection);
            Adapter.SelectCommand.Parameters.AddWithValue("@Parameter", "%" + Name + "%");
            Adapter.Fill(DataT);
            return DataT;
        }
        public bool Delete(int ID)
        {
            SqlConnection Connection = new SqlConnection(DBO_Connention);
            try
            {
                string Query = "Delete From Person Where Id = @ID ";
                SqlCommand Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@ID" , ID);
                Connection.Open();
                Command.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool Insert(string Name, string Family, string Phone, string Email)
        {
            SqlConnection connection = new SqlConnection(DBO_Connention);
            try
            {
                string stringQuery = "Insert Into dbo.Person (Name , Family , Phone , Email) Values (@Name , @Family , @Phone , @Email)";
                SqlCommand Command = new SqlCommand(stringQuery, connection);
                Command.Parameters.AddWithValue("@Name" , Name);
                Command.Parameters.AddWithValue("@Family", Family);
                Command.Parameters.AddWithValue("@Phone", Phone);
                Command.Parameters.AddWithValue("@Email" , Email);

                connection.Open();
                Command.ExecuteNonQuery();
                return true;
            }
            catch 
            { 
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        public DataTable SelectAll()
        {
            string Query = "Select * From Person";
            DataTable data = new DataTable();
            SqlConnection Connection = new SqlConnection(DBO_Connention);
            SqlDataAdapter adapter = new SqlDataAdapter(Query , Connection);
            adapter.Fill(data);

            return data;

        }

        public DataTable SelectRow(int ID)
        {
            string query = "select * from Person where ID =" +ID ;
            DataTable data = new DataTable();
            SqlConnection connection = new SqlConnection(DBO_Connention);
            SqlDataAdapter adapter = new SqlDataAdapter(query , connection);
            adapter.Fill(data);

            return data;
        }

        public bool Update(int ID, string Name, string Family, string Phone, string Email)
        {
            
            SqlConnection connection = new SqlConnection(DBO_Connention);
            try
            {
                string Query = "Update Person set Name = @Name , Family = @Family , Phone = @Phone , Email = @Email where Id = @Id ";
                SqlCommand command = new SqlCommand(Query, connection);
                command.Parameters.AddWithValue("@name", Name);
                command.Parameters.AddWithValue("@Family", Family);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@Id", ID);
                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }


    }
}

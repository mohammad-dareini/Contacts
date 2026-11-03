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
        private string DBO_Connention = "Data Source=DESKTOP-JL584C8\\TEST1;Initial Catalog=Contacts;Integrated Security=True;";

        public bool Delete(int ID)
        {
            throw new NotImplementedException();
        }

        public bool Insert(string Name, string Family, string Phone, string Email)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public bool Update(int ID, string Name, string Family, string Phone, string Email)
        {
            throw new NotImplementedException();
        }
    }
}

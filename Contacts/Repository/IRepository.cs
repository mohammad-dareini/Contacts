using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Contacts.Repository
{
    internal interface IRepository
    {

        DataTable SelectAll();
        DataTable SelectRow(int ID);

        bool Insert(string Name , string Family , string Phone , string Email);
        bool Update(int ID, string Name, string Family, string Phone, string Email);
        bool Delete(int ID);

    }
}

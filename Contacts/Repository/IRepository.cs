using System.Data;

namespace Contacts.Repository
{
    internal interface IRepository
    {

        DataTable SelectAll();
        DataTable SelectRow(int ID);
        DataTable Search(string Parametrs);

        bool Insert(string Name, string Family, string Phone, string Email);
        bool Update(int ID, string Name, string Family, string Phone, string Email);
        bool Delete(int ID);

    }
}

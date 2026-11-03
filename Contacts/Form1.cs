using Contacts.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contacts.Service;

namespace Contacts
{
    public partial class Form1 : Form
    {
        IRepository Mokhatab;
        public Form1()
        {
            InitializeComponent();
            Mokhatab = new Srepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Select();
        }

        private void Select()
        {
            dgv1.AutoGenerateColumns = false;
            dgv1.DataSource = Mokhatab.SelectAll();
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            Select();
        }
    }
}

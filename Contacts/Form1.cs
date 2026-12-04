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
        IRepository Query;
        public Form1()
        {
            InitializeComponent();
            Query = new Srepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Select();
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            Select();
        }

        private void Select()
        {
            dgv1.AutoGenerateColumns = false;
            dgv1.DataSource = Query.SelectAll();
        }

        private void tb1_Click(object sender, EventArgs e)
        {
            AddOrEdite AddNew = new AddOrEdite();
            AddNew.ShowDialog();
            if (AddNew.DialogResult == DialogResult.OK)
            {
                Select();
            }
        }

        private void btnHazf_Click(object sender, EventArgs e)
        {
            if (dgv1.CurrentRow != null)
            {
                string Name = (string) dgv1.CurrentRow.Cells[0].Value + " " + dgv1.CurrentRow.Cells[1].Value;
                if (MessageBox.Show($"آیا از حذف {Name} اطمینان دارید؟","اخطار",MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int IdCon = int.Parse(dgv1.CurrentRow.Cells[4].Value.ToString());
                    Query.Delete(IdCon);
                    Select();
                }
            }
            else
            {
                MessageBox.Show("لطفا فرد مورد نظر را انتخاب کنید", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void btnVirayesh_Click(object sender, EventArgs e)
        {
            if (dgv1.CurrentRow != null)
            {
                int ID = int.Parse(dgv1.CurrentRow.Cells[4].Value.ToString());
                AddOrEdite Edite = new AddOrEdite();
                Edite.IDPerson = ID;

                if (Edite.ShowDialog() == DialogResult.OK )
                {
                    MessageBox.Show("عملیات موفقیت آمیز بود","توجه",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    Select();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
           dgv1.DataSource = Query.Search(txtSearch.Text);
        }

    }
}

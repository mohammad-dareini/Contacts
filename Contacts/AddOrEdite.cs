using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contacts.Repository;
using Contacts.Service;

namespace Contacts
{
    public partial class AddOrEdite : Form
    {
        IRepository reopo;
        public int IDPerson = 0 ;
        public AddOrEdite()
        {
            InitializeComponent();
            reopo = new Srepository();

        }

        private void AddOrEdite_Load(object sender, EventArgs e)
        {
            if (IDPerson == 0)
            {
                this.Text = "افزودن شخص جدید" ;
            }
            else 
            
            {
                this.Text = "ویرایش شخص";
                DataTable DT = reopo.SelectRow(IDPerson);
                txtName.Text = DT.Rows[0][1].ToString();
                txtFamily.Text = DT.Rows[0][2].ToString();
                txtPhone.Text = DT.Rows[0][3].ToString();
                txtEmail.Text = DT.Rows[0][4].ToString();
                btnSubmit.Text = "ویرایش";
            }   
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        bool isValidInput()
        {

            if (txtName.Text == "")
            {
                MessageBox.Show("لطفا نام را وارد کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtEmail.Text == "")
            {
                MessageBox.Show("لطفا ایمیل را وارد کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtFamily.Text == "")
            {
                MessageBox.Show("لطفا نام خانوادگی را وارد کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (numAge.Value == 0)
            {
                MessageBox.Show("لطفا سن را وارد کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtPhone.Text == "")
            {
                MessageBox.Show("لطفا شماره تماس را وارد کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }


private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (isValidInput())
            {
                if (IDPerson != 0)
                {
                    DataTable dt = new DataTable();
                    dt = reopo.SelectRow(IDPerson);
                    bool isSuccess = reopo.Update(IDPerson, txtName.Text ,txtFamily.Text , txtPhone.Text , txtEmail.Text);
                    if (isSuccess == true)
                    {
                        MessageBox.Show("عملیات با موفقیت تمام شد", "تایید", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("عملیات با شکست مواجه شد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    bool isSuccess = reopo.Insert(txtName.Text, txtFamily.Text, txtPhone.Text, txtEmail.Text);
                    if (isSuccess == false)
                    {
                        MessageBox.Show("عملیات با شکست مواجه شد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("عملیات با موفقیت تمام شد", "تایید", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                    }
                }
            }
        }
    }
}

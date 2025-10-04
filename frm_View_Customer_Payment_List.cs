using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Milky_Way_Dairy_App
{
    public partial class frm_View_Customer_Payment_List : Form
    {
        public frm_View_Customer_Payment_List()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=Milky_Way_Dairy_App_DB;Integrated Security=True");

        void Con_Open()
        {
            if (Con.State != ConnectionState.Open)
            {
                Con.Open();
            }
        }

        void Con_Close()
        {
            if (Con.State != ConnectionState.Closed)
            {
                Con.Close();
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_View_Lists_MainForm obj = new frm_View_Lists_MainForm();
            obj.Show();
            this.Hide();
        }

        private void Only_Num_OR_Only_Text(object sender, KeyPressEventArgs e)
        {
            if (cmb_Search_By.SelectedIndex == 0)
            {
                if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (Char)Keys.Back)))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
                {
                    e.Handled = true;
                }
            }
        }

        void Bind_Grid(String Query)
        {
            Con_Open();

            dgv_Customer_Payment_Details.DataSource = "";

            SqlDataAdapter SDA = new SqlDataAdapter(Query, Con);
            DataTable dt = new DataTable();
            SDA.Fill(dt);

            dgv_Customer_Payment_Details.DataSource = dt;

            Con_Close();
        }

        private void frm_View_Customer_Payment_List_Load(object sender, EventArgs e)
        {
            Bind_Grid("Select * from Customer_Payment_Details");
        }

        private void tb_Search_By_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (tb_Search_By.Text == "")
                {
                    Bind_Grid("Select * from Customer_Payment_Details");
                    return;
                }
                if (cmb_Search_By.SelectedIndex == 0)
                {
                    Bind_Grid("Select * from Customer_Payment_Details where Customer_ID like'" + tb_Search_By.Text + "%'");
                }
                else if (cmb_Search_By.SelectedIndex == 1)
                {
                    Bind_Grid("Select * from Customer_Payment_Details where Customer_Name like'" + tb_Search_By.Text + "%'");
                }
                else if (cmb_Search_By.SelectedIndex == 2)
                {
                    Bind_Grid("Select * from Customer_Payment_Details where Cattle_Type like'" + tb_Search_By.Text + "%'");
                }
            }
            catch { }
        }
    }
}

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
    public partial class frm_Update_Customer_Details : Form
    {
        public frm_Update_Customer_Details()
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

        void Clear_Controls()
        {
            tb_Customer_ID.Clear();

            tb_Customer_Name.Clear();
            tb_Mobile_No.Clear();
            dtp_Date.Text = "";
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * From New_Customer_Details Where R_Customer_ID = @Cust_ID", Con);

            Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_Customer_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Customer_Name.Text = Dr.GetString(Dr.GetOrdinal("Customer_Name"));
                tb_Mobile_No.Text = (Dr["Mobile_No"].ToString());
                dtp_Date.Text = (Dr["Date"].ToString());
            }
            else
            {
                MessageBox.Show("No Record Found", "Invalid Member_ID");
                tb_Customer_ID.Clear();
            }

            Dr.Close();
            Cmd.Dispose();
            Con_Close();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Customer_MainForm obj = new frm_Customer_MainForm();
            obj.Show();
            this.Hide();
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Customer_ID.Text != "" && tb_Customer_Name.Text != "" && tb_Mobile_No.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update New_Customer_Details Set Customer_Name = @Cust_Name, Mobile_No = @Mob_No, Date = @Date Where R_Customer_Id = @Cust_ID ";


                Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_Customer_ID.Text;
                Cmd.Parameters.Add("Cust_Name", SqlDbType.NVarChar).Value = tb_Customer_Name.Text;
                Cmd.Parameters.Add("Mob_No", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;

                Cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully....");

                Cmd.Dispose();
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("First Fill All Fields");
            }

            Con_Close();
        }
    }
}

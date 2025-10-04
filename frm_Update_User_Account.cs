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
    public partial class frm_Update_User_Account : Form
    {
        public frm_Update_User_Account()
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
            tb_Member_ID.Clear();

            tb_Name.Clear();
            tb_Mobile_No.Clear();
            dtp_Date.Text = "";
            cmb_Cattle.SelectedIndex = -1;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_User_MainForm obj = new frm_User_MainForm();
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

        private void Only_Text(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space)))
            {
                e.Handled = true;
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * From New_Account_Details Where Member_ID = @Memb_ID", Con);

            Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Name.Text = Dr.GetString(Dr.GetOrdinal("Member_Name"));
                tb_Mobile_No.Text = (Dr["Mobile_No"].ToString());
                dtp_Date.Text = (Dr["Date"].ToString());
                cmb_Cattle.Text = (Dr["Cattle"].ToString());
            }
            else
            {
                MessageBox.Show("No Record Found", "Invalid Member_ID");
                tb_Member_ID.Clear();
            }

            Dr.Close();
            Cmd.Dispose();
            Con_Close();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Member_ID.Text != "" && tb_Name.Text != "" && tb_Mobile_No.Text != "" && cmb_Cattle.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update New_Account_Details Set Member_Name = @Memb_Name, Mobile_No = @Mob_No, Date = @Date, Cattle = @Cattle Where Member_Id = @Memb_ID ";


                Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;
                Cmd.Parameters.Add("Memb_Name", SqlDbType.NVarChar).Value = tb_Name.Text;
                Cmd.Parameters.Add("Mob_No", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("Cattle", SqlDbType.NVarChar).Value = cmb_Cattle.Text;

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

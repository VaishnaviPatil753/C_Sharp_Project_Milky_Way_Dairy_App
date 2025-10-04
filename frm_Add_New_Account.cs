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
    public partial class frm_Add_New_Account : Form
    {
        public frm_Add_New_Account()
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

        void Clear_Controls()
        {
            tb_Member_ID.Text = Convert.ToString(Auto_Incr());

            tb_Member_Name.Clear();
            tb_Mobile_No.Clear();
            dtp_Date.Text = "";
            cmb_Cattle.SelectedIndex = -1;
            tb_Aadhar_No.Clear();
            tb_Bank_Account_No.Clear();
            tb_IFSC_Code.Clear();
            tb_PAN_No.Clear();
        }

        int Auto_Incr()
        {
            int Cnt = 0;
            SqlCommand Cmd = new SqlCommand();

            Con_Open();

            Cmd.CommandText = "Select Count(Member_ID) from New_Account_Details";
            Cmd.Connection = Con;

            Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            Cmd.Dispose();

            if (Cnt > 0)
            {
                Cnt = Cnt + 1;
            }
            else
            {
                Cnt = 1;
            }

            Con_Close();
            return Cnt;
        }
      
        private void frm_Add_New_Account_Load(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_Member_ID.Focus();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Member_ID.Text != "" && tb_Member_Name.Text != "" && tb_Mobile_No.Text != "" && cmb_Cattle.Text != "" && tb_Aadhar_No.Text != "" && tb_Bank_Account_No.Text != "" && tb_IFSC_Code.Text != "" && tb_PAN_No.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into New_Account_Details (Member_ID, Member_Name, Mobile_No, Date, Cattle, Aadhar_No, Bank_Account_No, IFSC_Code, PAN_No) Values (@Memb_ID, @Memb_Name, @MobNo, @Date, @Cattle, @Aadhar_No, @Bank_Acc_No, @IFSC_Code, @PAN_No)";

                Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;
                Cmd.Parameters.Add("Memb_Name", SqlDbType.VarChar).Value = tb_Member_Name.Text;
                Cmd.Parameters.Add("MobNo", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("Cattle", SqlDbType.NVarChar).Value = cmb_Cattle.Text;
                Cmd.Parameters.Add("Aadhar_No", SqlDbType.Decimal).Value = tb_Aadhar_No.Text;
                Cmd.Parameters.Add("Bank_Acc_No", SqlDbType.Decimal).Value = tb_Bank_Account_No.Text;
                Cmd.Parameters.Add("IFSC_Code", SqlDbType.NVarChar).Value = tb_IFSC_Code.Text;
                Cmd.Parameters.Add("PAN_No", SqlDbType.NVarChar).Value = tb_PAN_No.Text;

                Cmd.ExecuteNonQuery();

                MessageBox.Show("Record Saved Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Cmd.Dispose();
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("First Fill All Fields", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Con_Close();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_User_MainForm obj = new frm_User_MainForm();
            obj.Show();
            this.Hide();
        }      
    }
}

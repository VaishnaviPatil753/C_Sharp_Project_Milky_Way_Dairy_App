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
    public partial class frm_Member_Payment : Form
    {
        public frm_Member_Payment()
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

            tb_Member_Name.Clear();
            cmb_Cattle_Type.SelectedIndex = -1;
            dtp_From.Text = "";
            dtp_To.Text = "";
            tb_Total_Amount.Clear();
            tb_Paid_Amount.Clear();
            cmb_Payment_Mode.SelectedIndex = -1;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Payment_MainForm obj = new frm_Payment_MainForm();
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

        private void btn_Search_Click(object sender, EventArgs e)
        {
            dgv_Evening.Rows.Clear();
            dgv_Morning.Rows.Clear();

            Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * From New_Account_Details Where Member_ID = @Memb_ID", Con);

            Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Member_Name.Text = Dr.GetString(Dr.GetOrdinal("Member_Name"));
                cmb_Cattle_Type.Text = (Dr["Cattle"].ToString());
            }
            else
            {
                MessageBox.Show("No Record Found", "Invalid Member_ID");
                tb_Member_ID.Clear();
            }

            Dr.Close();
            Con_Close();
        }

        private void btn_Search_Date_Click(object sender, EventArgs e)
        {
            dgv_Evening.Rows.Clear();
            dgv_Morning.Rows.Clear();

            Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * from Milk_Collection_Details where Member_ID = @Memb_ID And Status = 'true' And Date >= @FD And Date <= @TD", Con);

            Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;
            Cmd.Parameters.Add("FD",SqlDbType.Date).Value = dtp_From.Value.Date;
            Cmd.Parameters.Add("TD",SqlDbType.Date).Value = dtp_To.Value.Date;

            SqlDataReader Dr = Cmd.ExecuteReader();
            double Total = 0;

            while (Dr.Read())
            {
                bool Session = Convert.ToBoolean(Dr["Session"].ToString());

                if (Session == true)
                {
                    dgv_Morning.Rows.Add(tb_Member_ID.Text, Dr["Date"].ToString(), Dr.GetString(Dr.GetOrdinal("Cattle_Type")), Dr["Litter"].ToString(), Dr["Total_Rs"].ToString());
                }
                else
                {
                    dgv_Evening.Rows.Add(tb_Member_ID.Text, Dr["Date"].ToString(), Dr.GetString(Dr.GetOrdinal("Cattle_Type")), Dr["Litter"].ToString(), Dr["Total_Rs"].ToString());
                }

                Total += Convert.ToDouble(Dr["Total_Rs"].ToString());
                tb_Total_Amount.Text = Convert.ToString(Total);
            }

            Cmd.Dispose();
            Dr.Close();
        }

        private void btn_Confirm_Payment_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Member_ID.Text != "" && tb_Member_Name.Text != "" && cmb_Cattle_Type.Text != "" && tb_Total_Amount.Text != "" && tb_Paid_Amount.Text != "" && cmb_Payment_Mode.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Member_Payment_Details (Member_ID, Member_Name, Cattle_Type, From_Date, To_Date, Total_Amount, Paid_Amount, Payment_Mode) Values (@Memb_ID, @Memb_Name, @Cattle_Type, @FD, @TD, @T_Amount, @P_Amount, @P_Mode)";

                Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;
                Cmd.Parameters.Add("Memb_Name", SqlDbType.VarChar).Value = tb_Member_Name.Text;
                Cmd.Parameters.Add("Cattle_Type", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("FD", SqlDbType.Date).Value = dtp_From.Value.Date;
                Cmd.Parameters.Add("TD", SqlDbType.Date).Value = dtp_To.Value.Date;
                Cmd.Parameters.Add("T_Amount", SqlDbType.Money).Value = tb_Total_Amount.Text;
                Cmd.Parameters.Add("P_Amount", SqlDbType.Money).Value = tb_Paid_Amount.Text;
                Cmd.Parameters.Add("P_Mode", SqlDbType.NVarChar).Value = cmb_Payment_Mode.Text;

                Cmd.ExecuteNonQuery();

                MessageBox.Show("Payment Confirm Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Shared_Class.Memb_ID = Convert.ToInt32(tb_Member_ID.Text);
                Shared_Class.FDate = dtp_From.Value.Date;
                Shared_Class.TDate = dtp_To.Value.Date;
                
                Report.Crystal_Report_Form.frm_Member_Payment_Report obj = new Report.Crystal_Report_Form.frm_Member_Payment_Report();
                obj.Show();

                Clear_Controls();
            }
            else
            {
                MessageBox.Show("First Fill All Fields", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Con_Close();
        }
    }
}

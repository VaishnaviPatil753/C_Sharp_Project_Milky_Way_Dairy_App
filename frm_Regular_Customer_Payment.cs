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
    public partial class frm_Regular_Customer_Payment : Form
    {
        public frm_Regular_Customer_Payment()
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

        void Clear_Controls()
        {
            tb_R_Customer_ID.Clear();

            tb_Customer_Name.Clear();
            dtp_Date.Text = "";
            tb_Mobile_No.Clear();
            tb_Litter.Clear();
            tb_Total_Amount.Clear();
            cmb_Payment_Mode.SelectedIndex = -1;
        }
            
        private void btn_Search_Click(object sender, EventArgs e)
        {
            Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * From New_Customer_Details Where R_Customer_ID = @Cust_ID", Con);

            Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_R_Customer_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Customer_Name.Text = Dr.GetString(Dr.GetOrdinal("Customer_Name"));
                dtp_Date.Text = (Dr["Date"].ToString());
                tb_Mobile_No.Text = (Dr["Mobile_No"].ToString());
            }
            else
            {
                MessageBox.Show("No Record Found", "Invalid R_Customer_ID");
                tb_R_Customer_ID.Clear();
            }

            Dr.Close();
            Con_Close();
        }

        private void btn_Milk_Sales_Info_Search_Click(object sender, EventArgs e)
        {
            if (tb_R_Customer_ID.Text != "")
            {
                Con_Open();

                double No_of_Litres = 0, Total_Bill = 0;

                SqlCommand Cmd = new SqlCommand("Select Litter, Total_Amount From Regular_Customer_Sales_Details Where R_Customer_ID = @Cust_ID And Date Between @from And @To And Status = 'Unpaid'", Con);

                Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_R_Customer_ID.Text;
                Cmd.Parameters.Add("from", SqlDbType.Date).Value = dtp_From.Value.Date;
                Cmd.Parameters.Add("To", SqlDbType.Date).Value = dtp_To.Value.Date;

                SqlDataReader Dr = Cmd.ExecuteReader();

                while (Dr.Read())
                {
                    No_of_Litres += Convert.ToDouble((Dr["Litter"].ToString()));
                    Total_Bill += Convert.ToDouble((Dr["Total_Amount"].ToString()));              
                }

                tb_Litter.Text = Convert.ToString(No_of_Litres);
                tb_Total_Amount.Text = Convert.ToString(Total_Bill);

                Dr.Close();
                Con_Close();
            }
        }

        private void btn_Confirm_Payment_Click(object sender, EventArgs e)
        {
            Con_Open();

             if (tb_R_Customer_ID.Text != "" && tb_Total_Amount.Text != "" && cmb_Payment_Mode.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Customers_Payments_Details (R_Customer_ID, Date, Total_Amount, Payment_Mode) Values (@R_Cust_ID, @Date, @T_Amount, @P_Mode)";

                Cmd.Parameters.Add("R_Cust_ID", SqlDbType.Int).Value = tb_R_Customer_ID.Text; 
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("T_Amount", SqlDbType.Money).Value = tb_Total_Amount.Text;
                Cmd.Parameters.Add("P_Mode", SqlDbType.NVarChar).Value = cmb_Payment_Mode.Text;

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText ="Update Regular_Customer_Sales_Details Set Status = 'Paid' Where R_Customer_ID = @Cust_ID And Date Between @from And @To";
            
                Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_R_Customer_ID.Text;
                Cmd.Parameters.Add("from", SqlDbType.Date).Value = dtp_From.Value.Date;
                Cmd.Parameters.Add("To", SqlDbType.Date).Value = dtp_To.Value.Date;

                Cmd.ExecuteNonQuery();

                Cmd.Dispose();
                MessageBox.Show("Record Saved Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Max(Payment_ID) From Customers_Payments_Details";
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


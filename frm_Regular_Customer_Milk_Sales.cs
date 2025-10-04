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
    public partial class frm_Regular_Customer_Milk_Sales : Form
    {
        public frm_Regular_Customer_Milk_Sales()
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
            frm_Milk_Menu_Main_Form obj = new frm_Milk_Menu_Main_Form();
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
            tb_Mobile_No.Clear();
            dtp_Date.Text = "";
            cmb_Cattle_Type.SelectedIndex = -1;
            tb_Litter.Clear();
            tb_Rate.Clear();
            tb_Total_Amount.Clear();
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

        private void frm_Regular_Customer_Milk_Sales_Load(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_R_Customer_ID.Focus();
        }

        private void btn_Confirm_Payment_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_R_Customer_ID.Text != "" && cmb_Cattle_Type.Text != "" && tb_Litter.Text != "" && tb_Rate.Text != "" && tb_Total_Amount.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Regular_Customer_Sales_Details (R_Customer_ID, Date, Cattle_Type, Litter, Rate, Total_Amount, Status) Values (@R_Cust_ID, @Date, @Cattle_Type, @Litter, @Rate, @T_Amount, @St)";

                Cmd.Parameters.Add("R_Cust_ID", SqlDbType.Int).Value = tb_R_Customer_ID.Text; 
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("Cattle_Type", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("Litter", SqlDbType.Float).Value = tb_Litter.Text;
                Cmd.Parameters.Add("Rate", SqlDbType.Money).Value = tb_Rate.Text;
                Cmd.Parameters.Add("T_Amount", SqlDbType.Money).Value = tb_Total_Amount.Text;
                Cmd.Parameters.Add("St", SqlDbType.VarChar).Value = "Unpaid";

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Litter from Stock_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "'";

                SqlDataReader Dr = Cmd.ExecuteReader();

                Double CStock = 0;

                if (Dr.Read())
                {
                    CStock = Convert.ToDouble(Dr["Litter"].ToString()) - Convert.ToDouble(tb_Litter.Text);
                }

                Dr.Close();
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update Stock_Details Set Litter = " + CStock + " Where Cattle_Type = '" + cmb_Cattle_Type.Text + "'";

                Cmd.ExecuteNonQuery();

                MessageBox.Show("Record Saved Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Clear_Controls();
            }
            else
            {
                MessageBox.Show("First Fill All Fields", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Con_Close();
        }

        private void cmb_Cattle_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            Con_Open();

            SqlCommand Cmd = new SqlCommand();

            Cmd.Connection = Con;
            Cmd.CommandText = "Select New_Litter_Rate from Set_Litter_Rate_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + " '";

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Rate.Text = (Dr["New_Litter_Rate"].ToString());
            }

            Dr.Close();
            Con_Close();
        }

        private void tb_Litter_TextChanged(object sender, EventArgs e)
        {

            if (tb_Litter.Text != "" && tb_Rate.Text != "")
            {
                tb_Total_Amount.Text = Convert.ToString(Convert.ToDouble(tb_Litter.Text) * Convert.ToDouble(tb_Rate.Text));
            }
        }
    }
}

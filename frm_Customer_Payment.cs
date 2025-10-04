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
    public partial class frm_Customer_Payment : Form
    {
        public frm_Customer_Payment()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=Milky_Way_Dairy_App_DB;Integrated Security=True");

        Double CStock = 0;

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

        private void Only_Text(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space)))
            {
                e.Handled = true;
            }
        }

        void Clear_Controls()
        {
            tb_Customer_ID.Text = Convert.ToString(Auto_Incr());

            tb_Customer_Name.Clear();
            dtp_Date.ResetText();
            cmb_Cattle_Type.SelectedIndex = -1;
            tb_Litter.Clear();
            tb_Rate.Clear();
            tb_Total_Amount.Clear();
            cmb_Payment_Mode.SelectedIndex = -1;
        }

        private void frm_Customer_Payment_Load(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_Customer_ID.Text = Convert.ToString(Auto_Incr());
        }

        int Auto_Incr()
        {
            int Cnt = 0;
            Con_Open();
            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Con;
            Cmd.CommandText = "Select Count(*) from Customer_Payment_Details";


            Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                Cmd.CommandText = "Select Max(Customer_ID) from Customer_Payment_Details";
                Cnt = Convert.ToInt32(Cmd.ExecuteScalar()) + 1;
            }
            else
            {
                Cnt = 501;
            }

            Cmd.Dispose();
            Con_Close();
            return Cnt;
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

        private void btn_Confirm_Payment_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Customer_ID.Text != "" && tb_Customer_Name.Text != "" && cmb_Cattle_Type.Text != "" && tb_Litter.Text != "" && tb_Rate.Text != "" && tb_Total_Amount.Text != "" && cmb_Payment_Mode.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Customer_Payment_Details (Customer_ID, Customer_Name, Date, Cattle_Type, Litter, Rate, Total_Amount, Payment_Mode) Values (@Cust_ID, @Cust_Name, @Date, @C_Type, @Litter, @Rate, @T_Amount, @P_Mode)";

                Cmd.Parameters.Add("Cust_ID", SqlDbType.Int).Value = tb_Customer_ID.Text;
                Cmd.Parameters.Add("Cust_Name", SqlDbType.VarChar).Value = tb_Customer_Name.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("C_Type", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("Litter", SqlDbType.Float).Value = tb_Litter.Text;
                Cmd.Parameters.Add("Rate", SqlDbType.Money).Value = tb_Rate.Text;
                Cmd.Parameters.Add("T_Amount", SqlDbType.Money).Value = tb_Total_Amount.Text;
                Cmd.Parameters.Add("P_Mode", SqlDbType.NVarChar).Value = cmb_Payment_Mode.Text;

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Litter from Stock_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "'";

                SqlDataReader Dr = Cmd.ExecuteReader();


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

                Shared_Class.Pay_ID = Convert.ToInt32(tb_Customer_ID.Text);
                Report.Crystal_Report_Form.frm_Customer_Payment_Report obj = new Report.Crystal_Report_Form.frm_Customer_Payment_Report();
                obj.Show();

                Cmd.Dispose();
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

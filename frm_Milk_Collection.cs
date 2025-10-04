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
    public partial class frm_Milk_Collection : Form
    {
        public frm_Milk_Collection()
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
            dtp_Date.Text = "";
            cmb_Session.SelectedIndex = -1;
            cmb_Cattle_Type.SelectedIndex = -1;
            tb_Litter.Clear();
            tb_Rate.Clear();
            tb_Total_Rs.Clear();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
          Con_Open();

            SqlCommand Cmd = new SqlCommand("Select * From New_Account_Details Where Member_ID = @Memb_ID", Con);

            Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                String CType = (Dr["Cattle"].ToString());
                tb_Name.Text = Dr.GetString(Dr.GetOrdinal("Member_Name"));
                Dr.Close();
                cmb_Cattle_Type.Text = CType;
            }
            else
            {
                MessageBox.Show("No Record Found", "Invalid Member_ID");
                tb_Member_ID.Clear();
            }

            Con_Close();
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

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Con_Open();


            if (tb_Member_ID.Text != "" && tb_Name.Text != "" && dtp_Date.Text != "" && cmb_Session.Text != "" && cmb_Cattle_Type.Text !="" && tb_Litter.Text != "" && tb_Rate.Text != "" && tb_Total_Rs.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Milk_Collection_Details (Member_ID, Name, Date, Session, Cattle_Type, Litter, Fat, Rate, Total_Rs, Status) Values (@Memb_ID, @Name, @Date, @Session, @Cattle_Type, @Litter, @Fat, @Rate, @Total_Rs, @St)";

                Cmd.Parameters.Add("Memb_ID", SqlDbType.Int).Value = tb_Member_ID.Text;
                Cmd.Parameters.Add("Name", SqlDbType.VarChar).Value = tb_Name.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                if (cmb_Session.Text == "Morning")
                {
                    Cmd.Parameters.Add("Session", SqlDbType.Bit).Value = 0;
                }
                else
                {
                    Cmd.Parameters.Add("Session", SqlDbType.Bit).Value = 1;
                }

                Cmd.Parameters.Add("Cattle_Type", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("Litter", SqlDbType.Float).Value = tb_Litter.Text;
                Cmd.Parameters.Add("Fat", SqlDbType.VarChar).Value = nud_Fat.Value;
                Cmd.Parameters.Add("Rate", SqlDbType.Money).Value = tb_Rate.Text;
                Cmd.Parameters.Add("Total_Rs", SqlDbType.Money).Value = tb_Total_Rs.Text;
                Cmd.Parameters.Add("St", SqlDbType.Bit).Value = true;

                Cmd.ExecuteNonQuery();

                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Litter from Stock_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "'";

                SqlDataReader Dr = Cmd.ExecuteReader();

                Double CStock = 0;

                if (Dr.Read())
                {
                    CStock = Convert.ToDouble(Dr["Litter"].ToString()) + Convert.ToDouble(tb_Litter.Text);    
                }

                Dr.Close();
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update Stock_Details Set Litter = " + CStock + " Where Cattle_Type = '" + cmb_Cattle_Type.Text + "'";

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

        private void cmb_Cattle_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            Con_Open();

            SqlCommand Cmd = new SqlCommand();

            Cmd.Connection = Con;
            Cmd.CommandText = "Select Rate_Rs from Set_Fat_Rate_Change_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "' And Range_From = " + nud_Fat.Value + " ";

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                tb_Rate.Text = (Dr["Rate_Rs"].ToString());    
            }

            Dr.Close();
            Con_Close();
        }

        private void tb_Litter_TextChanged(object sender, EventArgs e)
        {
            if (tb_Litter.Text != "" && tb_Rate.Text != "")
            {
                double Amount = Convert.ToDouble(tb_Rate.Text) * Convert.ToDouble(tb_Litter.Text);

                tb_Total_Rs.Text = Convert.ToString(Amount);
            }
        }

        private void nud_Fat_ValueChanged(object sender, EventArgs e)
        {
            string Point = Convert.ToString( nud_Fat.Value);

            double Ltr = Convert.ToDouble(tb_Litter.Text);
            double Rate = 0;
            double Amount = 0;
            int Incr = Convert.ToInt32(Point[(Point.Length)-1]) - 48;

            int Dec = Convert.ToInt32(Point[(Point.Length) - 3]) - 48;

            if (cmb_Cattle_Type.Text != "")
            {
                Con_Open();

                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Rate_Rs, Increment from Set_Fat_Rate_Change_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "' And Range_From = " + Dec + " ";

                SqlDataReader Dr = Cmd.ExecuteReader();

                if (Dr.Read())
                {
                    Rate = Convert.ToDouble(Dr["Rate_Rs"].ToString()) + (Convert.ToDouble(Dr["Increment"].ToString()) * Incr);
                }

                Dr.Close();
                Con_Close();
            }

            tb_Rate.Text = Convert.ToString(Rate);

            if (tb_Litter.Text != "" && tb_Rate.Text != "")
            {
                Amount = Ltr * Rate;

                tb_Total_Rs.Text = Convert.ToString(Amount);
            }
        }
    }
}

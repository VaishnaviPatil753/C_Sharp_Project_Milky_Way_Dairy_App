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
    public partial class frm_Set_Litter_Rate : Form
    {
        public frm_Set_Litter_Rate()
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
            frm_Setting_MainForm obj = new frm_Setting_MainForm();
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
            cmb_Cattle_Type.SelectedIndex = -1;
            tb_Current_Litter_Rate.Clear();
            tb_New_Litter_Rate.Clear();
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
                tb_Current_Litter_Rate.Text = (Dr["New_Litter_Rate"].ToString());
            }

            Dr.Close();
            Con_Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (cmb_Cattle_Type.Text != "" && tb_Current_Litter_Rate.Text != "" && tb_New_Litter_Rate.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update Set_Litter_Rate_Details Set Current_Litter_Rate = @CL_Rate, New_Litter_Rate = @NL_Rate Where Cattle_Type = @C_Type";

                Cmd.Parameters.Add("C_Type", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("CL_Rate", SqlDbType.Money).Value = tb_Current_Litter_Rate.Text;
                Cmd.Parameters.Add("NL_Rate", SqlDbType.Money).Value = tb_New_Litter_Rate.Text;

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();
                
                MessageBox.Show("Rates Saved Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
 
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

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
    public partial class frm_Set_Fat_Rate_Change : Form
    {
        public frm_Set_Fat_Rate_Change()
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

        void Bind_Grid()
        {
            Con_Open();

            SqlDataAdapter sda = new SqlDataAdapter(" Select Cattle_Type, Date, Range_From, Range_To, Rate_Rs, Increment From Set_Fat_Rate_Change_Details where Cattle_Type = '" + cmb_Cattle_Type.Text + "' ", Con);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            dgv_Fat_Setting.DataSource = dt;

            Con_Close();
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void frm_Set_Fat_Rate_Change_Load(object sender, EventArgs e)
        {
            cmb_Cattle_Type.SelectedIndex = 0;
            Bind_Grid();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (cmb_Cattle_Type.Text != "" && tb_Rate_Rs.Text != "" && tb_Increment.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Update Set_Fat_Rate_Change_Details Set Date = @Dt, Rate_Rs = @Rate , Increment = @Incr where Cattle_Type = @CType And Range_From = @Rf And Range_To = @Rt";
                                                                                                                                                                                                                                                                                             
                Cmd.Parameters.Add("Dt", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("Rate", SqlDbType.Money).Value = tb_Rate_Rs.Text;
                Cmd.Parameters.Add("Incr", SqlDbType.Money).Value = tb_Increment.Text;
                Cmd.Parameters.Add("CType", SqlDbType.NVarChar).Value = cmb_Cattle_Type.Text;
                Cmd.Parameters.Add("Rf", SqlDbType.Float).Value = tb_Range_From.Text;
                Cmd.Parameters.Add("Rt", SqlDbType.Float).Value = tb_Range_To.Text;

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();

                MessageBox.Show("Rates Changed Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Bind_Grid();
            }
            else
            {
                MessageBox.Show("First Fill All Fields", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Con_Close();
        }

        private void cmb_Cattle_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bind_Grid();
        }

        private void dgv_Fat_Setting_SelectionChanged(object sender, EventArgs e)
        {
            tb_Range_From.Text = dgv_Fat_Setting.CurrentRow.Cells[2].Value.ToString();
            tb_Range_To.Text = dgv_Fat_Setting.CurrentRow.Cells[3].Value.ToString();
            tb_Rate_Rs.Text = dgv_Fat_Setting.CurrentRow.Cells[4].Value.ToString();
            tb_Increment.Text = dgv_Fat_Setting.CurrentRow.Cells[5].Value.ToString();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Setting_MainForm obj = new frm_Setting_MainForm();
            obj.Show();
            this.Hide();
        }
    }
}

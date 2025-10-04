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
    public partial class frm_Expenses : Form
    {
        public frm_Expenses()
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
            tb_Expenses_ID.Text = Convert.ToString(Auto_Incr());

            tb_Name.Clear();
            cmb_Expenses_Type.SelectedIndex = -1;
            dtp_Date.Text = "";           
            cmb_Payment_Mode.SelectedIndex = -1;
            tb_Amount.Clear();
        }

        private void frm_Expenses_Load(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_Expenses_ID.Text = Convert.ToString(Auto_Incr());
        }

        int Auto_Incr()
        {
            int Cnt = 0;
            Con_Open();
            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Con;
            Cmd.CommandText = "Select Count(*) from Expense_Details";
           
          
            Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                Cmd.CommandText = "Select Max(Expense_ID) from Expense_Details";
                Cnt = Convert.ToInt32(Cmd.ExecuteScalar()) + 1;
            }
            else
            {
                Cnt = 1001;
            }

            Cmd.Dispose();
            Con_Close();
            return Cnt;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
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

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Con_Open();

            if (tb_Expenses_ID.Text != "" && tb_Name.Text != "" && cmb_Expenses_Type.Text != "" && cmb_Payment_Mode.Text != "" && tb_Amount.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Con;
                Cmd.CommandText = "Insert Into Expense_Details (Expense_ID, Name, Expense_Type, Date, Payment_Mode, Amount) Values(@Exp_ID, @Name, @Exp_Type, @Date, @P_Mode, @Amount)";

                Cmd.Parameters.Add("Exp_ID", SqlDbType.Int).Value = tb_Expenses_ID.Text;
                Cmd.Parameters.Add("Name", SqlDbType.VarChar).Value = tb_Name.Text;
                Cmd.Parameters.Add("Exp_Type", SqlDbType.NVarChar).Value = cmb_Expenses_Type.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Value.Date;
                Cmd.Parameters.Add("P_Mode", SqlDbType.NVarChar).Value = cmb_Payment_Mode.Text;
                Cmd.Parameters.Add("Amount", SqlDbType.Money).Value = tb_Amount.Text;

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
    }
}

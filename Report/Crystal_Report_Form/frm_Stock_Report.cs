using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Milky_Way_Dairy_App.Report.Crystal_Report_Form
{
    public partial class frm_Stock_Report : Form
    {
        public frm_Stock_Report()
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

        private void frm_Stock_Report_Load(object sender, EventArgs e)
        {
            Con_Open();
            SqlDataAdapter SDA = new SqlDataAdapter("SP_Stock", Con);
            SDA.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtp1 = new DataTable();
            SDA.Fill(dtp1);
            Con_Close();

            Milky_Way_Dairy_App.Report.Crystal_Report.cr_Stock obj = new Milky_Way_Dairy_App.Report.Crystal_Report.cr_Stock();
            obj.Database.Tables["SP_Stock"].SetDataSource(dtp1);
            crv_Stock_Report.ReportSource = null;
            crv_Stock_Report.ReportSource = obj;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Report_MainForm obj = new frm_Report_MainForm();
            obj.Show();
            this.Hide();
        }
    }
}

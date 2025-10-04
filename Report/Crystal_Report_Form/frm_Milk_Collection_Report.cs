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
    public partial class frm_Milk_Collection_Report : Form
    {
        public frm_Milk_Collection_Report()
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

        void Bind_Report(DateTime Start, DateTime End)
        {
            Con_Open();

            SqlDataAdapter sqlda = new SqlDataAdapter("SP_Milk_Collection_Report", Con);
            sqlda.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlda.SelectCommand.Parameters.AddWithValue("@SDate", Start);
            sqlda.SelectCommand.Parameters.AddWithValue("@EDate", End);

            DataTable dtbl = new DataTable();
            sqlda.Fill(dtbl);

            Con_Close();

            Milky_Way_Dairy_App.Report.Crystal_Report.cr_Milk_Collection_Report cr_Mcr = new Milky_Way_Dairy_App.Report.Crystal_Report.cr_Milk_Collection_Report();

            cr_Mcr.Database.Tables["SP_Milk_Collection_Report"].SetDataSource(dtbl);

            crv_Milk_Collection_Report.ReportSource = null;
            crv_Milk_Collection_Report.ReportSource = cr_Mcr;
        }

        private void frm_Milk_Collection_Report_Load(object sender, EventArgs e)
        {
            dtp_SDate.Value = new DateTime(System.DateTime.Today.Year, System.DateTime.Today.Month, 1);
            Bind_Report(dtp_SDate.Value.Date, dtp_EDate.Value.Date);
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Bind_Report(dtp_SDate.Value.Date, dtp_EDate.Value.Date);
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Report_MainForm obj = new frm_Report_MainForm();
            obj.Show();
            this.Hide();
        }
    }
}

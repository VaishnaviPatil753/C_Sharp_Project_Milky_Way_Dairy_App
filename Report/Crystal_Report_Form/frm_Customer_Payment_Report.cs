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
    public partial class frm_Customer_Payment_Report : Form
    {
        public frm_Customer_Payment_Report()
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

        private void frm_Customer_Payment_Report_Load(object sender, EventArgs e)
        {
            Con_Open();
            SqlDataAdapter sqlDa = new SqlDataAdapter("SP_Customer_Payment_Report", Con);
            sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.SelectCommand.Parameters.AddWithValue("@Cust_ID", Shared_Class.Pay_ID);
            DataTable dtb1 = new DataTable();
            sqlDa.Fill(dtb1);
            Con_Close();

            Milky_Way_Dairy_App.Report.Crystal_Report.cr_Customer_Payment_Report cr_Cust = new Milky_Way_Dairy_App.Report.Crystal_Report.cr_Customer_Payment_Report();
            cr_Cust.Database.Tables["SP_Customer_Payment_Report"].SetDataSource(dtb1);
            crv_Customer_Payment_Report.ReportSource = null;
            crv_Customer_Payment_Report.ReportSource = cr_Cust;
        }
    }
}

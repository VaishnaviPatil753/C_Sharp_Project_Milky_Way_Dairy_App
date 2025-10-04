using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Milky_Way_Dairy_App
{
    public partial class frm_Report_MainForm : Form
    {
        public frm_Report_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Expense_Report_Click_1(object sender, EventArgs e)
        {
            Report.Crystal_Report_Form.frm_Expense_Datewise_Report obj = new Report.Crystal_Report_Form.frm_Expense_Datewise_Report();
            obj.Show();
            this.Hide();
        }

        private void btn_Stock_Report_Click_1(object sender, EventArgs e)
        {
            Report.Crystal_Report_Form.frm_Stock_Report obj = new Report.Crystal_Report_Form.frm_Stock_Report();
            obj.Show();
            this.Hide();
        }

        private void btn_Milk_Collection_Report_Click_1(object sender, EventArgs e)
        {
            Report.Crystal_Report_Form.frm_Milk_Collection_Report obj = new Report.Crystal_Report_Form.frm_Milk_Collection_Report();
            obj.Show();
            this.Hide();
        }

        private void btn_Customer_Payment_Report_Click(object sender, EventArgs e)
        {
            Report.Crystal_Report_Form.frm_R_Customer_Payment_Report obj = new Report.Crystal_Report_Form.frm_R_Customer_Payment_Report();
            obj.Show();
            this.Hide();
        }
    }
}

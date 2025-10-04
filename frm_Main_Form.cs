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
    public partial class frm_Main_Form : Form
    {
        public frm_Main_Form()
        {
            InitializeComponent();
        }

        private void btn_Account_Click(object sender, EventArgs e)
        {
             frm_User_MainForm obj = new frm_User_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_Milk_Menu_Click(object sender, EventArgs e)
        {
            frm_Milk_Menu_Main_Form obj = new frm_Milk_Menu_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Add_Customer_Click(object sender, EventArgs e)
        {
            frm_Customer_MainForm obj = new frm_Customer_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_Payment_Click(object sender, EventArgs e)
        {
            frm_Payment_MainForm obj = new frm_Payment_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_View_Lists_Click_1(object sender, EventArgs e)
        {
            frm_View_Lists_MainForm obj = new frm_View_Lists_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_Expencess_Click_1(object sender, EventArgs e)
        {
            frm_Expenses obj = new frm_Expenses();
            obj.Show();
            this.Hide();
        }

        private void btn_Setting_Click(object sender, EventArgs e)
        {
            frm_Setting_MainForm obj = new frm_Setting_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_Report_Click(object sender, EventArgs e)
        {
            frm_Report_MainForm obj = new frm_Report_MainForm();
            obj.Show();
            this.Hide();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            frm_Login obj = new frm_Login();
            obj.Show();
            this.Hide();
        }  
    }
}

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
    public partial class frm_View_Lists_MainForm : Form
    {
        public frm_View_Lists_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_View_All_Account_List_Click(object sender, EventArgs e)
        {
            frm_View_All_Account_List obj = new frm_View_All_Account_List();
            obj.Show();
            this.Hide();
        }

        private void btn_View_All_Customer_List_Click(object sender, EventArgs e)
        {
            frm_View_All_Customer_List obj = new frm_View_All_Customer_List();
            obj.Show();
            this.Hide();
        }

        private void btn_View_All_Milk_Collection_List_Click(object sender, EventArgs e)
        {
            frm_View_All_Milk_Collection obj = new frm_View_All_Milk_Collection();
            obj.Show();
            this.Hide();
        }

        private void btn_View_All_Member_Payment_List_Click_1(object sender, EventArgs e)
        {
            frm_View_Member_Payment_List obj = new frm_View_Member_Payment_List();
            obj.Show();
            this.Hide();
        }

        private void btn_View_Customer_Payment_Click_1(object sender, EventArgs e)
        {
            frm_View_Customer_Payment_List obj = new frm_View_Customer_Payment_List();
            obj.Show();
            this.Hide();
        }

        private void btn_All_Regular_Customer_Payment_List_Click_1(object sender, EventArgs e)
        {
            frm_View_Regular_Customer_Payment_List obj = new frm_View_Regular_Customer_Payment_List();
            obj.Show();
            this.Hide();
        }

        private void btn_Stock_List_Click(object sender, EventArgs e)
        {
            frm_View_All_Stock_List obj = new frm_View_All_Stock_List();
            obj.Show();
            this.Hide();
        }
    }
}

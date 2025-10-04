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
    public partial class frm_Customer_MainForm : Form
    {
        public frm_Customer_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Add_New_Customer_Click(object sender, EventArgs e)
        {
            frm_Add_Customer_Details obj = new frm_Add_Customer_Details();
            obj.Show();
            this.Hide();
        }

        private void btn_Update_Customer_Account_Click_1(object sender, EventArgs e)
        {
            frm_Update_Customer_Details obj = new frm_Update_Customer_Details();
            obj.Show();
            this.Hide();
        }
    }
}

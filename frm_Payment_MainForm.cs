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
    public partial class frm_Payment_MainForm : Form
    {
        public frm_Payment_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Member_Payment_Click(object sender, EventArgs e)
        {
            frm_Member_Payment obj = new frm_Member_Payment();
            obj.Show();
            this.Hide();
        }

        private void btn_Customer_Payment_Click_1(object sender, EventArgs e)
        {
            frm_Customer_Payment obj = new frm_Customer_Payment();
            obj.Show();
            this.Hide();
        }

        private void btn_Regular_Customer_Payment_Click_1(object sender, EventArgs e)
        {
            frm_Regular_Customer_Payment obj = new frm_Regular_Customer_Payment();
            obj.Show();
            this.Hide();
        }
    }
}

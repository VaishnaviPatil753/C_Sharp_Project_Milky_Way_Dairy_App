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
    public partial class frm_User_MainForm : Form
    {
        public frm_User_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Add_New_Account_Click(object sender, EventArgs e)
        {
            frm_Add_New_Account obj = new frm_Add_New_Account();
            obj.Show();
            this.Hide();
        }

        private void btn_Update_User_Account_Click(object sender, EventArgs e)
        {
            frm_Update_User_Account obj = new frm_Update_User_Account();
            obj.Show();
            this.Hide();
        }
    }
}

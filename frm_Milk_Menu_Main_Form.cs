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
    public partial class frm_Milk_Menu_Main_Form : Form
    {
        public frm_Milk_Menu_Main_Form()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Milk_Collection_Click_1(object sender, EventArgs e)
        {
            frm_Milk_Collection obj = new frm_Milk_Collection();
            obj.Show();
            this.Hide();
        }

        private void btn_R_Customer_Milk_Sales_Click_1(object sender, EventArgs e)
        {
            frm_Regular_Customer_Milk_Sales obj = new frm_Regular_Customer_Milk_Sales();
            obj.Show();
            this.Hide();
        }
    }
}

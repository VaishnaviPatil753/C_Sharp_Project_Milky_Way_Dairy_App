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
    public partial class frm_Setting_MainForm : Form
    {
        public frm_Setting_MainForm()
        {
            InitializeComponent();
        }

        private void btn_Back_Click_1(object sender, EventArgs e)
        {
            frm_Main_Form obj = new frm_Main_Form();
            obj.Show();
            this.Hide();
        }

        private void btn_Fat_Setting_Click(object sender, EventArgs e)
        {
            frm_Set_Fat_Rate_Change obj = new frm_Set_Fat_Rate_Change();
            obj.Show();
            this.Hide();
        }

        private void btn_Set_Litter_Rate_Click_1(object sender, EventArgs e)
        {
            frm_Set_Litter_Rate obj = new frm_Set_Litter_Rate();
            obj.Show();
            this.Hide();
        }
    }
}

namespace Milky_Way_Dairy_App.Report.Crystal_Report_Form
{
    partial class frm_Customer_Payment_Report
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.crv_Customer_Payment_Report = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crv_Customer_Payment_Report
            // 
            this.crv_Customer_Payment_Report.ActiveViewIndex = -1;
            this.crv_Customer_Payment_Report.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Customer_Payment_Report.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Customer_Payment_Report.DisplayStatusBar = false;
            this.crv_Customer_Payment_Report.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crv_Customer_Payment_Report.Location = new System.Drawing.Point(0, 0);
            this.crv_Customer_Payment_Report.Name = "crv_Customer_Payment_Report";
            this.crv_Customer_Payment_Report.Size = new System.Drawing.Size(1211, 745);
            this.crv_Customer_Payment_Report.TabIndex = 0;
            this.crv_Customer_Payment_Report.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // frm_Customer_Payment_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.crv_Customer_Payment_Report);
            this.Name = "frm_Customer_Payment_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Payment Report";
            this.Load += new System.EventHandler(this.frm_Customer_Payment_Report_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Customer_Payment_Report;
    }
}
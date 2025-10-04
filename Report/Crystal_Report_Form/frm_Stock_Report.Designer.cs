namespace Milky_Way_Dairy_App.Report.Crystal_Report_Form
{
    partial class frm_Stock_Report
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
            this.crv_Stock_Report = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Milk_Stock_Report = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // crv_Stock_Report
            // 
            this.crv_Stock_Report.ActiveViewIndex = -1;
            this.crv_Stock_Report.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Stock_Report.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Stock_Report.DisplayStatusBar = false;
            this.crv_Stock_Report.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Stock_Report.Location = new System.Drawing.Point(0, 114);
            this.crv_Stock_Report.Name = "crv_Stock_Report";
            this.crv_Stock_Report.Size = new System.Drawing.Size(1211, 631);
            this.crv_Stock_Report.TabIndex = 0;
            this.crv_Stock_Report.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 27;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Milk_Stock_Report
            // 
            this.lbl_Milk_Stock_Report.AutoSize = true;
            this.lbl_Milk_Stock_Report.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Milk_Stock_Report.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_Milk_Stock_Report.ForeColor = System.Drawing.Color.Black;
            this.lbl_Milk_Stock_Report.Location = new System.Drawing.Point(375, 21);
            this.lbl_Milk_Stock_Report.Name = "lbl_Milk_Stock_Report";
            this.lbl_Milk_Stock_Report.Size = new System.Drawing.Size(469, 68);
            this.lbl_Milk_Stock_Report.TabIndex = 28;
            this.lbl_Milk_Stock_Report.Text = "Milk Stock Report";
            // 
            // frm_Stock_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.lbl_Milk_Stock_Report);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.crv_Stock_Report);
            this.Name = "frm_Stock_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock Report";
            this.Load += new System.EventHandler(this.frm_Stock_Report_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Stock_Report;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Label lbl_Milk_Stock_Report;
    }
}
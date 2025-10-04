namespace Milky_Way_Dairy_App.Report.Crystal_Report_Form
{
    partial class frm_Expense_Datewise_Report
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
            this.crv_Expense_Datewise = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.dtp_SDate = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.dtp_EDate = new System.Windows.Forms.DateTimePicker();
            this.btn_Search = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // crv_Expense_Datewise
            // 
            this.crv_Expense_Datewise.ActiveViewIndex = -1;
            this.crv_Expense_Datewise.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Expense_Datewise.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Expense_Datewise.DisplayStatusBar = false;
            this.crv_Expense_Datewise.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Expense_Datewise.Location = new System.Drawing.Point(0, 137);
            this.crv_Expense_Datewise.Name = "crv_Expense_Datewise";
            this.crv_Expense_Datewise.Size = new System.Drawing.Size(1211, 608);
            this.crv_Expense_Datewise.TabIndex = 0;
            this.crv_Expense_Datewise.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // dtp_SDate
            // 
            this.dtp_SDate.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_SDate.Location = new System.Drawing.Point(286, 43);
            this.dtp_SDate.Name = "dtp_SDate";
            this.dtp_SDate.Size = new System.Drawing.Size(300, 47);
            this.dtp_SDate.TabIndex = 58;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(171, 50);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(89, 37);
            this.lbl_Date.TabIndex = 59;
            this.lbl_Date.Text = "Date :";
            // 
            // dtp_EDate
            // 
            this.dtp_EDate.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_EDate.Location = new System.Drawing.Point(625, 43);
            this.dtp_EDate.Name = "dtp_EDate";
            this.dtp_EDate.Size = new System.Drawing.Size(306, 47);
            this.dtp_EDate.TabIndex = 60;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Search.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_Search.Location = new System.Drawing.Point(1013, 45);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(118, 47);
            this.btn_Search.TabIndex = 61;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(134, 60);
            this.btn_Back.TabIndex = 62;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // frm_Expense_Datewise_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.dtp_EDate);
            this.Controls.Add(this.dtp_SDate);
            this.Controls.Add(this.lbl_Date);
            this.Controls.Add(this.crv_Expense_Datewise);
            this.Name = "frm_Expense_Datewise_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expense Datewise Report";
            this.Load += new System.EventHandler(this.frm_Expense_Datewise_Report_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Expense_Datewise;
        private System.Windows.Forms.DateTimePicker dtp_SDate;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.DateTimePicker dtp_EDate;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Button btn_Back;
    }
}
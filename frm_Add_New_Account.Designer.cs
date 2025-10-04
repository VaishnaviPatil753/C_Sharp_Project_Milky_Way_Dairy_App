namespace Milky_Way_Dairy_App
{
    partial class frm_Add_New_Account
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
            this.gb_Add_New_Account = new System.Windows.Forms.GroupBox();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.cmb_Cattle = new System.Windows.Forms.ComboBox();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Cattle = new System.Windows.Forms.Label();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Member_Name = new System.Windows.Forms.TextBox();
            this.tb_Member_ID = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Member_Name = new System.Windows.Forms.Label();
            this.lbl_Member_ID = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Add_Bank_Account = new System.Windows.Forms.GroupBox();
            this.tb_PAN_No = new System.Windows.Forms.TextBox();
            this.lbl_PAN_No = new System.Windows.Forms.Label();
            this.tb_IFSC_Code = new System.Windows.Forms.TextBox();
            this.tb_Aadhar_No = new System.Windows.Forms.TextBox();
            this.tb_Bank_Account_No = new System.Windows.Forms.TextBox();
            this.lbl_IFSC_Code = new System.Windows.Forms.Label();
            this.lbl_Aadhar_No = new System.Windows.Forms.Label();
            this.lbl_Bank_Account_No = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Add_New_Account = new System.Windows.Forms.Label();
            this.gb_Add_New_Account.SuspendLayout();
            this.gb_Add_Bank_Account.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Add_New_Account
            // 
            this.gb_Add_New_Account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Add_New_Account.Controls.Add(this.dtp_Date);
            this.gb_Add_New_Account.Controls.Add(this.cmb_Cattle);
            this.gb_Add_New_Account.Controls.Add(this.lbl_Date);
            this.gb_Add_New_Account.Controls.Add(this.lbl_Cattle);
            this.gb_Add_New_Account.Controls.Add(this.tb_Mobile_No);
            this.gb_Add_New_Account.Controls.Add(this.tb_Member_Name);
            this.gb_Add_New_Account.Controls.Add(this.tb_Member_ID);
            this.gb_Add_New_Account.Controls.Add(this.lbl_Mobile_No);
            this.gb_Add_New_Account.Controls.Add(this.lbl_Member_Name);
            this.gb_Add_New_Account.Controls.Add(this.lbl_Member_ID);
            this.gb_Add_New_Account.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_New_Account.Location = new System.Drawing.Point(13, 123);
            this.gb_Add_New_Account.Name = "gb_Add_New_Account";
            this.gb_Add_New_Account.Size = new System.Drawing.Size(1186, 256);
            this.gb_Add_New_Account.TabIndex = 1;
            this.gb_Add_New_Account.TabStop = false;
            this.gb_Add_New_Account.Text = "Add New Account";
            // 
            // dtp_Date
            // 
            this.dtp_Date.Enabled = false;
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(813, 37);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(355, 44);
            this.dtp_Date.TabIndex = 4;
            // 
            // cmb_Cattle
            // 
            this.cmb_Cattle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Cattle.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Cattle.FormattingEnabled = true;
            this.cmb_Cattle.Items.AddRange(new object[] {
            "Cow",
            "Buffello"});
            this.cmb_Cattle.Location = new System.Drawing.Point(810, 119);
            this.cmb_Cattle.MaxLength = 10;
            this.cmb_Cattle.Name = "cmb_Cattle";
            this.cmb_Cattle.Size = new System.Drawing.Size(358, 45);
            this.cmb_Cattle.TabIndex = 5;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(683, 36);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(89, 37);
            this.lbl_Date.TabIndex = 16;
            this.lbl_Date.Text = "Date :";
            // 
            // lbl_Cattle
            // 
            this.lbl_Cattle.AutoSize = true;
            this.lbl_Cattle.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle.Location = new System.Drawing.Point(683, 122);
            this.lbl_Cattle.Name = "lbl_Cattle";
            this.lbl_Cattle.Size = new System.Drawing.Size(103, 37);
            this.lbl_Cattle.TabIndex = 15;
            this.lbl_Cattle.Text = "Cattle :";
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(247, 199);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(371, 44);
            this.tb_Mobile_No.TabIndex = 3;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Member_Name
            // 
            this.tb_Member_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_Name.Location = new System.Drawing.Point(251, 119);
            this.tb_Member_Name.MaxLength = 50;
            this.tb_Member_Name.Name = "tb_Member_Name";
            this.tb_Member_Name.Size = new System.Drawing.Size(367, 44);
            this.tb_Member_Name.TabIndex = 2;
            this.tb_Member_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // tb_Member_ID
            // 
            this.tb_Member_ID.Enabled = false;
            this.tb_Member_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_ID.Location = new System.Drawing.Point(251, 36);
            this.tb_Member_ID.MaxLength = 10;
            this.tb_Member_ID.Name = "tb_Member_ID";
            this.tb_Member_ID.Size = new System.Drawing.Size(367, 44);
            this.tb_Member_ID.TabIndex = 1;
            this.tb_Member_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.AutoSize = true;
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.Location = new System.Drawing.Point(31, 203);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(169, 37);
            this.lbl_Mobile_No.TabIndex = 9;
            this.lbl_Mobile_No.Text = "Mobile No. :";
            // 
            // lbl_Member_Name
            // 
            this.lbl_Member_Name.AutoSize = true;
            this.lbl_Member_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_Name.Location = new System.Drawing.Point(29, 122);
            this.lbl_Member_Name.Name = "lbl_Member_Name";
            this.lbl_Member_Name.Size = new System.Drawing.Size(217, 37);
            this.lbl_Member_Name.TabIndex = 10;
            this.lbl_Member_Name.Text = "Member Name :";
            // 
            // lbl_Member_ID
            // 
            this.lbl_Member_ID.AutoSize = true;
            this.lbl_Member_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_ID.Location = new System.Drawing.Point(29, 36);
            this.lbl_Member_ID.Name = "lbl_Member_ID";
            this.lbl_Member_ID.Size = new System.Drawing.Size(171, 37);
            this.lbl_Member_ID.TabIndex = 11;
            this.lbl_Member_ID.Text = "Member ID :";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Save.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.Location = new System.Drawing.Point(505, 257);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(136, 63);
            this.btn_Save.TabIndex = 10;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // gb_Add_Bank_Account
            // 
            this.gb_Add_Bank_Account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Add_Bank_Account.Controls.Add(this.tb_PAN_No);
            this.gb_Add_Bank_Account.Controls.Add(this.lbl_PAN_No);
            this.gb_Add_Bank_Account.Controls.Add(this.tb_IFSC_Code);
            this.gb_Add_Bank_Account.Controls.Add(this.tb_Aadhar_No);
            this.gb_Add_Bank_Account.Controls.Add(this.tb_Bank_Account_No);
            this.gb_Add_Bank_Account.Controls.Add(this.lbl_IFSC_Code);
            this.gb_Add_Bank_Account.Controls.Add(this.lbl_Aadhar_No);
            this.gb_Add_Bank_Account.Controls.Add(this.lbl_Bank_Account_No);
            this.gb_Add_Bank_Account.Controls.Add(this.btn_Save);
            this.gb_Add_Bank_Account.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_Bank_Account.Location = new System.Drawing.Point(13, 386);
            this.gb_Add_Bank_Account.Name = "gb_Add_Bank_Account";
            this.gb_Add_Bank_Account.Size = new System.Drawing.Size(1186, 347);
            this.gb_Add_Bank_Account.TabIndex = 2;
            this.gb_Add_Bank_Account.TabStop = false;
            this.gb_Add_Bank_Account.Text = "Add Bank Account";
            // 
            // tb_PAN_No
            // 
            this.tb_PAN_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_PAN_No.Location = new System.Drawing.Point(813, 164);
            this.tb_PAN_No.MaxLength = 10;
            this.tb_PAN_No.Name = "tb_PAN_No";
            this.tb_PAN_No.Size = new System.Drawing.Size(355, 44);
            this.tb_PAN_No.TabIndex = 9;
            // 
            // lbl_PAN_No
            // 
            this.lbl_PAN_No.AutoSize = true;
            this.lbl_PAN_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PAN_No.Location = new System.Drawing.Point(659, 167);
            this.lbl_PAN_No.Name = "lbl_PAN_No";
            this.lbl_PAN_No.Size = new System.Drawing.Size(117, 37);
            this.lbl_PAN_No.TabIndex = 30;
            this.lbl_PAN_No.Text = "PAN No.";
            // 
            // tb_IFSC_Code
            // 
            this.tb_IFSC_Code.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_IFSC_Code.Location = new System.Drawing.Point(813, 58);
            this.tb_IFSC_Code.MaxLength = 11;
            this.tb_IFSC_Code.Name = "tb_IFSC_Code";
            this.tb_IFSC_Code.Size = new System.Drawing.Size(355, 44);
            this.tb_IFSC_Code.TabIndex = 8;
            // 
            // tb_Aadhar_No
            // 
            this.tb_Aadhar_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Aadhar_No.Location = new System.Drawing.Point(263, 61);
            this.tb_Aadhar_No.MaxLength = 12;
            this.tb_Aadhar_No.Name = "tb_Aadhar_No";
            this.tb_Aadhar_No.Size = new System.Drawing.Size(355, 44);
            this.tb_Aadhar_No.TabIndex = 6;
            // 
            // tb_Bank_Account_No
            // 
            this.tb_Bank_Account_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Bank_Account_No.Location = new System.Drawing.Point(263, 170);
            this.tb_Bank_Account_No.MaxLength = 11;
            this.tb_Bank_Account_No.Name = "tb_Bank_Account_No";
            this.tb_Bank_Account_No.Size = new System.Drawing.Size(355, 44);
            this.tb_Bank_Account_No.TabIndex = 7;
            // 
            // lbl_IFSC_Code
            // 
            this.lbl_IFSC_Code.AutoSize = true;
            this.lbl_IFSC_Code.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IFSC_Code.Location = new System.Drawing.Point(659, 64);
            this.lbl_IFSC_Code.Name = "lbl_IFSC_Code";
            this.lbl_IFSC_Code.Size = new System.Drawing.Size(139, 37);
            this.lbl_IFSC_Code.TabIndex = 24;
            this.lbl_IFSC_Code.Text = "IFSC Code";
            // 
            // lbl_Aadhar_No
            // 
            this.lbl_Aadhar_No.AutoSize = true;
            this.lbl_Aadhar_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Aadhar_No.Location = new System.Drawing.Point(16, 61);
            this.lbl_Aadhar_No.Name = "lbl_Aadhar_No";
            this.lbl_Aadhar_No.Size = new System.Drawing.Size(154, 37);
            this.lbl_Aadhar_No.TabIndex = 26;
            this.lbl_Aadhar_No.Text = "Aadhar No.";
            // 
            // lbl_Bank_Account_No
            // 
            this.lbl_Bank_Account_No.AutoSize = true;
            this.lbl_Bank_Account_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bank_Account_No.Location = new System.Drawing.Point(16, 167);
            this.lbl_Bank_Account_No.Name = "lbl_Bank_Account_No";
            this.lbl_Bank_Account_No.Size = new System.Drawing.Size(235, 37);
            this.lbl_Bank_Account_No.TabIndex = 25;
            this.lbl_Bank_Account_No.Text = "Bank Account No.";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Add_New_Account);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1186, 104);
            this.panel1.TabIndex = 3;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(3, 17);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 17;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Add_New_Account
            // 
            this.lbl_Add_New_Account.AutoSize = true;
            this.lbl_Add_New_Account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Add_New_Account.Font = new System.Drawing.Font("Cambria", 34.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Add_New_Account.ForeColor = System.Drawing.Color.Black;
            this.lbl_Add_New_Account.Location = new System.Drawing.Point(317, 17);
            this.lbl_Add_New_Account.Name = "lbl_Add_New_Account";
            this.lbl_Add_New_Account.Size = new System.Drawing.Size(555, 68);
            this.lbl_Add_New_Account.TabIndex = 1;
            this.lbl_Add_New_Account.Text = "ADD NEW ACCOUNT ";
            // 
            // frm_Add_New_Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Add_Bank_Account);
            this.Controls.Add(this.gb_Add_New_Account);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_New_Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Account";
            this.Load += new System.EventHandler(this.frm_Add_New_Account_Load);
            this.gb_Add_New_Account.ResumeLayout(false);
            this.gb_Add_New_Account.PerformLayout();
            this.gb_Add_Bank_Account.ResumeLayout(false);
            this.gb_Add_Bank_Account.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Add_New_Account;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.ComboBox cmb_Cattle;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_Cattle;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Member_Name;
        private System.Windows.Forms.TextBox tb_Member_ID;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Member_Name;
        private System.Windows.Forms.Label lbl_Member_ID;
        private System.Windows.Forms.GroupBox gb_Add_Bank_Account;
        private System.Windows.Forms.TextBox tb_PAN_No;
        private System.Windows.Forms.Label lbl_PAN_No;
        private System.Windows.Forms.TextBox tb_IFSC_Code;
        private System.Windows.Forms.TextBox tb_Aadhar_No;
        private System.Windows.Forms.TextBox tb_Bank_Account_No;
        private System.Windows.Forms.Label lbl_IFSC_Code;
        private System.Windows.Forms.Label lbl_Aadhar_No;
        private System.Windows.Forms.Label lbl_Bank_Account_No;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Add_New_Account;
        private System.Windows.Forms.Button btn_Back;
    }
}
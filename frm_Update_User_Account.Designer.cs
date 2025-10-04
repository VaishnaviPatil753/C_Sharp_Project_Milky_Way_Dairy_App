namespace Milky_Way_Dairy_App
{
    partial class frm_Update_User_Account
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
            this.gb_Update_Account = new System.Windows.Forms.GroupBox();
            this.btn_Update = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.cmb_Cattle = new System.Windows.Forms.ComboBox();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Cattle = new System.Windows.Forms.Label();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Name = new System.Windows.Forms.TextBox();
            this.tb_Member_ID = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.lbl_Member_ID = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Update_User_Account = new System.Windows.Forms.Label();
            this.gb_Update_Account.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Update_Account
            // 
            this.gb_Update_Account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Update_Account.Controls.Add(this.btn_Update);
            this.gb_Update_Account.Controls.Add(this.btn_Search);
            this.gb_Update_Account.Controls.Add(this.dtp_Date);
            this.gb_Update_Account.Controls.Add(this.cmb_Cattle);
            this.gb_Update_Account.Controls.Add(this.lbl_Date);
            this.gb_Update_Account.Controls.Add(this.lbl_Cattle);
            this.gb_Update_Account.Controls.Add(this.tb_Mobile_No);
            this.gb_Update_Account.Controls.Add(this.tb_Name);
            this.gb_Update_Account.Controls.Add(this.tb_Member_ID);
            this.gb_Update_Account.Controls.Add(this.lbl_Mobile_No);
            this.gb_Update_Account.Controls.Add(this.lbl_Name);
            this.gb_Update_Account.Controls.Add(this.lbl_Member_ID);
            this.gb_Update_Account.Location = new System.Drawing.Point(12, 114);
            this.gb_Update_Account.Name = "gb_Update_Account";
            this.gb_Update_Account.Size = new System.Drawing.Size(1187, 619);
            this.gb_Update_Account.TabIndex = 2;
            this.gb_Update_Account.TabStop = false;
            this.gb_Update_Account.Text = "Update Account";
            // 
            // btn_Update
            // 
            this.btn_Update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Update.Font = new System.Drawing.Font("Cambria", 24F);
            this.btn_Update.Location = new System.Drawing.Point(497, 530);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(168, 63);
            this.btn_Update.TabIndex = 7;
            this.btn_Update.Text = "Update";
            this.btn_Update.UseVisualStyleBackColor = false;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Search.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_Search.Location = new System.Drawing.Point(843, 41);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(141, 49);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // dtp_Date
            // 
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(458, 331);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(332, 48);
            this.dtp_Date.TabIndex = 5;
            // 
            // cmb_Cattle
            // 
            this.cmb_Cattle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Cattle.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Cattle.FormattingEnabled = true;
            this.cmb_Cattle.Items.AddRange(new object[] {
            "Cow",
            "Buffello"});
            this.cmb_Cattle.Location = new System.Drawing.Point(458, 421);
            this.cmb_Cattle.Name = "cmb_Cattle";
            this.cmb_Cattle.Size = new System.Drawing.Size(332, 48);
            this.cmb_Cattle.TabIndex = 6;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(272, 331);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(83, 41);
            this.lbl_Date.TabIndex = 26;
            this.lbl_Date.Text = "Date";
            // 
            // lbl_Cattle
            // 
            this.lbl_Cattle.AutoSize = true;
            this.lbl_Cattle.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle.Location = new System.Drawing.Point(272, 421);
            this.lbl_Cattle.Name = "lbl_Cattle";
            this.lbl_Cattle.Size = new System.Drawing.Size(99, 41);
            this.lbl_Cattle.TabIndex = 25;
            this.lbl_Cattle.Text = "Cattle";
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(458, 227);
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(332, 48);
            this.tb_Mobile_No.TabIndex = 4;
            // 
            // tb_Name
            // 
            this.tb_Name.Enabled = false;
            this.tb_Name.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Name.Location = new System.Drawing.Point(458, 141);
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(332, 48);
            this.tb_Name.TabIndex = 3;
            this.tb_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // tb_Member_ID
            // 
            this.tb_Member_ID.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_ID.Location = new System.Drawing.Point(458, 41);
            this.tb_Member_ID.Name = "tb_Member_ID";
            this.tb_Member_ID.Size = new System.Drawing.Size(332, 48);
            this.tb_Member_ID.TabIndex = 1;
            this.tb_Member_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.AutoSize = true;
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.Location = new System.Drawing.Point(272, 227);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(173, 41);
            this.lbl_Mobile_No.TabIndex = 19;
            this.lbl_Mobile_No.Text = "Mobile No.";
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Name.Location = new System.Drawing.Point(272, 141);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(100, 41);
            this.lbl_Name.TabIndex = 20;
            this.lbl_Name.Text = "Name";
            // 
            // lbl_Member_ID
            // 
            this.lbl_Member_ID.AutoSize = true;
            this.lbl_Member_ID.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_ID.Location = new System.Drawing.Point(269, 44);
            this.lbl_Member_ID.Name = "lbl_Member_ID";
            this.lbl_Member_ID.Size = new System.Drawing.Size(176, 41);
            this.lbl_Member_ID.TabIndex = 21;
            this.lbl_Member_ID.Text = "Member ID";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Update_User_Account);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1186, 95);
            this.panel1.TabIndex = 4;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(13, 13);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 18;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Update_User_Account
            // 
            this.lbl_Update_User_Account.AutoSize = true;
            this.lbl_Update_User_Account.Font = new System.Drawing.Font("Cambria", 34.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Update_User_Account.ForeColor = System.Drawing.Color.Black;
            this.lbl_Update_User_Account.Location = new System.Drawing.Point(263, 13);
            this.lbl_Update_User_Account.Name = "lbl_Update_User_Account";
            this.lbl_Update_User_Account.Size = new System.Drawing.Size(661, 68);
            this.lbl_Update_User_Account.TabIndex = 2;
            this.lbl_Update_User_Account.Text = "UPDATE USER ACCOUNT ";
            // 
            // frm_Update_User_Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Update_Account);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Update_User_Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update User Account";
            this.gb_Update_Account.ResumeLayout(false);
            this.gb_Update_Account.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Update_Account;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.ComboBox cmb_Cattle;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_Cattle;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Name;
        private System.Windows.Forms.TextBox tb_Member_ID;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Label lbl_Member_ID;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Update_User_Account;
        private System.Windows.Forms.Button btn_Back;
    }
}
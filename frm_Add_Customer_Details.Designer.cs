namespace Milky_Way_Dairy_App
{
    partial class frm_Add_Customer_Details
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
            this.gb_Add_Customer_Details = new System.Windows.Forms.GroupBox();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Customer_Name = new System.Windows.Forms.TextBox();
            this.lbl_Customer_Name = new System.Windows.Forms.Label();
            this.tb_R_Customer_ID = new System.Windows.Forms.TextBox();
            this.lbl_R_Customer_ID = new System.Windows.Forms.Label();
            this.gb_Add_Bank_Details = new System.Windows.Forms.GroupBox();
            this.tb_PAN_No = new System.Windows.Forms.TextBox();
            this.lbl_PAN_No = new System.Windows.Forms.Label();
            this.tb_IFSC_Code = new System.Windows.Forms.TextBox();
            this.tb_Aadhar_No = new System.Windows.Forms.TextBox();
            this.tb_Bank_Account_No = new System.Windows.Forms.TextBox();
            this.lbl_IFSC_Code = new System.Windows.Forms.Label();
            this.lbl_Aadhar_No = new System.Windows.Forms.Label();
            this.lbl_Bank_Account_No = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Add_Customer_Details = new System.Windows.Forms.Label();
            this.gb_Add_Customer_Details.SuspendLayout();
            this.gb_Add_Bank_Details.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Add_Customer_Details
            // 
            this.gb_Add_Customer_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Add_Customer_Details.Controls.Add(this.tb_Mobile_No);
            this.gb_Add_Customer_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_Add_Customer_Details.Controls.Add(this.dtp_Date);
            this.gb_Add_Customer_Details.Controls.Add(this.lbl_Date);
            this.gb_Add_Customer_Details.Controls.Add(this.tb_Customer_Name);
            this.gb_Add_Customer_Details.Controls.Add(this.lbl_Customer_Name);
            this.gb_Add_Customer_Details.Controls.Add(this.tb_R_Customer_ID);
            this.gb_Add_Customer_Details.Controls.Add(this.lbl_R_Customer_ID);
            this.gb_Add_Customer_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_Customer_Details.Location = new System.Drawing.Point(13, 112);
            this.gb_Add_Customer_Details.Name = "gb_Add_Customer_Details";
            this.gb_Add_Customer_Details.Size = new System.Drawing.Size(1186, 290);
            this.gb_Add_Customer_Details.TabIndex = 2;
            this.gb_Add_Customer_Details.TabStop = false;
            this.gb_Add_Customer_Details.Text = "Add Customer Details";
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(828, 171);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(339, 44);
            this.tb_Mobile_No.TabIndex = 50;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.AutoSize = true;
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.Location = new System.Drawing.Point(658, 174);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(154, 37);
            this.lbl_Mobile_No.TabIndex = 51;
            this.lbl_Mobile_No.Text = "Mobile No.";
            // 
            // dtp_Date
            // 
            this.dtp_Date.Enabled = false;
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(828, 64);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(339, 47);
            this.dtp_Date.TabIndex = 48;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(658, 70);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(89, 37);
            this.lbl_Date.TabIndex = 49;
            this.lbl_Date.Text = "Date :";
            // 
            // tb_Customer_Name
            // 
            this.tb_Customer_Name.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Customer_Name.Location = new System.Drawing.Point(262, 168);
            this.tb_Customer_Name.MaxLength = 50;
            this.tb_Customer_Name.Name = "tb_Customer_Name";
            this.tb_Customer_Name.Size = new System.Drawing.Size(373, 47);
            this.tb_Customer_Name.TabIndex = 45;
            this.tb_Customer_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // lbl_Customer_Name
            // 
            this.lbl_Customer_Name.AutoSize = true;
            this.lbl_Customer_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_Name.Location = new System.Drawing.Point(6, 171);
            this.lbl_Customer_Name.Name = "lbl_Customer_Name";
            this.lbl_Customer_Name.Size = new System.Drawing.Size(230, 37);
            this.lbl_Customer_Name.TabIndex = 47;
            this.lbl_Customer_Name.Text = "Customer Name :";
            // 
            // tb_R_Customer_ID
            // 
            this.tb_R_Customer_ID.Enabled = false;
            this.tb_R_Customer_ID.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_R_Customer_ID.Location = new System.Drawing.Point(262, 64);
            this.tb_R_Customer_ID.MaxLength = 10;
            this.tb_R_Customer_ID.Name = "tb_R_Customer_ID";
            this.tb_R_Customer_ID.Size = new System.Drawing.Size(373, 47);
            this.tb_R_Customer_ID.TabIndex = 44;
            this.tb_R_Customer_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_R_Customer_ID
            // 
            this.lbl_R_Customer_ID.AutoSize = true;
            this.lbl_R_Customer_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_R_Customer_ID.Location = new System.Drawing.Point(6, 70);
            this.lbl_R_Customer_ID.Name = "lbl_R_Customer_ID";
            this.lbl_R_Customer_ID.Size = new System.Drawing.Size(184, 37);
            this.lbl_R_Customer_ID.TabIndex = 46;
            this.lbl_R_Customer_ID.Text = "Customer ID :";
            // 
            // gb_Add_Bank_Details
            // 
            this.gb_Add_Bank_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Add_Bank_Details.Controls.Add(this.tb_PAN_No);
            this.gb_Add_Bank_Details.Controls.Add(this.lbl_PAN_No);
            this.gb_Add_Bank_Details.Controls.Add(this.tb_IFSC_Code);
            this.gb_Add_Bank_Details.Controls.Add(this.tb_Aadhar_No);
            this.gb_Add_Bank_Details.Controls.Add(this.tb_Bank_Account_No);
            this.gb_Add_Bank_Details.Controls.Add(this.lbl_IFSC_Code);
            this.gb_Add_Bank_Details.Controls.Add(this.lbl_Aadhar_No);
            this.gb_Add_Bank_Details.Controls.Add(this.lbl_Bank_Account_No);
            this.gb_Add_Bank_Details.Controls.Add(this.btn_Save);
            this.gb_Add_Bank_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_Bank_Details.Location = new System.Drawing.Point(13, 408);
            this.gb_Add_Bank_Details.Name = "gb_Add_Bank_Details";
            this.gb_Add_Bank_Details.Size = new System.Drawing.Size(1186, 325);
            this.gb_Add_Bank_Details.TabIndex = 3;
            this.gb_Add_Bank_Details.TabStop = false;
            this.gb_Add_Bank_Details.Text = "Add Bank Details";
            // 
            // tb_PAN_No
            // 
            this.tb_PAN_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_PAN_No.Location = new System.Drawing.Point(812, 163);
            this.tb_PAN_No.MaxLength = 10;
            this.tb_PAN_No.Name = "tb_PAN_No";
            this.tb_PAN_No.Size = new System.Drawing.Size(355, 44);
            this.tb_PAN_No.TabIndex = 34;
            // 
            // lbl_PAN_No
            // 
            this.lbl_PAN_No.AutoSize = true;
            this.lbl_PAN_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PAN_No.Location = new System.Drawing.Point(658, 166);
            this.lbl_PAN_No.Name = "lbl_PAN_No";
            this.lbl_PAN_No.Size = new System.Drawing.Size(117, 37);
            this.lbl_PAN_No.TabIndex = 39;
            this.lbl_PAN_No.Text = "PAN No.";
            // 
            // tb_IFSC_Code
            // 
            this.tb_IFSC_Code.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_IFSC_Code.Location = new System.Drawing.Point(812, 57);
            this.tb_IFSC_Code.MaxLength = 11;
            this.tb_IFSC_Code.Name = "tb_IFSC_Code";
            this.tb_IFSC_Code.Size = new System.Drawing.Size(355, 44);
            this.tb_IFSC_Code.TabIndex = 33;
            // 
            // tb_Aadhar_No
            // 
            this.tb_Aadhar_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Aadhar_No.Location = new System.Drawing.Point(262, 60);
            this.tb_Aadhar_No.MaxLength = 12;
            this.tb_Aadhar_No.Name = "tb_Aadhar_No";
            this.tb_Aadhar_No.Size = new System.Drawing.Size(373, 44);
            this.tb_Aadhar_No.TabIndex = 31;
            // 
            // tb_Bank_Account_No
            // 
            this.tb_Bank_Account_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Bank_Account_No.Location = new System.Drawing.Point(262, 169);
            this.tb_Bank_Account_No.MaxLength = 11;
            this.tb_Bank_Account_No.Name = "tb_Bank_Account_No";
            this.tb_Bank_Account_No.Size = new System.Drawing.Size(373, 44);
            this.tb_Bank_Account_No.TabIndex = 32;
            // 
            // lbl_IFSC_Code
            // 
            this.lbl_IFSC_Code.AutoSize = true;
            this.lbl_IFSC_Code.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IFSC_Code.Location = new System.Drawing.Point(658, 63);
            this.lbl_IFSC_Code.Name = "lbl_IFSC_Code";
            this.lbl_IFSC_Code.Size = new System.Drawing.Size(139, 37);
            this.lbl_IFSC_Code.TabIndex = 36;
            this.lbl_IFSC_Code.Text = "IFSC Code";
            // 
            // lbl_Aadhar_No
            // 
            this.lbl_Aadhar_No.AutoSize = true;
            this.lbl_Aadhar_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Aadhar_No.Location = new System.Drawing.Point(15, 60);
            this.lbl_Aadhar_No.Name = "lbl_Aadhar_No";
            this.lbl_Aadhar_No.Size = new System.Drawing.Size(154, 37);
            this.lbl_Aadhar_No.TabIndex = 38;
            this.lbl_Aadhar_No.Text = "Aadhar No.";
            // 
            // lbl_Bank_Account_No
            // 
            this.lbl_Bank_Account_No.AutoSize = true;
            this.lbl_Bank_Account_No.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bank_Account_No.Location = new System.Drawing.Point(15, 166);
            this.lbl_Bank_Account_No.Name = "lbl_Bank_Account_No";
            this.lbl_Bank_Account_No.Size = new System.Drawing.Size(235, 37);
            this.lbl_Bank_Account_No.TabIndex = 37;
            this.lbl_Bank_Account_No.Text = "Bank Account No.";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Save.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.Location = new System.Drawing.Point(511, 245);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(136, 63);
            this.btn_Save.TabIndex = 35;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Add_Customer_Details);
            this.panel1.Location = new System.Drawing.Point(12, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1186, 93);
            this.panel1.TabIndex = 4;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(14, 11);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 52;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Add_Customer_Details
            // 
            this.lbl_Add_Customer_Details.AutoSize = true;
            this.lbl_Add_Customer_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Add_Customer_Details.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_Add_Customer_Details.ForeColor = System.Drawing.Color.Black;
            this.lbl_Add_Customer_Details.Location = new System.Drawing.Point(310, 11);
            this.lbl_Add_Customer_Details.Name = "lbl_Add_Customer_Details";
            this.lbl_Add_Customer_Details.Size = new System.Drawing.Size(566, 68);
            this.lbl_Add_Customer_Details.TabIndex = 2;
            this.lbl_Add_Customer_Details.Text = "Add Customer Details";
            // 
            // frm_Add_Customer_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1211, 735);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Add_Bank_Details);
            this.Controls.Add(this.gb_Add_Customer_Details);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Customer_Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Customer Details";
            this.Load += new System.EventHandler(this.frm_Add_Customer_Details_Load);
            this.gb_Add_Customer_Details.ResumeLayout(false);
            this.gb_Add_Customer_Details.PerformLayout();
            this.gb_Add_Bank_Details.ResumeLayout(false);
            this.gb_Add_Bank_Details.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Add_Customer_Details;
        private System.Windows.Forms.GroupBox gb_Add_Bank_Details;
        private System.Windows.Forms.TextBox tb_Customer_Name;
        private System.Windows.Forms.Label lbl_Customer_Name;
        private System.Windows.Forms.TextBox tb_R_Customer_ID;
        private System.Windows.Forms.Label lbl_R_Customer_ID;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.TextBox tb_PAN_No;
        private System.Windows.Forms.Label lbl_PAN_No;
        private System.Windows.Forms.TextBox tb_IFSC_Code;
        private System.Windows.Forms.TextBox tb_Aadhar_No;
        private System.Windows.Forms.TextBox tb_Bank_Account_No;
        private System.Windows.Forms.Label lbl_IFSC_Code;
        private System.Windows.Forms.Label lbl_Aadhar_No;
        private System.Windows.Forms.Label lbl_Bank_Account_No;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Add_Customer_Details;
        private System.Windows.Forms.Button btn_Back;
    }
}
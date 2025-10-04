namespace Milky_Way_Dairy_App
{
    partial class frm_Customer_Payment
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
            this.gb_Customer_Payment = new System.Windows.Forms.GroupBox();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Customer_Name = new System.Windows.Forms.TextBox();
            this.lbl_Customer_Name = new System.Windows.Forms.Label();
            this.tb_Customer_ID = new System.Windows.Forms.TextBox();
            this.lbl_Customer_ID = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Customer_Payment = new System.Windows.Forms.Label();
            this.gb_Payment_Details = new System.Windows.Forms.GroupBox();
            this.tb_Rate = new System.Windows.Forms.TextBox();
            this.tb_Litter = new System.Windows.Forms.TextBox();
            this.lbl_Rate = new System.Windows.Forms.Label();
            this.lbl_Litter = new System.Windows.Forms.Label();
            this.cmb_Cattle_Type = new System.Windows.Forms.ComboBox();
            this.lbl_Cattle_Type = new System.Windows.Forms.Label();
            this.btn_Confirm_Payment = new System.Windows.Forms.Button();
            this.cmb_Payment_Mode = new System.Windows.Forms.ComboBox();
            this.lbl_Payment_Mode = new System.Windows.Forms.Label();
            this.tb_Total_Amount = new System.Windows.Forms.TextBox();
            this.lbl_Total_Amount = new System.Windows.Forms.Label();
            this.gb_Customer_Payment.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gb_Payment_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Customer_Payment
            // 
            this.gb_Customer_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Customer_Payment.Controls.Add(this.dtp_Date);
            this.gb_Customer_Payment.Controls.Add(this.lbl_Date);
            this.gb_Customer_Payment.Controls.Add(this.tb_Customer_Name);
            this.gb_Customer_Payment.Controls.Add(this.lbl_Customer_Name);
            this.gb_Customer_Payment.Controls.Add(this.tb_Customer_ID);
            this.gb_Customer_Payment.Controls.Add(this.lbl_Customer_ID);
            this.gb_Customer_Payment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Customer_Payment.Location = new System.Drawing.Point(12, 117);
            this.gb_Customer_Payment.Name = "gb_Customer_Payment";
            this.gb_Customer_Payment.Size = new System.Drawing.Size(1187, 214);
            this.gb_Customer_Payment.TabIndex = 3;
            this.gb_Customer_Payment.TabStop = false;
            this.gb_Customer_Payment.Text = "Customer Payment";
            // 
            // dtp_Date
            // 
            this.dtp_Date.Enabled = false;
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(837, 46);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(339, 47);
            this.dtp_Date.TabIndex = 56;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(627, 46);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(89, 37);
            this.lbl_Date.TabIndex = 57;
            this.lbl_Date.Text = "Date :";
            // 
            // tb_Customer_Name
            // 
            this.tb_Customer_Name.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Customer_Name.Location = new System.Drawing.Point(255, 137);
            this.tb_Customer_Name.MaxLength = 50;
            this.tb_Customer_Name.Name = "tb_Customer_Name";
            this.tb_Customer_Name.Size = new System.Drawing.Size(344, 47);
            this.tb_Customer_Name.TabIndex = 2;
            this.tb_Customer_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // lbl_Customer_Name
            // 
            this.lbl_Customer_Name.AutoSize = true;
            this.lbl_Customer_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_Name.Location = new System.Drawing.Point(6, 140);
            this.lbl_Customer_Name.Name = "lbl_Customer_Name";
            this.lbl_Customer_Name.Size = new System.Drawing.Size(230, 37);
            this.lbl_Customer_Name.TabIndex = 55;
            this.lbl_Customer_Name.Text = "Customer Name :";
            // 
            // tb_Customer_ID
            // 
            this.tb_Customer_ID.Enabled = false;
            this.tb_Customer_ID.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Customer_ID.Location = new System.Drawing.Point(255, 46);
            this.tb_Customer_ID.MaxLength = 10;
            this.tb_Customer_ID.Name = "tb_Customer_ID";
            this.tb_Customer_ID.Size = new System.Drawing.Size(344, 47);
            this.tb_Customer_ID.TabIndex = 1;
            this.tb_Customer_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Customer_ID
            // 
            this.lbl_Customer_ID.AutoSize = true;
            this.lbl_Customer_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_ID.Location = new System.Drawing.Point(6, 46);
            this.lbl_Customer_ID.Name = "lbl_Customer_ID";
            this.lbl_Customer_ID.Size = new System.Drawing.Size(184, 37);
            this.lbl_Customer_ID.TabIndex = 54;
            this.lbl_Customer_ID.Text = "Customer ID :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Customer_Payment);
            this.panel1.Location = new System.Drawing.Point(12, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1187, 98);
            this.panel1.TabIndex = 4;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(13, 11);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 7;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Customer_Payment
            // 
            this.lbl_Customer_Payment.AutoSize = true;
            this.lbl_Customer_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Customer_Payment.Font = new System.Drawing.Font("Cambria", 34.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_Payment.ForeColor = System.Drawing.Color.Black;
            this.lbl_Customer_Payment.Location = new System.Drawing.Point(345, 11);
            this.lbl_Customer_Payment.Name = "lbl_Customer_Payment";
            this.lbl_Customer_Payment.Size = new System.Drawing.Size(498, 68);
            this.lbl_Customer_Payment.TabIndex = 3;
            this.lbl_Customer_Payment.Text = "Customer Payment";
            // 
            // gb_Payment_Details
            // 
            this.gb_Payment_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Payment_Details.Controls.Add(this.tb_Rate);
            this.gb_Payment_Details.Controls.Add(this.tb_Litter);
            this.gb_Payment_Details.Controls.Add(this.lbl_Rate);
            this.gb_Payment_Details.Controls.Add(this.lbl_Litter);
            this.gb_Payment_Details.Controls.Add(this.cmb_Cattle_Type);
            this.gb_Payment_Details.Controls.Add(this.lbl_Cattle_Type);
            this.gb_Payment_Details.Controls.Add(this.btn_Confirm_Payment);
            this.gb_Payment_Details.Controls.Add(this.cmb_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.tb_Total_Amount);
            this.gb_Payment_Details.Controls.Add(this.lbl_Total_Amount);
            this.gb_Payment_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Payment_Details.Location = new System.Drawing.Point(12, 338);
            this.gb_Payment_Details.Name = "gb_Payment_Details";
            this.gb_Payment_Details.Size = new System.Drawing.Size(1187, 395);
            this.gb_Payment_Details.TabIndex = 5;
            this.gb_Payment_Details.TabStop = false;
            this.gb_Payment_Details.Text = "Payment Details";
            // 
            // tb_Rate
            // 
            this.tb_Rate.Enabled = false;
            this.tb_Rate.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.tb_Rate.Location = new System.Drawing.Point(835, 129);
            this.tb_Rate.MaxLength = 10;
            this.tb_Rate.Name = "tb_Rate";
            this.tb_Rate.Size = new System.Drawing.Size(339, 47);
            this.tb_Rate.TabIndex = 82;
            // 
            // tb_Litter
            // 
            this.tb_Litter.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.tb_Litter.Location = new System.Drawing.Point(257, 125);
            this.tb_Litter.MaxLength = 10;
            this.tb_Litter.Name = "tb_Litter";
            this.tb_Litter.Size = new System.Drawing.Size(344, 47);
            this.tb_Litter.TabIndex = 4;
            this.tb_Litter.TextChanged += new System.EventHandler(this.tb_Litter_TextChanged);
            // 
            // lbl_Rate
            // 
            this.lbl_Rate.AutoSize = true;
            this.lbl_Rate.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Rate.Location = new System.Drawing.Point(627, 129);
            this.lbl_Rate.Name = "lbl_Rate";
            this.lbl_Rate.Size = new System.Drawing.Size(72, 37);
            this.lbl_Rate.TabIndex = 84;
            this.lbl_Rate.Text = "Rate";
            // 
            // lbl_Litter
            // 
            this.lbl_Litter.AutoSize = true;
            this.lbl_Litter.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Litter.Location = new System.Drawing.Point(6, 129);
            this.lbl_Litter.Name = "lbl_Litter";
            this.lbl_Litter.Size = new System.Drawing.Size(88, 37);
            this.lbl_Litter.TabIndex = 83;
            this.lbl_Litter.Text = "Litter ";
            // 
            // cmb_Cattle_Type
            // 
            this.cmb_Cattle_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Cattle_Type.FormattingEnabled = true;
            this.cmb_Cattle_Type.Items.AddRange(new object[] {
            "Cow",
            "Buffello"});
            this.cmb_Cattle_Type.Location = new System.Drawing.Point(553, 29);
            this.cmb_Cattle_Type.MaxLength = 10;
            this.cmb_Cattle_Type.Name = "cmb_Cattle_Type";
            this.cmb_Cattle_Type.Size = new System.Drawing.Size(346, 47);
            this.cmb_Cattle_Type.TabIndex = 3;
            this.cmb_Cattle_Type.SelectedIndexChanged += new System.EventHandler(this.cmb_Cattle_Type_SelectedIndexChanged);
            // 
            // lbl_Cattle_Type
            // 
            this.lbl_Cattle_Type.AutoSize = true;
            this.lbl_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle_Type.Location = new System.Drawing.Point(315, 29);
            this.lbl_Cattle_Type.Name = "lbl_Cattle_Type";
            this.lbl_Cattle_Type.Size = new System.Drawing.Size(173, 40);
            this.lbl_Cattle_Type.TabIndex = 80;
            this.lbl_Cattle_Type.Text = "Cattle Type ";
            // 
            // btn_Confirm_Payment
            // 
            this.btn_Confirm_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Confirm_Payment.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Confirm_Payment.Location = new System.Drawing.Point(402, 326);
            this.btn_Confirm_Payment.Name = "btn_Confirm_Payment";
            this.btn_Confirm_Payment.Size = new System.Drawing.Size(388, 63);
            this.btn_Confirm_Payment.TabIndex = 6;
            this.btn_Confirm_Payment.Text = "Confirm Payment";
            this.btn_Confirm_Payment.UseVisualStyleBackColor = false;
            this.btn_Confirm_Payment.Click += new System.EventHandler(this.btn_Confirm_Payment_Click);
            // 
            // cmb_Payment_Mode
            // 
            this.cmb_Payment_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Payment_Mode.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Payment_Mode.FormattingEnabled = true;
            this.cmb_Payment_Mode.Items.AddRange(new object[] {
            "Cash",
            "Online"});
            this.cmb_Payment_Mode.Location = new System.Drawing.Point(835, 234);
            this.cmb_Payment_Mode.MaxLength = 20;
            this.cmb_Payment_Mode.Name = "cmb_Payment_Mode";
            this.cmb_Payment_Mode.Size = new System.Drawing.Size(339, 45);
            this.cmb_Payment_Mode.TabIndex = 5;
            // 
            // lbl_Payment_Mode
            // 
            this.lbl_Payment_Mode.AutoSize = true;
            this.lbl_Payment_Mode.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Mode.Location = new System.Drawing.Point(627, 237);
            this.lbl_Payment_Mode.Name = "lbl_Payment_Mode";
            this.lbl_Payment_Mode.Size = new System.Drawing.Size(204, 37);
            this.lbl_Payment_Mode.TabIndex = 73;
            this.lbl_Payment_Mode.Text = "Payment Mode";
            // 
            // tb_Total_Amount
            // 
            this.tb_Total_Amount.Enabled = false;
            this.tb_Total_Amount.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total_Amount.Location = new System.Drawing.Point(257, 227);
            this.tb_Total_Amount.MaxLength = 10;
            this.tb_Total_Amount.Name = "tb_Total_Amount";
            this.tb_Total_Amount.Size = new System.Drawing.Size(344, 47);
            this.tb_Total_Amount.TabIndex = 71;
            // 
            // lbl_Total_Amount
            // 
            this.lbl_Total_Amount.AutoSize = true;
            this.lbl_Total_Amount.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total_Amount.Location = new System.Drawing.Point(6, 237);
            this.lbl_Total_Amount.Name = "lbl_Total_Amount";
            this.lbl_Total_Amount.Size = new System.Drawing.Size(182, 37);
            this.lbl_Total_Amount.TabIndex = 72;
            this.lbl_Total_Amount.Text = "Total Amount";
            // 
            // frm_Customer_Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1211, 745);
            this.Controls.Add(this.gb_Payment_Details);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Customer_Payment);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Customer_Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Payment";
            this.Load += new System.EventHandler(this.frm_Customer_Payment_Load);
            this.gb_Customer_Payment.ResumeLayout(false);
            this.gb_Customer_Payment.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gb_Payment_Details.ResumeLayout(false);
            this.gb_Payment_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Customer_Payment;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TextBox tb_Customer_Name;
        private System.Windows.Forms.Label lbl_Customer_Name;
        private System.Windows.Forms.TextBox tb_Customer_ID;
        private System.Windows.Forms.Label lbl_Customer_ID;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Customer_Payment;
        private System.Windows.Forms.GroupBox gb_Payment_Details;
        private System.Windows.Forms.Button btn_Confirm_Payment;
        private System.Windows.Forms.ComboBox cmb_Payment_Mode;
        private System.Windows.Forms.Label lbl_Payment_Mode;
        private System.Windows.Forms.TextBox tb_Total_Amount;
        private System.Windows.Forms.Label lbl_Total_Amount;
        private System.Windows.Forms.ComboBox cmb_Cattle_Type;
        private System.Windows.Forms.Label lbl_Cattle_Type;
        private System.Windows.Forms.TextBox tb_Rate;
        private System.Windows.Forms.TextBox tb_Litter;
        private System.Windows.Forms.Label lbl_Rate;
        private System.Windows.Forms.Label lbl_Litter;
        private System.Windows.Forms.Button btn_Back;
    }
}
namespace Milky_Way_Dairy_App
{
    partial class frm_Milk_Collection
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
            this.gb_Details = new System.Windows.Forms.GroupBox();
            this.cmb_Session = new System.Windows.Forms.ComboBox();
            this.lbl_Session = new System.Windows.Forms.Label();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Name = new System.Windows.Forms.TextBox();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.btn_Search = new System.Windows.Forms.Button();
            this.tb_Member_ID = new System.Windows.Forms.TextBox();
            this.lbl_Member_ID = new System.Windows.Forms.Label();
            this.gb_Quantity = new System.Windows.Forms.GroupBox();
            this.nud_Fat = new System.Windows.Forms.NumericUpDown();
            this.btn_Save = new System.Windows.Forms.Button();
            this.tb_Total_Rs = new System.Windows.Forms.TextBox();
            this.tb_Rate = new System.Windows.Forms.TextBox();
            this.tb_Litter = new System.Windows.Forms.TextBox();
            this.cmb_Cattle_Type = new System.Windows.Forms.ComboBox();
            this.lbl_Total_Rs = new System.Windows.Forms.Label();
            this.lbl_Fat = new System.Windows.Forms.Label();
            this.lbl_Rate = new System.Windows.Forms.Label();
            this.lbl_Litter = new System.Windows.Forms.Label();
            this.lbl_Cattle_Type = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Milk_Collection = new System.Windows.Forms.Label();
            this.gb_Details.SuspendLayout();
            this.gb_Quantity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Fat)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Details
            // 
            this.gb_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Details.Controls.Add(this.cmb_Session);
            this.gb_Details.Controls.Add(this.lbl_Session);
            this.gb_Details.Controls.Add(this.dtp_Date);
            this.gb_Details.Controls.Add(this.lbl_Date);
            this.gb_Details.Controls.Add(this.tb_Name);
            this.gb_Details.Controls.Add(this.lbl_Name);
            this.gb_Details.Controls.Add(this.btn_Search);
            this.gb_Details.Controls.Add(this.tb_Member_ID);
            this.gb_Details.Controls.Add(this.lbl_Member_ID);
            this.gb_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Details.Location = new System.Drawing.Point(12, 114);
            this.gb_Details.Name = "gb_Details";
            this.gb_Details.Size = new System.Drawing.Size(1170, 248);
            this.gb_Details.TabIndex = 1;
            this.gb_Details.TabStop = false;
            this.gb_Details.Text = "Details";
            // 
            // cmb_Session
            // 
            this.cmb_Session.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Session.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.cmb_Session.FormattingEnabled = true;
            this.cmb_Session.Items.AddRange(new object[] {
            "Morning",
            "Evening"});
            this.cmb_Session.Location = new System.Drawing.Point(788, 160);
            this.cmb_Session.Name = "cmb_Session";
            this.cmb_Session.Size = new System.Drawing.Size(348, 47);
            this.cmb_Session.TabIndex = 5;
            // 
            // lbl_Session
            // 
            this.lbl_Session.AutoSize = true;
            this.lbl_Session.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Session.Location = new System.Drawing.Point(638, 157);
            this.lbl_Session.Name = "lbl_Session";
            this.lbl_Session.Size = new System.Drawing.Size(124, 37);
            this.lbl_Session.TabIndex = 47;
            this.lbl_Session.Text = "Session :";
            // 
            // dtp_Date
            // 
            this.dtp_Date.Enabled = false;
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(788, 47);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(348, 47);
            this.dtp_Date.TabIndex = 4;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(638, 50);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(89, 37);
            this.lbl_Date.TabIndex = 45;
            this.lbl_Date.Text = "Date :";
            // 
            // tb_Name
            // 
            this.tb_Name.Enabled = false;
            this.tb_Name.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Name.Location = new System.Drawing.Point(203, 152);
            this.tb_Name.MaxLength = 50;
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(334, 47);
            this.tb_Name.TabIndex = 3;
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Name.Location = new System.Drawing.Point(6, 155);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(104, 37);
            this.lbl_Name.TabIndex = 43;
            this.lbl_Name.Text = "Name :";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Search.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_Search.Location = new System.Drawing.Point(435, 45);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(118, 47);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // tb_Member_ID
            // 
            this.tb_Member_ID.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_ID.Location = new System.Drawing.Point(203, 45);
            this.tb_Member_ID.MaxLength = 10;
            this.tb_Member_ID.Name = "tb_Member_ID";
            this.tb_Member_ID.Size = new System.Drawing.Size(226, 47);
            this.tb_Member_ID.TabIndex = 1;
            this.tb_Member_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Member_ID
            // 
            this.lbl_Member_ID.AutoSize = true;
            this.lbl_Member_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_ID.Location = new System.Drawing.Point(6, 45);
            this.lbl_Member_ID.Name = "lbl_Member_ID";
            this.lbl_Member_ID.Size = new System.Drawing.Size(171, 37);
            this.lbl_Member_ID.TabIndex = 40;
            this.lbl_Member_ID.Text = "Member ID :";
            // 
            // gb_Quantity
            // 
            this.gb_Quantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Quantity.Controls.Add(this.nud_Fat);
            this.gb_Quantity.Controls.Add(this.btn_Save);
            this.gb_Quantity.Controls.Add(this.tb_Total_Rs);
            this.gb_Quantity.Controls.Add(this.tb_Rate);
            this.gb_Quantity.Controls.Add(this.tb_Litter);
            this.gb_Quantity.Controls.Add(this.cmb_Cattle_Type);
            this.gb_Quantity.Controls.Add(this.lbl_Total_Rs);
            this.gb_Quantity.Controls.Add(this.lbl_Fat);
            this.gb_Quantity.Controls.Add(this.lbl_Rate);
            this.gb_Quantity.Controls.Add(this.lbl_Litter);
            this.gb_Quantity.Controls.Add(this.lbl_Cattle_Type);
            this.gb_Quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Quantity.Location = new System.Drawing.Point(12, 368);
            this.gb_Quantity.Name = "gb_Quantity";
            this.gb_Quantity.Size = new System.Drawing.Size(1170, 365);
            this.gb_Quantity.TabIndex = 2;
            this.gb_Quantity.TabStop = false;
            this.gb_Quantity.Text = "Quantity";
            // 
            // nud_Fat
            // 
            this.nud_Fat.DecimalPlaces = 1;
            this.nud_Fat.Font = new System.Drawing.Font("Calibri", 19F);
            this.nud_Fat.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_Fat.Location = new System.Drawing.Point(950, 71);
            this.nud_Fat.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            65536});
            this.nud_Fat.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nud_Fat.Name = "nud_Fat";
            this.nud_Fat.Size = new System.Drawing.Size(101, 46);
            this.nud_Fat.TabIndex = 8;
            this.nud_Fat.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.nud_Fat.ValueChanged += new System.EventHandler(this.nud_Fat_ValueChanged);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Save.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.Location = new System.Drawing.Point(529, 287);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(136, 63);
            this.btn_Save.TabIndex = 11;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // tb_Total_Rs
            // 
            this.tb_Total_Rs.Enabled = false;
            this.tb_Total_Rs.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.tb_Total_Rs.Location = new System.Drawing.Point(798, 198);
            this.tb_Total_Rs.MaxLength = 10;
            this.tb_Total_Rs.Name = "tb_Total_Rs";
            this.tb_Total_Rs.Size = new System.Drawing.Size(348, 47);
            this.tb_Total_Rs.TabIndex = 10;
            this.tb_Total_Rs.Text = "0";
            // 
            // tb_Rate
            // 
            this.tb_Rate.Enabled = false;
            this.tb_Rate.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.tb_Rate.Location = new System.Drawing.Point(203, 198);
            this.tb_Rate.MaxLength = 10;
            this.tb_Rate.Name = "tb_Rate";
            this.tb_Rate.Size = new System.Drawing.Size(334, 47);
            this.tb_Rate.TabIndex = 9;
            this.tb_Rate.Text = "0";
            // 
            // tb_Litter
            // 
            this.tb_Litter.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.tb_Litter.Location = new System.Drawing.Point(583, 70);
            this.tb_Litter.MaxLength = 10;
            this.tb_Litter.Name = "tb_Litter";
            this.tb_Litter.Size = new System.Drawing.Size(189, 47);
            this.tb_Litter.TabIndex = 7;
            this.tb_Litter.Text = "0";
            this.tb_Litter.TextChanged += new System.EventHandler(this.tb_Litter_TextChanged);
            // 
            // cmb_Cattle_Type
            // 
            this.cmb_Cattle_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Cattle_Type.Enabled = false;
            this.cmb_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Cattle_Type.FormattingEnabled = true;
            this.cmb_Cattle_Type.Items.AddRange(new object[] {
            "Cow",
            "Buffello"});
            this.cmb_Cattle_Type.Location = new System.Drawing.Point(202, 70);
            this.cmb_Cattle_Type.MaxLength = 10;
            this.cmb_Cattle_Type.Name = "cmb_Cattle_Type";
            this.cmb_Cattle_Type.Size = new System.Drawing.Size(205, 47);
            this.cmb_Cattle_Type.TabIndex = 6;
            this.cmb_Cattle_Type.SelectedIndexChanged += new System.EventHandler(this.cmb_Cattle_Type_SelectedIndexChanged);
            // 
            // lbl_Total_Rs
            // 
            this.lbl_Total_Rs.AutoSize = true;
            this.lbl_Total_Rs.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total_Rs.Location = new System.Drawing.Point(618, 202);
            this.lbl_Total_Rs.Name = "lbl_Total_Rs";
            this.lbl_Total_Rs.Size = new System.Drawing.Size(119, 37);
            this.lbl_Total_Rs.TabIndex = 18;
            this.lbl_Total_Rs.Text = "Total Rs.";
            // 
            // lbl_Fat
            // 
            this.lbl_Fat.AutoSize = true;
            this.lbl_Fat.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Fat.Location = new System.Drawing.Point(834, 75);
            this.lbl_Fat.Name = "lbl_Fat";
            this.lbl_Fat.Size = new System.Drawing.Size(54, 37);
            this.lbl_Fat.TabIndex = 18;
            this.lbl_Fat.Text = "Fat";
            // 
            // lbl_Rate
            // 
            this.lbl_Rate.AutoSize = true;
            this.lbl_Rate.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Rate.Location = new System.Drawing.Point(16, 198);
            this.lbl_Rate.Name = "lbl_Rate";
            this.lbl_Rate.Size = new System.Drawing.Size(72, 37);
            this.lbl_Rate.TabIndex = 18;
            this.lbl_Rate.Text = "Rate";
            // 
            // lbl_Litter
            // 
            this.lbl_Litter.AutoSize = true;
            this.lbl_Litter.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Litter.Location = new System.Drawing.Point(459, 74);
            this.lbl_Litter.Name = "lbl_Litter";
            this.lbl_Litter.Size = new System.Drawing.Size(88, 37);
            this.lbl_Litter.TabIndex = 18;
            this.lbl_Litter.Text = "Litter ";
            // 
            // lbl_Cattle_Type
            // 
            this.lbl_Cattle_Type.AutoSize = true;
            this.lbl_Cattle_Type.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle_Type.Location = new System.Drawing.Point(16, 74);
            this.lbl_Cattle_Type.Name = "lbl_Cattle_Type";
            this.lbl_Cattle_Type.Size = new System.Drawing.Size(161, 37);
            this.lbl_Cattle_Type.TabIndex = 18;
            this.lbl_Cattle_Type.Text = "Cattle Type ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Milk_Collection);
            this.panel1.Location = new System.Drawing.Point(12, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1170, 99);
            this.panel1.TabIndex = 3;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(13, 16);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 12;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Milk_Collection
            // 
            this.lbl_Milk_Collection.AutoSize = true;
            this.lbl_Milk_Collection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Milk_Collection.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_Milk_Collection.ForeColor = System.Drawing.Color.Black;
            this.lbl_Milk_Collection.Location = new System.Drawing.Point(399, 16);
            this.lbl_Milk_Collection.Name = "lbl_Milk_Collection";
            this.lbl_Milk_Collection.Size = new System.Drawing.Size(400, 68);
            this.lbl_Milk_Collection.TabIndex = 1;
            this.lbl_Milk_Collection.Text = "Milk Collection";
            // 
            // frm_Milk_Collection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1194, 734);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Quantity);
            this.Controls.Add(this.gb_Details);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Milk_Collection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Milk Collection";
            this.gb_Details.ResumeLayout(false);
            this.gb_Details.PerformLayout();
            this.gb_Quantity.ResumeLayout(false);
            this.gb_Quantity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Fat)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Details;
        private System.Windows.Forms.GroupBox gb_Quantity;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.TextBox tb_Member_ID;
        private System.Windows.Forms.Label lbl_Member_ID;
        private System.Windows.Forms.TextBox tb_Name;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.ComboBox cmb_Session;
        private System.Windows.Forms.Label lbl_Session;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.ComboBox cmb_Cattle_Type;
        private System.Windows.Forms.Label lbl_Cattle_Type;
        private System.Windows.Forms.TextBox tb_Litter;
        private System.Windows.Forms.Label lbl_Litter;
        private System.Windows.Forms.Label lbl_Fat;
        private System.Windows.Forms.TextBox tb_Total_Rs;
        private System.Windows.Forms.TextBox tb_Rate;
        private System.Windows.Forms.Label lbl_Total_Rs;
        private System.Windows.Forms.Label lbl_Rate;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Milk_Collection;
        private System.Windows.Forms.NumericUpDown nud_Fat;
        private System.Windows.Forms.Button btn_Back;
    }
}
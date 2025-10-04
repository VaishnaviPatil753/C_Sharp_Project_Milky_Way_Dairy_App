namespace Milky_Way_Dairy_App
{
    partial class frm_Member_Payment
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
            this.gb_Member_Payment = new System.Windows.Forms.GroupBox();
            this.lbl_Morning = new System.Windows.Forms.Label();
            this.lbl_Evening = new System.Windows.Forms.Label();
            this.btn_Search_Date = new System.Windows.Forms.Button();
            this.gb_Payment = new System.Windows.Forms.GroupBox();
            this.cmb_Payment_Mode = new System.Windows.Forms.ComboBox();
            this.lbl_Total_Amount = new System.Windows.Forms.Label();
            this.lbl_Paid_Amount = new System.Windows.Forms.Label();
            this.tb_Total_Amount = new System.Windows.Forms.TextBox();
            this.lbl_Payment_Mode = new System.Windows.Forms.Label();
            this.tb_Paid_Amount = new System.Windows.Forms.TextBox();
            this.cmb_Cattle_Type = new System.Windows.Forms.ComboBox();
            this.lbl_Cattle_Type = new System.Windows.Forms.Label();
            this.btn_Search = new System.Windows.Forms.Button();
            this.dtp_From = new System.Windows.Forms.DateTimePicker();
            this.lbl_From = new System.Windows.Forms.Label();
            this.dgv_Evening = new System.Windows.Forms.DataGridView();
            this.E_Member_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.E_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.E_Cattle_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Litter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.E_Total_Rs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_Morning = new System.Windows.Forms.DataGridView();
            this.M_Member_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.M_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.M_Cattle_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.M_Litter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.M_Total_Rs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Confirm_Payment = new System.Windows.Forms.Button();
            this.lbl_To = new System.Windows.Forms.Label();
            this.dtp_To = new System.Windows.Forms.DateTimePicker();
            this.tb_Member_Name = new System.Windows.Forms.TextBox();
            this.lbl_Member_Name = new System.Windows.Forms.Label();
            this.tb_Member_ID = new System.Windows.Forms.TextBox();
            this.lbl_Member_ID = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Member_Payment = new System.Windows.Forms.Label();
            this.gb_Member_Payment.SuspendLayout();
            this.gb_Payment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Evening)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Morning)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Member_Payment
            // 
            this.gb_Member_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Member_Payment.Controls.Add(this.lbl_Morning);
            this.gb_Member_Payment.Controls.Add(this.lbl_Evening);
            this.gb_Member_Payment.Controls.Add(this.btn_Search_Date);
            this.gb_Member_Payment.Controls.Add(this.gb_Payment);
            this.gb_Member_Payment.Controls.Add(this.cmb_Cattle_Type);
            this.gb_Member_Payment.Controls.Add(this.lbl_Cattle_Type);
            this.gb_Member_Payment.Controls.Add(this.btn_Search);
            this.gb_Member_Payment.Controls.Add(this.dtp_From);
            this.gb_Member_Payment.Controls.Add(this.lbl_From);
            this.gb_Member_Payment.Controls.Add(this.dgv_Evening);
            this.gb_Member_Payment.Controls.Add(this.dgv_Morning);
            this.gb_Member_Payment.Controls.Add(this.btn_Confirm_Payment);
            this.gb_Member_Payment.Controls.Add(this.lbl_To);
            this.gb_Member_Payment.Controls.Add(this.dtp_To);
            this.gb_Member_Payment.Controls.Add(this.tb_Member_Name);
            this.gb_Member_Payment.Controls.Add(this.lbl_Member_Name);
            this.gb_Member_Payment.Controls.Add(this.tb_Member_ID);
            this.gb_Member_Payment.Controls.Add(this.lbl_Member_ID);
            this.gb_Member_Payment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Member_Payment.Location = new System.Drawing.Point(13, 104);
            this.gb_Member_Payment.Name = "gb_Member_Payment";
            this.gb_Member_Payment.Size = new System.Drawing.Size(1199, 752);
            this.gb_Member_Payment.TabIndex = 4;
            this.gb_Member_Payment.TabStop = false;
            this.gb_Member_Payment.Text = "Member Payment";
            // 
            // lbl_Morning
            // 
            this.lbl_Morning.AutoSize = true;
            this.lbl_Morning.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Morning.Location = new System.Drawing.Point(242, 195);
            this.lbl_Morning.Name = "lbl_Morning";
            this.lbl_Morning.Size = new System.Drawing.Size(122, 37);
            this.lbl_Morning.TabIndex = 101;
            this.lbl_Morning.Text = "Morning";
            // 
            // lbl_Evening
            // 
            this.lbl_Evening.AutoSize = true;
            this.lbl_Evening.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Evening.Location = new System.Drawing.Point(842, 195);
            this.lbl_Evening.Name = "lbl_Evening";
            this.lbl_Evening.Size = new System.Drawing.Size(113, 37);
            this.lbl_Evening.TabIndex = 102;
            this.lbl_Evening.Text = "Evening";
            // 
            // btn_Search_Date
            // 
            this.btn_Search_Date.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search_Date.Location = new System.Drawing.Point(1029, 136);
            this.btn_Search_Date.Name = "btn_Search_Date";
            this.btn_Search_Date.Size = new System.Drawing.Size(118, 47);
            this.btn_Search_Date.TabIndex = 5;
            this.btn_Search_Date.Text = "Search";
            this.btn_Search_Date.UseVisualStyleBackColor = true;
            this.btn_Search_Date.Click += new System.EventHandler(this.btn_Search_Date_Click);
            // 
            // gb_Payment
            // 
            this.gb_Payment.Controls.Add(this.cmb_Payment_Mode);
            this.gb_Payment.Controls.Add(this.lbl_Total_Amount);
            this.gb_Payment.Controls.Add(this.lbl_Paid_Amount);
            this.gb_Payment.Controls.Add(this.tb_Total_Amount);
            this.gb_Payment.Controls.Add(this.lbl_Payment_Mode);
            this.gb_Payment.Controls.Add(this.tb_Paid_Amount);
            this.gb_Payment.Location = new System.Drawing.Point(11, 548);
            this.gb_Payment.Name = "gb_Payment";
            this.gb_Payment.Size = new System.Drawing.Size(1182, 131);
            this.gb_Payment.TabIndex = 99;
            this.gb_Payment.TabStop = false;
            this.gb_Payment.Text = "Payment";
            // 
            // cmb_Payment_Mode
            // 
            this.cmb_Payment_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Payment_Mode.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Payment_Mode.FormattingEnabled = true;
            this.cmb_Payment_Mode.Items.AddRange(new object[] {
            "Cash",
            "Online"});
            this.cmb_Payment_Mode.Location = new System.Drawing.Point(814, 22);
            this.cmb_Payment_Mode.Name = "cmb_Payment_Mode";
            this.cmb_Payment_Mode.Size = new System.Drawing.Size(339, 45);
            this.cmb_Payment_Mode.TabIndex = 7;
            // 
            // lbl_Total_Amount
            // 
            this.lbl_Total_Amount.AutoSize = true;
            this.lbl_Total_Amount.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total_Amount.Location = new System.Drawing.Point(25, 27);
            this.lbl_Total_Amount.Name = "lbl_Total_Amount";
            this.lbl_Total_Amount.Size = new System.Drawing.Size(182, 37);
            this.lbl_Total_Amount.TabIndex = 95;
            this.lbl_Total_Amount.Text = "Total Amount";
            // 
            // lbl_Paid_Amount
            // 
            this.lbl_Paid_Amount.AutoSize = true;
            this.lbl_Paid_Amount.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Paid_Amount.Location = new System.Drawing.Point(25, 80);
            this.lbl_Paid_Amount.Name = "lbl_Paid_Amount";
            this.lbl_Paid_Amount.Size = new System.Drawing.Size(175, 37);
            this.lbl_Paid_Amount.TabIndex = 96;
            this.lbl_Paid_Amount.Text = "Paid Amount";
            // 
            // tb_Total_Amount
            // 
            this.tb_Total_Amount.Enabled = false;
            this.tb_Total_Amount.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total_Amount.Location = new System.Drawing.Point(219, 26);
            this.tb_Total_Amount.MaxLength = 10;
            this.tb_Total_Amount.Name = "tb_Total_Amount";
            this.tb_Total_Amount.Size = new System.Drawing.Size(339, 44);
            this.tb_Total_Amount.TabIndex = 6;
            this.tb_Total_Amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Payment_Mode
            // 
            this.lbl_Payment_Mode.AutoSize = true;
            this.lbl_Payment_Mode.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Mode.Location = new System.Drawing.Point(604, 27);
            this.lbl_Payment_Mode.Name = "lbl_Payment_Mode";
            this.lbl_Payment_Mode.Size = new System.Drawing.Size(204, 37);
            this.lbl_Payment_Mode.TabIndex = 94;
            this.lbl_Payment_Mode.Text = "Payment Mode";
            // 
            // tb_Paid_Amount
            // 
            this.tb_Paid_Amount.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Paid_Amount.Location = new System.Drawing.Point(219, 79);
            this.tb_Paid_Amount.MaxLength = 10;
            this.tb_Paid_Amount.Name = "tb_Paid_Amount";
            this.tb_Paid_Amount.Size = new System.Drawing.Size(339, 44);
            this.tb_Paid_Amount.TabIndex = 6;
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
            this.cmb_Cattle_Type.Location = new System.Drawing.Point(833, 31);
            this.cmb_Cattle_Type.MaxLength = 10;
            this.cmb_Cattle_Type.Name = "cmb_Cattle_Type";
            this.cmb_Cattle_Type.Size = new System.Drawing.Size(339, 47);
            this.cmb_Cattle_Type.TabIndex = 97;
            // 
            // lbl_Cattle_Type
            // 
            this.lbl_Cattle_Type.AutoSize = true;
            this.lbl_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle_Type.Location = new System.Drawing.Point(623, 30);
            this.lbl_Cattle_Type.Name = "lbl_Cattle_Type";
            this.lbl_Cattle_Type.Size = new System.Drawing.Size(173, 40);
            this.lbl_Cattle_Type.TabIndex = 98;
            this.lbl_Cattle_Type.Text = "Cattle Type ";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Search.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_Search.Location = new System.Drawing.Point(479, 23);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(118, 47);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // dtp_From
            // 
            this.dtp_From.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_From.Location = new System.Drawing.Point(317, 136);
            this.dtp_From.Name = "dtp_From";
            this.dtp_From.Size = new System.Drawing.Size(305, 47);
            this.dtp_From.TabIndex = 3;
            // 
            // lbl_From
            // 
            this.lbl_From.AutoSize = true;
            this.lbl_From.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_From.Location = new System.Drawing.Point(218, 143);
            this.lbl_From.Name = "lbl_From";
            this.lbl_From.Size = new System.Drawing.Size(81, 37);
            this.lbl_From.TabIndex = 91;
            this.lbl_From.Text = "From";
            // 
            // dgv_Evening
            // 
            this.dgv_Evening.AllowUserToAddRows = false;
            this.dgv_Evening.AllowUserToDeleteRows = false;
            this.dgv_Evening.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Evening.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Evening.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.E_Member_ID,
            this.E_Date,
            this.E_Cattle_Type,
            this.Litter,
            this.E_Total_Rs});
            this.dgv_Evening.Location = new System.Drawing.Point(613, 235);
            this.dgv_Evening.Name = "dgv_Evening";
            this.dgv_Evening.ReadOnly = true;
            this.dgv_Evening.RowTemplate.Height = 24;
            this.dgv_Evening.Size = new System.Drawing.Size(579, 307);
            this.dgv_Evening.TabIndex = 88;
            // 
            // E_Member_ID
            // 
            this.E_Member_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.E_Member_ID.HeaderText = "M ID";
            this.E_Member_ID.Name = "E_Member_ID";
            this.E_Member_ID.ReadOnly = true;
            this.E_Member_ID.Width = 70;
            // 
            // E_Date
            // 
            this.E_Date.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.E_Date.HeaderText = "Date";
            this.E_Date.Name = "E_Date";
            this.E_Date.ReadOnly = true;
            this.E_Date.Width = 95;
            // 
            // E_Cattle_Type
            // 
            this.E_Cattle_Type.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.E_Cattle_Type.HeaderText = "Cattle Type";
            this.E_Cattle_Type.Name = "E_Cattle_Type";
            this.E_Cattle_Type.ReadOnly = true;
            this.E_Cattle_Type.Width = 109;
            // 
            // Litter
            // 
            this.Litter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Litter.HeaderText = "Litter";
            this.Litter.Name = "Litter";
            this.Litter.ReadOnly = true;
            this.Litter.Width = 73;
            // 
            // E_Total_Rs
            // 
            this.E_Total_Rs.HeaderText = "Total Rs";
            this.E_Total_Rs.Name = "E_Total_Rs";
            this.E_Total_Rs.ReadOnly = true;
            // 
            // dgv_Morning
            // 
            this.dgv_Morning.AllowUserToAddRows = false;
            this.dgv_Morning.AllowUserToDeleteRows = false;
            this.dgv_Morning.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Morning.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Morning.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.M_Member_ID,
            this.M_Date,
            this.M_Cattle_Type,
            this.M_Litter,
            this.M_Total_Rs});
            this.dgv_Morning.Location = new System.Drawing.Point(10, 235);
            this.dgv_Morning.Name = "dgv_Morning";
            this.dgv_Morning.ReadOnly = true;
            this.dgv_Morning.RowTemplate.Height = 24;
            this.dgv_Morning.Size = new System.Drawing.Size(595, 307);
            this.dgv_Morning.TabIndex = 87;
            // 
            // M_Member_ID
            // 
            this.M_Member_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.M_Member_ID.HeaderText = "M ID";
            this.M_Member_ID.Name = "M_Member_ID";
            this.M_Member_ID.ReadOnly = true;
            this.M_Member_ID.Width = 70;
            // 
            // M_Date
            // 
            this.M_Date.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.M_Date.HeaderText = "Date";
            this.M_Date.Name = "M_Date";
            this.M_Date.ReadOnly = true;
            this.M_Date.Width = 95;
            // 
            // M_Cattle_Type
            // 
            this.M_Cattle_Type.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.M_Cattle_Type.HeaderText = "Cattle Type";
            this.M_Cattle_Type.Name = "M_Cattle_Type";
            this.M_Cattle_Type.ReadOnly = true;
            this.M_Cattle_Type.Width = 109;
            // 
            // M_Litter
            // 
            this.M_Litter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.M_Litter.HeaderText = "Litter";
            this.M_Litter.Name = "M_Litter";
            this.M_Litter.ReadOnly = true;
            this.M_Litter.Width = 73;
            // 
            // M_Total_Rs
            // 
            this.M_Total_Rs.HeaderText = "Total Rs";
            this.M_Total_Rs.Name = "M_Total_Rs";
            this.M_Total_Rs.ReadOnly = true;
            // 
            // btn_Confirm_Payment
            // 
            this.btn_Confirm_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Confirm_Payment.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Confirm_Payment.Location = new System.Drawing.Point(395, 686);
            this.btn_Confirm_Payment.Name = "btn_Confirm_Payment";
            this.btn_Confirm_Payment.Size = new System.Drawing.Size(388, 60);
            this.btn_Confirm_Payment.TabIndex = 8;
            this.btn_Confirm_Payment.Text = "Confirm Payment";
            this.btn_Confirm_Payment.UseVisualStyleBackColor = false;
            this.btn_Confirm_Payment.Click += new System.EventHandler(this.btn_Confirm_Payment_Click);
            // 
            // lbl_To
            // 
            this.lbl_To.AutoSize = true;
            this.lbl_To.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_To.Location = new System.Drawing.Point(628, 143);
            this.lbl_To.Name = "lbl_To";
            this.lbl_To.Size = new System.Drawing.Size(45, 37);
            this.lbl_To.TabIndex = 78;
            this.lbl_To.Text = "To";
            // 
            // dtp_To
            // 
            this.dtp_To.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_To.Location = new System.Drawing.Point(679, 136);
            this.dtp_To.Name = "dtp_To";
            this.dtp_To.Size = new System.Drawing.Size(315, 47);
            this.dtp_To.TabIndex = 4;
            // 
            // tb_Member_Name
            // 
            this.tb_Member_Name.Enabled = false;
            this.tb_Member_Name.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_Name.Location = new System.Drawing.Point(253, 83);
            this.tb_Member_Name.MaxLength = 50;
            this.tb_Member_Name.Name = "tb_Member_Name";
            this.tb_Member_Name.Size = new System.Drawing.Size(344, 47);
            this.tb_Member_Name.TabIndex = 71;
            // 
            // lbl_Member_Name
            // 
            this.lbl_Member_Name.AutoSize = true;
            this.lbl_Member_Name.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_Name.Location = new System.Drawing.Point(4, 86);
            this.lbl_Member_Name.Name = "lbl_Member_Name";
            this.lbl_Member_Name.Size = new System.Drawing.Size(217, 37);
            this.lbl_Member_Name.TabIndex = 73;
            this.lbl_Member_Name.Text = "Member Name :";
            // 
            // tb_Member_ID
            // 
            this.tb_Member_ID.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Member_ID.Location = new System.Drawing.Point(255, 23);
            this.tb_Member_ID.MaxLength = 10;
            this.tb_Member_ID.Name = "tb_Member_ID";
            this.tb_Member_ID.Size = new System.Drawing.Size(206, 47);
            this.tb_Member_ID.TabIndex = 1;
            this.tb_Member_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Member_ID
            // 
            this.lbl_Member_ID.AutoSize = true;
            this.lbl_Member_ID.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Member_ID.Location = new System.Drawing.Point(6, 23);
            this.lbl_Member_ID.Name = "lbl_Member_ID";
            this.lbl_Member_ID.Size = new System.Drawing.Size(171, 37);
            this.lbl_Member_ID.TabIndex = 72;
            this.lbl_Member_ID.Text = "Member ID :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Member_Payment);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1199, 85);
            this.panel1.TabIndex = 5;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(11, 14);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 9;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Member_Payment
            // 
            this.lbl_Member_Payment.AutoSize = true;
            this.lbl_Member_Payment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Member_Payment.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_Member_Payment.ForeColor = System.Drawing.Color.Black;
            this.lbl_Member_Payment.Location = new System.Drawing.Point(364, 14);
            this.lbl_Member_Payment.Name = "lbl_Member_Payment";
            this.lbl_Member_Payment.Size = new System.Drawing.Size(465, 68);
            this.lbl_Member_Payment.TabIndex = 4;
            this.lbl_Member_Payment.Text = "Member Payment";
            // 
            // frm_Member_Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1218, 851);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Member_Payment);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Member_Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Member Payment";
            this.gb_Member_Payment.ResumeLayout(false);
            this.gb_Member_Payment.PerformLayout();
            this.gb_Payment.ResumeLayout(false);
            this.gb_Payment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Evening)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Morning)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Member_Payment;
        private System.Windows.Forms.Button btn_Confirm_Payment;
        private System.Windows.Forms.TextBox tb_Member_Name;
        private System.Windows.Forms.Label lbl_Member_Name;
        private System.Windows.Forms.TextBox tb_Member_ID;
        private System.Windows.Forms.Label lbl_Member_ID;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Member_Payment;
        private System.Windows.Forms.DataGridView dgv_Evening;
        private System.Windows.Forms.DataGridView dgv_Morning;
        private System.Windows.Forms.DateTimePicker dtp_From;
        private System.Windows.Forms.Label lbl_From;
        private System.Windows.Forms.Label lbl_To;
        private System.Windows.Forms.DateTimePicker dtp_To;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.ComboBox cmb_Cattle_Type;
        private System.Windows.Forms.Label lbl_Cattle_Type;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.GroupBox gb_Payment;
        private System.Windows.Forms.ComboBox cmb_Payment_Mode;
        private System.Windows.Forms.Label lbl_Total_Amount;
        private System.Windows.Forms.Label lbl_Paid_Amount;
        private System.Windows.Forms.TextBox tb_Total_Amount;
        private System.Windows.Forms.Label lbl_Payment_Mode;
        private System.Windows.Forms.TextBox tb_Paid_Amount;
        private System.Windows.Forms.Button btn_Search_Date;
        private System.Windows.Forms.Label lbl_Evening;
        private System.Windows.Forms.Label lbl_Morning;
        private System.Windows.Forms.DataGridViewTextBoxColumn M_Member_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn M_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn M_Cattle_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn M_Litter;
        private System.Windows.Forms.DataGridViewTextBoxColumn M_Total_Rs;
        private System.Windows.Forms.DataGridViewTextBoxColumn E_Member_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn E_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn E_Cattle_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Litter;
        private System.Windows.Forms.DataGridViewTextBoxColumn E_Total_Rs;
    }
}
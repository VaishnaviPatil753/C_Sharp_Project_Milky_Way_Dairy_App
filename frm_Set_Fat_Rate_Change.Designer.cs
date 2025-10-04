namespace Milky_Way_Dairy_App
{
    partial class frm_Set_Fat_Rate_Change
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gb_Fat_Setting = new System.Windows.Forms.GroupBox();
            this.gb_Rate_Setting = new System.Windows.Forms.GroupBox();
            this.lbl_Fat_Range = new System.Windows.Forms.Label();
            this.lbl_Rate_Rs = new System.Windows.Forms.Label();
            this.lbl_To = new System.Windows.Forms.Label();
            this.lbl_Plus = new System.Windows.Forms.Label();
            this.tb_Increment = new System.Windows.Forms.TextBox();
            this.lbl_Increment = new System.Windows.Forms.Label();
            this.tb_Range_To = new System.Windows.Forms.TextBox();
            this.tb_Rate_Rs = new System.Windows.Forms.TextBox();
            this.tb_Range_From = new System.Windows.Forms.TextBox();
            this.dgv_Fat_Setting = new System.Windows.Forms.DataGridView();
            this.btn_Save = new System.Windows.Forms.Button();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.cmb_Cattle_Type = new System.Windows.Forms.ComboBox();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Cattle_Type = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_Set_Fat_Rate_Change = new System.Windows.Forms.Label();
            this.gb_Fat_Setting.SuspendLayout();
            this.gb_Rate_Setting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Fat_Setting)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Fat_Setting
            // 
            this.gb_Fat_Setting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.gb_Fat_Setting.Controls.Add(this.gb_Rate_Setting);
            this.gb_Fat_Setting.Controls.Add(this.dgv_Fat_Setting);
            this.gb_Fat_Setting.Controls.Add(this.btn_Save);
            this.gb_Fat_Setting.Controls.Add(this.dtp_Date);
            this.gb_Fat_Setting.Controls.Add(this.cmb_Cattle_Type);
            this.gb_Fat_Setting.Controls.Add(this.lbl_Date);
            this.gb_Fat_Setting.Controls.Add(this.lbl_Cattle_Type);
            this.gb_Fat_Setting.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Fat_Setting.Location = new System.Drawing.Point(12, 118);
            this.gb_Fat_Setting.Name = "gb_Fat_Setting";
            this.gb_Fat_Setting.Size = new System.Drawing.Size(1118, 615);
            this.gb_Fat_Setting.TabIndex = 2;
            this.gb_Fat_Setting.TabStop = false;
            this.gb_Fat_Setting.Text = "Fat Setting";
            // 
            // gb_Rate_Setting
            // 
            this.gb_Rate_Setting.Controls.Add(this.lbl_Fat_Range);
            this.gb_Rate_Setting.Controls.Add(this.lbl_Rate_Rs);
            this.gb_Rate_Setting.Controls.Add(this.lbl_To);
            this.gb_Rate_Setting.Controls.Add(this.lbl_Plus);
            this.gb_Rate_Setting.Controls.Add(this.tb_Increment);
            this.gb_Rate_Setting.Controls.Add(this.lbl_Increment);
            this.gb_Rate_Setting.Controls.Add(this.tb_Range_To);
            this.gb_Rate_Setting.Controls.Add(this.tb_Rate_Rs);
            this.gb_Rate_Setting.Controls.Add(this.tb_Range_From);
            this.gb_Rate_Setting.Location = new System.Drawing.Point(6, 367);
            this.gb_Rate_Setting.Name = "gb_Rate_Setting";
            this.gb_Rate_Setting.Size = new System.Drawing.Size(1097, 164);
            this.gb_Rate_Setting.TabIndex = 56;
            this.gb_Rate_Setting.TabStop = false;
            this.gb_Rate_Setting.Text = "Rate Setting";
            // 
            // lbl_Fat_Range
            // 
            this.lbl_Fat_Range.AutoSize = true;
            this.lbl_Fat_Range.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Fat_Range.Location = new System.Drawing.Point(137, 23);
            this.lbl_Fat_Range.Name = "lbl_Fat_Range";
            this.lbl_Fat_Range.Size = new System.Drawing.Size(155, 40);
            this.lbl_Fat_Range.TabIndex = 20;
            this.lbl_Fat_Range.Text = "Fat Range ";
            // 
            // lbl_Rate_Rs
            // 
            this.lbl_Rate_Rs.AutoSize = true;
            this.lbl_Rate_Rs.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Rate_Rs.Location = new System.Drawing.Point(694, 25);
            this.lbl_Rate_Rs.Name = "lbl_Rate_Rs";
            this.lbl_Rate_Rs.Size = new System.Drawing.Size(124, 40);
            this.lbl_Rate_Rs.TabIndex = 20;
            this.lbl_Rate_Rs.Text = "Rate Rs.";
            // 
            // lbl_To
            // 
            this.lbl_To.AutoSize = true;
            this.lbl_To.Font = new System.Drawing.Font("Calibri", 19.2F);
            this.lbl_To.Location = new System.Drawing.Point(225, 87);
            this.lbl_To.Name = "lbl_To";
            this.lbl_To.Size = new System.Drawing.Size(45, 40);
            this.lbl_To.TabIndex = 52;
            this.lbl_To.Text = "to";
            // 
            // lbl_Plus
            // 
            this.lbl_Plus.AutoSize = true;
            this.lbl_Plus.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Plus.Location = new System.Drawing.Point(862, 90);
            this.lbl_Plus.Name = "lbl_Plus";
            this.lbl_Plus.Size = new System.Drawing.Size(33, 40);
            this.lbl_Plus.TabIndex = 20;
            this.lbl_Plus.Text = "+";
            // 
            // tb_Increment
            // 
            this.tb_Increment.Font = new System.Drawing.Font("Calibri", 16F);
            this.tb_Increment.Location = new System.Drawing.Point(925, 87);
            this.tb_Increment.MaxLength = 10;
            this.tb_Increment.Name = "tb_Increment";
            this.tb_Increment.Size = new System.Drawing.Size(132, 40);
            this.tb_Increment.TabIndex = 4;
            this.tb_Increment.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Increment
            // 
            this.lbl_Increment.AutoSize = true;
            this.lbl_Increment.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Increment.Location = new System.Drawing.Point(918, 25);
            this.lbl_Increment.Name = "lbl_Increment";
            this.lbl_Increment.Size = new System.Drawing.Size(154, 40);
            this.lbl_Increment.TabIndex = 20;
            this.lbl_Increment.Text = "Increment";
            // 
            // tb_Range_To
            // 
            this.tb_Range_To.Enabled = false;
            this.tb_Range_To.Font = new System.Drawing.Font("Calibri", 16F);
            this.tb_Range_To.Location = new System.Drawing.Point(300, 88);
            this.tb_Range_To.MaxLength = 10;
            this.tb_Range_To.Name = "tb_Range_To";
            this.tb_Range_To.Size = new System.Drawing.Size(132, 40);
            this.tb_Range_To.TabIndex = 7;
            // 
            // tb_Rate_Rs
            // 
            this.tb_Rate_Rs.Font = new System.Drawing.Font("Calibri", 16F);
            this.tb_Rate_Rs.Location = new System.Drawing.Point(696, 87);
            this.tb_Rate_Rs.MaxLength = 10;
            this.tb_Rate_Rs.Name = "tb_Rate_Rs";
            this.tb_Rate_Rs.Size = new System.Drawing.Size(132, 40);
            this.tb_Rate_Rs.TabIndex = 3;
            this.tb_Rate_Rs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Range_From
            // 
            this.tb_Range_From.Enabled = false;
            this.tb_Range_From.Font = new System.Drawing.Font("Calibri", 16F);
            this.tb_Range_From.Location = new System.Drawing.Point(48, 87);
            this.tb_Range_From.MaxLength = 10;
            this.tb_Range_From.Name = "tb_Range_From";
            this.tb_Range_From.Size = new System.Drawing.Size(132, 40);
            this.tb_Range_From.TabIndex = 7;
            // 
            // dgv_Fat_Setting
            // 
            this.dgv_Fat_Setting.AllowUserToAddRows = false;
            this.dgv_Fat_Setting.AllowUserToDeleteRows = false;
            this.dgv_Fat_Setting.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Fat_Setting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Fat_Setting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Fat_Setting.Location = new System.Drawing.Point(6, 120);
            this.dgv_Fat_Setting.Name = "dgv_Fat_Setting";
            this.dgv_Fat_Setting.ReadOnly = true;
            this.dgv_Fat_Setting.RowTemplate.Height = 24;
            this.dgv_Fat_Setting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Fat_Setting.Size = new System.Drawing.Size(1097, 241);
            this.dgv_Fat_Setting.TabIndex = 55;
            this.dgv_Fat_Setting.SelectionChanged += new System.EventHandler(this.dgv_Fat_Setting_SelectionChanged);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Save.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.Location = new System.Drawing.Point(491, 537);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(136, 63);
            this.btn_Save.TabIndex = 5;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // dtp_Date
            // 
            this.dtp_Date.Enabled = false;
            this.dtp_Date.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(737, 52);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(304, 47);
            this.dtp_Date.TabIndex = 2;
            // 
            // cmb_Cattle_Type
            // 
            this.cmb_Cattle_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Cattle_Type.FormattingEnabled = true;
            this.cmb_Cattle_Type.Items.AddRange(new object[] {
            "Cow",
            "Buffello"});
            this.cmb_Cattle_Type.Location = new System.Drawing.Point(252, 51);
            this.cmb_Cattle_Type.MaxLength = 10;
            this.cmb_Cattle_Type.Name = "cmb_Cattle_Type";
            this.cmb_Cattle_Type.Size = new System.Drawing.Size(277, 47);
            this.cmb_Cattle_Type.TabIndex = 1;
            this.cmb_Cattle_Type.SelectedIndexChanged += new System.EventHandler(this.cmb_Cattle_Type_SelectedIndexChanged);
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(624, 58);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(96, 40);
            this.lbl_Date.TabIndex = 20;
            this.lbl_Date.Text = "Date :";
            // 
            // lbl_Cattle_Type
            // 
            this.lbl_Cattle_Type.AutoSize = true;
            this.lbl_Cattle_Type.Font = new System.Drawing.Font("Calibri", 19.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cattle_Type.Location = new System.Drawing.Point(50, 58);
            this.lbl_Cattle_Type.Name = "lbl_Cattle_Type";
            this.lbl_Cattle_Type.Size = new System.Drawing.Size(173, 40);
            this.lbl_Cattle_Type.TabIndex = 20;
            this.lbl_Cattle_Type.Text = "Cattle Type ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_Set_Fat_Rate_Change);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1117, 99);
            this.panel1.TabIndex = 3;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(5, 16);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 18;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_Set_Fat_Rate_Change
            // 
            this.lbl_Set_Fat_Rate_Change.AutoSize = true;
            this.lbl_Set_Fat_Rate_Change.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Set_Fat_Rate_Change.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_Set_Fat_Rate_Change.ForeColor = System.Drawing.Color.Black;
            this.lbl_Set_Fat_Rate_Change.Location = new System.Drawing.Point(306, 16);
            this.lbl_Set_Fat_Rate_Change.Name = "lbl_Set_Fat_Rate_Change";
            this.lbl_Set_Fat_Rate_Change.Size = new System.Drawing.Size(515, 68);
            this.lbl_Set_Fat_Rate_Change.TabIndex = 2;
            this.lbl_Set_Fat_Rate_Change.Text = "Set Fat Rate Change";
            // 
            // frm_Set_Fat_Rate_Change
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1142, 745);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gb_Fat_Setting);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Set_Fat_Rate_Change";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Set Fat Rate Change";
            this.Load += new System.EventHandler(this.frm_Set_Fat_Rate_Change_Load);
            this.gb_Fat_Setting.ResumeLayout(false);
            this.gb_Fat_Setting.PerformLayout();
            this.gb_Rate_Setting.ResumeLayout(false);
            this.gb_Rate_Setting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Fat_Setting)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Fat_Setting;
        private System.Windows.Forms.ComboBox cmb_Cattle_Type;
        private System.Windows.Forms.Label lbl_Cattle_Type;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_To;
        private System.Windows.Forms.TextBox tb_Rate_Rs;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.Label lbl_Rate_Rs;
        private System.Windows.Forms.Label lbl_Fat_Range;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Set_Fat_Rate_Change;
        private System.Windows.Forms.TextBox tb_Increment;
        private System.Windows.Forms.Label lbl_Increment;
        private System.Windows.Forms.Label lbl_Plus;
        private System.Windows.Forms.DataGridView dgv_Fat_Setting;
        private System.Windows.Forms.TextBox tb_Range_To;
        private System.Windows.Forms.TextBox tb_Range_From;
        private System.Windows.Forms.GroupBox gb_Rate_Setting;
        private System.Windows.Forms.Button btn_Back;
    }
}
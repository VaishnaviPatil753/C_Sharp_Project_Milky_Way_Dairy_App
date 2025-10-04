namespace Milky_Way_Dairy_App
{
    partial class frm_View_Regular_Customer_Payment_List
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_View_Regular_Customer_Payment_List = new System.Windows.Forms.Label();
            this.tb_Search_By = new System.Windows.Forms.TextBox();
            this.cmb_Search_By = new System.Windows.Forms.ComboBox();
            this.lbl_Search_By = new System.Windows.Forms.Label();
            this.dgv_Customers_Payment = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Customers_Payment)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_View_Regular_Customer_Payment_List);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1225, 99);
            this.panel1.TabIndex = 6;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(5, 16);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(135, 68);
            this.btn_Back.TabIndex = 18;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_View_Regular_Customer_Payment_List
            // 
            this.lbl_View_Regular_Customer_Payment_List.AutoSize = true;
            this.lbl_View_Regular_Customer_Payment_List.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_View_Regular_Customer_Payment_List.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_View_Regular_Customer_Payment_List.ForeColor = System.Drawing.Color.Black;
            this.lbl_View_Regular_Customer_Payment_List.Location = new System.Drawing.Point(200, 16);
            this.lbl_View_Regular_Customer_Payment_List.Name = "lbl_View_Regular_Customer_Payment_List";
            this.lbl_View_Regular_Customer_Payment_List.Size = new System.Drawing.Size(945, 68);
            this.lbl_View_Regular_Customer_Payment_List.TabIndex = 2;
            this.lbl_View_Regular_Customer_Payment_List.Text = "View Regular Customer Payment List";
            // 
            // tb_Search_By
            // 
            this.tb_Search_By.Font = new System.Drawing.Font("Calibri", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Search_By.Location = new System.Drawing.Point(780, 141);
            this.tb_Search_By.MaxLength = 10;
            this.tb_Search_By.Name = "tb_Search_By";
            this.tb_Search_By.Size = new System.Drawing.Size(263, 48);
            this.tb_Search_By.TabIndex = 14;
            this.tb_Search_By.TextChanged += new System.EventHandler(this.tb_Search_By_TextChanged);
            this.tb_Search_By.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Num_OR_Only_Text);
            // 
            // cmb_Search_By
            // 
            this.cmb_Search_By.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Search_By.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Search_By.FormattingEnabled = true;
            this.cmb_Search_By.Items.AddRange(new object[] {
            "ID"});
            this.cmb_Search_By.Location = new System.Drawing.Point(454, 141);
            this.cmb_Search_By.Name = "cmb_Search_By";
            this.cmb_Search_By.Size = new System.Drawing.Size(255, 46);
            this.cmb_Search_By.TabIndex = 13;
            // 
            // lbl_Search_By
            // 
            this.lbl_Search_By.AutoSize = true;
            this.lbl_Search_By.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Search_By.Font = new System.Drawing.Font("Cambria", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Search_By.ForeColor = System.Drawing.Color.Black;
            this.lbl_Search_By.Location = new System.Drawing.Point(229, 144);
            this.lbl_Search_By.Name = "lbl_Search_By";
            this.lbl_Search_By.Size = new System.Drawing.Size(156, 38);
            this.lbl_Search_By.TabIndex = 12;
            this.lbl_Search_By.Text = "Search By";
            // 
            // dgv_Customers_Payment
            // 
            this.dgv_Customers_Payment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Customers_Payment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Customers_Payment.Location = new System.Drawing.Point(12, 213);
            this.dgv_Customers_Payment.Name = "dgv_Customers_Payment";
            this.dgv_Customers_Payment.RowTemplate.Height = 24;
            this.dgv_Customers_Payment.Size = new System.Drawing.Size(1225, 520);
            this.dgv_Customers_Payment.TabIndex = 15;
            // 
            // frm_View_Regular_Customer_Payment_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1249, 745);
            this.Controls.Add(this.dgv_Customers_Payment);
            this.Controls.Add(this.tb_Search_By);
            this.Controls.Add(this.cmb_Search_By);
            this.Controls.Add(this.lbl_Search_By);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_View_Regular_Customer_Payment_List";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Regular Customer Payment List";
            this.Load += new System.EventHandler(this.frm_View_Regular_Customer_Payment_List_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Customers_Payment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Label lbl_View_Regular_Customer_Payment_List;
        private System.Windows.Forms.TextBox tb_Search_By;
        private System.Windows.Forms.ComboBox cmb_Search_By;
        private System.Windows.Forms.Label lbl_Search_By;
        private System.Windows.Forms.DataGridView dgv_Customers_Payment;
    }
}
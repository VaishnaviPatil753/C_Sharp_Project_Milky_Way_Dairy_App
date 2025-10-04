namespace Milky_Way_Dairy_App
{
    partial class frm_View_Member_Payment_List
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_View_Member_Payment_List = new System.Windows.Forms.Label();
            this.memberPaymentDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.milky_Way_Dairy_App_DBDataSet5 = new Milky_Way_Dairy_App.Milky_Way_Dairy_App_DBDataSet5();
            this.member_Payment_DetailsTableAdapter = new Milky_Way_Dairy_App.Milky_Way_Dairy_App_DBDataSet5TableAdapters.Member_Payment_DetailsTableAdapter();
            this.tb_Search_By = new System.Windows.Forms.TextBox();
            this.cmb_Search_By = new System.Windows.Forms.ComboBox();
            this.lbl_Search_By = new System.Windows.Forms.Label();
            this.dgv_Member_Payment_Details = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memberPaymentDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.milky_Way_Dairy_App_DBDataSet5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Member_Payment_Details)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.lbl_View_Member_Payment_List);
            this.panel1.Location = new System.Drawing.Point(13, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1224, 99);
            this.panel1.TabIndex = 6;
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
            // lbl_View_Member_Payment_List
            // 
            this.lbl_View_Member_Payment_List.AutoSize = true;
            this.lbl_View_Member_Payment_List.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_View_Member_Payment_List.Font = new System.Drawing.Font("Cambria", 34.2F);
            this.lbl_View_Member_Payment_List.ForeColor = System.Drawing.Color.Black;
            this.lbl_View_Member_Payment_List.Location = new System.Drawing.Point(273, 16);
            this.lbl_View_Member_Payment_List.Name = "lbl_View_Member_Payment_List";
            this.lbl_View_Member_Payment_List.Size = new System.Drawing.Size(707, 68);
            this.lbl_View_Member_Payment_List.TabIndex = 2;
            this.lbl_View_Member_Payment_List.Text = "View Member Payment List";
            // 
            // memberPaymentDetailsBindingSource
            // 
            this.memberPaymentDetailsBindingSource.DataMember = "Member_Payment_Details";
            this.memberPaymentDetailsBindingSource.DataSource = this.milky_Way_Dairy_App_DBDataSet5;
            // 
            // milky_Way_Dairy_App_DBDataSet5
            // 
            this.milky_Way_Dairy_App_DBDataSet5.DataSetName = "Milky_Way_Dairy_App_DBDataSet5";
            this.milky_Way_Dairy_App_DBDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // member_Payment_DetailsTableAdapter
            // 
            this.member_Payment_DetailsTableAdapter.ClearBeforeFill = true;
            // 
            // tb_Search_By
            // 
            this.tb_Search_By.Font = new System.Drawing.Font("Calibri", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Search_By.Location = new System.Drawing.Point(781, 138);
            this.tb_Search_By.MaxLength = 10;
            this.tb_Search_By.Name = "tb_Search_By";
            this.tb_Search_By.Size = new System.Drawing.Size(263, 48);
            this.tb_Search_By.TabIndex = 35;
            this.tb_Search_By.TextChanged += new System.EventHandler(this.tb_Search_By_TextChanged);
            this.tb_Search_By.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Num_OR_Only_Text);
            // 
            // cmb_Search_By
            // 
            this.cmb_Search_By.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Search_By.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Search_By.FormattingEnabled = true;
            this.cmb_Search_By.Items.AddRange(new object[] {
            "ID",
            "Name"});
            this.cmb_Search_By.Location = new System.Drawing.Point(455, 138);
            this.cmb_Search_By.Name = "cmb_Search_By";
            this.cmb_Search_By.Size = new System.Drawing.Size(255, 46);
            this.cmb_Search_By.TabIndex = 34;
            // 
            // lbl_Search_By
            // 
            this.lbl_Search_By.AutoSize = true;
            this.lbl_Search_By.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lbl_Search_By.Font = new System.Drawing.Font("Cambria", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Search_By.ForeColor = System.Drawing.Color.Black;
            this.lbl_Search_By.Location = new System.Drawing.Point(230, 141);
            this.lbl_Search_By.Name = "lbl_Search_By";
            this.lbl_Search_By.Size = new System.Drawing.Size(156, 38);
            this.lbl_Search_By.TabIndex = 33;
            this.lbl_Search_By.Text = "Search By";
            // 
            // dgv_Member_Payment_Details
            // 
            this.dgv_Member_Payment_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Member_Payment_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Member_Payment_Details.Location = new System.Drawing.Point(11, 207);
            this.dgv_Member_Payment_Details.Name = "dgv_Member_Payment_Details";
            this.dgv_Member_Payment_Details.RowTemplate.Height = 24;
            this.dgv_Member_Payment_Details.Size = new System.Drawing.Size(1226, 528);
            this.dgv_Member_Payment_Details.TabIndex = 32;
            // 
            // frm_View_Member_Payment_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1249, 745);
            this.Controls.Add(this.tb_Search_By);
            this.Controls.Add(this.cmb_Search_By);
            this.Controls.Add(this.lbl_Search_By);
            this.Controls.Add(this.dgv_Member_Payment_Details);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_View_Member_Payment_List";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Member Payment List";
            this.Load += new System.EventHandler(this.frm_View_Member_Payment_List_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memberPaymentDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.milky_Way_Dairy_App_DBDataSet5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Member_Payment_Details)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Label lbl_View_Member_Payment_List;
        private Milky_Way_Dairy_App_DBDataSet5 milky_Way_Dairy_App_DBDataSet5;
        private System.Windows.Forms.BindingSource memberPaymentDetailsBindingSource;
        private Milky_Way_Dairy_App_DBDataSet5TableAdapters.Member_Payment_DetailsTableAdapter member_Payment_DetailsTableAdapter;
        private System.Windows.Forms.TextBox tb_Search_By;
        private System.Windows.Forms.ComboBox cmb_Search_By;
        private System.Windows.Forms.Label lbl_Search_By;
        private System.Windows.Forms.DataGridView dgv_Member_Payment_Details;
    }
}
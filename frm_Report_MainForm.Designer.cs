namespace Milky_Way_Dairy_App
{
    partial class frm_Report_MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Report_MainForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Milk_Collection_Report = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_Stock_Report = new System.Windows.Forms.Button();
            this.btn_Expense_Report = new System.Windows.Forms.Button();
            this.btn_Customer_Payment_Report = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1141, 745);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Milk_Collection_Report
            // 
            this.btn_Milk_Collection_Report.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Milk_Collection_Report.Location = new System.Drawing.Point(309, 405);
            this.btn_Milk_Collection_Report.Name = "btn_Milk_Collection_Report";
            this.btn_Milk_Collection_Report.Size = new System.Drawing.Size(545, 63);
            this.btn_Milk_Collection_Report.TabIndex = 34;
            this.btn_Milk_Collection_Report.Text = "Milk Collection Report";
            this.btn_Milk_Collection_Report.UseVisualStyleBackColor = true;
            this.btn_Milk_Collection_Report.Click += new System.EventHandler(this.btn_Milk_Collection_Report_Click_1);
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 32;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click_1);
            // 
            // btn_Stock_Report
            // 
            this.btn_Stock_Report.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Stock_Report.Location = new System.Drawing.Point(309, 273);
            this.btn_Stock_Report.Name = "btn_Stock_Report";
            this.btn_Stock_Report.Size = new System.Drawing.Size(545, 63);
            this.btn_Stock_Report.TabIndex = 31;
            this.btn_Stock_Report.Text = "Stock Report";
            this.btn_Stock_Report.UseVisualStyleBackColor = true;
            this.btn_Stock_Report.Click += new System.EventHandler(this.btn_Stock_Report_Click_1);
            // 
            // btn_Expense_Report
            // 
            this.btn_Expense_Report.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Expense_Report.Location = new System.Drawing.Point(309, 151);
            this.btn_Expense_Report.Name = "btn_Expense_Report";
            this.btn_Expense_Report.Size = new System.Drawing.Size(545, 63);
            this.btn_Expense_Report.TabIndex = 30;
            this.btn_Expense_Report.Text = "Expense Report";
            this.btn_Expense_Report.UseVisualStyleBackColor = true;
            this.btn_Expense_Report.Click += new System.EventHandler(this.btn_Expense_Report_Click_1);
            // 
            // btn_Customer_Payment_Report
            // 
            this.btn_Customer_Payment_Report.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Customer_Payment_Report.Location = new System.Drawing.Point(309, 541);
            this.btn_Customer_Payment_Report.Name = "btn_Customer_Payment_Report";
            this.btn_Customer_Payment_Report.Size = new System.Drawing.Size(545, 63);
            this.btn_Customer_Payment_Report.TabIndex = 35;
            this.btn_Customer_Payment_Report.Text = "Customer Payment Report";
            this.btn_Customer_Payment_Report.UseVisualStyleBackColor = true;
            this.btn_Customer_Payment_Report.Click += new System.EventHandler(this.btn_Customer_Payment_Report_Click);
            // 
            // frm_Report_MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1142, 745);
            this.Controls.Add(this.btn_Customer_Payment_Report);
            this.Controls.Add(this.btn_Milk_Collection_Report);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Stock_Report);
            this.Controls.Add(this.btn_Expense_Report);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Report_MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Report_MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Milk_Collection_Report;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Button btn_Stock_Report;
        private System.Windows.Forms.Button btn_Expense_Report;
        private System.Windows.Forms.Button btn_Customer_Payment_Report;

    }
}
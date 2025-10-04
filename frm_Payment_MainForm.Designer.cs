namespace Milky_Way_Dairy_App
{
    partial class frm_Payment_MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Payment_MainForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Regular_Customer_Payment = new System.Windows.Forms.Button();
            this.btn_Customer_Payment = new System.Windows.Forms.Button();
            this.btn_Member_Payment = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1142, 745);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Regular_Customer_Payment
            // 
            this.btn_Regular_Customer_Payment.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Regular_Customer_Payment.Location = new System.Drawing.Point(291, 517);
            this.btn_Regular_Customer_Payment.Name = "btn_Regular_Customer_Payment";
            this.btn_Regular_Customer_Payment.Size = new System.Drawing.Size(544, 57);
            this.btn_Regular_Customer_Payment.TabIndex = 31;
            this.btn_Regular_Customer_Payment.Text = "Regular Customer Payment";
            this.btn_Regular_Customer_Payment.UseVisualStyleBackColor = true;
            this.btn_Regular_Customer_Payment.Click += new System.EventHandler(this.btn_Regular_Customer_Payment_Click_1);
            // 
            // btn_Customer_Payment
            // 
            this.btn_Customer_Payment.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Customer_Payment.Location = new System.Drawing.Point(291, 370);
            this.btn_Customer_Payment.Name = "btn_Customer_Payment";
            this.btn_Customer_Payment.Size = new System.Drawing.Size(544, 63);
            this.btn_Customer_Payment.TabIndex = 30;
            this.btn_Customer_Payment.Text = "Customer Payment";
            this.btn_Customer_Payment.UseVisualStyleBackColor = true;
            this.btn_Customer_Payment.Click += new System.EventHandler(this.btn_Customer_Payment_Click_1);
            // 
            // btn_Member_Payment
            // 
            this.btn_Member_Payment.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Member_Payment.Location = new System.Drawing.Point(291, 225);
            this.btn_Member_Payment.Name = "btn_Member_Payment";
            this.btn_Member_Payment.Size = new System.Drawing.Size(544, 63);
            this.btn_Member_Payment.TabIndex = 29;
            this.btn_Member_Payment.Text = "Member Payment";
            this.btn_Member_Payment.UseVisualStyleBackColor = true;
            this.btn_Member_Payment.Click += new System.EventHandler(this.btn_Member_Payment_Click);
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 28;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click_1);
            // 
            // frm_Payment_MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1142, 745);
            this.Controls.Add(this.btn_Regular_Customer_Payment);
            this.Controls.Add(this.btn_Customer_Payment);
            this.Controls.Add(this.btn_Member_Payment);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Payment_MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Regular_Customer_Payment;
        private System.Windows.Forms.Button btn_Customer_Payment;
        private System.Windows.Forms.Button btn_Member_Payment;
        private System.Windows.Forms.Button btn_Back;

    }
}
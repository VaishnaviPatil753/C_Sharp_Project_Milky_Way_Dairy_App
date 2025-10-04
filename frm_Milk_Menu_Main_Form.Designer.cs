namespace Milky_Way_Dairy_App
{
    partial class frm_Milk_Menu_Main_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Milk_Menu_Main_Form));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_R_Customer_Milk_Sales = new System.Windows.Forms.Button();
            this.btn_Milk_Collection = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1143, 745);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 27;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click_1);
            // 
            // btn_R_Customer_Milk_Sales
            // 
            this.btn_R_Customer_Milk_Sales.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_R_Customer_Milk_Sales.Location = new System.Drawing.Point(338, 392);
            this.btn_R_Customer_Milk_Sales.Name = "btn_R_Customer_Milk_Sales";
            this.btn_R_Customer_Milk_Sales.Size = new System.Drawing.Size(460, 63);
            this.btn_R_Customer_Milk_Sales.TabIndex = 26;
            this.btn_R_Customer_Milk_Sales.Text = "Customer Milk Sales ";
            this.btn_R_Customer_Milk_Sales.UseVisualStyleBackColor = true;
            this.btn_R_Customer_Milk_Sales.Click += new System.EventHandler(this.btn_R_Customer_Milk_Sales_Click_1);
            // 
            // btn_Milk_Collection
            // 
            this.btn_Milk_Collection.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Milk_Collection.Location = new System.Drawing.Point(338, 243);
            this.btn_Milk_Collection.Name = "btn_Milk_Collection";
            this.btn_Milk_Collection.Size = new System.Drawing.Size(460, 63);
            this.btn_Milk_Collection.TabIndex = 25;
            this.btn_Milk_Collection.Text = "Milk Collection";
            this.btn_Milk_Collection.UseVisualStyleBackColor = true;
            this.btn_Milk_Collection.Click += new System.EventHandler(this.btn_Milk_Collection_Click_1);
            // 
            // frm_Milk_Menu_Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1142, 745);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_R_Customer_Milk_Sales);
            this.Controls.Add(this.btn_Milk_Collection);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Milk_Menu_Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Milk Menu Main Form";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Button btn_R_Customer_Milk_Sales;
        private System.Windows.Forms.Button btn_Milk_Collection;

    }
}
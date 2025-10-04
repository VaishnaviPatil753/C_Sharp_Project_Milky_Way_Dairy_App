namespace Milky_Way_Dairy_App
{
    partial class frm_Setting_MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Setting_MainForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Set_Litter_Rate = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_Fat_Setting = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1142, 743);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Set_Litter_Rate
            // 
            this.btn_Set_Litter_Rate.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Set_Litter_Rate.Location = new System.Drawing.Point(324, 381);
            this.btn_Set_Litter_Rate.Name = "btn_Set_Litter_Rate";
            this.btn_Set_Litter_Rate.Size = new System.Drawing.Size(485, 63);
            this.btn_Set_Litter_Rate.TabIndex = 26;
            this.btn_Set_Litter_Rate.Text = "Set Litter Rate";
            this.btn_Set_Litter_Rate.UseVisualStyleBackColor = true;
            this.btn_Set_Litter_Rate.Click += new System.EventHandler(this.btn_Set_Litter_Rate_Click_1);
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_Back.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(12, 12);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(148, 68);
            this.btn_Back.TabIndex = 25;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click_1);
            // 
            // btn_Fat_Setting
            // 
            this.btn_Fat_Setting.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Fat_Setting.Location = new System.Drawing.Point(324, 256);
            this.btn_Fat_Setting.Name = "btn_Fat_Setting";
            this.btn_Fat_Setting.Size = new System.Drawing.Size(485, 63);
            this.btn_Fat_Setting.TabIndex = 24;
            this.btn_Fat_Setting.Text = "Fat Setting";
            this.btn_Fat_Setting.UseVisualStyleBackColor = true;
            this.btn_Fat_Setting.Click += new System.EventHandler(this.btn_Fat_Setting_Click);
            // 
            // frm_Setting_MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1142, 745);
            this.Controls.Add(this.btn_Set_Litter_Rate);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Fat_Setting);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Setting_MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setting MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Set_Litter_Rate;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Button btn_Fat_Setting;

    }
}
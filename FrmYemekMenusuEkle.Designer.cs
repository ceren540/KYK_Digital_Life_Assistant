namespace YurtYonetimSistemi
{
    partial class FrmYemekMenusuEkle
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
            this.txtKahvalti = new System.Windows.Forms.TextBox();
            this.txtAksam = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtKahvalti
            // 
            this.txtKahvalti.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKahvalti.Location = new System.Drawing.Point(12, 29);
            this.txtKahvalti.Name = "txtKahvalti";
            this.txtKahvalti.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKahvalti.Size = new System.Drawing.Size(527, 52);
            this.txtKahvalti.TabIndex = 0;
            // 
            // txtAksam
            // 
            this.txtAksam.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAksam.Location = new System.Drawing.Point(12, 104);
            this.txtAksam.Name = "txtAksam";
            this.txtAksam.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAksam.Size = new System.Drawing.Size(527, 52);
            this.txtAksam.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(124, 205);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 77);
            this.button1.TabIndex = 2;
            this.button1.Text = "Kaydet";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FrmYemekMenusuEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(566, 332);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtAksam);
            this.Controls.Add(this.txtKahvalti);
            this.Name = "FrmYemekMenusuEkle";
            this.Text = "FrmYemekMenusuEkle";
            this.Load += new System.EventHandler(this.FrmYemekMenusuEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKahvalti;
        private System.Windows.Forms.TextBox txtAksam;
        private System.Windows.Forms.Button button1;
    }
}
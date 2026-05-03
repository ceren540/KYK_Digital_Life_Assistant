using System;

namespace YurtYonetimSistemi
{
    partial class FrmYemekhane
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
            this.txtYorum = new System.Windows.Forms.TextBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.picStar1 = new System.Windows.Forms.PictureBox();
            this.picStar2 = new System.Windows.Forms.PictureBox();
            this.picStar3 = new System.Windows.Forms.PictureBox();
            this.picStar4 = new System.Windows.Forms.PictureBox();
            this.picStar5 = new System.Windows.Forms.PictureBox();
            this.cmbOgun = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblyemek = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picStar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtYorum
            // 
            this.txtYorum.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYorum.Location = new System.Drawing.Point(16, 320);
            this.txtYorum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtYorum.Name = "txtYorum";
            this.txtYorum.Size = new System.Drawing.Size(374, 38);
            this.txtYorum.TabIndex = 5;
            // 
            // btnGonder
            // 
            this.btnGonder.BackColor = System.Drawing.Color.LightBlue;
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.Location = new System.Drawing.Point(150, 362);
            this.btnGonder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(106, 56);
            this.btnGonder.TabIndex = 6;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // picStar1
            // 
            this.picStar1.Location = new System.Drawing.Point(16, 255);
            this.picStar1.Name = "picStar1";
            this.picStar1.Size = new System.Drawing.Size(70, 60);
            this.picStar1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStar1.TabIndex = 8;
            this.picStar1.TabStop = false;
            // 
            // picStar2
            // 
            this.picStar2.Location = new System.Drawing.Point(92, 255);
            this.picStar2.Name = "picStar2";
            this.picStar2.Size = new System.Drawing.Size(70, 60);
            this.picStar2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStar2.TabIndex = 9;
            this.picStar2.TabStop = false;
            // 
            // picStar3
            // 
            this.picStar3.Location = new System.Drawing.Point(168, 255);
            this.picStar3.Name = "picStar3";
            this.picStar3.Size = new System.Drawing.Size(70, 60);
            this.picStar3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStar3.TabIndex = 10;
            this.picStar3.TabStop = false;
            // 
            // picStar4
            // 
            this.picStar4.Location = new System.Drawing.Point(244, 255);
            this.picStar4.Name = "picStar4";
            this.picStar4.Size = new System.Drawing.Size(70, 60);
            this.picStar4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStar4.TabIndex = 11;
            this.picStar4.TabStop = false;
            // 
            // picStar5
            // 
            this.picStar5.Location = new System.Drawing.Point(320, 255);
            this.picStar5.Name = "picStar5";
            this.picStar5.Size = new System.Drawing.Size(70, 60);
            this.picStar5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStar5.TabIndex = 12;
            this.picStar5.TabStop = false;
            // 
            // cmbOgun
            // 
            this.cmbOgun.BackColor = System.Drawing.Color.SkyBlue;
            this.cmbOgun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgun.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbOgun.ForeColor = System.Drawing.Color.Black;
            this.cmbOgun.FormattingEnabled = true;
            this.cmbOgun.Location = new System.Drawing.Point(16, 182);
            this.cmbOgun.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbOgun.Name = "cmbOgun";
            this.cmbOgun.Size = new System.Drawing.Size(298, 44);
            this.cmbOgun.TabIndex = 3;
            this.cmbOgun.SelectedIndexChanged += new System.EventHandler(this.cmbOgun_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(88, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 40);
            this.label1.TabIndex = 13;
            this.label1.Text = "label1";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::YurtYonetimSistemi.Properties.Resources.spoon_and_fork_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(66, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // lblyemek
            // 
            this.lblyemek.AutoSize = true;
            this.lblyemek.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblyemek.Location = new System.Drawing.Point(13, 125);
            this.lblyemek.Name = "lblyemek";
            this.lblyemek.Size = new System.Drawing.Size(103, 40);
            this.lblyemek.TabIndex = 15;
            this.lblyemek.Text = "label2";
            // 
            // FrmYemekhane
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(409, 450);
            this.Controls.Add(this.lblyemek);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picStar5);
            this.Controls.Add(this.picStar4);
            this.Controls.Add(this.picStar3);
            this.Controls.Add(this.picStar2);
            this.Controls.Add(this.picStar1);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.txtYorum);
            this.Controls.Add(this.cmbOgun);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmYemekhane";
            this.Text = "FrmYemekhane";
            this.Load += new System.EventHandler(this.FrmYemekhane_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picStar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStar5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        

        #endregion
        private System.Windows.Forms.TextBox txtYorum;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.PictureBox picStar1;
        private System.Windows.Forms.PictureBox picStar2;
        private System.Windows.Forms.PictureBox picStar3;
        private System.Windows.Forms.PictureBox picStar4;
        private System.Windows.Forms.PictureBox picStar5;
        private System.Windows.Forms.ComboBox cmbOgun;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblyemek;
    }
}
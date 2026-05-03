namespace YurtYonetimSistemi
{
    partial class CamasirForm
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
            this.btnYenile = new System.Windows.Forms.Button();
            this.flowLayoutPanelMakine = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(203, 249);
            this.btnYenile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(162, 72);
            this.btnYenile.TabIndex = 1;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // flowLayoutPanelMakine
            // 
            this.flowLayoutPanelMakine.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanelMakine.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelMakine.Name = "flowLayoutPanelMakine";
            this.flowLayoutPanelMakine.Size = new System.Drawing.Size(600, 247);
            this.flowLayoutPanelMakine.TabIndex = 7;
            // 
            // CamasirForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.flowLayoutPanelMakine);
            this.Controls.Add(this.btnYenile);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CamasirForm";
            this.Text = "Çamaşırhane Durumu";
            this.Load += new System.EventHandler(this.CamasirForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelMakine;
    }
}
namespace GURPSRules
{
    partial class FormSocorros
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbNt = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblObs = new System.Windows.Forms.Label();
            this.lblHT = new System.Windows.Forms.Label();
            this.lblTempo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "NT";
            // 
            // cbNt
            // 
            this.cbNt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNt.FormattingEnabled = true;
            this.cbNt.Items.AddRange(new object[] {
            "0-1",
            "2-3",
            "4",
            "5",
            "6-7",
            "8",
            "9+"});
            this.cbNt.Location = new System.Drawing.Point(31, 6);
            this.cbNt.Name = "cbNt";
            this.cbNt.Size = new System.Drawing.Size(58, 21);
            this.cbNt.TabIndex = 1;
            this.cbNt.SelectedIndexChanged += new System.EventHandler(this.cbNt_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblObs);
            this.panel1.Controls.Add(this.lblHT);
            this.panel1.Controls.Add(this.lblTempo);
            this.panel1.Location = new System.Drawing.Point(6, 33);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 155);
            this.panel1.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(275, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Quantidade de PVs recuperados (mínimo de 1):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(394, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tempo de imobilização e preparo da vítima antes da rolagem de PS:";
            // 
            // lblObs
            // 
            this.lblObs.AutoSize = true;
            this.lblObs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObs.Location = new System.Drawing.Point(6, 69);
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(0, 13);
            this.lblObs.TabIndex = 3;
            // 
            // lblHT
            // 
            this.lblHT.AutoSize = true;
            this.lblHT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHT.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblHT.Location = new System.Drawing.Point(287, 41);
            this.lblHT.Name = "lblHT";
            this.lblHT.Size = new System.Drawing.Size(13, 13);
            this.lblHT.TabIndex = 1;
            this.lblHT.Text = "0";
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTempo.Location = new System.Drawing.Point(406, 12);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(13, 13);
            this.lblTempo.TabIndex = 0;
            this.lblTempo.Text = "0";
            // 
            // FormSocorros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 195);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbNt);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSocorros";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Primeiros Socorros";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbNt;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblHT;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.Label lblObs;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}
namespace GURPSRules
{
    partial class formToleranciaTemperatura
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
            this.pn = new System.Windows.Forms.Panel();
            this.lblCustoRTCalor = new System.Windows.Forms.Label();
            this.lblCustoRTFrio = new System.Windows.Forms.Label();
            this.lblCustoHT = new System.Windows.Forms.Label();
            this.nudRTCalor = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudRTFrio = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudHT = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblCusto = new System.Windows.Forms.Label();
            this.lblVariacao = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRTCalor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRTFrio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHT)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn
            // 
            this.pn.Controls.Add(this.lblCustoRTCalor);
            this.pn.Controls.Add(this.lblCustoRTFrio);
            this.pn.Controls.Add(this.label6);
            this.pn.Controls.Add(this.lblCustoHT);
            this.pn.Controls.Add(this.panel2);
            this.pn.Controls.Add(this.nudRTCalor);
            this.pn.Controls.Add(this.nudHT);
            this.pn.Controls.Add(this.label8);
            this.pn.Controls.Add(this.label7);
            this.pn.Controls.Add(this.nudRTFrio);
            this.pn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn.Location = new System.Drawing.Point(0, 0);
            this.pn.Name = "pn";
            this.pn.Size = new System.Drawing.Size(367, 162);
            this.pn.TabIndex = 0;
            // 
            // lblCustoRTCalor
            // 
            this.lblCustoRTCalor.AutoSize = true;
            this.lblCustoRTCalor.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoRTCalor.Location = new System.Drawing.Point(287, 62);
            this.lblCustoRTCalor.Name = "lblCustoRTCalor";
            this.lblCustoRTCalor.Size = new System.Drawing.Size(19, 13);
            this.lblCustoRTCalor.TabIndex = 16;
            this.lblCustoRTCalor.Text = "[0]";
            // 
            // lblCustoRTFrio
            // 
            this.lblCustoRTFrio.AutoSize = true;
            this.lblCustoRTFrio.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoRTFrio.Location = new System.Drawing.Point(287, 36);
            this.lblCustoRTFrio.Name = "lblCustoRTFrio";
            this.lblCustoRTFrio.Size = new System.Drawing.Size(19, 13);
            this.lblCustoRTFrio.TabIndex = 15;
            this.lblCustoRTFrio.Text = "[0]";
            // 
            // lblCustoHT
            // 
            this.lblCustoHT.AutoSize = true;
            this.lblCustoHT.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoHT.Location = new System.Drawing.Point(287, 10);
            this.lblCustoHT.Name = "lblCustoHT";
            this.lblCustoHT.Size = new System.Drawing.Size(25, 13);
            this.lblCustoHT.TabIndex = 14;
            this.lblCustoHT.Text = "[20]";
            // 
            // nudRTCalor
            // 
            this.nudRTCalor.Location = new System.Drawing.Point(239, 60);
            this.nudRTCalor.Name = "nudRTCalor";
            this.nudRTCalor.Size = new System.Drawing.Size(42, 20);
            this.nudRTCalor.TabIndex = 13;
            this.nudRTCalor.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(211, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Nível de Resistência a Temperatura (Calor)";
            // 
            // nudRTFrio
            // 
            this.nudRTFrio.Location = new System.Drawing.Point(239, 34);
            this.nudRTFrio.Name = "nudRTFrio";
            this.nudRTFrio.Size = new System.Drawing.Size(42, 20);
            this.nudRTFrio.TabIndex = 11;
            this.nudRTFrio.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(204, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Nível de Resistência a Temperatura (Frio)";
            // 
            // nudHT
            // 
            this.nudHT.Location = new System.Drawing.Point(239, 8);
            this.nudHT.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudHT.Name = "nudHT";
            this.nudHT.Size = new System.Drawing.Size(42, 20);
            this.nudHT.TabIndex = 9;
            this.nudHT.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudHT.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "HT do Personagem";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblCusto);
            this.panel2.Controls.Add(this.lblVariacao);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(12, 86);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(344, 64);
            this.panel2.TabIndex = 7;
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCusto.Location = new System.Drawing.Point(10, 38);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(37, 13);
            this.lblCusto.TabIndex = 9;
            this.lblCusto.Text = "Custo:";
            // 
            // lblVariacao
            // 
            this.lblVariacao.AutoSize = true;
            this.lblVariacao.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblVariacao.Location = new System.Drawing.Point(222, 12);
            this.lblVariacao.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblVariacao.Name = "lblVariacao";
            this.lblVariacao.Size = new System.Drawing.Size(25, 13);
            this.lblVariacao.TabIndex = 1;
            this.lblVariacao.Text = "000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Variação de temperatura suportada";
            // 
            // formToleranciaTemperatura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(367, 162);
            this.Controls.Add(this.pn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formToleranciaTemperatura";
            this.ShowIcon = false;
            this.Text = "Tolerância a Temperatura";
            this.pn.ResumeLayout(false);
            this.pn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRTCalor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRTFrio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHT)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pn;
        private System.Windows.Forms.NumericUpDown nudRTCalor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudRTFrio;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudHT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblVariacao;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCustoRTCalor;
        private System.Windows.Forms.Label lblCustoRTFrio;
        private System.Windows.Forms.Label lblCustoHT;
        private System.Windows.Forms.Label lblCusto;
    }
}
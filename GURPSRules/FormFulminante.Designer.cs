namespace GURPSRules
{
    partial class FormFulminante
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudRolagem = new System.Windows.Forms.NumericUpDown();
            this.lblGFulminante = new System.Windows.Forms.Label();
            this.lblGFulmCabeca = new System.Windows.Forms.Label();
            this.lblFalha = new System.Windows.Forms.Label();
            this.lblFalhaDesarmado = new System.Windows.Forms.Label();
            this.lblFalhaMagia = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRolagem)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(260, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecione a rolagem obtida e leia o resultado da ação";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.nudRolagem);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1378, 35);
            this.panel1.TabIndex = 2;
            // 
            // nudRolagem
            // 
            this.nudRolagem.Location = new System.Drawing.Point(269, 7);
            this.nudRolagem.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudRolagem.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudRolagem.Name = "nudRolagem";
            this.nudRolagem.Size = new System.Drawing.Size(43, 20);
            this.nudRolagem.TabIndex = 1;
            this.nudRolagem.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudRolagem.ValueChanged += new System.EventHandler(this.cb_SelectedIndexChanged);
            // 
            // lblGFulminante
            // 
            this.lblGFulminante.AutoSize = true;
            this.lblGFulminante.Location = new System.Drawing.Point(6, 24);
            this.lblGFulminante.Name = "lblGFulminante";
            this.lblGFulminante.Size = new System.Drawing.Size(35, 13);
            this.lblGFulminante.TabIndex = 0;
            this.lblGFulminante.Text = "label2";
            // 
            // lblGFulmCabeca
            // 
            this.lblGFulmCabeca.AutoSize = true;
            this.lblGFulmCabeca.Location = new System.Drawing.Point(6, 28);
            this.lblGFulmCabeca.Name = "lblGFulmCabeca";
            this.lblGFulmCabeca.Size = new System.Drawing.Size(35, 13);
            this.lblGFulmCabeca.TabIndex = 0;
            this.lblGFulmCabeca.Text = "label2";
            // 
            // lblFalha
            // 
            this.lblFalha.AutoSize = true;
            this.lblFalha.Location = new System.Drawing.Point(6, 24);
            this.lblFalha.Name = "lblFalha";
            this.lblFalha.Size = new System.Drawing.Size(35, 13);
            this.lblFalha.TabIndex = 0;
            this.lblFalha.Text = "label3";
            // 
            // lblFalhaDesarmado
            // 
            this.lblFalhaDesarmado.AutoSize = true;
            this.lblFalhaDesarmado.Location = new System.Drawing.Point(6, 28);
            this.lblFalhaDesarmado.Name = "lblFalhaDesarmado";
            this.lblFalhaDesarmado.Size = new System.Drawing.Size(35, 13);
            this.lblFalhaDesarmado.TabIndex = 0;
            this.lblFalhaDesarmado.Text = "label4";
            // 
            // lblFalhaMagia
            // 
            this.lblFalhaMagia.AutoSize = true;
            this.lblFalhaMagia.Location = new System.Drawing.Point(5, 29);
            this.lblFalhaMagia.Name = "lblFalhaMagia";
            this.lblFalhaMagia.Size = new System.Drawing.Size(35, 13);
            this.lblFalhaMagia.TabIndex = 0;
            this.lblFalhaMagia.Text = "label5";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.PaleGreen;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblGFulminante);
            this.panel2.Location = new System.Drawing.Point(0, 41);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(681, 91);
            this.panel2.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(266, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Golpe Fulminante (sem direito a Defesa Ativa)";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.lblGFulmCabeca);
            this.panel3.Location = new System.Drawing.Point(0, 138);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(681, 100);
            this.panel3.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(331, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Golpe Fulminante na Cabeça (sem direito a Defesa Ativa)";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightSalmon;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.lblFalha);
            this.panel4.Location = new System.Drawing.Point(687, 41);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(681, 91);
            this.panel4.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(203, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Falha Crítica em Ataque com Arma";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Coral;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.lblFalhaDesarmado);
            this.panel5.Controls.Add(this.label5);
            this.panel5.Location = new System.Drawing.Point(687, 138);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(681, 100);
            this.panel5.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(211, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Falha Crítica com Golpe Desarmado";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.IndianRed;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.Controls.Add(this.lblFalhaMagia);
            this.panel6.Controls.Add(this.label7);
            this.panel6.Location = new System.Drawing.Point(687, 244);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(681, 100);
            this.panel6.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(216, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "Falha Crítica em Operações Mágicas";
            // 
            // FormFulminante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1378, 543);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormFulminante";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Tabelas de Sucessos Decisivos e Falhas Críticas";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRolagem)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblGFulminante;
        private System.Windows.Forms.Label lblGFulmCabeca;
        private System.Windows.Forms.Label lblFalha;
        private System.Windows.Forms.Label lblFalhaDesarmado;
        private System.Windows.Forms.Label lblFalhaMagia;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudRolagem;
    }
}
namespace GURPSRules
{
    partial class FormReguaVelocidadeDistancia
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
            this.lblRedutorMT = new System.Windows.Forms.Label();
            this.lblT = new System.Windows.Forms.Label();
            this.lblD = new System.Windows.Forms.Label();
            this.lblV = new System.Windows.Forms.Label();
            this.lblRedutorVelDist = new System.Windows.Forms.Label();
            this.lblVelocidade = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRedutorFinal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ckForma = new System.Windows.Forms.CheckBox();
            this.nudTamanho = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudDistancia = new System.Windows.Forms.NumericUpDown();
            this.nudVelocidade = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRedutorMT
            // 
            this.lblRedutorMT.AutoSize = true;
            this.lblRedutorMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedutorMT.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblRedutorMT.Location = new System.Drawing.Point(461, 9);
            this.lblRedutorMT.Name = "lblRedutorMT";
            this.lblRedutorMT.Size = new System.Drawing.Size(13, 13);
            this.lblRedutorMT.TabIndex = 2;
            this.lblRedutorMT.Text = "0";
            this.lblRedutorMT.TextChanged += new System.EventHandler(this.lblRedutorVelDist_TextChanged);
            // 
            // lblT
            // 
            this.lblT.AutoSize = true;
            this.lblT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblT.Location = new System.Drawing.Point(18, 9);
            this.lblT.Name = "lblT";
            this.lblT.Size = new System.Drawing.Size(105, 13);
            this.lblT.TabIndex = 3;
            this.lblT.Text = "Tamanho do alvo";
            // 
            // lblD
            // 
            this.lblD.AutoSize = true;
            this.lblD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblD.Location = new System.Drawing.Point(6, 26);
            this.lblD.Name = "lblD";
            this.lblD.Size = new System.Drawing.Size(121, 13);
            this.lblD.TabIndex = 6;
            this.lblD.Text = "Distância até o alvo";
            // 
            // lblV
            // 
            this.lblV.AutoSize = true;
            this.lblV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblV.Location = new System.Drawing.Point(6, 58);
            this.lblV.Name = "lblV";
            this.lblV.Size = new System.Drawing.Size(266, 13);
            this.lblV.TabIndex = 9;
            this.lblV.Text = "Velocidade em m/s (se estiver em movimento)";
            // 
            // lblRedutorVelDist
            // 
            this.lblRedutorVelDist.AutoSize = true;
            this.lblRedutorVelDist.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedutorVelDist.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblRedutorVelDist.Location = new System.Drawing.Point(449, 40);
            this.lblRedutorVelDist.Name = "lblRedutorVelDist";
            this.lblRedutorVelDist.Size = new System.Drawing.Size(13, 13);
            this.lblRedutorVelDist.TabIndex = 8;
            this.lblRedutorVelDist.Text = "0";
            this.lblRedutorVelDist.TextChanged += new System.EventHandler(this.lblRedutorVelDist_TextChanged);
            // 
            // lblVelocidade
            // 
            this.lblVelocidade.AutoSize = true;
            this.lblVelocidade.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblVelocidade.Location = new System.Drawing.Point(342, 58);
            this.lblVelocidade.Name = "lblVelocidade";
            this.lblVelocidade.Size = new System.Drawing.Size(13, 13);
            this.lblVelocidade.TabIndex = 7;
            this.lblVelocidade.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblRedutorFinal);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 156);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(567, 51);
            this.panel1.TabIndex = 10;
            // 
            // lblRedutorFinal
            // 
            this.lblRedutorFinal.AutoSize = true;
            this.lblRedutorFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedutorFinal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRedutorFinal.Location = new System.Drawing.Point(99, 18);
            this.lblRedutorFinal.Name = "lblRedutorFinal";
            this.lblRedutorFinal.Size = new System.Drawing.Size(14, 13);
            this.lblRedutorFinal.TabIndex = 11;
            this.lblRedutorFinal.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Modificador:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift Condensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(18, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(541, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Se o alvo for muito menor em uma de suas dimensões, como uma corda ou galho, util" +
    "ize a menor dimensão!";
            // 
            // ckForma
            // 
            this.ckForma.AutoSize = true;
            this.ckForma.Location = new System.Drawing.Point(226, 8);
            this.ckForma.Name = "ckForma";
            this.ckForma.Size = new System.Drawing.Size(172, 17);
            this.ckForma.TabIndex = 13;
            this.ckForma.Text = "Forma de esfera, caixa ou gota";
            this.ckForma.UseVisualStyleBackColor = true;
            this.ckForma.CheckedChanged += new System.EventHandler(this.ckForma_CheckedChanged);
            // 
            // nudTamanho
            // 
            this.nudTamanho.DecimalPlaces = 3;
            this.nudTamanho.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudTamanho.Location = new System.Drawing.Point(144, 7);
            this.nudTamanho.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.nudTamanho.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudTamanho.Name = "nudTamanho";
            this.nudTamanho.Size = new System.Drawing.Size(55, 20);
            this.nudTamanho.TabIndex = 14;
            this.nudTamanho.Value = new decimal(new int[] {
            180,
            0,
            0,
            131072});
            this.nudTamanho.ValueChanged += new System.EventHandler(this.tbTamanho_Scroll);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(201, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "m";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(198, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(15, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "m";
            // 
            // nudDistancia
            // 
            this.nudDistancia.Location = new System.Drawing.Point(134, 24);
            this.nudDistancia.Maximum = new decimal(new int[] {
            1001,
            0,
            0,
            0});
            this.nudDistancia.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDistancia.Name = "nudDistancia";
            this.nudDistancia.Size = new System.Drawing.Size(58, 20);
            this.nudDistancia.TabIndex = 16;
            this.nudDistancia.ThousandsSeparator = true;
            this.nudDistancia.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.nudDistancia.ValueChanged += new System.EventHandler(this.tbDistancia_Scroll);
            // 
            // nudVelocidade
            // 
            this.nudVelocidade.Location = new System.Drawing.Point(279, 56);
            this.nudVelocidade.Maximum = new decimal(new int[] {
            1501,
            0,
            0,
            0});
            this.nudVelocidade.Name = "nudVelocidade";
            this.nudVelocidade.Size = new System.Drawing.Size(57, 20);
            this.nudVelocidade.TabIndex = 18;
            this.nudVelocidade.ThousandsSeparator = true;
            this.nudVelocidade.ValueChanged += new System.EventHandler(this.tbVelocidade_Scroll);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblD);
            this.groupBox1.Controls.Add(this.nudVelocidade);
            this.groupBox1.Controls.Add(this.lblRedutorVelDist);
            this.groupBox1.Controls.Add(this.lblVelocidade);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblV);
            this.groupBox1.Controls.Add(this.nudDistancia);
            this.groupBox1.Location = new System.Drawing.Point(12, 59);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(547, 88);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Distância e Velocidade";
            // 
            // FormReguaVelocidadeDistancia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(567, 207);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudTamanho);
            this.Controls.Add(this.ckForma);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblT);
            this.Controls.Add(this.lblRedutorMT);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "FormReguaVelocidadeDistancia";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Régua Tamanho x Velocidade x Distância para Ataques à Distância";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblRedutorMT;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.Label lblD;
        private System.Windows.Forms.Label lblV;
        private System.Windows.Forms.Label lblRedutorVelDist;
        private System.Windows.Forms.Label lblVelocidade;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblRedutorFinal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ckForma;
        private System.Windows.Forms.NumericUpDown nudTamanho;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDistancia;
        private System.Windows.Forms.NumericUpDown nudVelocidade;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
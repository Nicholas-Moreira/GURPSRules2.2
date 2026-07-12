namespace GURPSRules
{
    partial class FormCrescimento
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
            this.nudNivel = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.lblAltura = new System.Windows.Forms.Label();
            this.lblAlcance = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblST = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblCustoSTAdicional = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.lblCustoSTPadrao = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.nudSTPadrao = new System.Windows.Forms.NumericUpDown();
            this.lblCustoVantagem = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblAlturaNormal = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.ckTamanhoMaximo = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTempo = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblDesconto = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSTPadrao)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(196, 33);
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(39, 20);
            this.nudNivel.TabIndex = 0;
            this.nudNivel.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudNivel.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nivel de Crescimento ou MT máximo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Custo Total:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(102, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Altura máxima:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Alcance máximo dos braços:";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(86, 15);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 5;
            this.lblCusto.Text = "0";
            // 
            // lblAltura
            // 
            this.lblAltura.AutoSize = true;
            this.lblAltura.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltura.ForeColor = System.Drawing.Color.Navy;
            this.lblAltura.Location = new System.Drawing.Point(180, 13);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(24, 13);
            this.lblAltura.TabIndex = 6;
            this.lblAltura.Text = "2 m";
            // 
            // lblAlcance
            // 
            this.lblAlcance.AutoSize = true;
            this.lblAlcance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlcance.ForeColor = System.Drawing.Color.Navy;
            this.lblAlcance.Location = new System.Drawing.Point(180, 39);
            this.lblAlcance.Name = "lblAlcance";
            this.lblAlcance.Size = new System.Drawing.Size(13, 13);
            this.lblAlcance.TabIndex = 7;
            this.lblAlcance.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(57, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "MT normal do personagem:";
            // 
            // lblST
            // 
            this.lblST.AutoSize = true;
            this.lblST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblST.ForeColor = System.Drawing.Color.Navy;
            this.lblST.Location = new System.Drawing.Point(181, 41);
            this.lblST.Name = "lblST";
            this.lblST.Size = new System.Drawing.Size(13, 13);
            this.lblST.TabIndex = 11;
            this.lblST.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 41);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(170, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "ST para sustentar a altura máxima:";
            // 
            // lblCustoSTAdicional
            // 
            this.lblCustoSTAdicional.AutoSize = true;
            this.lblCustoSTAdicional.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoSTAdicional.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoSTAdicional.Location = new System.Drawing.Point(331, 41);
            this.lblCustoSTAdicional.Name = "lblCustoSTAdicional";
            this.lblCustoSTAdicional.Size = new System.Drawing.Size(14, 13);
            this.lblCustoSTAdicional.TabIndex = 13;
            this.lblCustoSTAdicional.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(252, 41);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 12;
            this.label9.Text = "Custo adicional:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblDesconto);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.lblCustoSTPadrao);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.nudSTPadrao);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.lblST);
            this.panel1.Controls.Add(this.lblCustoSTAdicional);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(11, 160);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(451, 117);
            this.panel1.TabIndex = 15;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label13.Location = new System.Drawing.Point(6, 70);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(408, 26);
            this.label13.TabIndex = 19;
            this.label13.Text = "Obs.: Aumentando a ST com a altura, obtém-se um desconto no custo da ST adicional" +
    "\n igual a 10% por nível, até o limite de 80%!";
            // 
            // lblCustoSTPadrao
            // 
            this.lblCustoSTPadrao.AutoSize = true;
            this.lblCustoSTPadrao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoSTPadrao.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoSTPadrao.Location = new System.Drawing.Point(331, 11);
            this.lblCustoSTPadrao.Name = "lblCustoSTPadrao";
            this.lblCustoSTPadrao.Size = new System.Drawing.Size(21, 13);
            this.lblCustoSTPadrao.TabIndex = 18;
            this.lblCustoSTPadrao.Text = "20";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label14.Location = new System.Drawing.Point(229, 11);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(105, 13);
            this.label14.TabIndex = 17;
            this.label14.Text = "Custo da ST padrão:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(44, 11);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(134, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "ST Padrão do personagem";
            // 
            // nudSTPadrao
            // 
            this.nudSTPadrao.Location = new System.Drawing.Point(184, 9);
            this.nudSTPadrao.Name = "nudSTPadrao";
            this.nudSTPadrao.Size = new System.Drawing.Size(39, 20);
            this.nudSTPadrao.TabIndex = 15;
            this.nudSTPadrao.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudSTPadrao.ValueChanged += new System.EventHandler(this.nudSTPadrao_ValueChanged);
            // 
            // lblCustoVantagem
            // 
            this.lblCustoVantagem.AutoSize = true;
            this.lblCustoVantagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoVantagem.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoVantagem.Location = new System.Drawing.Point(401, 35);
            this.lblCustoVantagem.Name = "lblCustoVantagem";
            this.lblCustoVantagem.Size = new System.Drawing.Size(14, 13);
            this.lblCustoVantagem.TabIndex = 17;
            this.lblCustoVantagem.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label8.Location = new System.Drawing.Point(241, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(163, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Custo da vantagem Crescimento:";
            // 
            // lblAlturaNormal
            // 
            this.lblAlturaNormal.AutoSize = true;
            this.lblAlturaNormal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlturaNormal.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblAlturaNormal.Location = new System.Drawing.Point(401, 9);
            this.lblAlturaNormal.Name = "lblAlturaNormal";
            this.lblAlturaNormal.Size = new System.Drawing.Size(27, 13);
            this.lblAlturaNormal.TabIndex = 19;
            this.lblAlturaNormal.Text = "2 m";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label10.Location = new System.Drawing.Point(277, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(127, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "Altura máxima para o MT:";
            // 
            // ckTamanhoMaximo
            // 
            this.ckTamanhoMaximo.AutoSize = true;
            this.ckTamanhoMaximo.Location = new System.Drawing.Point(260, 118);
            this.ckTamanhoMaximo.Name = "ckTamanhoMaximo";
            this.ckTamanhoMaximo.Size = new System.Drawing.Size(195, 30);
            this.ckTamanhoMaximo.TabIndex = 15;
            this.ckTamanhoMaximo.Text = "O personagem só pode assumir o\ntamanho máximo, de uma vez [+0%]";
            this.ckTamanhoMaximo.UseVisualStyleBackColor = true;
            this.ckTamanhoMaximo.CheckedChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblCusto);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 290);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(470, 46);
            this.panel2.TabIndex = 20;
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.ForeColor = System.Drawing.Color.Navy;
            this.lblTempo.Location = new System.Drawing.Point(180, 65);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(33, 13);
            this.lblTempo.TabIndex = 22;
            this.lblTempo.Text = "0 seg";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 65);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(174, 13);
            this.label11.TabIndex = 21;
            this.label11.Text = "Tempo para atingir a altura máxima:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblTempo);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.lblAltura);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.lblAlcance);
            this.panel3.Location = new System.Drawing.Point(11, 59);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(243, 95);
            this.panel3.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(196, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "0";
            // 
            // lblDesconto
            // 
            this.lblDesconto.AutoSize = true;
            this.lblDesconto.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDesconto.Location = new System.Drawing.Point(366, 41);
            this.lblDesconto.Name = "lblDesconto";
            this.lblDesconto.Size = new System.Drawing.Size(57, 13);
            this.lblDesconto.TabIndex = 20;
            this.lblDesconto.Text = "(desconto)";
            // 
            // FormCrescimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 336);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.ckTamanhoMaximo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblAlturaNormal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudNivel);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblCustoVantagem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormCrescimento";
            this.ShowIcon = false;
            this.Text = "Criando Gigantes";
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSTPadrao)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Label lblAlcance;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblST;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblCustoSTAdicional;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCustoVantagem;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblAlturaNormal;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox ckTamanhoMaximo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCustoSTPadrao;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nudSTPadrao;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblDesconto;
    }
}
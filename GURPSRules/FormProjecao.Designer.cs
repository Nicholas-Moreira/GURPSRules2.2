namespace GURPSRules
{
    partial class FormProjecao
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
            this.gbAtaque = new System.Windows.Forms.GroupBox();
            this.rbOutros = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.pnPenetracao = new System.Windows.Forms.Panel();
            this.rbNaoRD = new System.Windows.Forms.RadioButton();
            this.rbSimRD = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.rbCorte = new System.Windows.Forms.RadioButton();
            this.rbContusao = new System.Windows.Forms.RadioButton();
            this.gbAlvo = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.gbEfeitos = new System.Windows.Forms.GroupBox();
            this.lblEfeitos = new System.Windows.Forms.Label();
            this.nudDano = new System.Windows.Forms.NumericUpDown();
            this.nudPV = new System.Windows.Forms.NumericUpDown();
            this.gbAtaque.SuspendLayout();
            this.pnPenetracao.SuspendLayout();
            this.gbAlvo.SuspendLayout();
            this.gbEfeitos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDano)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).BeginInit();
            this.SuspendLayout();
            // 
            // gbAtaque
            // 
            this.gbAtaque.Controls.Add(this.nudDano);
            this.gbAtaque.Controls.Add(this.rbOutros);
            this.gbAtaque.Controls.Add(this.label2);
            this.gbAtaque.Controls.Add(this.pnPenetracao);
            this.gbAtaque.Controls.Add(this.rbCorte);
            this.gbAtaque.Controls.Add(this.rbContusao);
            this.gbAtaque.Location = new System.Drawing.Point(12, 12);
            this.gbAtaque.Name = "gbAtaque";
            this.gbAtaque.Size = new System.Drawing.Size(301, 126);
            this.gbAtaque.TabIndex = 0;
            this.gbAtaque.TabStop = false;
            this.gbAtaque.Text = "Ataque";
            // 
            // rbOutros
            // 
            this.rbOutros.AutoSize = true;
            this.rbOutros.Location = new System.Drawing.Point(142, 19);
            this.rbOutros.Name = "rbOutros";
            this.rbOutros.Size = new System.Drawing.Size(155, 17);
            this.rbOutros.TabIndex = 5;
            this.rbOutros.TabStop = true;
            this.rbOutros.Text = "Jato D\'Água, Empurrão, etc";
            this.rbOutros.UseVisualStyleBackColor = true;
            this.rbOutros.CheckedChanged += new System.EventHandler(this.rbContusao_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Quantidade de dano (sem subtrair a RD)";
            // 
            // pnPenetracao
            // 
            this.pnPenetracao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnPenetracao.Controls.Add(this.rbNaoRD);
            this.pnPenetracao.Controls.Add(this.rbSimRD);
            this.pnPenetracao.Controls.Add(this.label1);
            this.pnPenetracao.Enabled = false;
            this.pnPenetracao.Location = new System.Drawing.Point(10, 42);
            this.pnPenetracao.Name = "pnPenetracao";
            this.pnPenetracao.Size = new System.Drawing.Size(285, 42);
            this.pnPenetracao.TabIndex = 2;
            // 
            // rbNaoRD
            // 
            this.rbNaoRD.AutoSize = true;
            this.rbNaoRD.Checked = true;
            this.rbNaoRD.Location = new System.Drawing.Point(219, 9);
            this.rbNaoRD.Name = "rbNaoRD";
            this.rbNaoRD.Size = new System.Drawing.Size(45, 17);
            this.rbNaoRD.TabIndex = 3;
            this.rbNaoRD.TabStop = true;
            this.rbNaoRD.Text = "Não";
            this.rbNaoRD.UseVisualStyleBackColor = true;
            this.rbNaoRD.CheckedChanged += new System.EventHandler(this.rbContusao_CheckedChanged);
            // 
            // rbSimRD
            // 
            this.rbSimRD.AutoSize = true;
            this.rbSimRD.Location = new System.Drawing.Point(155, 9);
            this.rbSimRD.Name = "rbSimRD";
            this.rbSimRD.Size = new System.Drawing.Size(42, 17);
            this.rbSimRD.TabIndex = 2;
            this.rbSimRD.TabStop = true;
            this.rbSimRD.Text = "Sim";
            this.rbSimRD.UseVisualStyleBackColor = true;
            this.rbSimRD.CheckedChanged += new System.EventHandler(this.rbContusao_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Houve penetração da RD?";
            // 
            // rbCorte
            // 
            this.rbCorte.AutoSize = true;
            this.rbCorte.Location = new System.Drawing.Point(86, 19);
            this.rbCorte.Name = "rbCorte";
            this.rbCorte.Size = new System.Drawing.Size(50, 17);
            this.rbCorte.TabIndex = 1;
            this.rbCorte.TabStop = true;
            this.rbCorte.Text = "Corte";
            this.rbCorte.UseVisualStyleBackColor = true;
            this.rbCorte.CheckedChanged += new System.EventHandler(this.rbContusao_CheckedChanged);
            // 
            // rbContusao
            // 
            this.rbContusao.AutoSize = true;
            this.rbContusao.Checked = true;
            this.rbContusao.Location = new System.Drawing.Point(10, 19);
            this.rbContusao.Name = "rbContusao";
            this.rbContusao.Size = new System.Drawing.Size(70, 17);
            this.rbContusao.TabIndex = 0;
            this.rbContusao.TabStop = true;
            this.rbContusao.Text = "Contusão";
            this.rbContusao.UseVisualStyleBackColor = true;
            this.rbContusao.CheckedChanged += new System.EventHandler(this.rbContusao_CheckedChanged);
            // 
            // gbAlvo
            // 
            this.gbAlvo.Controls.Add(this.nudPV);
            this.gbAlvo.Controls.Add(this.label3);
            this.gbAlvo.Location = new System.Drawing.Point(12, 144);
            this.gbAlvo.Name = "gbAlvo";
            this.gbAlvo.Size = new System.Drawing.Size(301, 51);
            this.gbAlvo.TabIndex = 1;
            this.gbAlvo.TabStop = false;
            this.gbAlvo.Text = "Alvo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(21, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "PV";
            // 
            // gbEfeitos
            // 
            this.gbEfeitos.Controls.Add(this.lblEfeitos);
            this.gbEfeitos.Location = new System.Drawing.Point(13, 201);
            this.gbEfeitos.Name = "gbEfeitos";
            this.gbEfeitos.Size = new System.Drawing.Size(301, 219);
            this.gbEfeitos.TabIndex = 2;
            this.gbEfeitos.TabStop = false;
            this.gbEfeitos.Text = "Efeitos";
            // 
            // lblEfeitos
            // 
            this.lblEfeitos.AutoSize = true;
            this.lblEfeitos.ForeColor = System.Drawing.Color.Navy;
            this.lblEfeitos.Location = new System.Drawing.Point(6, 26);
            this.lblEfeitos.Name = "lblEfeitos";
            this.lblEfeitos.Size = new System.Drawing.Size(39, 13);
            this.lblEfeitos.TabIndex = 5;
            this.lblEfeitos.Text = "Efeitos";
            // 
            // nudDano
            // 
            this.nudDano.Location = new System.Drawing.Point(210, 95);
            this.nudDano.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDano.Name = "nudDano";
            this.nudDano.Size = new System.Drawing.Size(47, 20);
            this.nudDano.TabIndex = 6;
            this.nudDano.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDano.ValueChanged += new System.EventHandler(this.tbDano_TextChanged);
            // 
            // nudPV
            // 
            this.nudPV.Location = new System.Drawing.Point(33, 19);
            this.nudPV.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPV.Name = "nudPV";
            this.nudPV.Size = new System.Drawing.Size(47, 20);
            this.nudPV.TabIndex = 7;
            this.nudPV.Value = new decimal(new int[] {
            13,
            0,
            0,
            0});
            this.nudPV.ValueChanged += new System.EventHandler(this.tbDano_TextChanged);
            // 
            // FormProjecao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(326, 431);
            this.Controls.Add(this.gbEfeitos);
            this.Controls.Add(this.gbAlvo);
            this.Controls.Add(this.gbAtaque);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormProjecao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Projeção";
            this.gbAtaque.ResumeLayout(false);
            this.gbAtaque.PerformLayout();
            this.pnPenetracao.ResumeLayout(false);
            this.pnPenetracao.PerformLayout();
            this.gbAlvo.ResumeLayout(false);
            this.gbAlvo.PerformLayout();
            this.gbEfeitos.ResumeLayout(false);
            this.gbEfeitos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDano)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAtaque;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnPenetracao;
        private System.Windows.Forms.RadioButton rbNaoRD;
        private System.Windows.Forms.RadioButton rbSimRD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbCorte;
        private System.Windows.Forms.RadioButton rbContusao;
        private System.Windows.Forms.GroupBox gbAlvo;
        private System.Windows.Forms.RadioButton rbOutros;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbEfeitos;
        private System.Windows.Forms.Label lblEfeitos;
        private System.Windows.Forms.NumericUpDown nudDano;
        private System.Windows.Forms.NumericUpDown nudPV;
    }
}
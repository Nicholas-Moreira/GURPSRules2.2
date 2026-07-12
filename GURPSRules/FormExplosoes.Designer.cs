namespace GURPSRules
{
    partial class FormExplosoes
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
            this.gbxDispersao = new System.Windows.Forms.GroupBox();
            this.nudDirecao = new System.Windows.Forms.NumericUpDown();
            this.nudMargem = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblMargem = new System.Windows.Forms.Label();
            this.ckSituacao = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxDano = new System.Windows.Forms.TextBox();
            this.tbxFragmentacao = new System.Windows.Forms.TextBox();
            this.lblObs = new System.Windows.Forms.Label();
            this.lbxDano = new System.Windows.Forms.ListBox();
            this.lblFragmentacao = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblRaio = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gbArmas = new System.Windows.Forms.GroupBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.tbProcura = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnFrag1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gbxDispersao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirecao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMargem)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbArmas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnFrag1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxDispersao
            // 
            this.gbxDispersao.Controls.Add(this.nudDirecao);
            this.gbxDispersao.Controls.Add(this.nudMargem);
            this.gbxDispersao.Controls.Add(this.panel1);
            this.gbxDispersao.Controls.Add(this.ckSituacao);
            this.gbxDispersao.Controls.Add(this.label3);
            this.gbxDispersao.Controls.Add(this.label4);
            this.gbxDispersao.Location = new System.Drawing.Point(7, 356);
            this.gbxDispersao.Name = "gbxDispersao";
            this.gbxDispersao.Size = new System.Drawing.Size(749, 163);
            this.gbxDispersao.TabIndex = 0;
            this.gbxDispersao.TabStop = false;
            this.gbxDispersao.Text = "Dispersão da explosão";
            // 
            // nudDirecao
            // 
            this.nudDirecao.Location = new System.Drawing.Point(325, 52);
            this.nudDirecao.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudDirecao.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDirecao.Name = "nudDirecao";
            this.nudDirecao.Size = new System.Drawing.Size(41, 20);
            this.nudDirecao.TabIndex = 16;
            this.nudDirecao.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDirecao.ValueChanged += new System.EventHandler(this.Explosao_Recalcular);
            // 
            // nudMargem
            // 
            this.nudMargem.Location = new System.Drawing.Point(519, 25);
            this.nudMargem.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudMargem.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMargem.Name = "nudMargem";
            this.nudMargem.Size = new System.Drawing.Size(41, 20);
            this.nudMargem.TabIndex = 15;
            this.nudMargem.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMargem.ValueChanged += new System.EventHandler(this.Explosao_Recalcular);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblMargem);
            this.panel1.Location = new System.Drawing.Point(9, 109);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(726, 43);
            this.panel1.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Dispersão:";
            // 
            // lblMargem
            // 
            this.lblMargem.AutoSize = true;
            this.lblMargem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMargem.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMargem.Location = new System.Drawing.Point(80, 13);
            this.lblMargem.Name = "lblMargem";
            this.lblMargem.Size = new System.Drawing.Size(101, 13);
            this.lblMargem.TabIndex = 11;
            this.lblMargem.Text = "1 m à frente do alvo";
            // 
            // ckSituacao
            // 
            this.ckSituacao.AutoSize = true;
            this.ckSituacao.Location = new System.Drawing.Point(9, 78);
            this.ckSituacao.Name = "ckSituacao";
            this.ckSituacao.Size = new System.Drawing.Size(624, 17);
            this.ckSituacao.TabIndex = 5;
            this.ckSituacao.Text = "Alvo estava voando ou submerso, ou Atacante está usando as perícias Artilharia ou" +
    " Soltar ( não ocorre se o alvo se esquivou )";
            this.ckSituacao.UseVisualStyleBackColor = true;
            this.ckSituacao.CheckedChanged += new System.EventHandler(this.Explosao_Recalcular);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(507, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Selecione a margem de sucesso da \"Esquiva e Queda\" da vítima, ou a margem pela qu" +
    "al o ataque falhou";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(313, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Jogue 1d para verificar a direção do erro, e selecione o resultado";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(9, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dano";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Sienna;
            this.label2.Location = new System.Drawing.Point(11, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fragmentação";
            // 
            // tbxDano
            // 
            this.tbxDano.ForeColor = System.Drawing.Color.Maroon;
            this.tbxDano.Location = new System.Drawing.Point(52, 18);
            this.tbxDano.Name = "tbxDano";
            this.tbxDano.Size = new System.Drawing.Size(41, 20);
            this.tbxDano.TabIndex = 3;
            this.tbxDano.Text = "2dx6";
            this.tbxDano.TextChanged += new System.EventHandler(this.tbxDano_TextChanged);
            // 
            // tbxFragmentacao
            // 
            this.tbxFragmentacao.ForeColor = System.Drawing.Color.Maroon;
            this.tbxFragmentacao.Location = new System.Drawing.Point(104, 7);
            this.tbxFragmentacao.Name = "tbxFragmentacao";
            this.tbxFragmentacao.Size = new System.Drawing.Size(41, 20);
            this.tbxFragmentacao.TabIndex = 4;
            this.tbxFragmentacao.Text = "2d";
            this.tbxFragmentacao.TextChanged += new System.EventHandler(this.tbxFragmentacao_TextChanged);
            // 
            // lblObs
            // 
            this.lblObs.AutoSize = true;
            this.lblObs.Font = new System.Drawing.Font("Bahnschrift Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObs.Location = new System.Drawing.Point(4, 334);
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(23, 16);
            this.lblObs.TabIndex = 7;
            this.lblObs.Text = "Obs";
            // 
            // lbxDano
            // 
            this.lbxDano.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lbxDano.FormattingEnabled = true;
            this.lbxDano.Location = new System.Drawing.Point(7, 236);
            this.lbxDano.Name = "lbxDano";
            this.lbxDano.Size = new System.Drawing.Size(749, 95);
            this.lbxDano.TabIndex = 6;
            this.lbxDano.SelectedIndexChanged += new System.EventHandler(this.lbxDano_SelectedIndexChanged);
            // 
            // lblFragmentacao
            // 
            this.lblFragmentacao.AutoSize = true;
            this.lblFragmentacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFragmentacao.ForeColor = System.Drawing.Color.Brown;
            this.lblFragmentacao.Location = new System.Drawing.Point(342, 10);
            this.lblFragmentacao.Name = "lblFragmentacao";
            this.lblFragmentacao.Size = new System.Drawing.Size(24, 13);
            this.lblFragmentacao.TabIndex = 5;
            this.lblFragmentacao.Text = "0 m";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Sienna;
            this.label9.Location = new System.Drawing.Point(205, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(139, 13);
            this.label9.TabIndex = 4;
            this.label9.Text = "Raio da Fragmentação:";
            // 
            // lblRaio
            // 
            this.lblRaio.AutoSize = true;
            this.lblRaio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRaio.ForeColor = System.Drawing.Color.Maroon;
            this.lblRaio.Location = new System.Drawing.Point(269, 21);
            this.lblRaio.Name = "lblRaio";
            this.lblRaio.Size = new System.Drawing.Size(24, 13);
            this.lblRaio.TabIndex = 1;
            this.lblRaio.Text = "0 m";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkRed;
            this.label6.Location = new System.Drawing.Point(160, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Raio da Explosão:";
            // 
            // gbArmas
            // 
            this.gbArmas.Controls.Add(this.dgv);
            this.gbArmas.Controls.Add(this.label11);
            this.gbArmas.Controls.Add(this.tbProcura);
            this.gbArmas.Location = new System.Drawing.Point(7, 2);
            this.gbArmas.Name = "gbArmas";
            this.gbArmas.Size = new System.Drawing.Size(749, 170);
            this.gbArmas.TabIndex = 86;
            this.gbArmas.TabStop = false;
            this.gbArmas.Text = "Selecione o explosivo usado no ataque";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgv.Location = new System.Drawing.Point(12, 42);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(724, 115);
            this.dgv.TabIndex = 77;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 13);
            this.label11.TabIndex = 81;
            this.label11.Text = "Busca rápida";
            // 
            // tbProcura
            // 
            this.tbProcura.Location = new System.Drawing.Point(87, 18);
            this.tbProcura.Name = "tbProcura";
            this.tbProcura.Size = new System.Drawing.Size(136, 20);
            this.tbProcura.TabIndex = 80;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.ForeColor = System.Drawing.Color.Brown;
            this.lblTipo.Location = new System.Drawing.Point(99, 21);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 87;
            this.lblTipo.Text = "cont";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Brown;
            this.label8.Location = new System.Drawing.Point(148, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(31, 13);
            this.label8.TabIndex = 88;
            this.label8.Text = "corte";
            // 
            // pnFrag1
            // 
            this.pnFrag1.Controls.Add(this.label9);
            this.pnFrag1.Controls.Add(this.lblFragmentacao);
            this.pnFrag1.Controls.Add(this.tbxFragmentacao);
            this.pnFrag1.Controls.Add(this.label8);
            this.pnFrag1.Controls.Add(this.label2);
            this.pnFrag1.Location = new System.Drawing.Point(336, 12);
            this.pnFrag1.Name = "pnFrag1";
            this.pnFrag1.Size = new System.Drawing.Size(408, 31);
            this.pnFrag1.TabIndex = 89;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.tbxDano);
            this.panel2.Controls.Add(this.pnFrag1);
            this.panel2.Controls.Add(this.lblRaio);
            this.panel2.Controls.Add(this.lblTipo);
            this.panel2.Location = new System.Drawing.Point(7, 178);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(749, 52);
            this.panel2.TabIndex = 90;
            // 
            // FormExplosoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(766, 531);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblObs);
            this.Controls.Add(this.lbxDano);
            this.Controls.Add(this.gbArmas);
            this.Controls.Add(this.gbxDispersao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormExplosoes";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Explosões";
            this.gbxDispersao.ResumeLayout(false);
            this.gbxDispersao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirecao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMargem)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbArmas.ResumeLayout(false);
            this.gbArmas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnFrag1.ResumeLayout(false);
            this.pnFrag1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxDispersao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxDano;
        private System.Windows.Forms.TextBox tbxFragmentacao;
        private System.Windows.Forms.CheckBox ckSituacao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblMargem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRaio;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFragmentacao;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListBox lbxDano;
        private System.Windows.Forms.Label lblObs;
        private System.Windows.Forms.GroupBox gbArmas;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbProcura;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnFrag1;
        private System.Windows.Forms.NumericUpDown nudMargem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown nudDirecao;
    }
}
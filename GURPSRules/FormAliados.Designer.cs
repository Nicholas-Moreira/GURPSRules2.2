namespace GURPSRules
{
    partial class FormAliados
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
            this.lblCusto = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFrequencia = new System.Windows.Forms.Label();
            this.cbxFrequencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblIntencao = new System.Windows.Forms.Label();
            this.cbxQuantidade = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPoder = new System.Windows.Forms.Label();
            this.cbxPoder = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbxAmpliacoes = new System.Windows.Forms.GroupBox();
            this.ckLacaioEscravo = new System.Windows.Forms.CheckBox();
            this.ckLacaio = new System.Windows.Forms.CheckBox();
            this.ckInvocavel = new System.Windows.Forms.CheckBox();
            this.ckHabilidades = new System.Windows.Forms.CheckBox();
            this.gbxLimitacoes = new System.Windows.Forms.GroupBox();
            this.ckRelutante = new System.Windows.Forms.CheckBox();
            this.ckFerimentosAfetamAliado = new System.Windows.Forms.CheckBox();
            this.ckFerimentosAfetamPDJ = new System.Windows.Forms.CheckBox();
            this.ckAfinidadeMorte = new System.Windows.Forms.CheckBox();
            this.ckAfinidadeMorteSim = new System.Windows.Forms.CheckBox();
            this.gbxAmpliacoes.SuspendLayout();
            this.gbxLimitacoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCusto.Location = new System.Drawing.Point(58, 362);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 362);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Location = new System.Drawing.Point(334, 66);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(18, 13);
            this.lblFrequencia.TabIndex = 19;
            this.lblFrequencia.Text = "x1";
            // 
            // cbxFrequencia
            // 
            this.cbxFrequencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFrequencia.FormattingEnabled = true;
            this.cbxFrequencia.Items.AddRange(new object[] {
            "Constantemente (sem teste) (x4)",
            "Quase todo o tempo (15 ou menos) (x3)",
            "Bastante frequência (12 ou menos) (x2)",
            "Com frequência (9 ou menos) (x1)",
            "Esporadicamente (6 ou menos) (x1/2)"});
            this.cbxFrequencia.Location = new System.Drawing.Point(73, 66);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(255, 21);
            this.cbxFrequencia.TabIndex = 18;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Frequência";
            // 
            // lblIntencao
            // 
            this.lblIntencao.AutoSize = true;
            this.lblIntencao.Location = new System.Drawing.Point(334, 39);
            this.lblIntencao.Name = "lblIntencao";
            this.lblIntencao.Size = new System.Drawing.Size(18, 13);
            this.lblIntencao.TabIndex = 16;
            this.lblIntencao.Text = "x1";
            // 
            // cbxQuantidade
            // 
            this.cbxQuantidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxQuantidade.FormattingEnabled = true;
            this.cbxQuantidade.Items.AddRange(new object[] {
            "Apenas 1 Aliado (x1)",
            "Grupo de 6-10 Aliados (x6)",
            "Grupo de 11-20 Aliados (x8)",
            "Grupo de 21-50 Aliados (x10)",
            "Grupo de 51-100 Aliados (x12)"});
            this.cbxQuantidade.Location = new System.Drawing.Point(73, 39);
            this.cbxQuantidade.Name = "cbxQuantidade";
            this.cbxQuantidade.Size = new System.Drawing.Size(255, 21);
            this.cbxQuantidade.TabIndex = 15;
            this.cbxQuantidade.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Quantidade";
            // 
            // lblPoder
            // 
            this.lblPoder.AutoSize = true;
            this.lblPoder.Location = new System.Drawing.Point(334, 12);
            this.lblPoder.Name = "lblPoder";
            this.lblPoder.Size = new System.Drawing.Size(13, 13);
            this.lblPoder.TabIndex = 13;
            this.lblPoder.Text = "5";
            // 
            // cbxPoder
            // 
            this.cbxPoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPoder.FormattingEnabled = true;
            this.cbxPoder.Items.AddRange(new object[] {
            "Aliado com 25% dos pontos do PdJ (1)",
            "Aliado com 50% dos pontos do PdJ (2)",
            "Aliado com 75% dos pontos do PdJ (3)",
            "Aliado com 100% dos pontos do PdJ (5)",
            "Aliado com 150% dos pontos do PdJ (10)"});
            this.cbxPoder.Location = new System.Drawing.Point(73, 12);
            this.cbxPoder.Name = "cbxPoder";
            this.cbxPoder.Size = new System.Drawing.Size(255, 21);
            this.cbxPoder.TabIndex = 12;
            this.cbxPoder.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Poder";
            // 
            // gbxAmpliacoes
            // 
            this.gbxAmpliacoes.Controls.Add(this.ckLacaioEscravo);
            this.gbxAmpliacoes.Controls.Add(this.ckLacaio);
            this.gbxAmpliacoes.Controls.Add(this.ckInvocavel);
            this.gbxAmpliacoes.Controls.Add(this.ckHabilidades);
            this.gbxAmpliacoes.Location = new System.Drawing.Point(12, 93);
            this.gbxAmpliacoes.Name = "gbxAmpliacoes";
            this.gbxAmpliacoes.Size = new System.Drawing.Size(347, 114);
            this.gbxAmpliacoes.TabIndex = 22;
            this.gbxAmpliacoes.TabStop = false;
            this.gbxAmpliacoes.Text = "Ampliações Especiais";
            // 
            // ckLacaioEscravo
            // 
            this.ckLacaioEscravo.AutoSize = true;
            this.ckLacaioEscravo.Location = new System.Drawing.Point(6, 88);
            this.ckLacaioEscravo.Name = "ckLacaioEscravo";
            this.ckLacaioEscravo.Size = new System.Drawing.Size(251, 17);
            this.ckLacaioEscravo.TabIndex = 3;
            this.ckLacaioEscravo.Text = "Lacaio com Mentalidade Escrava ou IQ 0 (+0%)";
            this.ckLacaioEscravo.UseVisualStyleBackColor = true;
            this.ckLacaioEscravo.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            this.ckLacaioEscravo.CheckStateChanged += new System.EventHandler(this.ckLacaioEscravo_CheckStateChanged);
            // 
            // ckLacaio
            // 
            this.ckLacaio.AutoSize = true;
            this.ckLacaio.Location = new System.Drawing.Point(6, 65);
            this.ckLacaio.Name = "ckLacaio";
            this.ckLacaio.Size = new System.Drawing.Size(93, 17);
            this.ckLacaio.TabIndex = 2;
            this.ckLacaio.Text = "Lacaio (+50%)";
            this.ckLacaio.UseVisualStyleBackColor = true;
            this.ckLacaio.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            this.ckLacaio.CheckStateChanged += new System.EventHandler(this.ckLacaio_CheckStateChanged);
            // 
            // ckInvocavel
            // 
            this.ckInvocavel.AutoSize = true;
            this.ckInvocavel.Location = new System.Drawing.Point(6, 42);
            this.ckInvocavel.Name = "ckInvocavel";
            this.ckInvocavel.Size = new System.Drawing.Size(114, 17);
            this.ckInvocavel.TabIndex = 1;
            this.ckInvocavel.Text = "Invocável (+100%)";
            this.ckInvocavel.UseVisualStyleBackColor = true;
            this.ckInvocavel.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            this.ckInvocavel.CheckStateChanged += new System.EventHandler(this.ckInvocavel_CheckStateChanged);
            // 
            // ckHabilidades
            // 
            this.ckHabilidades.AutoSize = true;
            this.ckHabilidades.Location = new System.Drawing.Point(6, 19);
            this.ckHabilidades.Name = "ckHabilidades";
            this.ckHabilidades.Size = new System.Drawing.Size(163, 17);
            this.ckHabilidades.TabIndex = 0;
            this.ckHabilidades.Text = "Habilidades especiais (+50%)";
            this.ckHabilidades.UseVisualStyleBackColor = true;
            this.ckHabilidades.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // gbxLimitacoes
            // 
            this.gbxLimitacoes.Controls.Add(this.ckRelutante);
            this.gbxLimitacoes.Controls.Add(this.ckFerimentosAfetamAliado);
            this.gbxLimitacoes.Controls.Add(this.ckFerimentosAfetamPDJ);
            this.gbxLimitacoes.Controls.Add(this.ckAfinidadeMorte);
            this.gbxLimitacoes.Controls.Add(this.ckAfinidadeMorteSim);
            this.gbxLimitacoes.Location = new System.Drawing.Point(12, 213);
            this.gbxLimitacoes.Name = "gbxLimitacoes";
            this.gbxLimitacoes.Size = new System.Drawing.Size(347, 136);
            this.gbxLimitacoes.TabIndex = 23;
            this.gbxLimitacoes.TabStop = false;
            this.gbxLimitacoes.Text = "Limitações Especiais";
            // 
            // ckRelutante
            // 
            this.ckRelutante.AutoSize = true;
            this.ckRelutante.Location = new System.Drawing.Point(6, 111);
            this.ckRelutante.Name = "ckRelutante";
            this.ckRelutante.Size = new System.Drawing.Size(104, 17);
            this.ckRelutante.TabIndex = 4;
            this.ckRelutante.Text = "Relutante (-50%)";
            this.ckRelutante.UseVisualStyleBackColor = true;
            this.ckRelutante.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckFerimentosAfetamAliado
            // 
            this.ckFerimentosAfetamAliado.AutoSize = true;
            this.ckFerimentosAfetamAliado.Location = new System.Drawing.Point(6, 88);
            this.ckFerimentosAfetamAliado.Name = "ckFerimentosAfetamAliado";
            this.ckFerimentosAfetamAliado.Size = new System.Drawing.Size(215, 17);
            this.ckFerimentosAfetamAliado.TabIndex = 3;
            this.ckFerimentosAfetamAliado.Text = "Ferimentos do PdJ afetam o Aliado (-5%)";
            this.ckFerimentosAfetamAliado.UseVisualStyleBackColor = true;
            this.ckFerimentosAfetamAliado.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckFerimentosAfetamPDJ
            // 
            this.ckFerimentosAfetamPDJ.AutoSize = true;
            this.ckFerimentosAfetamPDJ.Location = new System.Drawing.Point(6, 65);
            this.ckFerimentosAfetamPDJ.Name = "ckFerimentosAfetamPDJ";
            this.ckFerimentosAfetamPDJ.Size = new System.Drawing.Size(221, 17);
            this.ckFerimentosAfetamPDJ.TabIndex = 2;
            this.ckFerimentosAfetamPDJ.Text = "Ferimentos do Aliado afetam o PdJ (-10%)";
            this.ckFerimentosAfetamPDJ.UseVisualStyleBackColor = true;
            this.ckFerimentosAfetamPDJ.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckAfinidadeMorte
            // 
            this.ckAfinidadeMorte.AutoSize = true;
            this.ckAfinidadeMorte.Location = new System.Drawing.Point(6, 42);
            this.ckAfinidadeMorte.Name = "ckAfinidadeMorte";
            this.ckAfinidadeMorte.Size = new System.Drawing.Size(275, 17);
            this.ckAfinidadeMorte.TabIndex = 1;
            this.ckAfinidadeMorte.Text = "Afinidade, a morte de um reduz o outro a 0 PV (-25%)";
            this.ckAfinidadeMorte.UseVisualStyleBackColor = true;
            this.ckAfinidadeMorte.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            this.ckAfinidadeMorte.CheckStateChanged += new System.EventHandler(this.ckAfinidadeMorte_CheckStateChanged);
            // 
            // ckAfinidadeMorteSim
            // 
            this.ckAfinidadeMorteSim.AutoSize = true;
            this.ckAfinidadeMorteSim.Location = new System.Drawing.Point(6, 19);
            this.ckAfinidadeMorteSim.Name = "ckAfinidadeMorteSim";
            this.ckAfinidadeMorteSim.Size = new System.Drawing.Size(210, 17);
            this.ckAfinidadeMorteSim.TabIndex = 0;
            this.ckAfinidadeMorteSim.Text = "Afinidade, com morte simultânea (-50%)";
            this.ckAfinidadeMorteSim.UseVisualStyleBackColor = true;
            this.ckAfinidadeMorteSim.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            this.ckAfinidadeMorteSim.CheckStateChanged += new System.EventHandler(this.ckAfinidadeMorteSim_CheckStateChanged);
            // 
            // FormAliados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 393);
            this.Controls.Add(this.gbxLimitacoes);
            this.Controls.Add(this.gbxAmpliacoes);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblIntencao);
            this.Controls.Add(this.cbxQuantidade);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPoder);
            this.Controls.Add(this.cbxPoder);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAliados";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Calculadora de Aliados";
            this.gbxAmpliacoes.ResumeLayout(false);
            this.gbxAmpliacoes.PerformLayout();
            this.gbxLimitacoes.ResumeLayout(false);
            this.gbxLimitacoes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblIntencao;
        private System.Windows.Forms.ComboBox cbxQuantidade;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPoder;
        private System.Windows.Forms.ComboBox cbxPoder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbxAmpliacoes;
        private System.Windows.Forms.CheckBox ckLacaioEscravo;
        private System.Windows.Forms.CheckBox ckLacaio;
        private System.Windows.Forms.CheckBox ckInvocavel;
        private System.Windows.Forms.CheckBox ckHabilidades;
        private System.Windows.Forms.GroupBox gbxLimitacoes;
        private System.Windows.Forms.CheckBox ckRelutante;
        private System.Windows.Forms.CheckBox ckFerimentosAfetamAliado;
        private System.Windows.Forms.CheckBox ckFerimentosAfetamPDJ;
        private System.Windows.Forms.CheckBox ckAfinidadeMorte;
        private System.Windows.Forms.CheckBox ckAfinidadeMorteSim;
    }
}
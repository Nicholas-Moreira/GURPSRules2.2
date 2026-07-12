namespace GURPSRules
{
    partial class FormClarissenciencia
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
            this.lblTituloDistancia = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.gbLimitacoesEspeciais = new System.Windows.Forms.GroupBox();
            this.ckVisaoNormal = new System.Windows.Forms.CheckBox();
            this.ckDistanciaFixa = new System.Windows.Forms.CheckBox();
            this.ckManifestacaoVisivel = new System.Windows.Forms.CheckBox();
            this.ckPES = new System.Windows.Forms.CheckBox();
            this.rbClariaudiencia = new System.Windows.Forms.RadioButton();
            this.rbClariosmia = new System.Windows.Forms.RadioButton();
            this.rbClarividencia = new System.Windows.Forms.RadioButton();
            this.rbClarisenciencia = new System.Windows.Forms.RadioButton();
            this.gbAlcanceAmpliado = new System.Windows.Forms.GroupBox();
            this.rbSemAlcanceAmpliado = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado60 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado50 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado40 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado30 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado20 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado10 = new System.Windows.Forms.RadioButton();
            this.gbAlcanceReduzido = new System.Windows.Forms.GroupBox();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.rbSemAlcance = new System.Windows.Forms.RadioButton();
            this.gbLimitacoesEspeciais.SuspendLayout();
            this.gbAlcanceAmpliado.SuspendLayout();
            this.gbAlcanceReduzido.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloDistancia
            // 
            this.lblTituloDistancia.AutoSize = true;
            this.lblTituloDistancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloDistancia.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblTituloDistancia.Location = new System.Drawing.Point(7, 272);
            this.lblTituloDistancia.Name = "lblTituloDistancia";
            this.lblTituloDistancia.Size = new System.Drawing.Size(201, 13);
            this.lblTituloDistancia.TabIndex = 24;
            this.lblTituloDistancia.Text = "Alcance máximo da Clarisenciência:  10 m";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(64, 250);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(21, 13);
            this.lblCusto.TabIndex = 23;
            this.lblCusto.Text = "50";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(7, 250);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(59, 13);
            this.lblInfo.TabIndex = 22;
            this.lblInfo.Text = "Custo final:";
            // 
            // gbLimitacoesEspeciais
            // 
            this.gbLimitacoesEspeciais.Controls.Add(this.ckVisaoNormal);
            this.gbLimitacoesEspeciais.Controls.Add(this.ckDistanciaFixa);
            this.gbLimitacoesEspeciais.Controls.Add(this.ckManifestacaoVisivel);
            this.gbLimitacoesEspeciais.Controls.Add(this.ckPES);
            this.gbLimitacoesEspeciais.Controls.Add(this.rbClariaudiencia);
            this.gbLimitacoesEspeciais.Controls.Add(this.rbClariosmia);
            this.gbLimitacoesEspeciais.Controls.Add(this.rbClarividencia);
            this.gbLimitacoesEspeciais.Controls.Add(this.rbClarisenciencia);
            this.gbLimitacoesEspeciais.Location = new System.Drawing.Point(10, 3);
            this.gbLimitacoesEspeciais.Name = "gbLimitacoesEspeciais";
            this.gbLimitacoesEspeciais.Size = new System.Drawing.Size(483, 117);
            this.gbLimitacoesEspeciais.TabIndex = 26;
            this.gbLimitacoesEspeciais.TabStop = false;
            this.gbLimitacoesEspeciais.Text = "Limitações Especiais";
            // 
            // ckVisaoNormal
            // 
            this.ckVisaoNormal.AutoSize = true;
            this.ckVisaoNormal.Location = new System.Drawing.Point(161, 88);
            this.ckVisaoNormal.Name = "ckVisaoNormal";
            this.ckVisaoNormal.Size = new System.Drawing.Size(235, 17);
            this.ckVisaoNormal.TabIndex = 7;
            this.ckVisaoNormal.Text = "Visão normal: Não enxerga no escuro (-20%)";
            this.ckVisaoNormal.UseVisualStyleBackColor = true;
            this.ckVisaoNormal.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // ckDistanciaFixa
            // 
            this.ckDistanciaFixa.AutoSize = true;
            this.ckDistanciaFixa.Location = new System.Drawing.Point(161, 66);
            this.ckDistanciaFixa.Name = "ckDistanciaFixa";
            this.ckDistanciaFixa.Size = new System.Drawing.Size(311, 17);
            this.ckDistanciaFixa.TabIndex = 6;
            this.ckDistanciaFixa.Text = "Distância Fixa: Pode dobrar a distância gastando 2 PF  (-5%)";
            this.ckDistanciaFixa.UseVisualStyleBackColor = true;
            this.ckDistanciaFixa.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // ckManifestacaoVisivel
            // 
            this.ckManifestacaoVisivel.AutoSize = true;
            this.ckManifestacaoVisivel.Location = new System.Drawing.Point(161, 42);
            this.ckManifestacaoVisivel.Name = "ckManifestacaoVisivel";
            this.ckManifestacaoVisivel.Size = new System.Drawing.Size(275, 17);
            this.ckManifestacaoVisivel.TabIndex = 5;
            this.ckManifestacaoVisivel.Text = "Manifestação visível, como um rosto flutuante (-10%)";
            this.ckManifestacaoVisivel.UseVisualStyleBackColor = true;
            this.ckManifestacaoVisivel.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // ckPES
            // 
            this.ckPES.AutoSize = true;
            this.ckPES.Location = new System.Drawing.Point(161, 19);
            this.ckPES.Name = "ckPES";
            this.ckPES.Size = new System.Drawing.Size(132, 17);
            this.ckPES.TabIndex = 4;
            this.ckPES.Text = "Habilidade PES (-10%)";
            this.ckPES.UseVisualStyleBackColor = true;
            this.ckPES.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbClariaudiencia
            // 
            this.rbClariaudiencia.AutoSize = true;
            this.rbClariaudiencia.Location = new System.Drawing.Point(10, 42);
            this.rbClariaudiencia.Name = "rbClariaudiencia";
            this.rbClariaudiencia.Size = new System.Drawing.Size(123, 17);
            this.rbClariaudiencia.TabIndex = 3;
            this.rbClariaudiencia.Text = "Clariaudiência (-30%)";
            this.rbClariaudiencia.UseVisualStyleBackColor = true;
            this.rbClariaudiencia.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbClariosmia
            // 
            this.rbClariosmia.AutoSize = true;
            this.rbClariosmia.Location = new System.Drawing.Point(10, 65);
            this.rbClariosmia.Name = "rbClariosmia";
            this.rbClariosmia.Size = new System.Drawing.Size(104, 17);
            this.rbClariosmia.TabIndex = 2;
            this.rbClariosmia.Text = "Clariosmia (-60%)";
            this.rbClariosmia.UseVisualStyleBackColor = true;
            this.rbClariosmia.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbClarividencia
            // 
            this.rbClarividencia.AutoSize = true;
            this.rbClarividencia.Location = new System.Drawing.Point(10, 88);
            this.rbClarividencia.Name = "rbClarividencia";
            this.rbClarividencia.Size = new System.Drawing.Size(117, 17);
            this.rbClarividencia.TabIndex = 1;
            this.rbClarividencia.Text = "Clarividência (-10%)";
            this.rbClarividencia.UseVisualStyleBackColor = true;
            this.rbClarividencia.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbClarisenciencia
            // 
            this.rbClarisenciencia.AutoSize = true;
            this.rbClarisenciencia.Checked = true;
            this.rbClarisenciencia.Location = new System.Drawing.Point(10, 19);
            this.rbClarisenciencia.Name = "rbClarisenciencia";
            this.rbClarisenciencia.Size = new System.Drawing.Size(119, 17);
            this.rbClarisenciencia.TabIndex = 0;
            this.rbClarisenciencia.TabStop = true;
            this.rbClarisenciencia.Text = "Clarisenciencia (0%)";
            this.rbClarisenciencia.UseVisualStyleBackColor = true;
            this.rbClarisenciencia.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // gbAlcanceAmpliado
            // 
            this.gbAlcanceAmpliado.Controls.Add(this.rbSemAlcanceAmpliado);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado60);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado50);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado40);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado30);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado20);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado10);
            this.gbAlcanceAmpliado.Location = new System.Drawing.Point(10, 126);
            this.gbAlcanceAmpliado.Name = "gbAlcanceAmpliado";
            this.gbAlcanceAmpliado.Size = new System.Drawing.Size(238, 117);
            this.gbAlcanceAmpliado.TabIndex = 45;
            this.gbAlcanceAmpliado.TabStop = false;
            this.gbAlcanceAmpliado.Text = "Alcance Ampliado";
            // 
            // rbSemAlcanceAmpliado
            // 
            this.rbSemAlcanceAmpliado.AutoSize = true;
            this.rbSemAlcanceAmpliado.Checked = true;
            this.rbSemAlcanceAmpliado.Location = new System.Drawing.Point(6, 19);
            this.rbSemAlcanceAmpliado.Name = "rbSemAlcanceAmpliado";
            this.rbSemAlcanceAmpliado.Size = new System.Drawing.Size(155, 17);
            this.rbSemAlcanceAmpliado.TabIndex = 6;
            this.rbSemAlcanceAmpliado.TabStop = true;
            this.rbSemAlcanceAmpliado.Text = "Sem alcance ampliado (0%)";
            this.rbSemAlcanceAmpliado.UseVisualStyleBackColor = true;
            this.rbSemAlcanceAmpliado.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado60
            // 
            this.rbAlcanceAmpliado60.AutoSize = true;
            this.rbAlcanceAmpliado60.Location = new System.Drawing.Point(133, 89);
            this.rbAlcanceAmpliado60.Name = "rbAlcanceAmpliado60";
            this.rbAlcanceAmpliado60.Size = new System.Drawing.Size(83, 17);
            this.rbAlcanceAmpliado60.TabIndex = 5;
            this.rbAlcanceAmpliado60.Text = "100x (+60%)";
            this.rbAlcanceAmpliado60.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado60.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado50
            // 
            this.rbAlcanceAmpliado50.AutoSize = true;
            this.rbAlcanceAmpliado50.Location = new System.Drawing.Point(133, 65);
            this.rbAlcanceAmpliado50.Name = "rbAlcanceAmpliado50";
            this.rbAlcanceAmpliado50.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado50.TabIndex = 4;
            this.rbAlcanceAmpliado50.Text = "50x (+50%)";
            this.rbAlcanceAmpliado50.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado50.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado40
            // 
            this.rbAlcanceAmpliado40.AutoSize = true;
            this.rbAlcanceAmpliado40.Location = new System.Drawing.Point(133, 42);
            this.rbAlcanceAmpliado40.Name = "rbAlcanceAmpliado40";
            this.rbAlcanceAmpliado40.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado40.TabIndex = 3;
            this.rbAlcanceAmpliado40.Text = "20x (+40%)";
            this.rbAlcanceAmpliado40.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado40.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado30
            // 
            this.rbAlcanceAmpliado30.AutoSize = true;
            this.rbAlcanceAmpliado30.Location = new System.Drawing.Point(6, 89);
            this.rbAlcanceAmpliado30.Name = "rbAlcanceAmpliado30";
            this.rbAlcanceAmpliado30.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado30.TabIndex = 2;
            this.rbAlcanceAmpliado30.Text = "10x (+30%)";
            this.rbAlcanceAmpliado30.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado30.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado20
            // 
            this.rbAlcanceAmpliado20.AutoSize = true;
            this.rbAlcanceAmpliado20.Location = new System.Drawing.Point(6, 66);
            this.rbAlcanceAmpliado20.Name = "rbAlcanceAmpliado20";
            this.rbAlcanceAmpliado20.Size = new System.Drawing.Size(71, 17);
            this.rbAlcanceAmpliado20.TabIndex = 1;
            this.rbAlcanceAmpliado20.Text = "5x (+20%)";
            this.rbAlcanceAmpliado20.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado20.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbAlcanceAmpliado10
            // 
            this.rbAlcanceAmpliado10.AutoSize = true;
            this.rbAlcanceAmpliado10.Location = new System.Drawing.Point(6, 42);
            this.rbAlcanceAmpliado10.Name = "rbAlcanceAmpliado10";
            this.rbAlcanceAmpliado10.Size = new System.Drawing.Size(71, 17);
            this.rbAlcanceAmpliado10.TabIndex = 0;
            this.rbAlcanceAmpliado10.Text = "2x (+10%)";
            this.rbAlcanceAmpliado10.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado10.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // gbAlcanceReduzido
            // 
            this.gbAlcanceReduzido.Controls.Add(this.radioButton7);
            this.gbAlcanceReduzido.Controls.Add(this.radioButton5);
            this.gbAlcanceReduzido.Controls.Add(this.radioButton6);
            this.gbAlcanceReduzido.Controls.Add(this.rbSemAlcance);
            this.gbAlcanceReduzido.Location = new System.Drawing.Point(254, 126);
            this.gbAlcanceReduzido.Name = "gbAlcanceReduzido";
            this.gbAlcanceReduzido.Size = new System.Drawing.Size(239, 117);
            this.gbAlcanceReduzido.TabIndex = 46;
            this.gbAlcanceReduzido.TabStop = false;
            this.gbAlcanceReduzido.Text = "Alcance Reduzido";
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(6, 89);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(113, 17);
            this.radioButton7.TabIndex = 9;
            this.radioButton7.TabStop = true;
            this.radioButton7.Text = "Alcance/10 (-30%)";
            this.radioButton7.UseVisualStyleBackColor = true;
            this.radioButton7.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(6, 66);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(107, 17);
            this.radioButton5.TabIndex = 8;
            this.radioButton5.TabStop = true;
            this.radioButton5.Text = "Alcance/5 (-20%)";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(6, 42);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(107, 17);
            this.radioButton6.TabIndex = 7;
            this.radioButton6.TabStop = true;
            this.radioButton6.Text = "Alcance/2 (-10%)";
            this.radioButton6.UseVisualStyleBackColor = true;
            this.radioButton6.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbSemAlcance
            // 
            this.rbSemAlcance.AutoSize = true;
            this.rbSemAlcance.Checked = true;
            this.rbSemAlcance.Location = new System.Drawing.Point(6, 19);
            this.rbSemAlcance.Name = "rbSemAlcance";
            this.rbSemAlcance.Size = new System.Drawing.Size(153, 17);
            this.rbSemAlcance.TabIndex = 6;
            this.rbSemAlcance.TabStop = true;
            this.rbSemAlcance.Text = "Sem alcance reduzido (0%)";
            this.rbSemAlcance.UseVisualStyleBackColor = true;
            this.rbSemAlcance.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // FormClarissenciencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 297);
            this.Controls.Add(this.gbAlcanceReduzido);
            this.Controls.Add(this.gbAlcanceAmpliado);
            this.Controls.Add(this.gbLimitacoesEspeciais);
            this.Controls.Add(this.lblTituloDistancia);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.lblInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormClarissenciencia";
            this.ShowIcon = false;
            this.Text = "Clarisenciencia";
            this.gbLimitacoesEspeciais.ResumeLayout(false);
            this.gbLimitacoesEspeciais.PerformLayout();
            this.gbAlcanceAmpliado.ResumeLayout(false);
            this.gbAlcanceAmpliado.PerformLayout();
            this.gbAlcanceReduzido.ResumeLayout(false);
            this.gbAlcanceReduzido.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTituloDistancia;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.GroupBox gbLimitacoesEspeciais;
        private System.Windows.Forms.CheckBox ckManifestacaoVisivel;
        private System.Windows.Forms.CheckBox ckPES;
        private System.Windows.Forms.RadioButton rbClariaudiencia;
        private System.Windows.Forms.RadioButton rbClariosmia;
        private System.Windows.Forms.RadioButton rbClarividencia;
        private System.Windows.Forms.RadioButton rbClarisenciencia;
        private System.Windows.Forms.GroupBox gbAlcanceAmpliado;
        private System.Windows.Forms.RadioButton rbSemAlcanceAmpliado;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado60;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado50;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado40;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado30;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado20;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado10;
        private System.Windows.Forms.GroupBox gbAlcanceReduzido;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.RadioButton rbSemAlcance;
        private System.Windows.Forms.CheckBox ckDistanciaFixa;
        private System.Windows.Forms.CheckBox ckVisaoNormal;
    }
}
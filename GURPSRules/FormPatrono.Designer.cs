namespace GURPSRules
{
    partial class FormPatrono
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
            this.lblPoder = new System.Windows.Forms.Label();
            this.cbxPoder = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbxAmpliacoes = new System.Windows.Forms.GroupBox();
            this.ckHabilidades = new System.Windows.Forms.CheckBox();
            this.ckPoderes = new System.Windows.Forms.CheckBox();
            this.ckEquipamentos = new System.Windows.Forms.CheckBox();
            this.ckAcessivel = new System.Windows.Forms.CheckBox();
            this.gbxLimitacoes = new System.Windows.Forms.GroupBox();
            this.ckSegredo = new System.Windows.Forms.CheckBox();
            this.ckCoercao = new System.Windows.Forms.CheckBox();
            this.ckMenosUtil = new System.Windows.Forms.CheckBox();
            this.gbxAmpliacoes.SuspendLayout();
            this.gbxLimitacoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(55, 220);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(21, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "10";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 220);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrequencia.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblFrequencia.Location = new System.Drawing.Point(334, 44);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(20, 13);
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
            this.cbxFrequencia.Location = new System.Drawing.Point(73, 41);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(255, 21);
            this.cbxFrequencia.TabIndex = 18;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Frequência";
            // 
            // lblPoder
            // 
            this.lblPoder.AutoSize = true;
            this.lblPoder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoder.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPoder.Location = new System.Drawing.Point(650, 15);
            this.lblPoder.Name = "lblPoder";
            this.lblPoder.Size = new System.Drawing.Size(21, 13);
            this.lblPoder.TabIndex = 13;
            this.lblPoder.Text = "10";
            // 
            // cbxPoder
            // 
            this.cbxPoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPoder.FormattingEnabled = true;
            this.cbxPoder.Items.AddRange(new object[] {
            "Indivíduo com 150% dos pontos do PdJ ou organização com 1.000x os recursos inicia" +
                "is (10)",
            "Indivíduo com 200% dos pontos do PdJ ou organização com 10.000x os recursos inici" +
                "ais (15)",
            "Indivíduo ultrapoderoso [sem limite de pontos] ou organização com 100.000x os rec" +
                "ursos iniciais (20)",
            "Organização extremamente poderosa, com 1.000.000x os recursos iniciais (25)",
            "Governo nacional, multinacional gigantesca ou um deus (30)"});
            this.cbxPoder.Location = new System.Drawing.Point(72, 12);
            this.cbxPoder.Name = "cbxPoder";
            this.cbxPoder.Size = new System.Drawing.Size(572, 21);
            this.cbxPoder.TabIndex = 12;
            this.cbxPoder.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Poder";
            // 
            // gbxAmpliacoes
            // 
            this.gbxAmpliacoes.Controls.Add(this.ckHabilidades);
            this.gbxAmpliacoes.Controls.Add(this.ckPoderes);
            this.gbxAmpliacoes.Controls.Add(this.ckEquipamentos);
            this.gbxAmpliacoes.Controls.Add(this.ckAcessivel);
            this.gbxAmpliacoes.Location = new System.Drawing.Point(13, 68);
            this.gbxAmpliacoes.Name = "gbxAmpliacoes";
            this.gbxAmpliacoes.Size = new System.Drawing.Size(347, 140);
            this.gbxAmpliacoes.TabIndex = 23;
            this.gbxAmpliacoes.TabStop = false;
            this.gbxAmpliacoes.Text = "Ampliações Especiais";
            // 
            // ckHabilidades
            // 
            this.ckHabilidades.AutoSize = true;
            this.ckHabilidades.Location = new System.Drawing.Point(13, 88);
            this.ckHabilidades.Name = "ckHabilidades";
            this.ckHabilidades.Size = new System.Drawing.Size(319, 17);
            this.ckHabilidades.TabIndex = 3;
            this.ckHabilidades.Text = "Possui habilidades especiais fora da realidade do PdJ (+100%)";
            this.ckHabilidades.UseVisualStyleBackColor = true;
            this.ckHabilidades.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckPoderes
            // 
            this.ckPoderes.AutoSize = true;
            this.ckPoderes.Location = new System.Drawing.Point(13, 65);
            this.ckPoderes.Name = "ckPoderes";
            this.ckPoderes.Size = new System.Drawing.Size(306, 17);
            this.ckPoderes.TabIndex = 2;
            this.ckPoderes.Text = "Possui poder desproporcional se comparado ao PdJ (+50%)";
            this.ckPoderes.UseVisualStyleBackColor = true;
            this.ckPoderes.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckEquipamentos
            // 
            this.ckEquipamentos.AutoSize = true;
            this.ckEquipamentos.Location = new System.Drawing.Point(13, 42);
            this.ckEquipamentos.Name = "ckEquipamentos";
            this.ckEquipamentos.Size = new System.Drawing.Size(296, 17);
            this.ckEquipamentos.TabIndex = 1;
            this.ckEquipamentos.Text = "Fornece equipamentos úteis que o PdJ pode reter (+50%)";
            this.ckEquipamentos.UseVisualStyleBackColor = true;
            this.ckEquipamentos.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckAcessivel
            // 
            this.ckAcessivel.AutoSize = true;
            this.ckAcessivel.Location = new System.Drawing.Point(13, 19);
            this.ckAcessivel.Name = "ckAcessivel";
            this.ckAcessivel.Size = new System.Drawing.Size(158, 17);
            this.ckAcessivel.TabIndex = 0;
            this.ckAcessivel.Text = "Altamente Acessível (+50%)";
            this.ckAcessivel.UseVisualStyleBackColor = true;
            this.ckAcessivel.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // gbxLimitacoes
            // 
            this.gbxLimitacoes.Controls.Add(this.ckSegredo);
            this.gbxLimitacoes.Controls.Add(this.ckCoercao);
            this.gbxLimitacoes.Controls.Add(this.ckMenosUtil);
            this.gbxLimitacoes.Location = new System.Drawing.Point(366, 68);
            this.gbxLimitacoes.Name = "gbxLimitacoes";
            this.gbxLimitacoes.Size = new System.Drawing.Size(312, 140);
            this.gbxLimitacoes.TabIndex = 24;
            this.gbxLimitacoes.TabStop = false;
            this.gbxLimitacoes.Text = "Limitações Especiais";
            // 
            // ckSegredo
            // 
            this.ckSegredo.AutoSize = true;
            this.ckSegredo.Location = new System.Drawing.Point(12, 88);
            this.ckSegredo.Name = "ckSegredo";
            this.ckSegredo.Size = new System.Drawing.Size(137, 17);
            this.ckSegredo.TabIndex = 2;
            this.ckSegredo.Text = "Age em Segredo (-50%)";
            this.ckSegredo.UseVisualStyleBackColor = true;
            this.ckSegredo.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckCoercao
            // 
            this.ckCoercao.AutoSize = true;
            this.ckCoercao.Location = new System.Drawing.Point(12, 52);
            this.ckCoercao.Name = "ckCoercao";
            this.ckCoercao.Size = new System.Drawing.Size(225, 17);
            this.ckCoercao.TabIndex = 1;
            this.ckCoercao.Text = "Foi conseguido através de coerção (-50%)";
            this.ckCoercao.UseVisualStyleBackColor = true;
            this.ckCoercao.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // ckMenosUtil
            // 
            this.ckMenosUtil.AutoSize = true;
            this.ckMenosUtil.Location = new System.Drawing.Point(12, 19);
            this.ckMenosUtil.Name = "ckMenosUtil";
            this.ckMenosUtil.Size = new System.Drawing.Size(267, 17);
            this.ckMenosUtil.TabIndex = 0;
            this.ckMenosUtil.Text = "É menos útil do que sugere o nível de poder (-50%)";
            this.ckMenosUtil.UseVisualStyleBackColor = true;
            this.ckMenosUtil.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // FormPatrono
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 248);
            this.Controls.Add(this.gbxLimitacoes);
            this.Controls.Add(this.gbxAmpliacoes);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblPoder);
            this.Controls.Add(this.cbxPoder);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPatrono";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Calculadora de Patronos";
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
        private System.Windows.Forms.Label lblPoder;
        private System.Windows.Forms.ComboBox cbxPoder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbxAmpliacoes;
        private System.Windows.Forms.CheckBox ckHabilidades;
        private System.Windows.Forms.CheckBox ckPoderes;
        private System.Windows.Forms.CheckBox ckEquipamentos;
        private System.Windows.Forms.CheckBox ckAcessivel;
        private System.Windows.Forms.GroupBox gbxLimitacoes;
        private System.Windows.Forms.CheckBox ckSegredo;
        private System.Windows.Forms.CheckBox ckCoercao;
        private System.Windows.Forms.CheckBox ckMenosUtil;
    }
}
namespace GURPSRules
{
    partial class FormDeficienciaFisica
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
            this.cbxPernas = new System.Windows.Forms.ComboBox();
            this.tbxDeficiencia = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPernas = new System.Windows.Forms.Label();
            this.lblBracos = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxBracos = new System.Windows.Forms.ComboBox();
            this.lblVisao = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxVisao = new System.Windows.Forms.ComboBox();
            this.ckMitigadorVisao = new System.Windows.Forms.CheckBox();
            this.lblAudicao = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbxAudicao = new System.Windows.Forms.ComboBox();
            this.lblFala = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxFala = new System.Windows.Forms.ComboBox();
            this.lblOutras = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxOutras = new System.Windows.Forms.ComboBox();
            this.lblMitigador = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxMitigador = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ckFonte = new System.Windows.Forms.CheckBox();
            this.ckReceita = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbxPernas
            // 
            this.cbxPernas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPernas.FormattingEnabled = true;
            this.cbxPernas.Items.AddRange(new object[] {
            "Sem deficiência nos membros inferiores [0]",
            "Perna incapacitada [-10]",
            "Pernas faltando [-20]",
            "Nenhuma perna [-30]",
            "Paraplégico [-30]",
            "Pernas Tortas [-1]",
            "Joelho Dolorido [-1]"});
            this.cbxPernas.Location = new System.Drawing.Point(121, 12);
            this.cbxPernas.Name = "cbxPernas";
            this.cbxPernas.Size = new System.Drawing.Size(341, 21);
            this.cbxPernas.TabIndex = 0;
            this.cbxPernas.SelectedIndexChanged += new System.EventHandler(this.cbxPernas_SelectedIndexChanged);
            // 
            // tbxDeficiencia
            // 
            this.tbxDeficiencia.BackColor = System.Drawing.SystemColors.Control;
            this.tbxDeficiencia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDeficiencia.Enabled = false;
            this.tbxDeficiencia.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.tbxDeficiencia.Location = new System.Drawing.Point(15, 338);
            this.tbxDeficiencia.Multiline = true;
            this.tbxDeficiencia.Name = "tbxDeficiencia";
            this.tbxDeficiencia.Size = new System.Drawing.Size(497, 210);
            this.tbxDeficiencia.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Membros Inferiores";
            // 
            // lblPernas
            // 
            this.lblPernas.AutoSize = true;
            this.lblPernas.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPernas.Location = new System.Drawing.Point(468, 15);
            this.lblPernas.Name = "lblPernas";
            this.lblPernas.Size = new System.Drawing.Size(13, 13);
            this.lblPernas.TabIndex = 3;
            this.lblPernas.Text = "0";
            this.lblPernas.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // lblBracos
            // 
            this.lblBracos.AutoSize = true;
            this.lblBracos.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblBracos.Location = new System.Drawing.Point(468, 42);
            this.lblBracos.Name = "lblBracos";
            this.lblBracos.Size = new System.Drawing.Size(13, 13);
            this.lblBracos.TabIndex = 6;
            this.lblBracos.Text = "0";
            this.lblBracos.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Membros Superiores";
            // 
            // cbxBracos
            // 
            this.cbxBracos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBracos.FormattingEnabled = true;
            this.cbxBracos.Items.AddRange(new object[] {
            "Sem deficiência nos membros superiores [0]",
            "Maneta (Um braço) [-20]",
            "Maneta (Uma mão) [-15]",
            "Sem Um Dedo [-2]",
            "Sem o Polegar [-5]"});
            this.cbxBracos.Location = new System.Drawing.Point(121, 39);
            this.cbxBracos.Name = "cbxBracos";
            this.cbxBracos.Size = new System.Drawing.Size(341, 21);
            this.cbxBracos.TabIndex = 4;
            this.cbxBracos.SelectedIndexChanged += new System.EventHandler(this.cbxBracos_SelectedIndexChanged);
            // 
            // lblVisao
            // 
            this.lblVisao.AutoSize = true;
            this.lblVisao.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblVisao.Location = new System.Drawing.Point(468, 69);
            this.lblVisao.Name = "lblVisao";
            this.lblVisao.Size = new System.Drawing.Size(13, 13);
            this.lblVisao.TabIndex = 12;
            this.lblVisao.Text = "0";
            this.lblVisao.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Visão";
            // 
            // cbxVisao
            // 
            this.cbxVisao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVisao.FormattingEnabled = true;
            this.cbxVisao.Items.AddRange(new object[] {
            "Sem deficiência visual [0]",
            "Zarolho [-15]",
            "Hipermetropia [-25]",
            "Miopia [-25]",
            "Cegueira [-50]",
            "Cegueira Noturna [-10]",
            "Daltonismo [-10]"});
            this.cbxVisao.Location = new System.Drawing.Point(121, 66);
            this.cbxVisao.Name = "cbxVisao";
            this.cbxVisao.Size = new System.Drawing.Size(341, 21);
            this.cbxVisao.TabIndex = 10;
            this.cbxVisao.SelectedIndexChanged += new System.EventHandler(this.cbxVisao_SelectedIndexChanged);
            // 
            // ckMitigadorVisao
            // 
            this.ckMitigadorVisao.AutoSize = true;
            this.ckMitigadorVisao.Location = new System.Drawing.Point(121, 93);
            this.ckMitigadorVisao.Name = "ckMitigadorVisao";
            this.ckMitigadorVisao.Size = new System.Drawing.Size(401, 17);
            this.ckMitigadorVisao.TabIndex = 13;
            this.ckMitigadorVisao.Text = "Personagem vive em mundo NT5+ (apenas para Miopia e Hipermetropia) [-60%]";
            this.ckMitigadorVisao.UseVisualStyleBackColor = true;
            this.ckMitigadorVisao.CheckedChanged += new System.EventHandler(this.cbxVisao_SelectedIndexChanged);
            // 
            // lblAudicao
            // 
            this.lblAudicao.AutoSize = true;
            this.lblAudicao.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblAudicao.Location = new System.Drawing.Point(468, 119);
            this.lblAudicao.Name = "lblAudicao";
            this.lblAudicao.Size = new System.Drawing.Size(13, 13);
            this.lblAudicao.TabIndex = 16;
            this.lblAudicao.Text = "0";
            this.lblAudicao.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Audição";
            // 
            // cbxAudicao
            // 
            this.cbxAudicao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxAudicao.FormattingEnabled = true;
            this.cbxAudicao.Items.AddRange(new object[] {
            "Sem deficiência auditiva [0]",
            "Duro de Ouvido [-10]",
            "Surdez [-20]"});
            this.cbxAudicao.Location = new System.Drawing.Point(121, 116);
            this.cbxAudicao.Name = "cbxAudicao";
            this.cbxAudicao.Size = new System.Drawing.Size(341, 21);
            this.cbxAudicao.TabIndex = 14;
            this.cbxAudicao.SelectedIndexChanged += new System.EventHandler(this.cbxAudicao_SelectedIndexChanged);
            // 
            // lblFala
            // 
            this.lblFala.AutoSize = true;
            this.lblFala.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblFala.Location = new System.Drawing.Point(468, 146);
            this.lblFala.Name = "lblFala";
            this.lblFala.Size = new System.Drawing.Size(13, 13);
            this.lblFala.TabIndex = 19;
            this.lblFala.Text = "0";
            this.lblFala.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Fala/Olfato/Paladar";
            // 
            // cbxFala
            // 
            this.cbxFala.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFala.FormattingEnabled = true;
            this.cbxFala.Items.AddRange(new object[] {
            "Sem deficiência na fala, no olfato ou no paladar [0]",
            "Incapaz de falar [-15]",
            "Mudez [-25]",
            "Disosmia [-5]"});
            this.cbxFala.Location = new System.Drawing.Point(121, 143);
            this.cbxFala.Name = "cbxFala";
            this.cbxFala.Size = new System.Drawing.Size(341, 21);
            this.cbxFala.TabIndex = 17;
            this.cbxFala.SelectedIndexChanged += new System.EventHandler(this.cbxFala_SelectedIndexChanged);
            // 
            // lblOutras
            // 
            this.lblOutras.AutoSize = true;
            this.lblOutras.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblOutras.Location = new System.Drawing.Point(468, 173);
            this.lblOutras.Name = "lblOutras";
            this.lblOutras.Size = new System.Drawing.Size(13, 13);
            this.lblOutras.TabIndex = 22;
            this.lblOutras.Text = "0";
            this.lblOutras.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 173);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 13);
            this.label7.TabIndex = 21;
            this.label7.Text = "Outras";
            // 
            // cbxOutras
            // 
            this.cbxOutras.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxOutras.FormattingEnabled = true;
            this.cbxOutras.Items.AddRange(new object[] {
            "Sem outras deficiências [0]",
            "Corcunda [-10]",
            "Castrado [-1]",
            "Distúrbio Neurológico Suave [-15]",
            "Distúrbio Neurológico Grave [-35]",
            "Distúrbio Neurológico Incapacitante [-55]",
            "Epilepsia [-30]",
            "Acima do Peso [-1]",
            "Gordo [-3]",
            "Muito Gordo [-5]",
            "Nanismo [-15]"});
            this.cbxOutras.Location = new System.Drawing.Point(121, 170);
            this.cbxOutras.Name = "cbxOutras";
            this.cbxOutras.Size = new System.Drawing.Size(341, 21);
            this.cbxOutras.TabIndex = 20;
            this.cbxOutras.SelectedIndexChanged += new System.EventHandler(this.cbxOutras_SelectedIndexChanged);
            // 
            // lblMitigador
            // 
            this.lblMitigador.AutoSize = true;
            this.lblMitigador.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblMitigador.Location = new System.Drawing.Point(453, 15);
            this.lblMitigador.Name = "lblMitigador";
            this.lblMitigador.Size = new System.Drawing.Size(24, 13);
            this.lblMitigador.TabIndex = 25;
            this.lblMitigador.Text = "-0%";
            this.lblMitigador.TextChanged += new System.EventHandler(this.lblPernas_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "Mitigador";
            // 
            // cbxMitigador
            // 
            this.cbxMitigador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMitigador.FormattingEnabled = true;
            this.cbxMitigador.Items.AddRange(new object[] {
            "Sem mitigador possível [-0%]",
            "Mitigador vulnerável, pode ser roubado ou perdido (ex.: óculos) [-60%]",
            "Mitigador é uma droga, que precisa ser tomada diariamente [-60%]",
            "Mitigador envolve um tratamento semanal [-65%]",
            "Mitigador envolve um tratamento mensal [-70%]"});
            this.cbxMitigador.Location = new System.Drawing.Point(106, 12);
            this.cbxMitigador.Name = "cbxMitigador";
            this.cbxMitigador.Size = new System.Drawing.Size(341, 21);
            this.cbxMitigador.TabIndex = 23;
            this.cbxMitigador.SelectedIndexChanged += new System.EventHandler(this.cbxMitigador_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ckFonte);
            this.panel1.Controls.Add(this.ckReceita);
            this.panel1.Controls.Add(this.cbxMitigador);
            this.panel1.Controls.Add(this.lblMitigador);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(15, 197);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(497, 92);
            this.panel1.TabIndex = 26;
            // 
            // ckFonte
            // 
            this.ckFonte.AutoSize = true;
            this.ckFonte.Enabled = false;
            this.ckFonte.Location = new System.Drawing.Point(106, 62);
            this.ckFonte.Name = "ckFonte";
            this.ckFonte.Size = new System.Drawing.Size(366, 17);
            this.ckFonte.TabIndex = 27;
            this.ckFonte.Text = "Mitigador depende de fonte específica ou medicina experimental [+10%]";
            this.ckFonte.UseVisualStyleBackColor = true;
            this.ckFonte.CheckedChanged += new System.EventHandler(this.cbxMitigador_SelectedIndexChanged);
            // 
            // ckReceita
            // 
            this.ckReceita.AutoSize = true;
            this.ckReceita.Enabled = false;
            this.ckReceita.Location = new System.Drawing.Point(106, 39);
            this.ckReceita.Name = "ckReceita";
            this.ckReceita.Size = new System.Drawing.Size(367, 17);
            this.ckReceita.TabIndex = 26;
            this.ckReceita.Text = "Mitigador depende de uma receita especial (e possivelmente cara) [+5%]";
            this.ckReceita.UseVisualStyleBackColor = true;
            this.ckReceita.CheckedChanged += new System.EventHandler(this.cbxMitigador_SelectedIndexChanged);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblCusto);
            this.panel2.Location = new System.Drawing.Point(15, 295);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(497, 37);
            this.panel2.TabIndex = 41;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 33;
            this.label2.Text = "Custo:";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(59, 10);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 34;
            this.lblCusto.Text = "0";
            // 
            // FormDeficienciaFisica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(524, 561);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblOutras);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbxOutras);
            this.Controls.Add(this.lblFala);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbxFala);
            this.Controls.Add(this.lblAudicao);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbxAudicao);
            this.Controls.Add(this.ckMitigadorVisao);
            this.Controls.Add(this.lblVisao);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbxVisao);
            this.Controls.Add(this.lblBracos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxBracos);
            this.Controls.Add(this.lblPernas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxDeficiencia);
            this.Controls.Add(this.cbxPernas);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormDeficienciaFisica";
            this.Text = "Biblioteca das Deficiências Físicas (Não-Raciais) em GURPS";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxPernas;
        private System.Windows.Forms.TextBox tbxDeficiencia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPernas;
        private System.Windows.Forms.Label lblBracos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxBracos;
        private System.Windows.Forms.Label lblVisao;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxVisao;
        private System.Windows.Forms.CheckBox ckMitigadorVisao;
        private System.Windows.Forms.Label lblAudicao;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxAudicao;
        private System.Windows.Forms.Label lblFala;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxFala;
        private System.Windows.Forms.Label lblOutras;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxOutras;
        private System.Windows.Forms.Label lblMitigador;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxMitigador;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ckFonte;
        private System.Windows.Forms.CheckBox ckReceita;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCusto;
    }
}
namespace GURPSRules
{
    partial class FormDeslocamentoQuantico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDeslocamentoQuantico));
            this.gbDeslocamento = new System.Windows.Forms.GroupBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblEvento = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ckOrquestrador = new System.Windows.Forms.CheckBox();
            this.ckPlano = new System.Windows.Forms.CheckBox();
            this.cbxDivergencia = new System.Windows.Forms.ComboBox();
            this.nudDeslocamento = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbxTempo = new System.Windows.Forms.GroupBox();
            this.lblModTempo = new System.Windows.Forms.Label();
            this.lblTempo = new System.Windows.Forms.Label();
            this.nudTempo = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudQuantum = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbInfinity = new System.Windows.Forms.RadioButton();
            this.rbCentrum = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.gbxJanela = new System.Windows.Forms.GroupBox();
            this.lblJanela = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblExplicacao = new System.Windows.Forms.Label();
            this.nudJanela = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.gbxRetardo = new System.Windows.Forms.GroupBox();
            this.lblRetardo = new System.Windows.Forms.Label();
            this.nudRetardo = new System.Windows.Forms.NumericUpDown();
            this.lblAncora = new System.Windows.Forms.Label();
            this.gbDeslocamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslocamento)).BeginInit();
            this.gbxTempo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantum)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbxJanela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudJanela)).BeginInit();
            this.gbxRetardo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetardo)).BeginInit();
            this.SuspendLayout();
            // 
            // gbDeslocamento
            // 
            this.gbDeslocamento.Controls.Add(this.lblAncora);
            this.gbDeslocamento.Controls.Add(this.lblResultado);
            this.gbDeslocamento.Controls.Add(this.lblEvento);
            this.gbDeslocamento.Controls.Add(this.label6);
            this.gbDeslocamento.Controls.Add(this.ckOrquestrador);
            this.gbDeslocamento.Controls.Add(this.ckPlano);
            this.gbDeslocamento.Controls.Add(this.cbxDivergencia);
            this.gbDeslocamento.Controls.Add(this.nudDeslocamento);
            this.gbDeslocamento.Controls.Add(this.label1);
            this.gbDeslocamento.Enabled = false;
            this.gbDeslocamento.Location = new System.Drawing.Point(12, 154);
            this.gbDeslocamento.Name = "gbDeslocamento";
            this.gbDeslocamento.Size = new System.Drawing.Size(745, 230);
            this.gbDeslocamento.TabIndex = 0;
            this.gbDeslocamento.TabStop = false;
            this.gbDeslocamento.Text = "Deslocamento de Cronologia";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(10, 193);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(14, 13);
            this.lblResultado.TabIndex = 7;
            this.lblResultado.Text = "0";
            // 
            // lblEvento
            // 
            this.lblEvento.AutoSize = true;
            this.lblEvento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEvento.ForeColor = System.Drawing.Color.IndianRed;
            this.lblEvento.Location = new System.Drawing.Point(10, 152);
            this.lblEvento.Name = "lblEvento";
            this.lblEvento.Size = new System.Drawing.Size(13, 13);
            this.lblEvento.TabIndex = 6;
            this.lblEvento.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(424, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Selecione o grau da divergência ocorrida, que pode ter ajudado a deslocar a crono" +
    "logia:";
            // 
            // ckOrquestrador
            // 
            this.ckOrquestrador.AutoSize = true;
            this.ckOrquestrador.Location = new System.Drawing.Point(13, 81);
            this.ckOrquestrador.Name = "ckOrquestrador";
            this.ckOrquestrador.Size = new System.Drawing.Size(449, 17);
            this.ckOrquestrador.TabIndex = 4;
            this.ckOrquestrador.Text = "Orquestrador do plano centrano obteve sucesso decisivo na rolagem de Cliodinâmica" +
    " [+2]";
            this.ckOrquestrador.UseVisualStyleBackColor = true;
            this.ckOrquestrador.CheckedChanged += new System.EventHandler(this.cbxDivergencia_SelectedIndexChanged);
            // 
            // ckPlano
            // 
            this.ckPlano.AutoSize = true;
            this.ckPlano.Location = new System.Drawing.Point(13, 58);
            this.ckPlano.Name = "ckPlano";
            this.ckPlano.Size = new System.Drawing.Size(468, 17);
            this.ckPlano.TabIndex = 3;
            this.ckPlano.Text = "Violação ocorreu de acordo com plano do Centrum, e durante uma janela de instabil" +
    "idade [+3]";
            this.ckPlano.UseVisualStyleBackColor = true;
            this.ckPlano.CheckedChanged += new System.EventHandler(this.cbxDivergencia_SelectedIndexChanged);
            // 
            // cbxDivergencia
            // 
            this.cbxDivergencia.FormattingEnabled = true;
            this.cbxDivergencia.Items.AddRange(new object[] {
            "Evento Menor [+1]",
            "Evento Importante [+2]",
            "Evento Principal [+3]",
            "Evento Histórico [+4]",
            "Evento Mundial [+5]"});
            this.cbxDivergencia.Location = new System.Drawing.Point(13, 128);
            this.cbxDivergencia.Name = "cbxDivergencia";
            this.cbxDivergencia.Size = new System.Drawing.Size(269, 21);
            this.cbxDivergencia.TabIndex = 0;
            this.cbxDivergencia.SelectedIndexChanged += new System.EventHandler(this.cbxDivergencia_SelectedIndexChanged);
            // 
            // nudDeslocamento
            // 
            this.nudDeslocamento.Location = new System.Drawing.Point(510, 29);
            this.nudDeslocamento.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudDeslocamento.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudDeslocamento.Name = "nudDeslocamento";
            this.nudDeslocamento.Size = new System.Drawing.Size(48, 20);
            this.nudDeslocamento.TabIndex = 2;
            this.nudDeslocamento.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudDeslocamento.ValueChanged += new System.EventHandler(this.cbxDivergencia_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(494, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Se ocorrer algo que efetivamente possa mudar a cronologia de um eco, role 3d e se" +
    "lecione o resultado:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(260, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Role 3d para saber o retardo, e selecione o resultado:";
            // 
            // gbxTempo
            // 
            this.gbxTempo.Controls.Add(this.lblModTempo);
            this.gbxTempo.Controls.Add(this.lblTempo);
            this.gbxTempo.Controls.Add(this.nudTempo);
            this.gbxTempo.Controls.Add(this.label4);
            this.gbxTempo.Controls.Add(this.nudQuantum);
            this.gbxTempo.Controls.Add(this.panel1);
            this.gbxTempo.Controls.Add(this.label3);
            this.gbxTempo.Location = new System.Drawing.Point(389, 390);
            this.gbxTempo.Name = "gbxTempo";
            this.gbxTempo.Size = new System.Drawing.Size(368, 200);
            this.gbxTempo.TabIndex = 3;
            this.gbxTempo.TabStop = false;
            this.gbxTempo.Text = "Tempo para Localização";
            // 
            // lblModTempo
            // 
            this.lblModTempo.AutoSize = true;
            this.lblModTempo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblModTempo.Location = new System.Drawing.Point(286, 71);
            this.lblModTempo.Name = "lblModTempo";
            this.lblModTempo.Size = new System.Drawing.Size(19, 13);
            this.lblModTempo.TabIndex = 12;
            this.lblModTempo.Text = "[0]";
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.Location = new System.Drawing.Point(10, 157);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(14, 13);
            this.lblTempo.TabIndex = 11;
            this.lblTempo.Text = "0";
            // 
            // nudTempo
            // 
            this.nudTempo.Location = new System.Drawing.Point(232, 106);
            this.nudTempo.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudTempo.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudTempo.Name = "nudTempo";
            this.nudTempo.Size = new System.Drawing.Size(48, 20);
            this.nudTempo.TabIndex = 10;
            this.nudTempo.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudTempo.ValueChanged += new System.EventHandler(this.nudQuantum_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(10, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(196, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Quantum onde a cronologia estacionou:";
            // 
            // nudQuantum
            // 
            this.nudQuantum.Location = new System.Drawing.Point(232, 69);
            this.nudQuantum.Maximum = new decimal(new int[] {
            11,
            0,
            0,
            0});
            this.nudQuantum.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudQuantum.Name = "nudQuantum";
            this.nudQuantum.Size = new System.Drawing.Size(48, 20);
            this.nudQuantum.TabIndex = 8;
            this.nudQuantum.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudQuantum.ValueChanged += new System.EventHandler(this.nudQuantum_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbInfinity);
            this.panel1.Controls.Add(this.rbCentrum);
            this.panel1.Location = new System.Drawing.Point(13, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(347, 38);
            this.panel1.TabIndex = 4;
            // 
            // rbInfinity
            // 
            this.rbInfinity.AutoSize = true;
            this.rbInfinity.Checked = true;
            this.rbInfinity.Location = new System.Drawing.Point(74, 9);
            this.rbInfinity.Name = "rbInfinity";
            this.rbInfinity.Size = new System.Drawing.Size(78, 17);
            this.rbInfinity.TabIndex = 2;
            this.rbInfinity.TabStop = true;
            this.rbInfinity.Text = "Linha-Base";
            this.rbInfinity.UseVisualStyleBackColor = true;
            this.rbInfinity.CheckedChanged += new System.EventHandler(this.nudQuantum_ValueChanged);
            // 
            // rbCentrum
            // 
            this.rbCentrum.AutoSize = true;
            this.rbCentrum.Location = new System.Drawing.Point(196, 9);
            this.rbCentrum.Name = "rbCentrum";
            this.rbCentrum.Size = new System.Drawing.Size(64, 17);
            this.rbCentrum.TabIndex = 3;
            this.rbCentrum.Text = "Centrum";
            this.rbCentrum.UseVisualStyleBackColor = true;
            this.rbCentrum.CheckedChanged += new System.EventHandler(this.nudQuantum_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 26);
            this.label3.TabIndex = 1;
            this.label3.Text = "Role 3d para saber o tempo necessário para\nlocalizar a cronologia perdida:";
            // 
            // gbxJanela
            // 
            this.gbxJanela.Controls.Add(this.lblJanela);
            this.gbxJanela.Controls.Add(this.label7);
            this.gbxJanela.Controls.Add(this.lblExplicacao);
            this.gbxJanela.Controls.Add(this.nudJanela);
            this.gbxJanela.Controls.Add(this.label5);
            this.gbxJanela.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.gbxJanela.Location = new System.Drawing.Point(12, 12);
            this.gbxJanela.Name = "gbxJanela";
            this.gbxJanela.Size = new System.Drawing.Size(745, 136);
            this.gbxJanela.TabIndex = 2;
            this.gbxJanela.TabStop = false;
            this.gbxJanela.Text = "Janela de Instabilidade Paratemporal";
            // 
            // lblJanela
            // 
            this.lblJanela.AutoSize = true;
            this.lblJanela.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJanela.Location = new System.Drawing.Point(641, 112);
            this.lblJanela.Name = "lblJanela";
            this.lblJanela.Size = new System.Drawing.Size(49, 13);
            this.lblJanela.TabIndex = 8;
            this.lblJanela.Text = "Estável";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(11, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(573, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Para determinar aleatoriamente se o eco está numa janela de instabilidade paratem" +
    "poral, role 1d e selecione o resultado:";
            // 
            // lblExplicacao
            // 
            this.lblExplicacao.AutoSize = true;
            this.lblExplicacao.Location = new System.Drawing.Point(11, 26);
            this.lblExplicacao.Name = "lblExplicacao";
            this.lblExplicacao.Size = new System.Drawing.Size(726, 65);
            this.lblExplicacao.TabIndex = 6;
            this.lblExplicacao.Text = resources.GetString("lblExplicacao.Text");
            // 
            // nudJanela
            // 
            this.nudJanela.Location = new System.Drawing.Point(587, 110);
            this.nudJanela.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudJanela.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudJanela.Name = "nudJanela";
            this.nudJanela.Size = new System.Drawing.Size(48, 20);
            this.nudJanela.TabIndex = 5;
            this.nudJanela.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudJanela.ValueChanged += new System.EventHandler(this.nudJanela_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(547, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Para saber se um eco está passando por uma janela de instabilidade paratemporal, " +
    "role 1d e selecione o resultado:";
            // 
            // gbxRetardo
            // 
            this.gbxRetardo.Controls.Add(this.lblRetardo);
            this.gbxRetardo.Controls.Add(this.nudRetardo);
            this.gbxRetardo.Controls.Add(this.label2);
            this.gbxRetardo.Location = new System.Drawing.Point(12, 390);
            this.gbxRetardo.Name = "gbxRetardo";
            this.gbxRetardo.Size = new System.Drawing.Size(371, 200);
            this.gbxRetardo.TabIndex = 2;
            this.gbxRetardo.TabStop = false;
            this.gbxRetardo.Text = "Retardo do Deslocamento";
            // 
            // lblRetardo
            // 
            this.lblRetardo.AutoSize = true;
            this.lblRetardo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRetardo.Location = new System.Drawing.Point(11, 157);
            this.lblRetardo.Name = "lblRetardo";
            this.lblRetardo.Size = new System.Drawing.Size(14, 13);
            this.lblRetardo.TabIndex = 10;
            this.lblRetardo.Text = "0";
            // 
            // nudRetardo
            // 
            this.nudRetardo.Location = new System.Drawing.Point(277, 69);
            this.nudRetardo.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudRetardo.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudRetardo.Name = "nudRetardo";
            this.nudRetardo.Size = new System.Drawing.Size(48, 20);
            this.nudRetardo.TabIndex = 9;
            this.nudRetardo.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudRetardo.ValueChanged += new System.EventHandler(this.nudRetardo_ValueChanged);
            // 
            // lblAncora
            // 
            this.lblAncora.AutoSize = true;
            this.lblAncora.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAncora.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblAncora.Location = new System.Drawing.Point(564, 31);
            this.lblAncora.Name = "lblAncora";
            this.lblAncora.Size = new System.Drawing.Size(103, 13);
            this.lblAncora.TabIndex = 9;
            this.lblAncora.Text = "Possível âncora!";
            // 
            // FormDeslocamentoQuantico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 598);
            this.Controls.Add(this.gbxJanela);
            this.Controls.Add(this.gbxTempo);
            this.Controls.Add(this.gbxRetardo);
            this.Controls.Add(this.gbDeslocamento);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDeslocamentoQuantico";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Deslocamento de Cronologias";
            this.gbDeslocamento.ResumeLayout(false);
            this.gbDeslocamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslocamento)).EndInit();
            this.gbxTempo.ResumeLayout(false);
            this.gbxTempo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantum)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbxJanela.ResumeLayout(false);
            this.gbxJanela.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudJanela)).EndInit();
            this.gbxRetardo.ResumeLayout(false);
            this.gbxRetardo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetardo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDeslocamento;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxDivergencia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ckOrquestrador;
        private System.Windows.Forms.CheckBox ckPlano;
        private System.Windows.Forms.NumericUpDown nudDeslocamento;
        private System.Windows.Forms.GroupBox gbxTempo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbxJanela;
        private System.Windows.Forms.NumericUpDown nudJanela;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblEvento;
        private System.Windows.Forms.Label lblExplicacao;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.GroupBox gbxRetardo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbInfinity;
        private System.Windows.Forms.RadioButton rbCentrum;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudQuantum;
        private System.Windows.Forms.Label lblRetardo;
        private System.Windows.Forms.NumericUpDown nudRetardo;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.NumericUpDown nudTempo;
        private System.Windows.Forms.Label lblModTempo;
        private System.Windows.Forms.Label lblJanela;
        private System.Windows.Forms.Label lblAncora;
    }
}
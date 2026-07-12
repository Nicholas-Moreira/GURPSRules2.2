namespace GURPSRules
{
    partial class FormParacronica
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
            this.gbxTransportador = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.nudCarga = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.ckFurtividade = new System.Windows.Forms.CheckBox();
            this.cbxTipo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudTransportador = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudProjetor = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDados = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTempo = new System.Windows.Forms.Label();
            this.cbxFontes = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.gbxTransportador.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTransportador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProjetor)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxTransportador
            // 
            this.gbxTransportador.Controls.Add(this.label9);
            this.gbxTransportador.Controls.Add(this.nudCarga);
            this.gbxTransportador.Controls.Add(this.label8);
            this.gbxTransportador.Controls.Add(this.ckFurtividade);
            this.gbxTransportador.Controls.Add(this.cbxTipo);
            this.gbxTransportador.Controls.Add(this.label5);
            this.gbxTransportador.Controls.Add(this.label3);
            this.gbxTransportador.Controls.Add(this.nudTransportador);
            this.gbxTransportador.Controls.Add(this.label4);
            this.gbxTransportador.Controls.Add(this.label2);
            this.gbxTransportador.Controls.Add(this.nudProjetor);
            this.gbxTransportador.Controls.Add(this.label1);
            this.gbxTransportador.Location = new System.Drawing.Point(12, 12);
            this.gbxTransportador.Name = "gbxTransportador";
            this.gbxTransportador.Size = new System.Drawing.Size(461, 273);
            this.gbxTransportador.TabIndex = 0;
            this.gbxTransportador.TabStop = false;
            this.gbxTransportador.Text = "Transportador";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(401, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(19, 13);
            this.label9.TabIndex = 15;
            this.label9.Text = "kg";
            // 
            // nudCarga
            // 
            this.nudCarga.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudCarga.Location = new System.Drawing.Point(347, 68);
            this.nudCarga.Maximum = new decimal(new int[] {
            9000,
            0,
            0,
            0});
            this.nudCarga.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCarga.Name = "nudCarga";
            this.nudCarga.Size = new System.Drawing.Size(48, 20);
            this.nudCarga.TabIndex = 13;
            this.nudCarga.Value = new decimal(new int[] {
            900,
            0,
            0,
            0});
            this.nudCarga.ValueChanged += new System.EventHandler(this.cbxTipo_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(318, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Carga aproximada a ser transportada (pessoal, equipamentos, etc)";
            // 
            // ckFurtividade
            // 
            this.ckFurtividade.AutoSize = true;
            this.ckFurtividade.Location = new System.Drawing.Point(6, 150);
            this.ckFurtividade.Name = "ckFurtividade";
            this.ckFurtividade.Size = new System.Drawing.Size(124, 17);
            this.ckFurtividade.TabIndex = 11;
            this.ckFurtividade.Text = "Furtividade Quântica";
            this.ckFurtividade.UseVisualStyleBackColor = true;
            this.ckFurtividade.CheckedChanged += new System.EventHandler(this.cbxTipo_SelectedIndexChanged);
            // 
            // cbxTipo
            // 
            this.cbxTipo.FormattingEnabled = true;
            this.cbxTipo.Items.AddRange(new object[] {
            "Subquântico",
            "Quântico",
            "Biquântico"});
            this.cbxTipo.Location = new System.Drawing.Point(108, 27);
            this.cbxTipo.Name = "cbxTipo";
            this.cbxTipo.Size = new System.Drawing.Size(138, 21);
            this.cbxTipo.TabIndex = 9;
            this.cbxTipo.SelectedIndexChanged += new System.EventHandler(this.cbxTipo_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Gerador de Campo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(401, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "ton";
            // 
            // nudTransportador
            // 
            this.nudTransportador.Location = new System.Drawing.Point(347, 28);
            this.nudTransportador.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTransportador.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTransportador.Name = "nudTransportador";
            this.nudTransportador.Size = new System.Drawing.Size(48, 20);
            this.nudTransportador.TabIndex = 4;
            this.nudTransportador.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTransportador.ValueChanged += new System.EventHandler(this.cbxTipo_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(277, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Capacidade";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(240, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "ton";
            // 
            // nudProjetor
            // 
            this.nudProjetor.Location = new System.Drawing.Point(186, 108);
            this.nudProjetor.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudProjetor.Name = "nudProjetor";
            this.nudProjetor.Size = new System.Drawing.Size(48, 20);
            this.nudProjetor.TabIndex = 1;
            this.nudProjetor.ValueChanged += new System.EventHandler(this.cbxTipo_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Capacidade do Projetor (se houver)";
            // 
            // lblDados
            // 
            this.lblDados.AutoSize = true;
            this.lblDados.Location = new System.Drawing.Point(3, 33);
            this.lblDados.Name = "lblDados";
            this.lblDados.Size = new System.Drawing.Size(48, 13);
            this.lblDados.TabIndex = 6;
            this.lblDados.Text = "lblDados";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.lblDados);
            this.panel1.Location = new System.Drawing.Point(479, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(333, 273);
            this.panel1.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(115, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Dados";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTempo);
            this.groupBox1.Controls.Add(this.cbxFontes);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(12, 291);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 74);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Recarga caseira (em análise)";
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Location = new System.Drawing.Point(426, 34);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(240, 13);
            this.lblTempo.TabIndex = 12;
            this.lblTempo.Text = "Tempo necessário para abastecimento da bateria";
            // 
            // cbxFontes
            // 
            this.cbxFontes.FormattingEnabled = true;
            this.cbxFontes.Items.AddRange(new object[] {
            "Esteira acionada por ser humano com ST 10 [NT 1]",
            "Esteira acionada por boi com ST 27 [NT 1]",
            "Penteconter grego com 50 remadores [NT 2]",
            "Roda d\'água romana [NT 2]",
            "Esteira acionada por cavalo com ST 25 usando colar [NT 3]",
            "Moinho de vento persa [NT 3]",
            "Moinho de vento alemão [NT 4]",
            "Moinho de vento holandês [NT 5]",
            "Motor a vapor anterior a 1690 [NT 5]",
            "Motor a Vapor de Newcomen (a partir de 1712) [NT 5]",
            "Motor a Vapor de Watt (a partir de 1760) [NT 5]",
            "Motor de Locomotiva [NT 5]"});
            this.cbxFontes.Location = new System.Drawing.Point(108, 31);
            this.cbxFontes.Name = "cbxFontes";
            this.cbxFontes.Size = new System.Drawing.Size(287, 21);
            this.cbxFontes.TabIndex = 11;
            this.cbxFontes.SelectedIndexChanged += new System.EventHandler(this.cbxFontes_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 34);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(93, 13);
            this.label10.TabIndex = 10;
            this.label10.Text = "Fontes de Energia";
            // 
            // FormParacronica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 377);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gbxTransportador);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormParacronica";
            this.ShowInTaskbar = false;
            this.Text = "Calculadora Paracrônica";
            this.gbxTransportador.ResumeLayout(false);
            this.gbxTransportador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTransportador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProjetor)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxTransportador;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudProjetor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTransportador;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox ckFurtividade;
        private System.Windows.Forms.ComboBox cbxTipo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDados;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudCarga;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbxFontes;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblTempo;
    }
}
namespace GURPSRules
{
    partial class FormEncolhimento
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
            this.lblCustoVantagem = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nudMT = new System.Windows.Forms.NumericUpDown();
            this.lblAltura = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudNivel = new System.Windows.Forms.NumericUpDown();
            this.cbxAfetaOutros = new System.Windows.Forms.ComboBox();
            this.cbxCarregarObjetos = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.lblCusto = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTempo = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblAlturaMT = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblRedPeso = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblMT = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.nudPeso = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudMT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCustoVantagem
            // 
            this.lblCustoVantagem.AutoSize = true;
            this.lblCustoVantagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoVantagem.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCustoVantagem.Location = new System.Drawing.Point(374, 35);
            this.lblCustoVantagem.Name = "lblCustoVantagem";
            this.lblCustoVantagem.Size = new System.Drawing.Size(14, 13);
            this.lblCustoVantagem.TabIndex = 29;
            this.lblCustoVantagem.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(60, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 13);
            this.label5.TabIndex = 27;
            this.label5.Text = "MT normal do personagem";
            // 
            // nudMT
            // 
            this.nudMT.Location = new System.Drawing.Point(199, 7);
            this.nudMT.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudMT.Name = "nudMT";
            this.nudMT.Size = new System.Drawing.Size(45, 20);
            this.nudMT.TabIndex = 26;
            this.nudMT.ValueChanged += new System.EventHandler(this.nudMT_ValueChanged);
            // 
            // lblAltura
            // 
            this.lblAltura.AutoSize = true;
            this.lblAltura.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltura.ForeColor = System.Drawing.Color.Navy;
            this.lblAltura.Location = new System.Drawing.Point(183, 40);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(24, 13);
            this.lblAltura.TabIndex = 24;
            this.lblAltura.Text = "0 m";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(80, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "Nivel de Encolhimento";
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(199, 33);
            this.nudNivel.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(45, 20);
            this.nudNivel.TabIndex = 20;
            this.nudNivel.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // cbxAfetaOutros
            // 
            this.cbxAfetaOutros.FormattingEnabled = true;
            this.cbxAfetaOutros.Items.AddRange(new object[] {
            "Não afeta a outros [+0%]",
            "Pode carregar 1 pessoa [+50%]",
            "Pode carregar até 2 pessoas [+100%]",
            "Pode carregar até 3 pessoas [+150%]",
            "Pode carregar até 4 pessoas [+200%]"});
            this.cbxAfetaOutros.Location = new System.Drawing.Point(13, 43);
            this.cbxAfetaOutros.Name = "cbxAfetaOutros";
            this.cbxAfetaOutros.Size = new System.Drawing.Size(348, 21);
            this.cbxAfetaOutros.TabIndex = 32;
            this.cbxAfetaOutros.SelectedIndexChanged += new System.EventHandler(this.cbxAfetaOutros_SelectedIndexChanged);
            // 
            // cbxCarregarObjetos
            // 
            this.cbxCarregarObjetos.FormattingEnabled = true;
            this.cbxCarregarObjetos.Items.AddRange(new object[] {
            "Não pode carregar objetos [+0%]",
            "Pode caregar até Nenhuma Carga [+10%]",
            "Pode carregar até Carga Leve [+20%]",
            "Pode carregar até Carga Média [+50%]",
            "Pode carregar até Carga Pesada [+100%]"});
            this.cbxCarregarObjetos.Location = new System.Drawing.Point(13, 90);
            this.cbxCarregarObjetos.Name = "cbxCarregarObjetos";
            this.cbxCarregarObjetos.Size = new System.Drawing.Size(348, 21);
            this.cbxCarregarObjetos.TabIndex = 33;
            this.cbxCarregarObjetos.SelectedIndexChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "Afeta outros";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 13);
            this.label4.TabIndex = 35;
            this.label4.Text = "Capaz de carregar objetos";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(12, 121);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(291, 17);
            this.checkBox1.TabIndex = 36;
            this.checkBox1.Text = "Pode provocar dano total em tamanho reduzido [+100%]";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(12, 144);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(290, 17);
            this.checkBox2.TabIndex = 37;
            this.checkBox2.Text = "Possui Deslocamento total em tamanho reduzido [+30%]";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(12, 167);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(236, 17);
            this.checkBox3.TabIndex = 38;
            this.checkBox3.Text = "Possui PV total em tamanho reduzido [+30%]";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(12, 190);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(238, 17);
            this.checkBox4.TabIndex = 39;
            this.checkBox4.Text = "Possui RD total em tamanho reduzido [+30%]";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(91, 23);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 41;
            this.lblCusto.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 13);
            this.label6.TabIndex = 40;
            this.label6.Text = "Custo Total:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblCusto);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 448);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(477, 60);
            this.panel1.TabIndex = 42;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbxAfetaOutros);
            this.groupBox1.Controls.Add(this.checkBox4);
            this.groupBox1.Controls.Add(this.cbxCarregarObjetos);
            this.groupBox1.Controls.Add(this.checkBox3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Location = new System.Drawing.Point(10, 219);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(453, 221);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Modificadores";
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.ForeColor = System.Drawing.Color.Navy;
            this.lblTempo.Location = new System.Drawing.Point(183, 96);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(33, 13);
            this.lblTempo.TabIndex = 45;
            this.lblTempo.Text = "0 seg";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Location = new System.Drawing.Point(250, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 13);
            this.label7.TabIndex = 48;
            this.label7.Text = "Altura mínima:";
            // 
            // lblAlturaMT
            // 
            this.lblAlturaMT.AutoSize = true;
            this.lblAlturaMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlturaMT.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblAlturaMT.Location = new System.Drawing.Point(330, 9);
            this.lblAlturaMT.Name = "lblAlturaMT";
            this.lblAlturaMT.Size = new System.Drawing.Size(45, 13);
            this.lblAlturaMT.TabIndex = 49;
            this.lblAlturaMT.Text = "1,51 m";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(249, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(119, 13);
            this.label9.TabIndex = 46;
            this.label9.Text = "Custo do Encolhimento:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblRedPeso);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.lblMT);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label15);
            this.panel3.Controls.Add(this.lblAltura);
            this.panel3.Controls.Add(this.lblTempo);
            this.panel3.Location = new System.Drawing.Point(10, 85);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(243, 128);
            this.panel3.TabIndex = 50;
            // 
            // lblRedPeso
            // 
            this.lblRedPeso.AutoSize = true;
            this.lblRedPeso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedPeso.ForeColor = System.Drawing.Color.Navy;
            this.lblRedPeso.Location = new System.Drawing.Point(183, 68);
            this.lblRedPeso.Name = "lblRedPeso";
            this.lblRedPeso.Size = new System.Drawing.Size(28, 13);
            this.lblRedPeso.TabIndex = 51;
            this.lblRedPeso.Text = "0 kg";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(89, 68);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 13);
            this.label11.TabIndex = 50;
            this.label11.Text = "Peso para o MT:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(109, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 13);
            this.label8.TabIndex = 48;
            this.label8.Text = "MT atingido:";
            // 
            // lblMT
            // 
            this.lblMT.AutoSize = true;
            this.lblMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMT.ForeColor = System.Drawing.Color.Navy;
            this.lblMT.Location = new System.Drawing.Point(183, 12);
            this.lblMT.Name = "lblMT";
            this.lblMT.Size = new System.Drawing.Size(16, 13);
            this.lblMT.TabIndex = 49;
            this.lblMT.Text = "-1";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(26, 40);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(149, 13);
            this.label12.TabIndex = 3;
            this.label12.Text = "Altura máxima atingida no MT:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(22, 96);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(153, 13);
            this.label15.TabIndex = 21;
            this.label15.Text = "Tempo para atingir o novo MT:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(80, 61);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(107, 13);
            this.label10.TabIndex = 52;
            this.label10.Text = "Peso do personagem";
            // 
            // nudPeso
            // 
            this.nudPeso.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudPeso.Location = new System.Drawing.Point(199, 59);
            this.nudPeso.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPeso.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPeso.Name = "nudPeso";
            this.nudPeso.Size = new System.Drawing.Size(45, 20);
            this.nudPeso.TabIndex = 51;
            this.nudPeso.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            this.nudPeso.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(247, 61);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(19, 13);
            this.label13.TabIndex = 53;
            this.label13.Text = "kg";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(259, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 52);
            this.label3.TabIndex = 54;
            this.label3.Text = "Obs.: Aumentando a ST com a altura,\nobtém-se um desconto no custo da ST\nadicional" +
    " igual a 10% por nível,\naté o limite de 80%!";
            // 
            // FormEncolhimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 508);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.nudPeso);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.lblCustoVantagem);
            this.Controls.Add(this.lblAlturaMT);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudMT);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudNivel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormEncolhimento";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Calculadora de Encolhimento";
            ((System.ComponentModel.ISupportInitialize)(this.nudMT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCustoVantagem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudMT;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.ComboBox cbxAfetaOutros;
        private System.Windows.Forms.ComboBox cbxCarregarObjetos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblAlturaMT;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblMT;
        private System.Windows.Forms.Label lblRedPeso;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudPeso;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label3;
    }
}
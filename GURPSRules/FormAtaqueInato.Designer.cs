namespace GURPSRules
{
    partial class FormAtaqueInato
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
            this.lblDano = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox9 = new System.Windows.Forms.CheckBox();
            this.checkBox10 = new System.Windows.Forms.CheckBox();
            this.checkBox11 = new System.Windows.Forms.CheckBox();
            this.cbxPerfurante = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.gbMod = new System.Windows.Forms.GroupBox();
            this.checkBox13 = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxRadiacao = new System.Windows.Forms.ComboBox();
            this.checkBox12 = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxPerigo = new System.Windows.Forms.ComboBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label12 = new System.Windows.Forms.Label();
            this.nudDanoAdicional = new System.Windows.Forms.NumericUpDown();
            this.ck1Ponto = new System.Windows.Forms.CheckBox();
            this.gbAtaque = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDanoBruto = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            this.gbMod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDanoAdicional)).BeginInit();
            this.gbAtaque.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(46, 162);
            this.nudNivel.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudNivel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(53, 20);
            this.nudNivel.TabIndex = 0;
            this.nudNivel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNivel.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nivel";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(265, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Dano:";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDano.Location = new System.Drawing.Point(298, 164);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(21, 13);
            this.lblDano.TabIndex = 3;
            this.lblDano.Text = "1d";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(17, 422);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(510, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Obs.: Via de regra, este é um ataque à distância com 1/2D 10, Max 100, Prec 3, Cd" +
    "T 1, Tiros N/A e Recuo 1";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Location = new System.Drawing.Point(11, 19);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(113, 17);
            this.checkBox1.TabIndex = 6;
            this.checkBox1.Text = "Contusão [5/nivel]";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(393, 42);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(119, 17);
            this.checkBox6.TabIndex = 11;
            this.checkBox6.Text = "Por Toxina [4/nivel]";
            this.checkBox6.UseVisualStyleBackColor = true;
            this.checkBox6.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(203, 42);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(120, 17);
            this.checkBox7.TabIndex = 12;
            this.checkBox7.Text = "Perfuração [8/nivel]";
            this.checkBox7.UseVisualStyleBackColor = true;
            this.checkBox7.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(203, 19);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(106, 17);
            this.checkBox8.TabIndex = 13;
            this.checkBox8.Text = "Fadiga [10/nivel]";
            this.checkBox8.UseVisualStyleBackColor = true;
            this.checkBox8.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox9
            // 
            this.checkBox9.AutoSize = true;
            this.checkBox9.Location = new System.Drawing.Point(11, 42);
            this.checkBox9.Name = "checkBox9";
            this.checkBox9.Size = new System.Drawing.Size(116, 17);
            this.checkBox9.TabIndex = 14;
            this.checkBox9.Text = "Corrosão [10/nivel]";
            this.checkBox9.UseVisualStyleBackColor = true;
            this.checkBox9.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox10
            // 
            this.checkBox10.AutoSize = true;
            this.checkBox10.Location = new System.Drawing.Point(393, 19);
            this.checkBox10.Name = "checkBox10";
            this.checkBox10.Size = new System.Drawing.Size(125, 17);
            this.checkBox10.TabIndex = 15;
            this.checkBox10.Text = "Queimadura [5/nivel]";
            this.checkBox10.UseVisualStyleBackColor = true;
            this.checkBox10.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox11
            // 
            this.checkBox11.AutoSize = true;
            this.checkBox11.Location = new System.Drawing.Point(11, 65);
            this.checkBox11.Name = "checkBox11";
            this.checkBox11.Size = new System.Drawing.Size(93, 17);
            this.checkBox11.TabIndex = 16;
            this.checkBox11.Text = "Corte [7/nivel]";
            this.checkBox11.UseVisualStyleBackColor = true;
            this.checkBox11.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cbxPerfurante
            // 
            this.cbxPerfurante.FormattingEnabled = true;
            this.cbxPerfurante.Items.AddRange(new object[] {
            "Não-Perfurante [0/nivel]",
            "Pouco Perfurante (pa-): Dardos e outros projéteis de baixa energia ou que tendem " +
                "a atravessar o alvo [3/nivel]",
            "Perfurante (pa): Maioria das balas de rifle e pistolas [5/nivel]",
            "Muito Perfurante (pa+): Balas sólidas de alto calibre, de ponta oca ou que abrem " +
                "grandes feridas [6/nivel]",
            "Extremamente Perfurante (pa++): Projéteis que abrem ferimentos ainda maiores! [8/" +
                "nivel]"});
            this.cbxPerfurante.Location = new System.Drawing.Point(11, 110);
            this.cbxPerfurante.Name = "cbxPerfurante";
            this.cbxPerfurante.Size = new System.Drawing.Size(507, 21);
            this.cbxPerfurante.TabIndex = 17;
            this.cbxPerfurante.SelectedIndexChanged += new System.EventHandler(this.cbxPerfurante_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 94);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Perfurante";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 398);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Custo final: ";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(85, 398);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "0";
            // 
            // gbMod
            // 
            this.gbMod.Controls.Add(this.checkBox13);
            this.gbMod.Controls.Add(this.label11);
            this.gbMod.Controls.Add(this.label10);
            this.gbMod.Controls.Add(this.cbxRadiacao);
            this.gbMod.Controls.Add(this.checkBox12);
            this.gbMod.Controls.Add(this.label9);
            this.gbMod.Controls.Add(this.label8);
            this.gbMod.Controls.Add(this.cbxPerigo);
            this.gbMod.Controls.Add(this.checkBox5);
            this.gbMod.Controls.Add(this.checkBox4);
            this.gbMod.Controls.Add(this.checkBox3);
            this.gbMod.Controls.Add(this.checkBox2);
            this.gbMod.Location = new System.Drawing.Point(9, 223);
            this.gbMod.Name = "gbMod";
            this.gbMod.Size = new System.Drawing.Size(525, 163);
            this.gbMod.TabIndex = 22;
            this.gbMod.TabStop = false;
            this.gbMod.Text = "Modificadores de Dano";
            // 
            // checkBox13
            // 
            this.checkBox13.AutoSize = true;
            this.checkBox13.Location = new System.Drawing.Point(271, 65);
            this.checkBox13.Name = "checkBox13";
            this.checkBox13.Size = new System.Drawing.Size(207, 17);
            this.checkBox13.TabIndex = 26;
            this.checkBox13.Text = "Trauma por Impacto Duplo (tid) [+20%]";
            this.checkBox13.UseVisualStyleBackColor = true;
            this.checkBox13.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label11.Location = new System.Drawing.Point(309, 126);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(203, 13);
            this.label11.TabIndex = 25;
            this.label11.Text = "Obs.: Apenas para Toxina ou Queimadura";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 126);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 24;
            this.label10.Text = "Radiação";
            // 
            // cbxRadiacao
            // 
            this.cbxRadiacao.Enabled = false;
            this.cbxRadiacao.FormattingEnabled = true;
            this.cbxRadiacao.Items.AddRange(new object[] {
            "Sem dano por Radiação [+0%]",
            "Em dano por Toxina [+25%]",
            "Em dano por Queimadura [+100%]"});
            this.cbxRadiacao.Location = new System.Drawing.Point(67, 123);
            this.cbxRadiacao.Name = "cbxRadiacao";
            this.cbxRadiacao.Size = new System.Drawing.Size(242, 21);
            this.cbxRadiacao.TabIndex = 23;
            this.cbxRadiacao.SelectedIndexChanged += new System.EventHandler(this.cbxRadiacao_SelectedIndexChanged);
            // 
            // checkBox12
            // 
            this.checkBox12.AutoSize = true;
            this.checkBox12.Location = new System.Drawing.Point(271, 42);
            this.checkBox12.Name = "checkBox12";
            this.checkBox12.Size = new System.Drawing.Size(147, 17);
            this.checkBox12.TabIndex = 22;
            this.checkBox12.Text = "Sobretensão (sob) [+20%]";
            this.checkBox12.UseVisualStyleBackColor = true;
            this.checkBox12.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(309, 99);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(130, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Obs.: Apenas para Fadiga";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(23, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 20;
            this.label8.Text = "Perigo";
            // 
            // cbxPerigo
            // 
            this.cbxPerigo.Enabled = false;
            this.cbxPerigo.FormattingEnabled = true;
            this.cbxPerigo.Items.AddRange(new object[] {
            "Ataque Inato sem Fadiga [+0%]",
            "Afogamento [+0%]",
            "Congelamento [+20%]",
            "Desidratação [+20%]",
            "Sono Perdido [+50%]",
            "Fome [+40%]",
            "Sufocamento [+0%]"});
            this.cbxPerigo.Location = new System.Drawing.Point(67, 96);
            this.cbxPerigo.Name = "cbxPerigo";
            this.cbxPerigo.Size = new System.Drawing.Size(242, 21);
            this.cbxPerigo.TabIndex = 19;
            this.cbxPerigo.SelectedIndexChanged += new System.EventHandler(this.cbxRadiacao_SelectedIndexChanged);
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(5, 42);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(185, 17);
            this.checkBox5.TabIndex = 10;
            this.checkBox5.Text = "Fragmentação (frag) [+15%/dado]";
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(5, 65);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(136, 17);
            this.checkBox4.TabIndex = 9;
            this.checkBox4.Text = "Incendiário (inc) [+10%]";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(271, 19);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(161, 17);
            this.checkBox3.TabIndex = 8;
            this.checkBox3.Text = "Projeção Dupla (pdp) [+20%]";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(5, 19);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(157, 17);
            this.checkBox2.TabIndex = 7;
            this.checkBox2.Text = "Explosão (exp) [+50%/nivel]";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(122, 164);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(77, 13);
            this.label12.TabIndex = 24;
            this.label12.Text = "Dados parciais";
            // 
            // nudDanoAdicional
            // 
            this.nudDanoAdicional.Location = new System.Drawing.Point(205, 162);
            this.nudDanoAdicional.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudDanoAdicional.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            -2147483648});
            this.nudDanoAdicional.Name = "nudDanoAdicional";
            this.nudDanoAdicional.Size = new System.Drawing.Size(41, 20);
            this.nudDanoAdicional.TabIndex = 23;
            this.nudDanoAdicional.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // ck1Ponto
            // 
            this.ck1Ponto.AutoSize = true;
            this.ck1Ponto.ForeColor = System.Drawing.Color.Maroon;
            this.ck1Ponto.Location = new System.Drawing.Point(72, 200);
            this.ck1Ponto.Name = "ck1Ponto";
            this.ck1Ponto.Size = new System.Drawing.Size(376, 17);
            this.ck1Ponto.TabIndex = 19;
            this.ck1Ponto.Text = "O Ataque Inato produz apenas 1 ponto de dano (ex. dardo de zarabatana)";
            this.ck1Ponto.UseVisualStyleBackColor = true;
            this.ck1Ponto.CheckedChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // gbAtaque
            // 
            this.gbAtaque.Controls.Add(this.checkBox11);
            this.gbAtaque.Controls.Add(this.checkBox1);
            this.gbAtaque.Controls.Add(this.label5);
            this.gbAtaque.Controls.Add(this.checkBox8);
            this.gbAtaque.Controls.Add(this.cbxPerfurante);
            this.gbAtaque.Controls.Add(this.checkBox6);
            this.gbAtaque.Controls.Add(this.checkBox7);
            this.gbAtaque.Controls.Add(this.checkBox9);
            this.gbAtaque.Controls.Add(this.checkBox10);
            this.gbAtaque.Location = new System.Drawing.Point(9, 12);
            this.gbAtaque.Name = "gbAtaque";
            this.gbAtaque.Size = new System.Drawing.Size(525, 144);
            this.gbAtaque.TabIndex = 25;
            this.gbAtaque.TabStop = false;
            this.gbAtaque.Text = "Tipo de Ataque";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(413, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 26;
            this.label3.Text = "Custo bruto:";
            // 
            // lblDanoBruto
            // 
            this.lblDanoBruto.AutoSize = true;
            this.lblDanoBruto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanoBruto.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDanoBruto.Location = new System.Drawing.Point(475, 164);
            this.lblDanoBruto.Name = "lblDanoBruto";
            this.lblDanoBruto.Size = new System.Drawing.Size(14, 13);
            this.lblDanoBruto.TabIndex = 27;
            this.lblDanoBruto.Text = "5";
            this.lblDanoBruto.TextChanged += new System.EventHandler(this.lblDanoBruto_TextChanged);
            // 
            // FormAtaqueInato
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(542, 452);
            this.Controls.Add(this.lblDanoBruto);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.gbAtaque);
            this.Controls.Add(this.ck1Ponto);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.nudDanoAdicional);
            this.Controls.Add(this.gbMod);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblDano);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudNivel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormAtaqueInato";
            this.Text = "Calculadora de Ataques Inatos";
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            this.gbMod.ResumeLayout(false);
            this.gbMod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDanoAdicional)).EndInit();
            this.gbAtaque.ResumeLayout(false);
            this.gbAtaque.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.CheckBox checkBox9;
        private System.Windows.Forms.CheckBox checkBox10;
        private System.Windows.Forms.CheckBox checkBox11;
        private System.Windows.Forms.ComboBox cbxPerfurante;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.GroupBox gbMod;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxPerigo;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxRadiacao;
        private System.Windows.Forms.CheckBox checkBox12;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nudDanoAdicional;
        private System.Windows.Forms.CheckBox ck1Ponto;
        private System.Windows.Forms.GroupBox gbAtaque;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDanoBruto;
    }
}
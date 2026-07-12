namespace GURPSRules
{
    partial class FormVoo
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
            this.label2 = new System.Windows.Forms.Label();
            this.lblDeslVooAtmosferico = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudModDeslocamento = new System.Windows.Forms.NumericUpDown();
            this.lblCustoModDeslocamento = new System.Windows.Forms.Label();
            this.ckEspacial = new System.Windows.Forms.CheckBox();
            this.ckEspacialNewtoniano = new System.Windows.Forms.CheckBox();
            this.ckAlado = new System.Windows.Forms.CheckBox();
            this.ckAsasPequenas = new System.Windows.Forms.CheckBox();
            this.ckIncapazPairar = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.rbSemLimiteVoo = new System.Windows.Forms.RadioButton();
            this.ckMaisLeve = new System.Windows.Forms.CheckBox();
            this.ckPlanar = new System.Windows.Forms.CheckBox();
            this.ckPlanarControlado = new System.Windows.Forms.CheckBox();
            this.ckSomenteVooEspacial = new System.Windows.Forms.CheckBox();
            this.ckPlanetario = new System.Windows.Forms.CheckBox();
            this.ckExigeSuperficie = new System.Windows.Forms.CheckBox();
            this.lblDeslVooEspacial = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblDeslVooMin = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCusto = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblMult = new System.Windows.Forms.Label();
            this.lblCustoDeslAmpliadoEspaco = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblCustoDeslAmpliadoAr = new System.Windows.Forms.Label();
            this.nudDeslAmpliadoEspaco = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.nudModVB = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.lblCustoModVB = new System.Windows.Forms.Label();
            this.nudDeslAmpliadoAr = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudVB = new System.Windows.Forms.NumericUpDown();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudModDeslocamento)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliadoEspaco)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudModVB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliadoAr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVB)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label2.Location = new System.Drawing.Point(14, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Deslocamento máximo em Vôo Atmosférico:";
            // 
            // lblDeslVooAtmosferico
            // 
            this.lblDeslVooAtmosferico.AutoSize = true;
            this.lblDeslVooAtmosferico.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeslVooAtmosferico.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblDeslVooAtmosferico.Location = new System.Drawing.Point(233, 18);
            this.lblDeslVooAtmosferico.Name = "lblDeslVooAtmosferico";
            this.lblDeslVooAtmosferico.Size = new System.Drawing.Size(46, 13);
            this.lblDeslVooAtmosferico.TabIndex = 3;
            this.lblDeslVooAtmosferico.Text = "11 m/s";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(201, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Variação no Deslocamento em Voo (m/s)";
            // 
            // nudModDeslocamento
            // 
            this.nudModDeslocamento.Location = new System.Drawing.Point(222, 27);
            this.nudModDeslocamento.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudModDeslocamento.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nudModDeslocamento.Name = "nudModDeslocamento";
            this.nudModDeslocamento.Size = new System.Drawing.Size(48, 20);
            this.nudModDeslocamento.TabIndex = 5;
            this.nudModDeslocamento.ValueChanged += new System.EventHandler(this.nudDeslocamento_ValueChanged);
            // 
            // lblCustoModDeslocamento
            // 
            this.lblCustoModDeslocamento.AutoSize = true;
            this.lblCustoModDeslocamento.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoModDeslocamento.Location = new System.Drawing.Point(276, 29);
            this.lblCustoModDeslocamento.Name = "lblCustoModDeslocamento";
            this.lblCustoModDeslocamento.Size = new System.Drawing.Size(19, 13);
            this.lblCustoModDeslocamento.TabIndex = 6;
            this.lblCustoModDeslocamento.Text = "[0]";
            // 
            // ckEspacial
            // 
            this.ckEspacial.AutoSize = true;
            this.ckEspacial.Location = new System.Drawing.Point(6, 22);
            this.ckEspacial.Name = "ckEspacial";
            this.ckEspacial.Size = new System.Drawing.Size(123, 17);
            this.ckEspacial.TabIndex = 7;
            this.ckEspacial.Text = "Vôo Espacial [+50%]";
            this.ckEspacial.UseVisualStyleBackColor = true;
            this.ckEspacial.CheckedChanged += new System.EventHandler(this.ckEspacial_CheckedChanged);
            // 
            // ckEspacialNewtoniano
            // 
            this.ckEspacialNewtoniano.AutoSize = true;
            this.ckEspacialNewtoniano.Location = new System.Drawing.Point(6, 45);
            this.ckEspacialNewtoniano.Name = "ckEspacialNewtoniano";
            this.ckEspacialNewtoniano.Size = new System.Drawing.Size(183, 17);
            this.ckEspacialNewtoniano.TabIndex = 8;
            this.ckEspacialNewtoniano.Text = "Vôo Espacial Newtoniano [+25%]";
            this.ckEspacialNewtoniano.UseVisualStyleBackColor = true;
            this.ckEspacialNewtoniano.CheckedChanged += new System.EventHandler(this.ckNewtoniano_CheckedChanged);
            // 
            // ckAlado
            // 
            this.ckAlado.AutoSize = true;
            this.ckAlado.Location = new System.Drawing.Point(6, 68);
            this.ckAlado.Name = "ckAlado";
            this.ckAlado.Size = new System.Drawing.Size(85, 17);
            this.ckAlado.TabIndex = 9;
            this.ckAlado.Text = "Alado [-25%]";
            this.ckAlado.UseVisualStyleBackColor = true;
            this.ckAlado.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // ckAsasPequenas
            // 
            this.ckAsasPequenas.AutoSize = true;
            this.ckAsasPequenas.Location = new System.Drawing.Point(6, 91);
            this.ckAsasPequenas.Name = "ckAsasPequenas";
            this.ckAsasPequenas.Size = new System.Drawing.Size(131, 17);
            this.ckAsasPequenas.TabIndex = 10;
            this.ckAsasPequenas.Text = "Asas pequenas [-10%]";
            this.ckAsasPequenas.UseVisualStyleBackColor = true;
            this.ckAsasPequenas.CheckedChanged += new System.EventHandler(this.ckAsasPequenas_CheckedChanged);
            // 
            // ckIncapazPairar
            // 
            this.ckIncapazPairar.AutoSize = true;
            this.ckIncapazPairar.Location = new System.Drawing.Point(6, 114);
            this.ckIncapazPairar.Name = "ckIncapazPairar";
            this.ckIncapazPairar.Size = new System.Drawing.Size(140, 17);
            this.ckIncapazPairar.TabIndex = 11;
            this.ckIncapazPairar.Text = "Incapaz de pairar [-15%]";
            this.ckIncapazPairar.UseVisualStyleBackColor = true;
            this.ckIncapazPairar.CheckedChanged += new System.EventHandler(this.ckIncapazPairar_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton4);
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.rbSemLimiteVoo);
            this.groupBox1.Location = new System.Drawing.Point(422, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(176, 123);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Limite baixo de vôo";
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(6, 89);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(156, 17);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.Text = "Teto de vôo de 1,5m [-25%]";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.nudDeslocamento_ValueChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(6, 67);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(147, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "Teto de vôo de 3m [-20%]";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.nudDeslocamento_ValueChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(6, 45);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(147, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Teto de vôo de 9m [-10%]";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.nudDeslocamento_ValueChanged);
            // 
            // rbSemLimiteVoo
            // 
            this.rbSemLimiteVoo.AutoSize = true;
            this.rbSemLimiteVoo.Checked = true;
            this.rbSemLimiteVoo.Location = new System.Drawing.Point(6, 23);
            this.rbSemLimiteVoo.Name = "rbSemLimiteVoo";
            this.rbSemLimiteVoo.Size = new System.Drawing.Size(134, 17);
            this.rbSemLimiteVoo.TabIndex = 0;
            this.rbSemLimiteVoo.TabStop = true;
            this.rbSemLimiteVoo.Text = "Sem limite de vôo [-0%]";
            this.rbSemLimiteVoo.UseVisualStyleBackColor = true;
            this.rbSemLimiteVoo.CheckedChanged += new System.EventHandler(this.nudDeslocamento_ValueChanged);
            // 
            // ckMaisLeve
            // 
            this.ckMaisLeve.AutoSize = true;
            this.ckMaisLeve.Location = new System.Drawing.Point(6, 137);
            this.ckMaisLeve.Name = "ckMaisLeve";
            this.ckMaisLeve.Size = new System.Drawing.Size(145, 17);
            this.ckMaisLeve.TabIndex = 13;
            this.ckMaisLeve.Text = "Mais leve que o ar [-10%]";
            this.ckMaisLeve.UseVisualStyleBackColor = true;
            this.ckMaisLeve.CheckStateChanged += new System.EventHandler(this.ckMaisLeve_CheckStateChanged);
            // 
            // ckPlanar
            // 
            this.ckPlanar.AutoSize = true;
            this.ckPlanar.Location = new System.Drawing.Point(197, 22);
            this.ckPlanar.Name = "ckPlanar";
            this.ckPlanar.Size = new System.Drawing.Size(88, 17);
            this.ckPlanar.TabIndex = 14;
            this.ckPlanar.Text = "Planar [-50%]";
            this.ckPlanar.UseVisualStyleBackColor = true;
            this.ckPlanar.CheckedChanged += new System.EventHandler(this.ckPlanar_CheckedChanged);
            // 
            // ckPlanarControlado
            // 
            this.ckPlanarControlado.AutoSize = true;
            this.ckPlanarControlado.Location = new System.Drawing.Point(197, 45);
            this.ckPlanarControlado.Name = "ckPlanarControlado";
            this.ckPlanarControlado.Size = new System.Drawing.Size(141, 17);
            this.ckPlanarControlado.TabIndex = 15;
            this.ckPlanarControlado.Text = "Planar controlado [-45%]";
            this.ckPlanarControlado.UseVisualStyleBackColor = true;
            this.ckPlanarControlado.CheckedChanged += new System.EventHandler(this.ckPlanarControlado_CheckedChanged);
            // 
            // ckSomenteVooEspacial
            // 
            this.ckSomenteVooEspacial.AutoSize = true;
            this.ckSomenteVooEspacial.Location = new System.Drawing.Point(197, 68);
            this.ckSomenteVooEspacial.Name = "ckSomenteVooEspacial";
            this.ckSomenteVooEspacial.Size = new System.Drawing.Size(163, 17);
            this.ckSomenteVooEspacial.TabIndex = 16;
            this.ckSomenteVooEspacial.Text = "Somente vôo espacial [-75%]";
            this.ckSomenteVooEspacial.UseVisualStyleBackColor = true;
            this.ckSomenteVooEspacial.CheckedChanged += new System.EventHandler(this.ckSomenteVooEspacial_CheckedChanged);
            // 
            // ckPlanetario
            // 
            this.ckPlanetario.AutoSize = true;
            this.ckPlanetario.Location = new System.Drawing.Point(197, 91);
            this.ckPlanetario.Name = "ckPlanetario";
            this.ckPlanetario.Size = new System.Drawing.Size(184, 17);
            this.ckPlanetario.TabIndex = 17;
            this.ckPlanetario.Text = "Planetário (GURPS Powers) [-5%]";
            this.ckPlanetario.UseVisualStyleBackColor = true;
            this.ckPlanetario.CheckedChanged += new System.EventHandler(this.ckPlanetario_CheckedChanged);
            // 
            // ckExigeSuperficie
            // 
            this.ckExigeSuperficie.AutoSize = true;
            this.ckExigeSuperficie.Location = new System.Drawing.Point(197, 114);
            this.ckExigeSuperficie.Name = "ckExigeSuperficie";
            this.ckExigeSuperficie.Size = new System.Drawing.Size(219, 17);
            this.ckExigeSuperficie.TabIndex = 18;
            this.ckExigeSuperficie.Text = "Exige superfície (GURPS Powers) [-20%]";
            this.ckExigeSuperficie.UseVisualStyleBackColor = true;
            this.ckExigeSuperficie.CheckedChanged += new System.EventHandler(this.ckExigeSuperficie_CheckedChanged);
            // 
            // lblDeslVooEspacial
            // 
            this.lblDeslVooEspacial.AutoSize = true;
            this.lblDeslVooEspacial.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeslVooEspacial.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblDeslVooEspacial.Location = new System.Drawing.Point(191, 70);
            this.lblDeslVooEspacial.Name = "lblDeslVooEspacial";
            this.lblDeslVooEspacial.Size = new System.Drawing.Size(14, 13);
            this.lblDeslVooEspacial.TabIndex = 23;
            this.lblDeslVooEspacial.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label6.Location = new System.Drawing.Point(15, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Deslocamento máximo no Espaço:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(309, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(282, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "Para acelerar até a Vel. da Luz, compre a partir do nível 25";
            // 
            // lblDeslVooMin
            // 
            this.lblDeslVooMin.AutoSize = true;
            this.lblDeslVooMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeslVooMin.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblDeslVooMin.Location = new System.Drawing.Point(276, 44);
            this.lblDeslVooMin.Name = "lblDeslVooMin";
            this.lblDeslVooMin.Size = new System.Drawing.Size(14, 13);
            this.lblDeslVooMin.TabIndex = 26;
            this.lblDeslVooMin.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label10.Location = new System.Drawing.Point(15, 44);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(255, 13);
            this.label10.TabIndex = 25;
            this.label10.Text = "Deslocamento mínimo possível em Vôo Atmosférico:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblDeslVooMin);
            this.panel1.Controls.Add(this.lblDeslVooAtmosferico);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.lblDeslVooEspacial);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(12, 382);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(609, 103);
            this.panel1.TabIndex = 27;
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(61, 504);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(21, 13);
            this.lblCusto.TabIndex = 29;
            this.lblCusto.Text = "40";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 504);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 28;
            this.label8.Text = "Custo:";
            // 
            // lblMult
            // 
            this.lblMult.AutoSize = true;
            this.lblMult.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblMult.Location = new System.Drawing.Point(93, 504);
            this.lblMult.Name = "lblMult";
            this.lblMult.Size = new System.Drawing.Size(213, 13);
            this.lblMult.TabIndex = 30;
            this.lblMult.Text = "( incluindo os 40 pontos da Vantagem Vôo )";
            // 
            // lblCustoDeslAmpliadoEspaco
            // 
            this.lblCustoDeslAmpliadoEspaco.AutoSize = true;
            this.lblCustoDeslAmpliadoEspaco.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoDeslAmpliadoEspaco.Location = new System.Drawing.Point(276, 89);
            this.lblCustoDeslAmpliadoEspaco.Name = "lblCustoDeslAmpliadoEspaco";
            this.lblCustoDeslAmpliadoEspaco.Size = new System.Drawing.Size(19, 13);
            this.lblCustoDeslAmpliadoEspaco.TabIndex = 35;
            this.lblCustoDeslAmpliadoEspaco.Text = "[0]";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 87);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(212, 13);
            this.label9.TabIndex = 34;
            this.label9.Text = "Nível em Deslocamento Ampliado (Espaço)";
            // 
            // lblCustoDeslAmpliadoAr
            // 
            this.lblCustoDeslAmpliadoAr.AutoSize = true;
            this.lblCustoDeslAmpliadoAr.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoDeslAmpliadoAr.Location = new System.Drawing.Point(276, 60);
            this.lblCustoDeslAmpliadoAr.Name = "lblCustoDeslAmpliadoAr";
            this.lblCustoDeslAmpliadoAr.Size = new System.Drawing.Size(19, 13);
            this.lblCustoDeslAmpliadoAr.TabIndex = 33;
            this.lblCustoDeslAmpliadoAr.Text = "[0]";
            // 
            // nudDeslAmpliadoEspaco
            // 
            this.nudDeslAmpliadoEspaco.Location = new System.Drawing.Point(222, 87);
            this.nudDeslAmpliadoEspaco.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudDeslAmpliadoEspaco.Name = "nudDeslAmpliadoEspaco";
            this.nudDeslAmpliadoEspaco.Size = new System.Drawing.Size(48, 20);
            this.nudDeslAmpliadoEspaco.TabIndex = 32;
            this.nudDeslAmpliadoEspaco.ValueChanged += new System.EventHandler(this.nudDeslAmpliadoEspaco_ValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 58);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(186, 13);
            this.label12.TabIndex = 31;
            this.label12.Text = "Nível em Deslocamento Ampliado (Ar)";
            // 
            // nudModVB
            // 
            this.nudModVB.DecimalPlaces = 2;
            this.nudModVB.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.nudModVB.Location = new System.Drawing.Point(525, 30);
            this.nudModVB.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudModVB.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nudModVB.Name = "nudModVB";
            this.nudModVB.Size = new System.Drawing.Size(48, 20);
            this.nudModVB.TabIndex = 37;
            this.nudModVB.ValueChanged += new System.EventHandler(this.nudAumentoVB_ValueChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(309, 30);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(155, 13);
            this.label13.TabIndex = 36;
            this.label13.Text = "Variação na Velocidade Básica";
            // 
            // lblCustoModVB
            // 
            this.lblCustoModVB.AutoSize = true;
            this.lblCustoModVB.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoModVB.Location = new System.Drawing.Point(579, 32);
            this.lblCustoModVB.Name = "lblCustoModVB";
            this.lblCustoModVB.Size = new System.Drawing.Size(19, 13);
            this.lblCustoModVB.TabIndex = 38;
            this.lblCustoModVB.Text = "[0]";
            // 
            // nudDeslAmpliadoAr
            // 
            this.nudDeslAmpliadoAr.Location = new System.Drawing.Point(222, 58);
            this.nudDeslAmpliadoAr.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudDeslAmpliadoAr.Name = "nudDeslAmpliadoAr";
            this.nudDeslAmpliadoAr.Size = new System.Drawing.Size(48, 20);
            this.nudDeslAmpliadoAr.TabIndex = 39;
            this.nudDeslAmpliadoAr.ValueChanged += new System.EventHandler(this.nudDeslAmpliadoAr_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(6, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Velocidade Básica do Personagem                           m/s";
            // 
            // nudVB
            // 
            this.nudVB.DecimalPlaces = 2;
            this.nudVB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudVB.Location = new System.Drawing.Point(185, 28);
            this.nudVB.Name = "nudVB";
            this.nudVB.Size = new System.Drawing.Size(60, 20);
            this.nudVB.TabIndex = 1;
            this.nudVB.Value = new decimal(new int[] {
            55,
            0,
            0,
            65536});
            this.nudVB.ValueChanged += new System.EventHandler(this.nudVB_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ckEspacial);
            this.groupBox2.Controls.Add(this.ckEspacialNewtoniano);
            this.groupBox2.Controls.Add(this.ckAlado);
            this.groupBox2.Controls.Add(this.ckAsasPequenas);
            this.groupBox2.Controls.Add(this.ckIncapazPairar);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.ckMaisLeve);
            this.groupBox2.Controls.Add(this.ckPlanar);
            this.groupBox2.Controls.Add(this.ckPlanarControlado);
            this.groupBox2.Controls.Add(this.ckSomenteVooEspacial);
            this.groupBox2.Controls.Add(this.ckPlanetario);
            this.groupBox2.Controls.Add(this.ckExigeSuperficie);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(609, 170);
            this.groupBox2.TabIndex = 40;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Modificadores de Vôo";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.nudVB);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.lblCustoModVB);
            this.groupBox3.Controls.Add(this.nudModVB);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Location = new System.Drawing.Point(12, 188);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(609, 65);
            this.groupBox3.TabIndex = 41;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Velocidade Básica";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.lblCustoDeslAmpliadoEspaco);
            this.groupBox4.Controls.Add(this.nudDeslAmpliadoAr);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.nudDeslAmpliadoEspaco);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.lblCustoDeslAmpliadoAr);
            this.groupBox4.Controls.Add(this.lblCustoModDeslocamento);
            this.groupBox4.Controls.Add(this.nudModDeslocamento);
            this.groupBox4.Location = new System.Drawing.Point(12, 259);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(609, 117);
            this.groupBox4.TabIndex = 42;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Deslocamento";
            // 
            // FormVoo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 536);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblMult);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimizeBox = false;
            this.Name = "FormVoo";
            this.ShowInTaskbar = false;
            this.Text = "Calculadora de Personagens Voadores";
            ((System.ComponentModel.ISupportInitialize)(this.nudModDeslocamento)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliadoEspaco)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudModVB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliadoAr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVB)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDeslVooAtmosferico;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudModDeslocamento;
        private System.Windows.Forms.Label lblCustoModDeslocamento;
        private System.Windows.Forms.CheckBox ckEspacial;
        private System.Windows.Forms.CheckBox ckEspacialNewtoniano;
        private System.Windows.Forms.CheckBox ckAlado;
        private System.Windows.Forms.CheckBox ckAsasPequenas;
        private System.Windows.Forms.CheckBox ckIncapazPairar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton rbSemLimiteVoo;
        private System.Windows.Forms.CheckBox ckMaisLeve;
        private System.Windows.Forms.CheckBox ckPlanar;
        private System.Windows.Forms.CheckBox ckPlanarControlado;
        private System.Windows.Forms.CheckBox ckSomenteVooEspacial;
        private System.Windows.Forms.CheckBox ckPlanetario;
        private System.Windows.Forms.CheckBox ckExigeSuperficie;
        private System.Windows.Forms.Label lblDeslVooEspacial;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblDeslVooMin;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblMult;
        private System.Windows.Forms.Label lblCustoDeslAmpliadoEspaco;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblCustoDeslAmpliadoAr;
        private System.Windows.Forms.NumericUpDown nudDeslAmpliadoEspaco;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nudModVB;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblCustoModVB;
        private System.Windows.Forms.NumericUpDown nudDeslAmpliadoAr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudVB;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
    }
}
namespace GURPSRules
{
    partial class FormEspingarda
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
            this.nudDisparos = new System.Windows.Forms.NumericUpDown();
            this.nudMunicao = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCdTEfetiva = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblBonus = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.nudRco = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudMax = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nudMeioDano = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudDistancia = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblMultProximidade = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.ckAlvoImovel = new System.Windows.Forms.CheckBox();
            this.lblRedutor = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.nudVelocidade = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.lblRd = new System.Windows.Forms.Label();
            this.nudRd = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblAcertos = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.nudMargemSucesso = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.lblCalculoRolagem = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.gbArmas = new System.Windows.Forms.GroupBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudDisparos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMunicao)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRco)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMeioDano)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRd)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMargemSucesso)).BeginInit();
            this.gbArmas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // nudDisparos
            // 
            this.nudDisparos.Location = new System.Drawing.Point(9, 23);
            this.nudDisparos.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDisparos.Name = "nudDisparos";
            this.nudDisparos.Size = new System.Drawing.Size(50, 20);
            this.nudDisparos.TabIndex = 0;
            this.nudDisparos.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudDisparos.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // nudMunicao
            // 
            this.nudMunicao.Location = new System.Drawing.Point(9, 62);
            this.nudMunicao.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudMunicao.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMunicao.Name = "nudMunicao";
            this.nudMunicao.Size = new System.Drawing.Size(50, 20);
            this.nudMunicao.TabIndex = 1;
            this.nudMunicao.Value = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.nudMunicao.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "X";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(65, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Disparos por turno";
            // 
            // lblCdTEfetiva
            // 
            this.lblCdTEfetiva.AutoSize = true;
            this.lblCdTEfetiva.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCdTEfetiva.Location = new System.Drawing.Point(65, 64);
            this.lblCdTEfetiva.Name = "lblCdTEfetiva";
            this.lblCdTEfetiva.Size = new System.Drawing.Size(68, 13);
            this.lblCdTEfetiva.TabIndex = 4;
            this.lblCdTEfetiva.Text = "CdT efetiva: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.lblBonus);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.nudRco);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.nudMax);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.nudMeioDano);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(12, 160);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(297, 192);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Informações da Espingarda";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.nudMunicao);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.lblCdTEfetiva);
            this.groupBox4.Controls.Add(this.nudDisparos);
            this.groupBox4.Location = new System.Drawing.Point(9, 25);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(189, 93);
            this.groupBox4.TabIndex = 14;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "CdT";
            // 
            // lblBonus
            // 
            this.lblBonus.AutoSize = true;
            this.lblBonus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBonus.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblBonus.Location = new System.Drawing.Point(253, 50);
            this.lblBonus.Name = "lblBonus";
            this.lblBonus.Size = new System.Drawing.Size(13, 13);
            this.lblBonus.TabIndex = 13;
            this.lblBonus.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(215, 50);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(43, 13);
            this.label15.TabIndex = 12;
            this.label15.Text = "Bônus: ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(215, 133);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(27, 13);
            this.label13.TabIndex = 11;
            this.label13.Text = "Rco";
            // 
            // nudRco
            // 
            this.nudRco.Location = new System.Drawing.Point(218, 149);
            this.nudRco.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudRco.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRco.Name = "nudRco";
            this.nudRco.Size = new System.Drawing.Size(50, 20);
            this.nudRco.TabIndex = 10;
            this.nudRco.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRco.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(173, 151);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(15, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "m";
            // 
            // nudMax
            // 
            this.nudMax.Location = new System.Drawing.Point(117, 149);
            this.nudMax.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudMax.Name = "nudMax";
            this.nudMax.Size = new System.Drawing.Size(50, 20);
            this.nudMax.TabIndex = 8;
            this.nudMax.Value = new decimal(new int[] {
            125,
            0,
            0,
            0});
            this.nudMax.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(114, 133);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 13);
            this.label10.TabIndex = 7;
            this.label10.Text = "Dano Max";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label8.Location = new System.Drawing.Point(74, 151);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "m";
            // 
            // nudMeioDano
            // 
            this.nudMeioDano.Location = new System.Drawing.Point(18, 149);
            this.nudMeioDano.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudMeioDano.Name = "nudMeioDano";
            this.nudMeioDano.Size = new System.Drawing.Size(50, 20);
            this.nudMeioDano.TabIndex = 2;
            this.nudMeioDano.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudMeioDano.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "1/2 Dano";
            // 
            // nudDistancia
            // 
            this.nudDistancia.Location = new System.Drawing.Point(68, 26);
            this.nudDistancia.Name = "nudDistancia";
            this.nudDistancia.Size = new System.Drawing.Size(50, 20);
            this.nudDistancia.TabIndex = 4;
            this.nudDistancia.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudDistancia.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Distância";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label20);
            this.groupBox5.Controls.Add(this.label19);
            this.groupBox5.Controls.Add(this.lblMultProximidade);
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.ckAlvoImovel);
            this.groupBox5.Controls.Add(this.lblRedutor);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Controls.Add(this.nudVelocidade);
            this.groupBox5.Controls.Add(this.label11);
            this.groupBox5.Controls.Add(this.nudDistancia);
            this.groupBox5.Controls.Add(this.lblRd);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.nudRd);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Location = new System.Drawing.Point(315, 160);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(470, 133);
            this.groupBox5.TabIndex = 3;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Informações do Alvo";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label20.Location = new System.Drawing.Point(124, 54);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(25, 13);
            this.label20.TabIndex = 17;
            this.label20.Text = "m/s";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label19.Location = new System.Drawing.Point(124, 28);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(15, 13);
            this.label19.TabIndex = 16;
            this.label19.Text = "m";
            // 
            // lblMultProximidade
            // 
            this.lblMultProximidade.AutoSize = true;
            this.lblMultProximidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMultProximidade.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMultProximidade.Location = new System.Drawing.Point(356, 55);
            this.lblMultProximidade.Name = "lblMultProximidade";
            this.lblMultProximidade.Size = new System.Drawing.Size(13, 13);
            this.lblMultProximidade.TabIndex = 15;
            this.lblMultProximidade.Text = "0";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label18.Location = new System.Drawing.Point(211, 55);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(147, 13);
            this.label18.TabIndex = 14;
            this.label18.Text = "Multiplicador por Proximidade:";
            // 
            // ckAlvoImovel
            // 
            this.ckAlvoImovel.AutoSize = true;
            this.ckAlvoImovel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ckAlvoImovel.Location = new System.Drawing.Point(9, 104);
            this.ckAlvoImovel.Name = "ckAlvoImovel";
            this.ckAlvoImovel.Size = new System.Drawing.Size(250, 17);
            this.ckAlvoImovel.TabIndex = 12;
            this.ckAlvoImovel.Text = "Alvo imóvel e sem redutor por distância ou MT?";
            this.ckAlvoImovel.UseVisualStyleBackColor = true;
            this.ckAlvoImovel.CheckedChanged += new System.EventHandler(this.ckAlvoImovel_CheckedChanged);
            // 
            // lblRedutor
            // 
            this.lblRedutor.AutoSize = true;
            this.lblRedutor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedutor.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRedutor.Location = new System.Drawing.Point(368, 28);
            this.lblRedutor.Name = "lblRedutor";
            this.lblRedutor.Size = new System.Drawing.Size(13, 13);
            this.lblRedutor.TabIndex = 11;
            this.lblRedutor.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Location = new System.Drawing.Point(211, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(162, 13);
            this.label12.TabIndex = 10;
            this.label12.Text = "Redutor Velocidade x Distância: ";
            // 
            // nudVelocidade
            // 
            this.nudVelocidade.Location = new System.Drawing.Point(68, 52);
            this.nudVelocidade.Name = "nudVelocidade";
            this.nudVelocidade.Size = new System.Drawing.Size(50, 20);
            this.nudVelocidade.TabIndex = 9;
            this.nudVelocidade.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 54);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 8;
            this.label11.Text = "Velocidade";
            // 
            // lblRd
            // 
            this.lblRd.AutoSize = true;
            this.lblRd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRd.Location = new System.Drawing.Point(295, 80);
            this.lblRd.Name = "lblRd";
            this.lblRd.Size = new System.Drawing.Size(13, 13);
            this.lblRd.TabIndex = 7;
            this.lblRd.Text = "0";
            // 
            // nudRd
            // 
            this.nudRd.Location = new System.Drawing.Point(68, 78);
            this.nudRd.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudRd.Name = "nudRd";
            this.nudRd.Size = new System.Drawing.Size(50, 20);
            this.nudRd.TabIndex = 6;
            this.nudRd.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudRd.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(211, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "RD final do alvo:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "RD";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDano.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDano.Location = new System.Drawing.Point(61, 51);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(13, 13);
            this.lblDano.TabIndex = 0;
            this.lblDano.Text = "0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblAcertos);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.lblDano);
            this.groupBox1.Location = new System.Drawing.Point(12, 358);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(773, 83);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Resultado";
            // 
            // lblAcertos
            // 
            this.lblAcertos.AutoSize = true;
            this.lblAcertos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcertos.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAcertos.Location = new System.Drawing.Point(61, 24);
            this.lblAcertos.Name = "lblAcertos";
            this.lblAcertos.Size = new System.Drawing.Size(13, 13);
            this.lblAcertos.TabIndex = 14;
            this.lblAcertos.Text = "0";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(9, 24);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(58, 13);
            this.label17.TabIndex = 13;
            this.label17.Text = "Acertos: ";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(17, 51);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(45, 13);
            this.label16.TabIndex = 12;
            this.label16.Text = "Dano: ";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.nudMargemSucesso);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.lblCalculoRolagem);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Location = new System.Drawing.Point(315, 299);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(470, 53);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Rolagem de Ataque";
            // 
            // nudMargemSucesso
            // 
            this.nudMargemSucesso.Location = new System.Drawing.Point(403, 20);
            this.nudMargemSucesso.Name = "nudMargemSucesso";
            this.nudMargemSucesso.Size = new System.Drawing.Size(50, 20);
            this.nudMargemSucesso.TabIndex = 4;
            this.nudMargemSucesso.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudMargemSucesso.ValueChanged += new System.EventHandler(this.nudDisparos_ValueChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(6, 22);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(53, 13);
            this.label14.TabIndex = 13;
            this.label14.Text = "Cálculo:";
            // 
            // lblCalculoRolagem
            // 
            this.lblCalculoRolagem.AutoSize = true;
            this.lblCalculoRolagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalculoRolagem.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCalculoRolagem.Location = new System.Drawing.Point(57, 22);
            this.lblCalculoRolagem.Name = "lblCalculoRolagem";
            this.lblCalculoRolagem.Size = new System.Drawing.Size(13, 13);
            this.lblCalculoRolagem.TabIndex = 12;
            this.lblCalculoRolagem.Text = "0";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(295, 22);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(102, 13);
            this.label22.TabIndex = 3;
            this.label22.Text = "Margem de sucesso";
            // 
            // gbArmas
            // 
            this.gbArmas.Controls.Add(this.dgv);
            this.gbArmas.Location = new System.Drawing.Point(12, 7);
            this.gbArmas.Name = "gbArmas";
            this.gbArmas.Size = new System.Drawing.Size(773, 147);
            this.gbArmas.TabIndex = 86;
            this.gbArmas.TabStop = false;
            this.gbArmas.Text = "Selecione a arma usada no ataque";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgv.Location = new System.Drawing.Point(12, 19);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(748, 115);
            this.dgv.TabIndex = 77;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // FormEspingarda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 454);
            this.Controls.Add(this.gbArmas);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormEspingarda";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Espingardas e Múltiplos Projéteis";
            ((System.ComponentModel.ISupportInitialize)(this.nudDisparos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMunicao)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRco)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMeioDano)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRd)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMargemSucesso)).EndInit();
            this.gbArmas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblCdTEfetiva;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudMunicao;
        private System.Windows.Forms.NumericUpDown nudDisparos;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown nudMeioDano;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDistancia;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblRd;
        private System.Windows.Forms.NumericUpDown nudRd;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudMax;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblRedutor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nudVelocidade;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudRco;
        private System.Windows.Forms.Label lblBonus;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblAcertos;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblCalculoRolagem;
        private System.Windows.Forms.NumericUpDown nudMargemSucesso;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.CheckBox ckAlvoImovel;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblMultProximidade;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox gbArmas;
        private System.Windows.Forms.DataGridView dgv;
    }
}
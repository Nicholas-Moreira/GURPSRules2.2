namespace GURPSRules
{
    partial class formArremesso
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.rbtnSemNH = new System.Windows.Forms.RadioButton();
            this.rbtnNHDX1 = new System.Windows.Forms.RadioButton();
            this.rbtnNHDX2 = new System.Windows.Forms.RadioButton();
            this.lblBC = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblLevant = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblGravidade = new System.Windows.Forms.Label();
            this.nudPeso = new System.Windows.Forms.NumericUpDown();
            this.nudST = new System.Windows.Forms.NumericUpDown();
            this.cbxGravidade = new System.Windows.Forms.ComboBox();
            this.lblPesoLimite = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rbtnNHArteDX1 = new System.Windows.Forms.RadioButton();
            this.rbtnNHArteDX2 = new System.Windows.Forms.RadioButton();
            this.label15 = new System.Windows.Forms.Label();
            this.lblCoeficiente = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblLevantar1Mao = new System.Windows.Forms.Label();
            this.lblPesoMaximo = new System.Windows.Forms.Label();
            this.lblLevantar2Maos = new System.Windows.Forms.Label();
            this.lblEmpurrarDerrubar = new System.Windows.Forms.Label();
            this.lblDeslocarLigeiramente = new System.Windows.Forms.Label();
            this.lblCarregarCostas = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblAlcance = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            this.nudLevantamento = new System.Windows.Forms.NumericUpDown();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLevantamento)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ST";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Peso do Objeto";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(167, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Kg";
            // 
            // rbtnSemNH
            // 
            this.rbtnSemNH.AutoSize = true;
            this.rbtnSemNH.Checked = true;
            this.rbtnSemNH.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbtnSemNH.Location = new System.Drawing.Point(9, 42);
            this.rbtnSemNH.Name = "rbtnSemNH";
            this.rbtnSemNH.Size = new System.Drawing.Size(358, 17);
            this.rbtnSemNH.TabIndex = 6;
            this.rbtnSemNH.TabStop = true;
            this.rbtnSemNH.Text = "Sem Arremesso, ou com NH em Arremesso ou Arte do Arremesso = DX";
            this.rbtnSemNH.UseVisualStyleBackColor = true;
            this.rbtnSemNH.CheckedChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // rbtnNHDX1
            // 
            this.rbtnNHDX1.AutoSize = true;
            this.rbtnNHDX1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbtnNHDX1.Location = new System.Drawing.Point(9, 65);
            this.rbtnNHDX1.Name = "rbtnNHDX1";
            this.rbtnNHDX1.Size = new System.Drawing.Size(173, 17);
            this.rbtnNHDX1.TabIndex = 7;
            this.rbtnNHDX1.Text = "Com NH em Arremesso = DX+1";
            this.rbtnNHDX1.UseVisualStyleBackColor = true;
            this.rbtnNHDX1.CheckedChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // rbtnNHDX2
            // 
            this.rbtnNHDX2.AutoSize = true;
            this.rbtnNHDX2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbtnNHDX2.Location = new System.Drawing.Point(9, 88);
            this.rbtnNHDX2.Name = "rbtnNHDX2";
            this.rbtnNHDX2.Size = new System.Drawing.Size(228, 17);
            this.rbtnNHDX2.TabIndex = 8;
            this.rbtnNHDX2.Text = "Com NH em Arremesso = DX+2 ou superior";
            this.rbtnNHDX2.UseVisualStyleBackColor = true;
            this.rbtnNHDX2.CheckedChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // lblBC
            // 
            this.lblBC.AutoSize = true;
            this.lblBC.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblBC.Location = new System.Drawing.Point(167, 7);
            this.lblBC.Name = "lblBC";
            this.lblBC.Size = new System.Drawing.Size(31, 13);
            this.lblBC.TabIndex = 11;
            this.lblBC.Text = "lblBC";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(310, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Margem de sucesso obtida no teste de Levantamento";
            // 
            // lblLevant
            // 
            this.lblLevant.AutoSize = true;
            this.lblLevant.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblLevant.Location = new System.Drawing.Point(371, 12);
            this.lblLevant.Name = "lblLevant";
            this.lblLevant.Size = new System.Drawing.Size(50, 13);
            this.lblLevant.TabIndex = 16;
            this.lblLevant.Text = "lblLevant";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(208, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 13);
            this.label5.TabIndex = 20;
            this.label5.Text = "G";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(8, 242);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Gravidade";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblGravidade);
            this.panel2.Controls.Add(this.nudPeso);
            this.panel2.Controls.Add(this.nudST);
            this.panel2.Controls.Add(this.cbxGravidade);
            this.panel2.Controls.Add(this.lblPesoLimite);
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lblCoeficiente);
            this.panel2.Controls.Add(this.lblBC);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(508, 272);
            this.panel2.TabIndex = 21;
            // 
            // lblGravidade
            // 
            this.lblGravidade.AutoSize = true;
            this.lblGravidade.Location = new System.Drawing.Point(177, 242);
            this.lblGravidade.Name = "lblGravidade";
            this.lblGravidade.Size = new System.Drawing.Size(13, 13);
            this.lblGravidade.TabIndex = 29;
            this.lblGravidade.Text = "1";
            this.lblGravidade.TextChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // nudPeso
            // 
            this.nudPeso.Location = new System.Drawing.Point(108, 34);
            this.nudPeso.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudPeso.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPeso.Name = "nudPeso";
            this.nudPeso.Size = new System.Drawing.Size(53, 20);
            this.nudPeso.TabIndex = 28;
            this.nudPeso.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudPeso.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // nudST
            // 
            this.nudST.Location = new System.Drawing.Point(108, 5);
            this.nudST.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudST.Name = "nudST";
            this.nudST.Size = new System.Drawing.Size(45, 20);
            this.nudST.TabIndex = 27;
            this.nudST.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudST.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // cbxGravidade
            // 
            this.cbxGravidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGravidade.FormattingEnabled = true;
            this.cbxGravidade.Items.AddRange(new object[] {
            "Terra",
            "Lua",
            "Marte"});
            this.cbxGravidade.Location = new System.Drawing.Point(79, 239);
            this.cbxGravidade.Name = "cbxGravidade";
            this.cbxGravidade.Size = new System.Drawing.Size(92, 21);
            this.cbxGravidade.TabIndex = 21;
            this.cbxGravidade.SelectedIndexChanged += new System.EventHandler(this.cbxGravidade_SelectedIndexChanged);
            // 
            // lblPesoLimite
            // 
            this.lblPesoLimite.AutoSize = true;
            this.lblPesoLimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesoLimite.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPesoLimite.Location = new System.Drawing.Point(193, 36);
            this.lblPesoLimite.Name = "lblPesoLimite";
            this.lblPesoLimite.Size = new System.Drawing.Size(68, 13);
            this.lblPesoLimite.TabIndex = 26;
            this.lblPesoLimite.Text = "lblPesoLimite";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rbtnNHArteDX1);
            this.groupBox3.Controls.Add(this.rbtnNHArteDX2);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.rbtnSemNH);
            this.groupBox3.Controls.Add(this.rbtnNHDX1);
            this.groupBox3.Controls.Add(this.rbtnNHDX2);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox3.Location = new System.Drawing.Point(11, 59);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(485, 167);
            this.groupBox3.TabIndex = 25;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Perícias Arremesso e Arte do Arremesso";
            // 
            // rbtnNHArteDX1
            // 
            this.rbtnNHArteDX1.AutoSize = true;
            this.rbtnNHArteDX1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbtnNHArteDX1.Location = new System.Drawing.Point(9, 111);
            this.rbtnNHArteDX1.Name = "rbtnNHArteDX1";
            this.rbtnNHArteDX1.Size = new System.Drawing.Size(210, 17);
            this.rbtnNHArteDX1.TabIndex = 12;
            this.rbtnNHArteDX1.Text = "Com NH em Arte do Arremesso = DX+1";
            this.rbtnNHArteDX1.UseVisualStyleBackColor = true;
            this.rbtnNHArteDX1.CheckedChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // rbtnNHArteDX2
            // 
            this.rbtnNHArteDX2.AutoSize = true;
            this.rbtnNHArteDX2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbtnNHArteDX2.Location = new System.Drawing.Point(9, 134);
            this.rbtnNHArteDX2.Name = "rbtnNHArteDX2";
            this.rbtnNHArteDX2.Size = new System.Drawing.Size(265, 17);
            this.rbtnNHArteDX2.TabIndex = 13;
            this.rbtnNHArteDX2.Text = "Com NH em Arte de Arremesso = DX+2 ou superior";
            this.rbtnNHArteDX2.UseVisualStyleBackColor = true;
            this.rbtnNHArteDX2.CheckedChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(6, 21);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(414, 13);
            this.label15.TabIndex = 11;
            this.label15.Text = "Apenas para objetos que cabem na palma da mão, como pedras, granadas e garrafas!";
            // 
            // lblCoeficiente
            // 
            this.lblCoeficiente.AutoSize = true;
            this.lblCoeficiente.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCoeficiente.Location = new System.Drawing.Point(308, 7);
            this.lblCoeficiente.Name = "lblCoeficiente";
            this.lblCoeficiente.Size = new System.Drawing.Size(70, 13);
            this.lblCoeficiente.TabIndex = 22;
            this.lblCoeficiente.Text = "lblCoeficiente";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.nudLevantamento);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblLevant);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 412);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(508, 232);
            this.panel1.TabIndex = 22;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.lblLevantar1Mao);
            this.groupBox2.Controls.Add(this.lblPesoMaximo);
            this.groupBox2.Controls.Add(this.lblLevantar2Maos);
            this.groupBox2.Controls.Add(this.lblEmpurrarDerrubar);
            this.groupBox2.Controls.Add(this.lblDeslocarLigeiramente);
            this.groupBox2.Controls.Add(this.lblCarregarCostas);
            this.groupBox2.Location = new System.Drawing.Point(10, 35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(485, 190);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Informações de Carga";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(8, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(142, 13);
            this.label9.TabIndex = 12;
            this.label9.Text = "Levantar com uma mão:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(8, 168);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "Peso efetivo final:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(8, 56);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(152, 13);
            this.label11.TabIndex = 13;
            this.label11.Text = "Levantar com duas mãos:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(8, 84);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(123, 13);
            this.label12.TabIndex = 14;
            this.label12.Text = "Empurrar e derrubar:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(8, 140);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(133, 13);
            this.label13.TabIndex = 16;
            this.label13.Text = "Deslocar ligeiramente:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(8, 112);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(124, 13);
            this.label14.TabIndex = 15;
            this.label14.Text = "Carregar nas costas:";
            // 
            // lblLevantar1Mao
            // 
            this.lblLevantar1Mao.AutoSize = true;
            this.lblLevantar1Mao.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLevantar1Mao.Location = new System.Drawing.Point(156, 28);
            this.lblLevantar1Mao.Name = "lblLevantar1Mao";
            this.lblLevantar1Mao.Size = new System.Drawing.Size(118, 13);
            this.lblLevantar1Mao.TabIndex = 6;
            this.lblLevantar1Mao.Text = "Levantar com uma mão";
            // 
            // lblPesoMaximo
            // 
            this.lblPesoMaximo.AutoSize = true;
            this.lblPesoMaximo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesoMaximo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPesoMaximo.Location = new System.Drawing.Point(124, 168);
            this.lblPesoMaximo.Name = "lblPesoMaximo";
            this.lblPesoMaximo.Size = new System.Drawing.Size(88, 13);
            this.lblPesoMaximo.TabIndex = 11;
            this.lblPesoMaximo.Text = "Peso efetivo final";
            // 
            // lblLevantar2Maos
            // 
            this.lblLevantar2Maos.AutoSize = true;
            this.lblLevantar2Maos.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLevantar2Maos.Location = new System.Drawing.Point(166, 56);
            this.lblLevantar2Maos.Name = "lblLevantar2Maos";
            this.lblLevantar2Maos.Size = new System.Drawing.Size(126, 13);
            this.lblLevantar2Maos.TabIndex = 7;
            this.lblLevantar2Maos.Text = "Levantar com duas mãos";
            // 
            // lblEmpurrarDerrubar
            // 
            this.lblEmpurrarDerrubar.AutoSize = true;
            this.lblEmpurrarDerrubar.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblEmpurrarDerrubar.Location = new System.Drawing.Point(137, 84);
            this.lblEmpurrarDerrubar.Name = "lblEmpurrarDerrubar";
            this.lblEmpurrarDerrubar.Size = new System.Drawing.Size(100, 13);
            this.lblEmpurrarDerrubar.TabIndex = 8;
            this.lblEmpurrarDerrubar.Text = "Empurrar e derrubar";
            // 
            // lblDeslocarLigeiramente
            // 
            this.lblDeslocarLigeiramente.AutoSize = true;
            this.lblDeslocarLigeiramente.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDeslocarLigeiramente.Location = new System.Drawing.Point(147, 140);
            this.lblDeslocarLigeiramente.Name = "lblDeslocarLigeiramente";
            this.lblDeslocarLigeiramente.Size = new System.Drawing.Size(108, 13);
            this.lblDeslocarLigeiramente.TabIndex = 10;
            this.lblDeslocarLigeiramente.Text = "Deslocar ligeiramente";
            // 
            // lblCarregarCostas
            // 
            this.lblCarregarCostas.AutoSize = true;
            this.lblCarregarCostas.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCarregarCostas.Location = new System.Drawing.Point(138, 112);
            this.lblCarregarCostas.Name = "lblCarregarCostas";
            this.lblCarregarCostas.Size = new System.Drawing.Size(101, 13);
            this.lblCarregarCostas.TabIndex = 9;
            this.lblCarregarCostas.Text = "Carregar nas costas";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbxDesc);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lblAlcance);
            this.groupBox1.Controls.Add(this.lblDano);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(12, 278);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(485, 128);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informações do Arremesso";
            // 
            // tbxDesc
            // 
            this.tbxDesc.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Monotype Corsiva", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(9, 74);
            this.tbxDesc.Multiline = true;
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(470, 48);
            this.tbxDesc.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(9, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(116, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Distância possível:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(9, 53);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(235, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "Dano causado pelo objeto arremessado:";
            // 
            // lblAlcance
            // 
            this.lblAlcance.AutoSize = true;
            this.lblAlcance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlcance.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAlcance.Location = new System.Drawing.Point(126, 28);
            this.lblAlcance.Name = "lblAlcance";
            this.lblAlcance.Size = new System.Drawing.Size(56, 13);
            this.lblAlcance.TabIndex = 5;
            this.lblAlcance.Text = "lblAlcance";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDano.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDano.Location = new System.Drawing.Point(249, 53);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(43, 13);
            this.lblDano.TabIndex = 12;
            this.lblDano.Text = "lblDano";
            // 
            // nudLevantamento
            // 
            this.nudLevantamento.Location = new System.Drawing.Point(326, 9);
            this.nudLevantamento.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudLevantamento.Name = "nudLevantamento";
            this.nudLevantamento.Size = new System.Drawing.Size(45, 20);
            this.nudLevantamento.TabIndex = 28;
            // 
            // formArremesso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(508, 644);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formArremesso";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Arremesso e Movimentação de Objetos";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLevantamento)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbtnSemNH;
        private System.Windows.Forms.RadioButton rbtnNHDX1;
        private System.Windows.Forms.RadioButton rbtnNHDX2;
        private System.Windows.Forms.Label lblBC;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLevant;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cbxGravidade;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblLevantar1Mao;
        private System.Windows.Forms.Label lblPesoMaximo;
        private System.Windows.Forms.Label lblLevantar2Maos;
        private System.Windows.Forms.Label lblEmpurrarDerrubar;
        private System.Windows.Forms.Label lblDeslocarLigeiramente;
        private System.Windows.Forms.Label lblCarregarCostas;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblAlcance;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblCoeficiente;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.RadioButton rbtnNHArteDX1;
        private System.Windows.Forms.RadioButton rbtnNHArteDX2;
        private System.Windows.Forms.Label lblPesoLimite;
        private System.Windows.Forms.NumericUpDown nudPeso;
        private System.Windows.Forms.NumericUpDown nudST;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.Label lblGravidade;
        private System.Windows.Forms.NumericUpDown nudLevantamento;
    }
}
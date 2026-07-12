namespace GURPSRules
{
    partial class formAtribulacao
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.cbxTipoAtribulacao = new System.Windows.Forms.ComboBox();
            this.lblCusto = new System.Windows.Forms.Label();
            this.gbAtribulacao = new System.Windows.Forms.GroupBox();
            this.ckAtordoamento = new System.Windows.Forms.CheckBox();
            this.ckCumulativo = new System.Windows.Forms.CheckBox();
            this.gbNivel = new System.Windows.Forms.GroupBox();
            this.lblRolagem = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCustoBase = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.nudNivel = new System.Windows.Forms.NumericUpDown();
            this.ckRaio = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox9 = new System.Windows.Forms.CheckBox();
            this.checkBox10 = new System.Windows.Forms.CheckBox();
            this.checkBox11 = new System.Windows.Forms.CheckBox();
            this.checkBox12 = new System.Windows.Forms.CheckBox();
            this.checkBox13 = new System.Windows.Forms.CheckBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.checkBox14 = new System.Windows.Forms.CheckBox();
            this.checkBox15 = new System.Windows.Forms.CheckBox();
            this.checkBox16 = new System.Windows.Forms.CheckBox();
            this.checkBox17 = new System.Windows.Forms.CheckBox();
            this.checkBox18 = new System.Windows.Forms.CheckBox();
            this.checkBox19 = new System.Windows.Forms.CheckBox();
            this.checkBox20 = new System.Windows.Forms.CheckBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.checkBox22 = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.checkBox21 = new System.Windows.Forms.CheckBox();
            this.checkBox23 = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbAtribulacao.SuspendLayout();
            this.gbNivel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(18, 557);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(133, 13);
            this.lblInfo.TabIndex = 8;
            this.lblInfo.Text = "Custo final da Atribulação: ";
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new System.Drawing.Point(6, 43);
            this.lblDescricao.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(55, 13);
            this.lblDescricao.TabIndex = 6;
            this.lblDescricao.Text = "Descrição";
            // 
            // cbxTipoAtribulacao
            // 
            this.cbxTipoAtribulacao.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbxTipoAtribulacao.FormattingEnabled = true;
            this.cbxTipoAtribulacao.Items.AddRange(new object[] {
            "Atordoamento [+0%]",
            "-- Condições irritantes --",
            "Bêbado [+20%]",
            "Dor moderada [+20%]",
            "Dor Severa [+40%]",
            "Dor Terrível [+60%]",
            "Embriagado [+10%]",
            "Espirro ou tosse [+20%]",
            "Euforia [+30%]",
            "Nauseado [+30%]",
            "Sonolento [+30%]",
            "-- Condições incapacitantes --",
            "Agonia [+100%]",
            "Alucinação [+50%]",
            "Ânsia [+100%]",
            "Asfixia [+100%]",
            "Convulsão [+200%]",
            "Êxtase [+100%]",
            "Inconsciência [+200%]",
            "Torpor [+50%]",
            "Paralisia [+150%]",
            "-- Condições fatais --",
            "Ataque cardíaco [+300%]",
            "Coma [+250%]",
            "-- Exemplos de Penalidades em Atributos --",
            "Redutor de -2 na ST (+5%/-1 na ST) [+10%]",
            "Redutor de -4 na ST (+5%/-1 na ST) [+20%]",
            "Redutor de -2 na HT (+5%/-1 na ST) [+10%]",
            "Redutor de -4 na HT (+5%/-1 na ST) [+20%]",
            "Redutor de -1 na DX (+10%/-1 na DX) [+10%]",
            "Redutor de -2 na DX (+10%/-1 na DX) [+20%]",
            "Redutor de -3 na DX (+10%/-1 na DX) [+30%]",
            "Redutor de -1 na IQ (+10%/-1 na DX) [+10%]",
            "Redutor de -2 na IQ (+10%/-1 na DX) [+20%]",
            "Redutor de -3 na IQ (+10%/-1 na DX) [+30%]",
            "-- Exemplos de Desvantagens e Vantagens --",
            "Produzir Desvantagem Covardia (-10, +1%/ponto de custo do atributo) [+10%]",
            "Produzir Desvantagem Luxúria (-15, +1%/ponto de custo do atributo) [+15%]",
            "Produzir Desvantagem Epilepsia (-30, +1%/ponto de custo do atributo) [+30%]",
            "Produzir Desvantagem Sem Manuseadores (-50, +1%/ponto de custo do atributo) [+50%" +
                "]",
            "Anular Vantagem Carisma até nível 2 (10, +1%/ponto de custo do atributo) [+10%]",
            "Anular Vantagem Deslocamento Ampliado até nível 1 (20, +1%/ponto de custo do atri" +
                "buto) [+20%]",
            "Anular Vantagem Telecinese até nível 5 (50, +1%/ponto de custo do atributo) [+50%" +
                "]",
            "Anular Vantagem Invisibilidade (80, +1%/ponto de custo do atributo) [+80%]",
            "Produzir Vantagem Carisma 2 (10, +10%/ponto de custo do atributo) [+100%]",
            "Produzir Vantagem Caminhar no Ar (20, +10%/ponto de custo do atributo) [+200%]"});
            this.cbxTipoAtribulacao.Location = new System.Drawing.Point(6, 19);
            this.cbxTipoAtribulacao.Name = "cbxTipoAtribulacao";
            this.cbxTipoAtribulacao.Size = new System.Drawing.Size(611, 21);
            this.cbxTipoAtribulacao.TabIndex = 5;
            this.cbxTipoAtribulacao.SelectedIndexChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(147, 557);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 9;
            this.lblCusto.Text = "0";
            // 
            // gbAtribulacao
            // 
            this.gbAtribulacao.Controls.Add(this.ckAtordoamento);
            this.gbAtribulacao.Controls.Add(this.ckCumulativo);
            this.gbAtribulacao.Controls.Add(this.cbxTipoAtribulacao);
            this.gbAtribulacao.Controls.Add(this.lblDescricao);
            this.gbAtribulacao.Location = new System.Drawing.Point(12, 296);
            this.gbAtribulacao.Name = "gbAtribulacao";
            this.gbAtribulacao.Size = new System.Drawing.Size(623, 246);
            this.gbAtribulacao.TabIndex = 10;
            this.gbAtribulacao.TabStop = false;
            this.gbAtribulacao.Text = "Efeito adicional";
            // 
            // ckAtordoamento
            // 
            this.ckAtordoamento.AutoSize = true;
            this.ckAtordoamento.Location = new System.Drawing.Point(202, 214);
            this.ckAtordoamento.Name = "ckAtordoamento";
            this.ckAtordoamento.Size = new System.Drawing.Size(133, 17);
            this.ckAtordoamento.TabIndex = 8;
            this.ckAtordoamento.Text = "Atordoamento? [+10%]";
            this.ckAtordoamento.UseVisualStyleBackColor = true;
            this.ckAtordoamento.Visible = false;
            this.ckAtordoamento.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // ckCumulativo
            // 
            this.ckCumulativo.AutoSize = true;
            this.ckCumulativo.Location = new System.Drawing.Point(9, 214);
            this.ckCumulativo.Name = "ckCumulativo";
            this.ckCumulativo.Size = new System.Drawing.Size(125, 17);
            this.ckCumulativo.TabIndex = 7;
            this.ckCumulativo.Text = "Cumulativo? [+400%]";
            this.ckCumulativo.UseVisualStyleBackColor = true;
            this.ckCumulativo.Visible = false;
            this.ckCumulativo.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // gbNivel
            // 
            this.gbNivel.Controls.Add(this.lblRolagem);
            this.gbNivel.Controls.Add(this.label1);
            this.gbNivel.Controls.Add(this.lblCustoBase);
            this.gbNivel.Controls.Add(this.lbl);
            this.gbNivel.Controls.Add(this.nudNivel);
            this.gbNivel.Location = new System.Drawing.Point(12, 12);
            this.gbNivel.Name = "gbNivel";
            this.gbNivel.Size = new System.Drawing.Size(623, 62);
            this.gbNivel.TabIndex = 11;
            this.gbNivel.TabStop = false;
            this.gbNivel.Text = "Selecione o nível da Atribulação";
            // 
            // lblRolagem
            // 
            this.lblRolagem.AutoSize = true;
            this.lblRolagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRolagem.Location = new System.Drawing.Point(363, 30);
            this.lblRolagem.Name = "lblRolagem";
            this.lblRolagem.Size = new System.Drawing.Size(57, 13);
            this.lblRolagem.TabIndex = 4;
            this.lblRolagem.Text = "HT + RD";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(209, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(389, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Rolagem de resistência do alvo:                   (+ MT, no caso de seres inanima" +
    "dos)";
            // 
            // lblCustoBase
            // 
            this.lblCustoBase.AutoSize = true;
            this.lblCustoBase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoBase.Location = new System.Drawing.Point(140, 30);
            this.lblCustoBase.Name = "lblCustoBase";
            this.lblCustoBase.Size = new System.Drawing.Size(21, 13);
            this.lblCustoBase.TabIndex = 2;
            this.lblCustoBase.Text = "10";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(77, 30);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(66, 13);
            this.lbl.TabIndex = 1;
            this.lbl.Text = "Custo base: ";
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(9, 28);
            this.nudNivel.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudNivel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(52, 20);
            this.nudNivel.TabIndex = 0;
            this.nudNivel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNivel.ValueChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // ckRaio
            // 
            this.ckRaio.AutoSize = true;
            this.ckRaio.Location = new System.Drawing.Point(6, 6);
            this.ckRaio.Name = "ckRaio";
            this.ckRaio.Size = new System.Drawing.Size(237, 17);
            this.ckRaio.TabIndex = 12;
            this.ckRaio.Text = "Emitido como se fosse um raio ou feixe [+0%]";
            this.ckRaio.UseVisualStyleBackColor = true;
            this.ckRaio.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(6, 29);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(196, 17);
            this.checkBox1.TabIndex = 13;
            this.checkBox1.Text = "Maldição por Imprecação 1 [+100%]";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(6, 52);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(326, 17);
            this.checkBox2.TabIndex = 14;
            this.checkBox2.Text = "Campo com Efeito de Área 1 (+50%) + Emanação (-20%) [+30%]";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(6, 75);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(326, 17);
            this.checkBox3.TabIndex = 15;
            this.checkBox3.Text = "Campo com Aura (+80%) + Ataque Corpo a Corpo (-30%) [+50%]";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(6, 98);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(369, 17);
            this.checkBox4.TabIndex = 16;
            this.checkBox4.Text = "Gás com Efeito de Área 3 (+150%) + Agente Respiratório (+50%) [+200%]";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(6, 121);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(383, 17);
            this.checkBox5.TabIndex = 17;
            this.checkBox5.Text = "Gás em forma de nuvem com Flutuação (+20%) + Persistente (+40%) [+60%]";
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(6, 144);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(407, 17);
            this.checkBox6.TabIndex = 18;
            this.checkBox6.Text = "Gás insidioso, com Assinatura Inexistente (+20%) + Atraso de 1 min (-10%) [+10%]";
            this.checkBox6.UseVisualStyleBackColor = true;
            this.checkBox6.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(12, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(623, 210);
            this.tabControl1.TabIndex = 19;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.ckRaio);
            this.tabPage1.Controls.Add(this.checkBox6);
            this.tabPage1.Controls.Add(this.checkBox1);
            this.tabPage1.Controls.Add(this.checkBox5);
            this.tabPage1.Controls.Add(this.checkBox2);
            this.tabPage1.Controls.Add(this.checkBox4);
            this.tabPage1.Controls.Add(this.checkBox3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(615, 184);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Exemplos do GURPS Powers 1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(255, 13);
            this.label5.TabIndex = 27;
            this.label5.Text = "* Imprecação requer teste de Vontade para funcionar";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.checkBox7);
            this.tabPage2.Controls.Add(this.checkBox8);
            this.tabPage2.Controls.Add(this.checkBox9);
            this.tabPage2.Controls.Add(this.checkBox10);
            this.tabPage2.Controls.Add(this.checkBox11);
            this.tabPage2.Controls.Add(this.checkBox12);
            this.tabPage2.Controls.Add(this.checkBox13);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(615, 184);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Exemplos do GURPS Powers 2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(283, 164);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(225, 13);
            this.label9.TabIndex = 36;
            this.label9.Text = "** Olhares funcionam com Ataque Inato (Olhar)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 164);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(255, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "* Imprecação requer teste de Vontade para funcionar";
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(6, 6);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(397, 17);
            this.checkBox7.TabIndex = 19;
            this.checkBox7.Text = "Efeito funciona até onde o personagem pode ver, usando Base Visual [+150%]";
            this.checkBox7.UseVisualStyleBackColor = true;
            this.checkBox7.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(6, 144);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(593, 17);
            this.checkBox8.TabIndex = 25;
            this.checkBox8.Text = "Estrondo com Base Auditiva (+150%), Efeito de Área 3 (+150%) + Emanação (-20%) qu" +
    "e provoca Surdez (+20%) [+300%]";
            this.checkBox8.UseVisualStyleBackColor = true;
            this.checkBox8.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox9
            // 
            this.checkBox9.AutoSize = true;
            this.checkBox9.Location = new System.Drawing.Point(6, 29);
            this.checkBox9.Name = "checkBox9";
            this.checkBox9.Size = new System.Drawing.Size(479, 17);
            this.checkBox9.TabIndex = 20;
            this.checkBox9.Text = "Olhar como o da Medusa, usando Imprecação 1 (+150%) + limitação Base Visual (-20%" +
    ") [+130%]";
            this.checkBox9.UseVisualStyleBackColor = true;
            this.checkBox9.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox10
            // 
            this.checkBox10.AutoSize = true;
            this.checkBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox10.Location = new System.Drawing.Point(6, 121);
            this.checkBox10.Name = "checkBox10";
            this.checkBox10.Size = new System.Drawing.Size(625, 17);
            this.checkBox10.TabIndex = 24;
            this.checkBox10.Text = "Clarão brilhante com Base Visual (+150%), Efeito de Área 3 (+150%) + Emanação (-2" +
    "0%) que provoca Cegueira (+50%) [+330%]";
            this.checkBox10.UseVisualStyleBackColor = true;
            this.checkBox10.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox11
            // 
            this.checkBox11.AutoSize = true;
            this.checkBox11.Location = new System.Drawing.Point(6, 52);
            this.checkBox11.Name = "checkBox11";
            this.checkBox11.Size = new System.Drawing.Size(451, 17);
            this.checkBox11.TabIndex = 21;
            this.checkBox11.Text = "Rajada Mental visível com Imprecação 2 (+150%) + Baseado em Vontade (+20%) [+170%" +
    "]";
            this.checkBox11.UseVisualStyleBackColor = true;
            this.checkBox11.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox12
            // 
            this.checkBox12.AutoSize = true;
            this.checkBox12.Location = new System.Drawing.Point(6, 98);
            this.checkBox12.Name = "checkBox12";
            this.checkBox12.Size = new System.Drawing.Size(383, 17);
            this.checkBox12.TabIndex = 23;
            this.checkBox12.Text = "Ataque sensorial com Efeito de Área 3 (+150%) + Emanação (-20%) [+130%]";
            this.checkBox12.UseVisualStyleBackColor = true;
            this.checkBox12.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox13
            // 
            this.checkBox13.AutoSize = true;
            this.checkBox13.Location = new System.Drawing.Point(6, 75);
            this.checkBox13.Name = "checkBox13";
            this.checkBox13.Size = new System.Drawing.Size(609, 17);
            this.checkBox13.TabIndex = 22;
            this.checkBox13.Text = "Rajada Mental invisível com Imprecação 2 (+150%) + Baseado em Vontade (+20%) + As" +
    "sinatura Inexistente (+20%) [+190%]";
            this.checkBox13.UseVisualStyleBackColor = true;
            this.checkBox13.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.checkBox14);
            this.tabPage3.Controls.Add(this.checkBox15);
            this.tabPage3.Controls.Add(this.checkBox16);
            this.tabPage3.Controls.Add(this.checkBox17);
            this.tabPage3.Controls.Add(this.checkBox18);
            this.tabPage3.Controls.Add(this.checkBox19);
            this.tabPage3.Controls.Add(this.checkBox20);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(615, 184);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Exemplos do GURPS Powers 3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(280, 164);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(284, 13);
            this.label8.TabIndex = 35;
            this.label8.Text = "** Veneno por borrifo ou saliva requer Ataque Inato (Sopro)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(255, 13);
            this.label6.TabIndex = 34;
            this.label6.Text = "* Imprecação requer teste de Vontade para funcionar";
            // 
            // checkBox14
            // 
            this.checkBox14.AutoSize = true;
            this.checkBox14.Location = new System.Drawing.Point(6, 6);
            this.checkBox14.Name = "checkBox14";
            this.checkBox14.Size = new System.Drawing.Size(512, 17);
            this.checkBox14.TabIndex = 27;
            this.checkBox14.Text = "Toque que funciona na pele nua, com Ataque Corpo a Corpo (-30%) + Agente de Conta" +
    "to (-30%) [-60%]";
            this.checkBox14.UseVisualStyleBackColor = true;
            this.checkBox14.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox15
            // 
            this.checkBox15.AutoSize = true;
            this.checkBox15.Location = new System.Drawing.Point(6, 144);
            this.checkBox15.Name = "checkBox15";
            this.checkBox15.Size = new System.Drawing.Size(378, 17);
            this.checkBox15.TabIndex = 33;
            this.checkBox15.Text = "O mesmo Veneno acima, com Atraso de 1 min para funcionar (-10%) [-50%]";
            this.checkBox15.UseVisualStyleBackColor = true;
            this.checkBox15.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox16
            // 
            this.checkBox16.AutoSize = true;
            this.checkBox16.Location = new System.Drawing.Point(6, 29);
            this.checkBox16.Name = "checkBox16";
            this.checkBox16.Size = new System.Drawing.Size(543, 17);
            this.checkBox16.TabIndex = 28;
            this.checkBox16.Text = "Toque que funciona numa ferida aberta, com Ataque Corpo a Corpo (-30%) + Agente S" +
    "anguineo (-40%) [-70%]";
            this.checkBox16.UseVisualStyleBackColor = true;
            this.checkBox16.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox17
            // 
            this.checkBox17.AutoSize = true;
            this.checkBox17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox17.Location = new System.Drawing.Point(6, 121);
            this.checkBox17.Name = "checkBox17";
            this.checkBox17.Size = new System.Drawing.Size(487, 17);
            this.checkBox17.TabIndex = 32;
            this.checkBox17.Text = "Veneno disseminado por saliva possui Acompanhamento [+0%] + Agente Sanguineo (-40" +
    "%) [-40%]";
            this.checkBox17.UseVisualStyleBackColor = true;
            this.checkBox17.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox18
            // 
            this.checkBox18.AutoSize = true;
            this.checkBox18.Location = new System.Drawing.Point(6, 52);
            this.checkBox18.Name = "checkBox18";
            this.checkBox18.Size = new System.Drawing.Size(507, 17);
            this.checkBox18.TabIndex = 29;
            this.checkBox18.Text = "O mesmo Toque acima, porém capaz de ultrapassar a RD do alvo, com Imprecação 1 (+" +
    "150%) [+80%]";
            this.checkBox18.UseVisualStyleBackColor = true;
            this.checkBox18.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox19
            // 
            this.checkBox19.AutoSize = true;
            this.checkBox19.Location = new System.Drawing.Point(6, 98);
            this.checkBox19.Name = "checkBox19";
            this.checkBox19.Size = new System.Drawing.Size(490, 17);
            this.checkBox19.TabIndex = 31;
            this.checkBox19.Text = "Veneno disseminado por borrifo possui Acompanhamento [+0%] + Agente de Contato (-" +
    "30%) [-30%]";
            this.checkBox19.UseVisualStyleBackColor = true;
            this.checkBox19.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox20
            // 
            this.checkBox20.AutoSize = true;
            this.checkBox20.Location = new System.Drawing.Point(6, 75);
            this.checkBox20.Name = "checkBox20";
            this.checkBox20.Size = new System.Drawing.Size(362, 17);
            this.checkBox20.TabIndex = 30;
            this.checkBox20.Text = "Veneno ministrado por presa, garra, etc possui Acompanhamento [+0%]";
            this.checkBox20.UseVisualStyleBackColor = true;
            this.checkBox20.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.checkBox22);
            this.tabPage4.Controls.Add(this.label7);
            this.tabPage4.Controls.Add(this.checkBox21);
            this.tabPage4.Controls.Add(this.checkBox23);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(615, 184);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Exemplos do GURPS Powers 4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // checkBox22
            // 
            this.checkBox22.AutoSize = true;
            this.checkBox22.Location = new System.Drawing.Point(6, 52);
            this.checkBox22.Name = "checkBox22";
            this.checkBox22.Size = new System.Drawing.Size(333, 17);
            this.checkBox22.TabIndex = 35;
            this.checkBox22.Text = "Anular a Desvantagem Fúria (com AC 12), de -10 pontos [+100%]";
            this.checkBox22.UseVisualStyleBackColor = true;
            this.checkBox22.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 164);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(255, 13);
            this.label7.TabIndex = 34;
            this.label7.Text = "* Imprecação requer teste de Vontade para funcionar";
            // 
            // checkBox21
            // 
            this.checkBox21.AutoSize = true;
            this.checkBox21.Location = new System.Drawing.Point(6, 6);
            this.checkBox21.Name = "checkBox21";
            this.checkBox21.Size = new System.Drawing.Size(456, 17);
            this.checkBox21.TabIndex = 27;
            this.checkBox21.Text = "Encolher um alvo até 1/10 do tamanho original, usando a Vantagem Encolhimento [+3" +
    "00%]";
            this.checkBox21.UseVisualStyleBackColor = true;
            this.checkBox21.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // checkBox23
            // 
            this.checkBox23.AutoSize = true;
            this.checkBox23.Location = new System.Drawing.Point(6, 29);
            this.checkBox23.Name = "checkBox23";
            this.checkBox23.Size = new System.Drawing.Size(414, 17);
            this.checkBox23.TabIndex = 28;
            this.checkBox23.Text = "Transformar o alvo num espectro, usando a Vantagem Insubstancialidade [+800%]";
            this.checkBox23.UseVisualStyleBackColor = true;
            this.checkBox23.CheckedChanged += new System.EventHandler(this.cbxTipoAtribulacao_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(346, 579);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(283, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "1/2 Dano 10, Max 100, Prec 3, CdT 1, Tiros N/A e Recuo 1.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(18, 579);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(331, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Obs.: Via de regra, qualquer Atribulação é um ataque à distância com";
            // 
            // formAtribulacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 604);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.gbNivel);
            this.Controls.Add(this.gbAtribulacao);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.lblInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formAtribulacao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Brainstorm com Atribulações do GURPS Powers";
            this.gbAtribulacao.ResumeLayout(false);
            this.gbAtribulacao.PerformLayout();
            this.gbNivel.ResumeLayout(false);
            this.gbNivel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.ComboBox cbxTipoAtribulacao;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.GroupBox gbAtribulacao;
        private System.Windows.Forms.GroupBox gbNivel;
        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.Label lblCustoBase;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblRolagem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckCumulativo;
        private System.Windows.Forms.CheckBox ckAtordoamento;
        private System.Windows.Forms.CheckBox ckRaio;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.CheckBox checkBox9;
        private System.Windows.Forms.CheckBox checkBox10;
        private System.Windows.Forms.CheckBox checkBox11;
        private System.Windows.Forms.CheckBox checkBox12;
        private System.Windows.Forms.CheckBox checkBox13;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox checkBox14;
        private System.Windows.Forms.CheckBox checkBox15;
        private System.Windows.Forms.CheckBox checkBox16;
        private System.Windows.Forms.CheckBox checkBox17;
        private System.Windows.Forms.CheckBox checkBox18;
        private System.Windows.Forms.CheckBox checkBox19;
        private System.Windows.Forms.CheckBox checkBox20;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox checkBox21;
        private System.Windows.Forms.CheckBox checkBox23;
        private System.Windows.Forms.CheckBox checkBox22;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}
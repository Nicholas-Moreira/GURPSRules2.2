namespace GURPSRules
{
    partial class FormRiquezaStatus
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
            this.cbxRiquezaInicial = new System.Windows.Forms.ComboBox();
            this.cbxStatus = new System.Windows.Forms.ComboBox();
            this.cbxNT = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNT = new System.Windows.Forms.Label();
            this.lblRiqueza = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDescStatus = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblStatusFinal = new System.Windows.Forms.Label();
            this.lblSalarioMensal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblCustoVida = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblPontosGastos = new System.Windows.Forms.Label();
            this.lblRecursoEquip = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblRenda = new System.Windows.Forms.Label();
            this.cbxRenda = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblDivida = new System.Windows.Forms.Label();
            this.cbxDivida = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ckStatusAutomatico = new System.Windows.Forms.CheckBox();
            this.lblStatusEmprego = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxRiquezaEmprego = new System.Windows.Forms.ComboBox();
            this.lblRiquezaEmprego = new System.Windows.Forms.Label();
            this.ckRealista = new System.Windows.Forms.CheckBox();
            this.ckSemPosses = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.lblStatusRiqueza = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cbxHierarquia = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.lblStatusHierarquia = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nível de Riqueza Inicial";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Status (-5 ou 5/Nível)";
            // 
            // cbxRiquezaInicial
            // 
            this.cbxRiquezaInicial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxRiquezaInicial.FormattingEnabled = true;
            this.cbxRiquezaInicial.Items.AddRange(new object[] {
            "Falido [x 0]",
            "Pobre [x1/5]",
            "Batalhador [x1/2]",
            "Médio [x1]",
            "Confortável [x2]",
            "Rico [x5]",
            "Muito Rico [x20]",
            "Podre de Rico [x100]",
            "Multimilionário 1 [x1.000]",
            "Multimilionário 2 [x10.000]",
            "Multimilionário 3 [x100.000]",
            "Multimilionário 4 [x1.000.000]"});
            this.cbxRiquezaInicial.Location = new System.Drawing.Point(159, 37);
            this.cbxRiquezaInicial.Name = "cbxRiquezaInicial";
            this.cbxRiquezaInicial.Size = new System.Drawing.Size(268, 21);
            this.cbxRiquezaInicial.TabIndex = 2;
            this.cbxRiquezaInicial.SelectedIndexChanged += new System.EventHandler(this.cbxRiqueza_SelectedIndexChanged);
            // 
            // cbxStatus
            // 
            this.cbxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxStatus.FormattingEnabled = true;
            this.cbxStatus.Items.AddRange(new object[] {
            "-2",
            "-1",
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cbxStatus.Location = new System.Drawing.Point(161, 227);
            this.cbxStatus.Name = "cbxStatus";
            this.cbxStatus.Size = new System.Drawing.Size(39, 21);
            this.cbxStatus.TabIndex = 3;
            this.cbxStatus.SelectedIndexChanged += new System.EventHandler(this.cbxStatus_SelectedIndexChanged);
            // 
            // cbxNT
            // 
            this.cbxNT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNT.FormattingEnabled = true;
            this.cbxNT.Items.AddRange(new object[] {
            "NT0 - Idade da Pedra (Pré-história)",
            "NT1 - Idade do Bronze (3500 aC +)",
            "NT2 - Idade do Ferro (1200 aC +)",
            "NT3 - Idade Média (600 dC +)",
            "NT4 - Era dos Descobrimentos (1450 +)",
            "NT5 - Revolução Industrial (1730 +)",
            "NT6 - Era da Automação (1880 +)",
            "NT7 - Era nuclear (1940 +)",
            "NT8 - Era Digital (1980 +)",
            "NT9 - Era da Microtecnologia (2025 +)",
            "NT10 - Era da Robótica (2070 +)",
            "NT11 - Era da Matéria Exótica (?)",
            "NT12+Who knows?... "});
            this.cbxNT.Location = new System.Drawing.Point(159, 7);
            this.cbxNT.Name = "cbxNT";
            this.cbxNT.Size = new System.Drawing.Size(268, 21);
            this.cbxNT.TabIndex = 5;
            this.cbxNT.SelectedIndexChanged += new System.EventHandler(this.cbxNT_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nível Tecnológico";
            // 
            // lblNT
            // 
            this.lblNT.AutoSize = true;
            this.lblNT.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblNT.Location = new System.Drawing.Point(433, 9);
            this.lblNT.Name = "lblNT";
            this.lblNT.Size = new System.Drawing.Size(32, 13);
            this.lblNT.TabIndex = 6;
            this.lblNT.Text = "lblNT";
            // 
            // lblRiqueza
            // 
            this.lblRiqueza.AutoSize = true;
            this.lblRiqueza.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRiqueza.Location = new System.Drawing.Point(433, 40);
            this.lblRiqueza.Name = "lblRiqueza";
            this.lblRiqueza.Size = new System.Drawing.Size(56, 13);
            this.lblRiqueza.TabIndex = 7;
            this.lblRiqueza.Text = "lblRiqueza";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblDescStatus);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.lblStatusFinal);
            this.panel1.Controls.Add(this.lblSalarioMensal);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblCustoVida);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.lblPontosGastos);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 341);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(657, 152);
            this.panel1.TabIndex = 9;
            // 
            // lblDescStatus
            // 
            this.lblDescStatus.AutoSize = true;
            this.lblDescStatus.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDescStatus.Location = new System.Drawing.Point(245, 62);
            this.lblDescStatus.Name = "lblDescStatus";
            this.lblDescStatus.Size = new System.Drawing.Size(72, 13);
            this.lblDescStatus.TabIndex = 25;
            this.lblDescStatus.Text = "lblDescStatus";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(20, 62);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(227, 13);
            this.label17.TabIndex = 24;
            this.label17.Text = "As pessoas em Ytarria com esse status";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(22, 38);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(90, 13);
            this.label14.TabIndex = 23;
            this.label14.Text = "Custo de Vida:";
            // 
            // lblStatusFinal
            // 
            this.lblStatusFinal.AutoSize = true;
            this.lblStatusFinal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblStatusFinal.Location = new System.Drawing.Point(97, 13);
            this.lblStatusFinal.Name = "lblStatusFinal";
            this.lblStatusFinal.Size = new System.Drawing.Size(69, 13);
            this.lblStatusFinal.TabIndex = 1;
            this.lblStatusFinal.Text = "lblStatusFinal";
            // 
            // lblSalarioMensal
            // 
            this.lblSalarioMensal.AutoSize = true;
            this.lblSalarioMensal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSalarioMensal.Location = new System.Drawing.Point(483, 13);
            this.lblSalarioMensal.Name = "lblSalarioMensal";
            this.lblSalarioMensal.Size = new System.Drawing.Size(83, 13);
            this.lblSalarioMensal.TabIndex = 0;
            this.lblSalarioMensal.Text = "lblSalarioMensal";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(22, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Status Real:";
            // 
            // lblCustoVida
            // 
            this.lblCustoVida.AutoSize = true;
            this.lblCustoVida.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCustoVida.Location = new System.Drawing.Point(110, 38);
            this.lblCustoVida.Name = "lblCustoVida";
            this.lblCustoVida.Size = new System.Drawing.Size(65, 13);
            this.lblCustoVida.TabIndex = 22;
            this.lblCustoVida.Text = "lblCustoVida";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(272, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(217, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Renda Mensal Total com Deduções: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(272, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Pontos gastos:";
            // 
            // lblPontosGastos
            // 
            this.lblPontosGastos.AutoSize = true;
            this.lblPontosGastos.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPontosGastos.Location = new System.Drawing.Point(361, 38);
            this.lblPontosGastos.Name = "lblPontosGastos";
            this.lblPontosGastos.Size = new System.Drawing.Size(83, 13);
            this.lblPontosGastos.TabIndex = 6;
            this.lblPontosGastos.Text = "lblPontosGastos";
            // 
            // lblRecursoEquip
            // 
            this.lblRecursoEquip.AutoSize = true;
            this.lblRecursoEquip.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRecursoEquip.Location = new System.Drawing.Point(454, 72);
            this.lblRecursoEquip.Name = "lblRecursoEquip";
            this.lblRecursoEquip.Size = new System.Drawing.Size(84, 13);
            this.lblRecursoEquip.TabIndex = 4;
            this.lblRecursoEquip.Text = "lblRecursoEquip";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label10.Location = new System.Drawing.Point(156, 72);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(304, 13);
            this.label10.TabIndex = 5;
            this.label10.Text = "Quantidade de recursos iniciais para equipamentos: ";
            // 
            // lblRenda
            // 
            this.lblRenda.AutoSize = true;
            this.lblRenda.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRenda.Location = new System.Drawing.Point(217, 259);
            this.lblRenda.Name = "lblRenda";
            this.lblRenda.Size = new System.Drawing.Size(49, 13);
            this.lblRenda.TabIndex = 12;
            this.lblRenda.Text = "lblRenda";
            // 
            // cbxRenda
            // 
            this.cbxRenda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxRenda.FormattingEnabled = true;
            this.cbxRenda.Items.AddRange(new object[] {
            "0",
            "1%",
            "2%",
            "3%",
            "4%",
            "5%",
            "6%",
            "7%",
            "8%",
            "9%",
            "10%",
            "11%",
            "12%",
            "13%",
            "14%",
            "15%",
            "16%",
            "17%",
            "18%",
            "19%",
            "20%"});
            this.cbxRenda.Location = new System.Drawing.Point(161, 255);
            this.cbxRenda.Name = "cbxRenda";
            this.cbxRenda.Size = new System.Drawing.Size(53, 21);
            this.cbxRenda.TabIndex = 11;
            this.cbxRenda.SelectedIndexChanged += new System.EventHandler(this.cbxRenda_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(13, 258);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(144, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Renda Própria (1/Nível)";
            // 
            // lblDivida
            // 
            this.lblDivida.AutoSize = true;
            this.lblDivida.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDivida.Location = new System.Drawing.Point(217, 287);
            this.lblDivida.Name = "lblDivida";
            this.lblDivida.Size = new System.Drawing.Size(47, 13);
            this.lblDivida.TabIndex = 15;
            this.lblDivida.Text = "lblDivida";
            // 
            // cbxDivida
            // 
            this.cbxDivida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDivida.FormattingEnabled = true;
            this.cbxDivida.Items.AddRange(new object[] {
            "0",
            "1%",
            "2%",
            "3%",
            "4%",
            "5%",
            "6%",
            "7%",
            "8%",
            "9%",
            "10%",
            "11%",
            "12%",
            "13%",
            "14%",
            "15%",
            "16%",
            "17%",
            "18%",
            "19%",
            "20%"});
            this.cbxDivida.Location = new System.Drawing.Point(161, 283);
            this.cbxDivida.Name = "cbxDivida";
            this.cbxDivida.Size = new System.Drawing.Size(53, 21);
            this.cbxDivida.TabIndex = 14;
            this.cbxDivida.SelectedIndexChanged += new System.EventHandler(this.cbxDivida_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(52, 286);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(105, 13);
            this.label11.TabIndex = 13;
            this.label11.Text = "Dívida (-1/Nível)";
            // 
            // ckStatusAutomatico
            // 
            this.ckStatusAutomatico.AutoSize = true;
            this.ckStatusAutomatico.Checked = true;
            this.ckStatusAutomatico.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckStatusAutomatico.Location = new System.Drawing.Point(333, 229);
            this.ckStatusAutomatico.Name = "ckStatusAutomatico";
            this.ckStatusAutomatico.Size = new System.Drawing.Size(268, 17);
            this.ckStatusAutomatico.TabIndex = 16;
            this.ckStatusAutomatico.Text = "Riqueza Inicial com Status Automático (MB pag.25)";
            this.ckStatusAutomatico.UseVisualStyleBackColor = true;
            this.ckStatusAutomatico.CheckedChanged += new System.EventHandler(this.ckRealista_CheckedChanged);
            // 
            // lblStatusEmprego
            // 
            this.lblStatusEmprego.AutoSize = true;
            this.lblStatusEmprego.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblStatusEmprego.Location = new System.Drawing.Point(272, 188);
            this.lblStatusEmprego.Name = "lblStatusEmprego";
            this.lblStatusEmprego.Size = new System.Drawing.Size(89, 13);
            this.lblStatusEmprego.TabIndex = 19;
            this.lblStatusEmprego.Text = "lblStatusEmprego";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "Emprego e Faixa Salarial";
            // 
            // cbxRiquezaEmprego
            // 
            this.cbxRiquezaEmprego.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxRiquezaEmprego.FormattingEnabled = true;
            this.cbxRiquezaEmprego.Items.AddRange(new object[] {
            "Desempregado [x0]",
            "Pobre: Escravo, morador de rua [x1/5]",
            "Batalhador: Servo, cidadão pobre [x1/2]",
            "Médio: Homem livre, aprendiz, cidadão comum [x1]",
            "Confortável: Fazendeiro, comerciante, padre, médico, conselheiro [x2]",
            "Rico: Cavaleiro sem terras, prefeito, líder comercial [x5]",
            "Muito Rico: Cavaleiro com terras, chefe dos ladrões, prefeito de uma grande cidad" +
                "e [x20]",
            "Podre de Rico: Nobre menos importante, representante do congresso, ator famoso [x" +
                "100]",
            "Multimilionário 1: Nobre importante, presidente de multinacional [x1.000]",
            "Multimilionário 2: Família real, governador [x10.000]",
            "Multimilionário 3: Rei, papa, presidente [x100.000]",
            "Multimilionário 4: Imperador, rei-deus, chefe supremo [x1.000.000]"});
            this.cbxRiquezaEmprego.Location = new System.Drawing.Point(159, 127);
            this.cbxRiquezaEmprego.Name = "cbxRiquezaEmprego";
            this.cbxRiquezaEmprego.Size = new System.Drawing.Size(484, 21);
            this.cbxRiquezaEmprego.TabIndex = 17;
            this.cbxRiquezaEmprego.SelectedIndexChanged += new System.EventHandler(this.cbxRiquezaEmprego_SelectedIndexChanged);
            // 
            // lblRiquezaEmprego
            // 
            this.lblRiquezaEmprego.AutoSize = true;
            this.lblRiquezaEmprego.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRiquezaEmprego.Location = new System.Drawing.Point(245, 161);
            this.lblRiquezaEmprego.Name = "lblRiquezaEmprego";
            this.lblRiquezaEmprego.Size = new System.Drawing.Size(98, 13);
            this.lblRiquezaEmprego.TabIndex = 18;
            this.lblRiquezaEmprego.Text = "lblRiquezaEmprego";
            // 
            // ckRealista
            // 
            this.ckRealista.AutoSize = true;
            this.ckRealista.Location = new System.Drawing.Point(333, 258);
            this.ckRealista.Name = "ckRealista";
            this.ckRealista.Size = new System.Drawing.Size(307, 17);
            this.ckRealista.TabIndex = 23;
            this.ckRealista.Text = "Campanha Realista (apenas 20% da RI para equipamentos)";
            this.ckRealista.UseVisualStyleBackColor = true;
            this.ckRealista.CheckedChanged += new System.EventHandler(this.ckRealista_CheckedChanged_1);
            // 
            // ckSemPosses
            // 
            this.ckSemPosses.AutoSize = true;
            this.ckSemPosses.Location = new System.Drawing.Point(333, 286);
            this.ckSemPosses.Name = "ckSemPosses";
            this.ckSemPosses.Size = new System.Drawing.Size(161, 17);
            this.ckSemPosses.TabIndex = 24;
            this.ckSemPosses.Text = "PdJ Viajante ou Sem Posses";
            this.ckSemPosses.UseVisualStyleBackColor = true;
            this.ckSemPosses.CheckedChanged += new System.EventHandler(this.ckSemPosses_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Location = new System.Drawing.Point(156, 188);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Status do Emprego:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label12.Location = new System.Drawing.Point(156, 161);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 13);
            this.label12.TabIndex = 25;
            this.label12.Text = "Salário Típico:";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.lblStatusRiqueza);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.lblNT);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.cbxNT);
            this.panel2.Controls.Add(this.lblStatusEmprego);
            this.panel2.Controls.Add(this.lblRiqueza);
            this.panel2.Controls.Add(this.lblRecursoEquip);
            this.panel2.Controls.Add(this.cbxRiquezaInicial);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.cbxRiquezaEmprego);
            this.panel2.Controls.Add(this.lblRiquezaEmprego);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(657, 221);
            this.panel2.TabIndex = 27;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label13.Location = new System.Drawing.Point(156, 100);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(119, 13);
            this.label13.TabIndex = 28;
            this.label13.Text = "Status por Riqueza:";
            // 
            // lblStatusRiqueza
            // 
            this.lblStatusRiqueza.AutoSize = true;
            this.lblStatusRiqueza.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblStatusRiqueza.Location = new System.Drawing.Point(272, 100);
            this.lblStatusRiqueza.Name = "lblStatusRiqueza";
            this.lblStatusRiqueza.Size = new System.Drawing.Size(86, 13);
            this.lblStatusRiqueza.TabIndex = 27;
            this.lblStatusRiqueza.Text = "lblStatusRiqueza";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(36, 314);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(121, 13);
            this.label15.TabIndex = 28;
            this.label15.Text = "Hierarquia (5/Nível)";
            // 
            // cbxHierarquia
            // 
            this.cbxHierarquia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHierarquia.FormattingEnabled = true;
            this.cbxHierarquia.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8+"});
            this.cbxHierarquia.Location = new System.Drawing.Point(161, 311);
            this.cbxHierarquia.Name = "cbxHierarquia";
            this.cbxHierarquia.Size = new System.Drawing.Size(39, 21);
            this.cbxHierarquia.TabIndex = 29;
            this.cbxHierarquia.SelectedIndexChanged += new System.EventHandler(this.cbxHierarquia_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label16.Location = new System.Drawing.Point(206, 314);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(127, 13);
            this.label16.TabIndex = 30;
            this.label16.Text = "Status da Hierarquia:";
            // 
            // lblStatusHierarquia
            // 
            this.lblStatusHierarquia.AutoSize = true;
            this.lblStatusHierarquia.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblStatusHierarquia.Location = new System.Drawing.Point(331, 314);
            this.lblStatusHierarquia.Name = "lblStatusHierarquia";
            this.lblStatusHierarquia.Size = new System.Drawing.Size(95, 13);
            this.lblStatusHierarquia.TabIndex = 31;
            this.lblStatusHierarquia.Text = "lblStatusHierarquia";
            // 
            // FormRiquezaStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 493);
            this.Controls.Add(this.lblStatusHierarquia);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.cbxHierarquia);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.ckSemPosses);
            this.Controls.Add(this.ckRealista);
            this.Controls.Add(this.ckStatusAutomatico);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbxRenda);
            this.Controls.Add(this.lblDivida);
            this.Controls.Add(this.cbxStatus);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cbxDivida);
            this.Controls.Add(this.lblRenda);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRiquezaStatus";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Status, Recursos Iniciais e Renda Mensal por NT";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxRiquezaInicial;
        private System.Windows.Forms.ComboBox cbxStatus;
        private System.Windows.Forms.ComboBox cbxNT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNT;
        private System.Windows.Forms.Label lblRiqueza;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSalarioMensal;
        private System.Windows.Forms.Label lblRenda;
        private System.Windows.Forms.ComboBox cbxRenda;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblDivida;
        private System.Windows.Forms.ComboBox cbxDivida;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox ckStatusAutomatico;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxRiquezaEmprego;
        private System.Windows.Forms.Label lblRiquezaEmprego;
        private System.Windows.Forms.Label lblStatusFinal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblRecursoEquip;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblCustoVida;
        private System.Windows.Forms.CheckBox ckRealista;
        private System.Windows.Forms.Label lblStatusEmprego;
        private System.Windows.Forms.CheckBox ckSemPosses;
        private System.Windows.Forms.Label lblPontosGastos;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblStatusRiqueza;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbxHierarquia;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblStatusHierarquia;
        private System.Windows.Forms.Label lblDescStatus;
        private System.Windows.Forms.Label label17;
    }
}
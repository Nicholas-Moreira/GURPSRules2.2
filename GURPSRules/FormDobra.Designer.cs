namespace GURPSRules
{
    partial class FormDobra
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
            this.cbxDistancia = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblPreparo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxPreparo = new System.Windows.Forms.ComboBox();
            this.ckVisao = new System.Windows.Forms.CheckBox();
            this.ckVisitado = new System.Windows.Forms.CheckBox();
            this.lblPF = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxPF = new System.Windows.Forms.ComboBox();
            this.ckNovaTentativa = new System.Windows.Forms.CheckBox();
            this.lblMod = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gbxRolagem = new System.Windows.Forms.GroupBox();
            this.ckModCego = new System.Windows.Forms.CheckBox();
            this.gbxCompra = new System.Windows.Forms.GroupBox();
            this.ckPsiquico = new System.Windows.Forms.CheckBox();
            this.ckSemCarga = new System.Windows.Forms.CheckBox();
            this.ckHipersalto2 = new System.Windows.Forms.CheckBox();
            this.ckHipersalto1 = new System.Windows.Forms.CheckBox();
            this.cbxLimiteDistancia = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.cbxCarga = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lblCarga = new System.Windows.Forms.Label();
            this.cbxConfiavel = new System.Windows.Forms.ComboBox();
            this.lblLimDistancia = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblConfiavel = new System.Windows.Forms.Label();
            this.ckCego = new System.Windows.Forms.CheckBox();
            this.ckSaltador = new System.Windows.Forms.CheckBox();
            this.gbxRolagem.SuspendLayout();
            this.gbxCompra.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbxDistancia
            // 
            this.cbxDistancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDistancia.FormattingEnabled = true;
            this.cbxDistancia.Items.AddRange(new object[] {
            "Até 10 metros [0]",
            "20 metros [-1]",
            "100 metros [-2]",
            "500 metros [-3]",
            "3 km [-4]",
            "15 km [-5]",
            "150 km [-6]",
            "1.500 km [-7]",
            "15.000 km [-8]",
            "150.000 km [-9]",
            "1.500.000 km [-10]"});
            this.cbxDistancia.Location = new System.Drawing.Point(18, 43);
            this.cbxDistancia.Name = "cbxDistancia";
            this.cbxDistancia.Size = new System.Drawing.Size(199, 21);
            this.cbxDistancia.TabIndex = 0;
            this.cbxDistancia.SelectedIndexChanged += new System.EventHandler(this.cbxDistancia_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Distância";
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Location = new System.Drawing.Point(235, 46);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(13, 13);
            this.lblDistancia.TabIndex = 2;
            this.lblDistancia.Text = "0";
            // 
            // lblPreparo
            // 
            this.lblPreparo.AutoSize = true;
            this.lblPreparo.Location = new System.Drawing.Point(235, 98);
            this.lblPreparo.Name = "lblPreparo";
            this.lblPreparo.Size = new System.Drawing.Size(13, 13);
            this.lblPreparo.TabIndex = 5;
            this.lblPreparo.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tempo de Preparo";
            // 
            // cbxPreparo
            // 
            this.cbxPreparo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPreparo.FormattingEnabled = true;
            this.cbxPreparo.Items.AddRange(new object[] {
            "Nenhum [-10]",
            "1 segundo [-5]",
            "2 segundos [-4]",
            "4 segundos [-3]",
            "8 segundos [-2]",
            "15 segundos [-1]",
            "30 segundos [0]",
            "1 minuto [+1]",
            "2 minutos [+2]",
            "4 minutos [+3]",
            "8 minutos [+4]",
            "15 minutos [+5]",
            "30 minutos [+6]",
            "1 hora [+7]",
            "2 horas [+8]",
            "4 horas [+9]",
            "8 horas [+10]"});
            this.cbxPreparo.Location = new System.Drawing.Point(18, 95);
            this.cbxPreparo.Name = "cbxPreparo";
            this.cbxPreparo.Size = new System.Drawing.Size(199, 21);
            this.cbxPreparo.TabIndex = 3;
            this.cbxPreparo.SelectedIndexChanged += new System.EventHandler(this.cbxPreparo_SelectedIndexChanged);
            // 
            // ckVisao
            // 
            this.ckVisao.AutoSize = true;
            this.ckVisao.Location = new System.Drawing.Point(18, 186);
            this.ckVisao.Name = "ckVisao";
            this.ckVisao.Size = new System.Drawing.Size(328, 17);
            this.ckVisao.TabIndex = 6;
            this.ckVisao.Text = "Ver o alvo pelos olhos de outra pessoa ou por uma televisão [-2]";
            this.ckVisao.UseVisualStyleBackColor = true;
            this.ckVisao.CheckedChanged += new System.EventHandler(this.ckVisao_CheckedChanged);
            // 
            // ckVisitado
            // 
            this.ckVisitado.AutoSize = true;
            this.ckVisitado.Location = new System.Drawing.Point(18, 209);
            this.ckVisitado.Name = "ckVisitado";
            this.ckVisitado.Size = new System.Drawing.Size(296, 17);
            this.ckVisitado.TabIndex = 7;
            this.ckVisitado.Text = "Local já visitado, mas não pode ser visto no momento [-2]";
            this.ckVisitado.UseVisualStyleBackColor = true;
            this.ckVisitado.CheckedChanged += new System.EventHandler(this.ckVisao_CheckedChanged);
            // 
            // lblPF
            // 
            this.lblPF.AutoSize = true;
            this.lblPF.Location = new System.Drawing.Point(235, 150);
            this.lblPF.Name = "lblPF";
            this.lblPF.Size = new System.Drawing.Size(13, 13);
            this.lblPF.TabIndex = 10;
            this.lblPF.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Gasto em PF";
            // 
            // cbxPF
            // 
            this.cbxPF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPF.FormattingEnabled = true;
            this.cbxPF.Items.AddRange(new object[] {
            "0 [0]",
            "1 [-1]",
            "2 [-2]",
            "3 [-3]",
            "4 [-4]",
            "5 [-5]",
            "6 [-6]",
            "7 [-7]",
            "8 [-8]",
            "9 [-9]",
            "10 [-10]",
            "11 [-11]",
            "12 [-12]",
            "13 [-13]",
            "14 [-14]",
            "15 [-15]"});
            this.cbxPF.Location = new System.Drawing.Point(18, 147);
            this.cbxPF.Name = "cbxPF";
            this.cbxPF.Size = new System.Drawing.Size(199, 21);
            this.cbxPF.TabIndex = 8;
            this.cbxPF.SelectedIndexChanged += new System.EventHandler(this.cbxPF_SelectedIndexChanged);
            // 
            // ckNovaTentativa
            // 
            this.ckNovaTentativa.AutoSize = true;
            this.ckNovaTentativa.Location = new System.Drawing.Point(18, 232);
            this.ckNovaTentativa.Name = "ckNovaTentativa";
            this.ckNovaTentativa.Size = new System.Drawing.Size(299, 17);
            this.ckNovaTentativa.TabIndex = 11;
            this.ckNovaTentativa.Text = "Dobra foi tentada sem sucesso nos últimos 10 minutos [-5]";
            this.ckNovaTentativa.UseVisualStyleBackColor = true;
            this.ckNovaTentativa.CheckedChanged += new System.EventHandler(this.ckVisao_CheckedChanged);
            // 
            // lblMod
            // 
            this.lblMod.AutoSize = true;
            this.lblMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMod.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMod.Location = new System.Drawing.Point(524, 351);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(14, 13);
            this.lblMod.TabIndex = 23;
            this.lblMod.Text = "0";
            this.lblMod.TextChanged += new System.EventHandler(this.lblMod_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(383, 351);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Modificador no teste de IQ:";
            // 
            // gbxRolagem
            // 
            this.gbxRolagem.Controls.Add(this.ckModCego);
            this.gbxRolagem.Controls.Add(this.label1);
            this.gbxRolagem.Controls.Add(this.cbxDistancia);
            this.gbxRolagem.Controls.Add(this.lblDistancia);
            this.gbxRolagem.Controls.Add(this.ckNovaTentativa);
            this.gbxRolagem.Controls.Add(this.cbxPreparo);
            this.gbxRolagem.Controls.Add(this.lblPF);
            this.gbxRolagem.Controls.Add(this.label3);
            this.gbxRolagem.Controls.Add(this.label4);
            this.gbxRolagem.Controls.Add(this.lblPreparo);
            this.gbxRolagem.Controls.Add(this.cbxPF);
            this.gbxRolagem.Controls.Add(this.ckVisao);
            this.gbxRolagem.Controls.Add(this.ckVisitado);
            this.gbxRolagem.Location = new System.Drawing.Point(368, 2);
            this.gbxRolagem.Name = "gbxRolagem";
            this.gbxRolagem.Size = new System.Drawing.Size(350, 329);
            this.gbxRolagem.TabIndex = 24;
            this.gbxRolagem.TabStop = false;
            this.gbxRolagem.Text = "Rolagem";
            // 
            // ckModCego
            // 
            this.ckModCego.AutoSize = true;
            this.ckModCego.Location = new System.Drawing.Point(18, 255);
            this.ckModCego.Name = "ckModCego";
            this.ckModCego.Size = new System.Drawing.Size(296, 17);
            this.ckModCego.TabIndex = 24;
            this.ckModCego.Text = "Dobra possui o modificador Cego (2 PF por +1 bonus) [-5]";
            this.ckModCego.UseVisualStyleBackColor = true;
            this.ckModCego.CheckedChanged += new System.EventHandler(this.ckVisao_CheckedChanged);
            // 
            // gbxCompra
            // 
            this.gbxCompra.Controls.Add(this.ckPsiquico);
            this.gbxCompra.Controls.Add(this.ckSemCarga);
            this.gbxCompra.Controls.Add(this.ckHipersalto2);
            this.gbxCompra.Controls.Add(this.ckHipersalto1);
            this.gbxCompra.Controls.Add(this.cbxLimiteDistancia);
            this.gbxCompra.Controls.Add(this.label6);
            this.gbxCompra.Controls.Add(this.cbxCarga);
            this.gbxCompra.Controls.Add(this.lblCarga);
            this.gbxCompra.Controls.Add(this.cbxConfiavel);
            this.gbxCompra.Controls.Add(this.lblLimDistancia);
            this.gbxCompra.Controls.Add(this.label11);
            this.gbxCompra.Controls.Add(this.label12);
            this.gbxCompra.Controls.Add(this.lblConfiavel);
            this.gbxCompra.Controls.Add(this.ckCego);
            this.gbxCompra.Controls.Add(this.ckSaltador);
            this.gbxCompra.Location = new System.Drawing.Point(12, 2);
            this.gbxCompra.Name = "gbxCompra";
            this.gbxCompra.Size = new System.Drawing.Size(350, 329);
            this.gbxCompra.TabIndex = 25;
            this.gbxCompra.TabStop = false;
            this.gbxCompra.Text = "Aquisição da Vantagem";
            // 
            // ckPsiquico
            // 
            this.ckPsiquico.AutoSize = true;
            this.ckPsiquico.Location = new System.Drawing.Point(18, 301);
            this.ckPsiquico.Name = "ckPsiquico";
            this.ckPsiquico.Size = new System.Drawing.Size(147, 17);
            this.ckPsiquico.TabIndex = 28;
            this.ckPsiquico.Text = "Teleporte psíquico [-10%]";
            this.ckPsiquico.UseVisualStyleBackColor = true;
            this.ckPsiquico.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // ckSemCarga
            // 
            this.ckSemCarga.AutoSize = true;
            this.ckSemCarga.Location = new System.Drawing.Point(18, 278);
            this.ckSemCarga.Name = "ckSemCarga";
            this.ckSemCarga.Size = new System.Drawing.Size(323, 17);
            this.ckSemCarga.TabIndex = 27;
            this.ckSemCarga.Text = "Impossível carregar algo, e sempre chega nu ao destino [-30%]";
            this.ckSemCarga.UseVisualStyleBackColor = true;
            this.ckSemCarga.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // ckHipersalto2
            // 
            this.ckHipersalto2.AutoSize = true;
            this.ckHipersalto2.Location = new System.Drawing.Point(18, 255);
            this.ckHipersalto2.Name = "ckHipersalto2";
            this.ckHipersalto2.Size = new System.Drawing.Size(320, 17);
            this.ckHipersalto2.TabIndex = 26;
            this.ckHipersalto2.Text = "Hipersalto: Capaz de viajar 1 ano/luz por dia (-17 na IQ) [-25%]";
            this.ckHipersalto2.UseVisualStyleBackColor = true;
            this.ckHipersalto2.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // ckHipersalto1
            // 
            this.ckHipersalto1.AutoSize = true;
            this.ckHipersalto1.Location = new System.Drawing.Point(18, 232);
            this.ckHipersalto1.Name = "ckHipersalto1";
            this.ckHipersalto1.Size = new System.Drawing.Size(322, 17);
            this.ckHipersalto1.TabIndex = 25;
            this.ckHipersalto1.Text = "Hipersalto: Viaja à velocidade da luz (280.0000 km/seg) [-50%]";
            this.ckHipersalto1.UseVisualStyleBackColor = true;
            this.ckHipersalto1.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // cbxLimiteDistancia
            // 
            this.cbxLimiteDistancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLimiteDistancia.FormattingEnabled = true;
            this.cbxLimiteDistancia.Items.AddRange(new object[] {
            "Até 10 metros [-50%]",
            "Até 20 metros [-45%]",
            "Até 100 metros [-40%]",
            "Até 500 metros [-35%]",
            "Até 3 km [-30%]",
            "Até 15 km [-25%]",
            "Até 150 km [-20%]",
            "Até 1.500 km [-15%]",
            "Até 15.000 km [-10%]",
            "Até 150.000 km [-5%]",
            "Sem limite de distância [0%]"});
            this.cbxLimiteDistancia.Location = new System.Drawing.Point(18, 147);
            this.cbxLimiteDistancia.Name = "cbxLimiteDistancia";
            this.cbxLimiteDistancia.Size = new System.Drawing.Size(199, 21);
            this.cbxLimiteDistancia.TabIndex = 24;
            this.cbxLimiteDistancia.SelectedIndexChanged += new System.EventHandler(this.cbxLimiteDistancia_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(156, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Capacidade Adicional de Carga";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(70, 351);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(28, 13);
            this.lblCusto.TabIndex = 23;
            this.lblCusto.Text = "100";
            // 
            // cbxCarga
            // 
            this.cbxCarga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCarga.FormattingEnabled = true;
            this.cbxCarga.Items.AddRange(new object[] {
            "Sem modificador de Carga [0%]",
            "Até Carga Leve [+10%]",
            "Até Carga Média [+20%]",
            "Até Carga Pesada [+30%]",
            "Até Carga Muito Pesada [+50%]"});
            this.cbxCarga.Location = new System.Drawing.Point(18, 43);
            this.cbxCarga.Name = "cbxCarga";
            this.cbxCarga.Size = new System.Drawing.Size(199, 21);
            this.cbxCarga.TabIndex = 0;
            this.cbxCarga.SelectedIndexChanged += new System.EventHandler(this.cbxCarga_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(27, 351);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Custo:";
            // 
            // lblCarga
            // 
            this.lblCarga.AutoSize = true;
            this.lblCarga.Location = new System.Drawing.Point(235, 46);
            this.lblCarga.Name = "lblCarga";
            this.lblCarga.Size = new System.Drawing.Size(13, 13);
            this.lblCarga.TabIndex = 2;
            this.lblCarga.Text = "0";
            // 
            // cbxConfiavel
            // 
            this.cbxConfiavel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxConfiavel.FormattingEnabled = true;
            this.cbxConfiavel.Items.AddRange(new object[] {
            "IQ [+0%]",
            "IQ+1 [+5%]",
            "IQ+2 [+10%]",
            "IQ+3 [+15%]",
            "IQ+4 [+20%]",
            "IQ+5 [+25%]",
            "IQ+6 [+30%]",
            "IQ+7 [+35%]",
            "IQ+8 [+40%]",
            "IQ+9 [+45%]",
            "IQ+10 [+50%]"});
            this.cbxConfiavel.Location = new System.Drawing.Point(18, 95);
            this.cbxConfiavel.Name = "cbxConfiavel";
            this.cbxConfiavel.Size = new System.Drawing.Size(199, 21);
            this.cbxConfiavel.TabIndex = 3;
            this.cbxConfiavel.SelectedIndexChanged += new System.EventHandler(this.cbxConfiavel_SelectedIndexChanged);
            // 
            // lblLimDistancia
            // 
            this.lblLimDistancia.AutoSize = true;
            this.lblLimDistancia.Location = new System.Drawing.Point(235, 150);
            this.lblLimDistancia.Name = "lblLimDistancia";
            this.lblLimDistancia.Size = new System.Drawing.Size(13, 13);
            this.lblLimDistancia.TabIndex = 10;
            this.lblLimDistancia.Text = "0";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(18, 79);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(51, 13);
            this.label11.TabIndex = 4;
            this.label11.Text = "Confiável";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(18, 131);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(96, 13);
            this.label12.TabIndex = 9;
            this.label12.Text = "Limite de Distância";
            // 
            // lblConfiavel
            // 
            this.lblConfiavel.AutoSize = true;
            this.lblConfiavel.Location = new System.Drawing.Point(235, 98);
            this.lblConfiavel.Name = "lblConfiavel";
            this.lblConfiavel.Size = new System.Drawing.Size(13, 13);
            this.lblConfiavel.TabIndex = 5;
            this.lblConfiavel.Text = "0";
            // 
            // ckCego
            // 
            this.ckCego.AutoSize = true;
            this.ckCego.Location = new System.Drawing.Point(18, 186);
            this.ckCego.Name = "ckCego";
            this.ckCego.Size = new System.Drawing.Size(86, 17);
            this.ckCego.TabIndex = 6;
            this.ckCego.Text = "Cego [+50%]";
            this.ckCego.UseVisualStyleBackColor = true;
            this.ckCego.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // ckSaltador
            // 
            this.ckSaltador.AutoSize = true;
            this.ckSaltador.Location = new System.Drawing.Point(18, 209);
            this.ckSaltador.Name = "ckSaltador";
            this.ckSaltador.Size = new System.Drawing.Size(226, 17);
            this.ckSaltador.TabIndex = 7;
            this.ckSaltador.Text = "Uma vantagem Saltador associada [+10%]";
            this.ckSaltador.UseVisualStyleBackColor = true;
            this.ckSaltador.CheckedChanged += new System.EventHandler(this.ckCego_CheckedChanged);
            // 
            // FormDobra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 385);
            this.Controls.Add(this.gbxCompra);
            this.Controls.Add(this.gbxRolagem);
            this.Controls.Add(this.lblMod);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormDobra";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Calculadora de Dobra";
            this.gbxRolagem.ResumeLayout(false);
            this.gbxRolagem.PerformLayout();
            this.gbxCompra.ResumeLayout(false);
            this.gbxCompra.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxDistancia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Label lblPreparo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxPreparo;
        private System.Windows.Forms.CheckBox ckVisao;
        private System.Windows.Forms.CheckBox ckVisitado;
        private System.Windows.Forms.Label lblPF;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxPF;
        private System.Windows.Forms.CheckBox ckNovaTentativa;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gbxRolagem;
        private System.Windows.Forms.CheckBox ckModCego;
        private System.Windows.Forms.GroupBox gbxCompra;
        private System.Windows.Forms.CheckBox ckPsiquico;
        private System.Windows.Forms.CheckBox ckSemCarga;
        private System.Windows.Forms.CheckBox ckHipersalto2;
        private System.Windows.Forms.CheckBox ckHipersalto1;
        private System.Windows.Forms.ComboBox cbxLimiteDistancia;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.ComboBox cbxCarga;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblCarga;
        private System.Windows.Forms.ComboBox cbxConfiavel;
        private System.Windows.Forms.Label lblLimDistancia;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblConfiavel;
        private System.Windows.Forms.CheckBox ckCego;
        private System.Windows.Forms.CheckBox ckSaltador;
    }
}
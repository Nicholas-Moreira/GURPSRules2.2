namespace GURPSRules
{
    partial class FormTelecineseMB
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
            this.nudNivel = new System.Windows.Forms.NumericUpDown();
            this.lblCustoBasico = new System.Windows.Forms.Label();
            this.gbAlcanceReduzido = new System.Windows.Forms.GroupBox();
            this.rbAlcanceReduzido30 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceReduzido20 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceReduzido10 = new System.Windows.Forms.RadioButton();
            this.rbSemAlcanceReduzido = new System.Windows.Forms.RadioButton();
            this.gbAlcanceAmpliado = new System.Windows.Forms.GroupBox();
            this.rbSemAlcanceAmpliado = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado60 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado50 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado40 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado30 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado20 = new System.Windows.Forms.RadioButton();
            this.rbAlcanceAmpliado10 = new System.Windows.Forms.RadioButton();
            this.lblTituloDistancia = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.gbLimitacoesEspeciais = new System.Windows.Forms.GroupBox();
            this.ckPsicocinetica = new System.Windows.Forms.CheckBox();
            this.ckManifestacaoVisivel = new System.Windows.Forms.CheckBox();
            this.ckMagnetica = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gbObjetos = new System.Windows.Forms.GroupBox();
            this.ckIndependente = new System.Windows.Forms.CheckBox();
            this.ckApenasAnimacao = new System.Windows.Forms.CheckBox();
            this.ckAnimacao = new System.Windows.Forms.CheckBox();
            this.gbAtracaoRepulsao = new System.Windows.Forms.GroupBox();
            this.ckSempreAtiva = new System.Windows.Forms.CheckBox();
            this.rbAtracaoRepulsao = new System.Windows.Forms.RadioButton();
            this.rbRepulsao = new System.Windows.Forms.RadioButton();
            this.rbAtracao = new System.Windows.Forms.RadioButton();
            this.groupBox14 = new System.Windows.Forms.GroupBox();
            this.ckEmanacao = new System.Windows.Forms.CheckBox();
            this.rbArea1 = new System.Windows.Forms.RadioButton();
            this.rbArea4 = new System.Windows.Forms.RadioButton();
            this.rbArea3 = new System.Windows.Forms.RadioButton();
            this.rbArea2 = new System.Windows.Forms.RadioButton();
            this.rbSemEfeito = new System.Windows.Forms.RadioButton();
            this.gbPoltergeist = new System.Windows.Forms.GroupBox();
            this.ckEfeitoPoltergeist = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            this.gbAlcanceReduzido.SuspendLayout();
            this.gbAlcanceAmpliado.SuspendLayout();
            this.gbLimitacoesEspeciais.SuspendLayout();
            this.gbObjetos.SuspendLayout();
            this.gbAtracaoRepulsao.SuspendLayout();
            this.groupBox14.SuspendLayout();
            this.gbPoltergeist.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(12, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nível";
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(51, 65);
            this.nudNivel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(41, 20);
            this.nudNivel.TabIndex = 1;
            this.nudNivel.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudNivel.ValueChanged += new System.EventHandler(this.nudNivel_ValueChanged);
            // 
            // lblCustoBasico
            // 
            this.lblCustoBasico.AutoSize = true;
            this.lblCustoBasico.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoBasico.Location = new System.Drawing.Point(98, 67);
            this.lblCustoBasico.Name = "lblCustoBasico";
            this.lblCustoBasico.Size = new System.Drawing.Size(25, 13);
            this.lblCustoBasico.TabIndex = 2;
            this.lblCustoBasico.Text = "[50]";
            // 
            // gbAlcanceReduzido
            // 
            this.gbAlcanceReduzido.Controls.Add(this.rbAlcanceReduzido30);
            this.gbAlcanceReduzido.Controls.Add(this.rbAlcanceReduzido20);
            this.gbAlcanceReduzido.Controls.Add(this.rbAlcanceReduzido10);
            this.gbAlcanceReduzido.Controls.Add(this.rbSemAlcanceReduzido);
            this.gbAlcanceReduzido.Location = new System.Drawing.Point(600, 12);
            this.gbAlcanceReduzido.Name = "gbAlcanceReduzido";
            this.gbAlcanceReduzido.Size = new System.Drawing.Size(168, 117);
            this.gbAlcanceReduzido.TabIndex = 51;
            this.gbAlcanceReduzido.TabStop = false;
            this.gbAlcanceReduzido.Text = "Alcance Reduzido";
            // 
            // rbAlcanceReduzido30
            // 
            this.rbAlcanceReduzido30.AutoSize = true;
            this.rbAlcanceReduzido30.Location = new System.Drawing.Point(6, 89);
            this.rbAlcanceReduzido30.Name = "rbAlcanceReduzido30";
            this.rbAlcanceReduzido30.Size = new System.Drawing.Size(113, 17);
            this.rbAlcanceReduzido30.TabIndex = 9;
            this.rbAlcanceReduzido30.TabStop = true;
            this.rbAlcanceReduzido30.Text = "Alcance/10 (-30%)";
            this.rbAlcanceReduzido30.UseVisualStyleBackColor = true;
            this.rbAlcanceReduzido30.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceReduzido20
            // 
            this.rbAlcanceReduzido20.AutoSize = true;
            this.rbAlcanceReduzido20.Location = new System.Drawing.Point(6, 66);
            this.rbAlcanceReduzido20.Name = "rbAlcanceReduzido20";
            this.rbAlcanceReduzido20.Size = new System.Drawing.Size(107, 17);
            this.rbAlcanceReduzido20.TabIndex = 8;
            this.rbAlcanceReduzido20.TabStop = true;
            this.rbAlcanceReduzido20.Text = "Alcance/5 (-20%)";
            this.rbAlcanceReduzido20.UseVisualStyleBackColor = true;
            this.rbAlcanceReduzido20.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceReduzido10
            // 
            this.rbAlcanceReduzido10.AutoSize = true;
            this.rbAlcanceReduzido10.Location = new System.Drawing.Point(6, 42);
            this.rbAlcanceReduzido10.Name = "rbAlcanceReduzido10";
            this.rbAlcanceReduzido10.Size = new System.Drawing.Size(107, 17);
            this.rbAlcanceReduzido10.TabIndex = 7;
            this.rbAlcanceReduzido10.TabStop = true;
            this.rbAlcanceReduzido10.Text = "Alcance/2 (-10%)";
            this.rbAlcanceReduzido10.UseVisualStyleBackColor = true;
            this.rbAlcanceReduzido10.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbSemAlcanceReduzido
            // 
            this.rbSemAlcanceReduzido.AutoSize = true;
            this.rbSemAlcanceReduzido.Checked = true;
            this.rbSemAlcanceReduzido.Location = new System.Drawing.Point(6, 19);
            this.rbSemAlcanceReduzido.Name = "rbSemAlcanceReduzido";
            this.rbSemAlcanceReduzido.Size = new System.Drawing.Size(153, 17);
            this.rbSemAlcanceReduzido.TabIndex = 6;
            this.rbSemAlcanceReduzido.TabStop = true;
            this.rbSemAlcanceReduzido.Text = "Sem alcance reduzido (0%)";
            this.rbSemAlcanceReduzido.UseVisualStyleBackColor = true;
            this.rbSemAlcanceReduzido.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // gbAlcanceAmpliado
            // 
            this.gbAlcanceAmpliado.Controls.Add(this.rbSemAlcanceAmpliado);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado60);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado50);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado40);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado30);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado20);
            this.gbAlcanceAmpliado.Controls.Add(this.rbAlcanceAmpliado10);
            this.gbAlcanceAmpliado.Location = new System.Drawing.Point(413, 12);
            this.gbAlcanceAmpliado.Name = "gbAlcanceAmpliado";
            this.gbAlcanceAmpliado.Size = new System.Drawing.Size(181, 117);
            this.gbAlcanceAmpliado.TabIndex = 50;
            this.gbAlcanceAmpliado.TabStop = false;
            this.gbAlcanceAmpliado.Text = "Alcance Ampliado";
            // 
            // rbSemAlcanceAmpliado
            // 
            this.rbSemAlcanceAmpliado.AutoSize = true;
            this.rbSemAlcanceAmpliado.Checked = true;
            this.rbSemAlcanceAmpliado.Location = new System.Drawing.Point(6, 19);
            this.rbSemAlcanceAmpliado.Name = "rbSemAlcanceAmpliado";
            this.rbSemAlcanceAmpliado.Size = new System.Drawing.Size(155, 17);
            this.rbSemAlcanceAmpliado.TabIndex = 6;
            this.rbSemAlcanceAmpliado.TabStop = true;
            this.rbSemAlcanceAmpliado.Text = "Sem alcance ampliado (0%)";
            this.rbSemAlcanceAmpliado.UseVisualStyleBackColor = true;
            this.rbSemAlcanceAmpliado.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado60
            // 
            this.rbAlcanceAmpliado60.AutoSize = true;
            this.rbAlcanceAmpliado60.Location = new System.Drawing.Point(89, 89);
            this.rbAlcanceAmpliado60.Name = "rbAlcanceAmpliado60";
            this.rbAlcanceAmpliado60.Size = new System.Drawing.Size(83, 17);
            this.rbAlcanceAmpliado60.TabIndex = 5;
            this.rbAlcanceAmpliado60.Text = "100x (+60%)";
            this.rbAlcanceAmpliado60.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado60.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado50
            // 
            this.rbAlcanceAmpliado50.AutoSize = true;
            this.rbAlcanceAmpliado50.Location = new System.Drawing.Point(89, 65);
            this.rbAlcanceAmpliado50.Name = "rbAlcanceAmpliado50";
            this.rbAlcanceAmpliado50.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado50.TabIndex = 4;
            this.rbAlcanceAmpliado50.Text = "50x (+50%)";
            this.rbAlcanceAmpliado50.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado50.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado40
            // 
            this.rbAlcanceAmpliado40.AutoSize = true;
            this.rbAlcanceAmpliado40.Location = new System.Drawing.Point(89, 42);
            this.rbAlcanceAmpliado40.Name = "rbAlcanceAmpliado40";
            this.rbAlcanceAmpliado40.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado40.TabIndex = 3;
            this.rbAlcanceAmpliado40.Text = "20x (+40%)";
            this.rbAlcanceAmpliado40.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado40.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado30
            // 
            this.rbAlcanceAmpliado30.AutoSize = true;
            this.rbAlcanceAmpliado30.Location = new System.Drawing.Point(6, 89);
            this.rbAlcanceAmpliado30.Name = "rbAlcanceAmpliado30";
            this.rbAlcanceAmpliado30.Size = new System.Drawing.Size(77, 17);
            this.rbAlcanceAmpliado30.TabIndex = 2;
            this.rbAlcanceAmpliado30.Text = "10x (+30%)";
            this.rbAlcanceAmpliado30.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado30.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado20
            // 
            this.rbAlcanceAmpliado20.AutoSize = true;
            this.rbAlcanceAmpliado20.Location = new System.Drawing.Point(6, 66);
            this.rbAlcanceAmpliado20.Name = "rbAlcanceAmpliado20";
            this.rbAlcanceAmpliado20.Size = new System.Drawing.Size(71, 17);
            this.rbAlcanceAmpliado20.TabIndex = 1;
            this.rbAlcanceAmpliado20.Text = "5x (+20%)";
            this.rbAlcanceAmpliado20.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado20.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAlcanceAmpliado10
            // 
            this.rbAlcanceAmpliado10.AutoSize = true;
            this.rbAlcanceAmpliado10.Location = new System.Drawing.Point(6, 42);
            this.rbAlcanceAmpliado10.Name = "rbAlcanceAmpliado10";
            this.rbAlcanceAmpliado10.Size = new System.Drawing.Size(71, 17);
            this.rbAlcanceAmpliado10.TabIndex = 0;
            this.rbAlcanceAmpliado10.Text = "2x (+10%)";
            this.rbAlcanceAmpliado10.UseVisualStyleBackColor = true;
            this.rbAlcanceAmpliado10.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // lblTituloDistancia
            // 
            this.lblTituloDistancia.AutoSize = true;
            this.lblTituloDistancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloDistancia.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblTituloDistancia.Location = new System.Drawing.Point(15, 341);
            this.lblTituloDistancia.Name = "lblTituloDistancia";
            this.lblTituloDistancia.Size = new System.Drawing.Size(181, 13);
            this.lblTituloDistancia.TabIndex = 49;
            this.lblTituloDistancia.Text = "Alcance máximo da Telecinese:  10 m";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(72, 319);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(21, 13);
            this.lblCusto.TabIndex = 48;
            this.lblCusto.Text = "50";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(15, 319);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(59, 13);
            this.lblInfo.TabIndex = 47;
            this.lblInfo.Text = "Custo final:";
            // 
            // gbLimitacoesEspeciais
            // 
            this.gbLimitacoesEspeciais.Controls.Add(this.ckPsicocinetica);
            this.gbLimitacoesEspeciais.Controls.Add(this.ckManifestacaoVisivel);
            this.gbLimitacoesEspeciais.Controls.Add(this.ckMagnetica);
            this.gbLimitacoesEspeciais.Location = new System.Drawing.Point(148, 12);
            this.gbLimitacoesEspeciais.Name = "gbLimitacoesEspeciais";
            this.gbLimitacoesEspeciais.Size = new System.Drawing.Size(259, 117);
            this.gbLimitacoesEspeciais.TabIndex = 52;
            this.gbLimitacoesEspeciais.TabStop = false;
            this.gbLimitacoesEspeciais.Text = "Limitações Especiais";
            // 
            // ckPsicocinetica
            // 
            this.ckPsicocinetica.AutoSize = true;
            this.ckPsicocinetica.Location = new System.Drawing.Point(6, 88);
            this.ckPsicocinetica.Name = "ckPsicocinetica";
            this.ckPsicocinetica.Size = new System.Drawing.Size(121, 17);
            this.ckPsicocinetica.TabIndex = 6;
            this.ckPsicocinetica.Text = "Psicocinética (-10%)";
            this.ckPsicocinetica.UseVisualStyleBackColor = true;
            this.ckPsicocinetica.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // ckManifestacaoVisivel
            // 
            this.ckManifestacaoVisivel.AutoSize = true;
            this.ckManifestacaoVisivel.Location = new System.Drawing.Point(6, 47);
            this.ckManifestacaoVisivel.Name = "ckManifestacaoVisivel";
            this.ckManifestacaoVisivel.Size = new System.Drawing.Size(246, 30);
            this.ckManifestacaoVisivel.TabIndex = 5;
            this.ckManifestacaoVisivel.Text = "Manifestação visível, como uma mão flutuante\nou um raio trator (-20%)";
            this.ckManifestacaoVisivel.UseVisualStyleBackColor = true;
            this.ckManifestacaoVisivel.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // ckMagnetica
            // 
            this.ckMagnetica.AutoSize = true;
            this.ckMagnetica.Location = new System.Drawing.Point(6, 20);
            this.ckMagnetica.Name = "ckMagnetica";
            this.ckMagnetica.Size = new System.Drawing.Size(108, 17);
            this.ckMagnetica.TabIndex = 4;
            this.ckMagnetica.Text = "Magnética (-50%)";
            this.ckMagnetica.UseVisualStyleBackColor = true;
            this.ckMagnetica.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(371, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 13);
            this.label2.TabIndex = 53;
            this.label2.Text = "Sugestões do GURPS Powers";
            // 
            // gbObjetos
            // 
            this.gbObjetos.Controls.Add(this.ckIndependente);
            this.gbObjetos.Controls.Add(this.ckApenasAnimacao);
            this.gbObjetos.Controls.Add(this.ckAnimacao);
            this.gbObjetos.Location = new System.Drawing.Point(12, 150);
            this.gbObjetos.Name = "gbObjetos";
            this.gbObjetos.Size = new System.Drawing.Size(238, 157);
            this.gbObjetos.TabIndex = 54;
            this.gbObjetos.TabStop = false;
            this.gbObjetos.Text = "Objetos Animados";
            // 
            // ckIndependente
            // 
            this.ckIndependente.AutoSize = true;
            this.ckIndependente.Location = new System.Drawing.Point(6, 66);
            this.ckIndependente.Name = "ckIndependente";
            this.ckIndependente.Size = new System.Drawing.Size(127, 17);
            this.ckIndependente.TabIndex = 9;
            this.ckIndependente.Text = "Independente (+70%)";
            this.ckIndependente.UseVisualStyleBackColor = true;
            this.ckIndependente.Visible = false;
            this.ckIndependente.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // ckApenasAnimacao
            // 
            this.ckApenasAnimacao.AutoSize = true;
            this.ckApenasAnimacao.Location = new System.Drawing.Point(6, 42);
            this.ckApenasAnimacao.Name = "ckApenasAnimacao";
            this.ckApenasAnimacao.Size = new System.Drawing.Size(208, 17);
            this.ckApenasAnimacao.TabIndex = 8;
            this.ckApenasAnimacao.Text = "Acesso: Apenas com Animação (-10%)";
            this.ckApenasAnimacao.UseVisualStyleBackColor = true;
            this.ckApenasAnimacao.Visible = false;
            this.ckApenasAnimacao.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // ckAnimacao
            // 
            this.ckAnimacao.AutoSize = true;
            this.ckAnimacao.Location = new System.Drawing.Point(6, 19);
            this.ckAnimacao.Name = "ckAnimacao";
            this.ckAnimacao.Size = new System.Drawing.Size(105, 17);
            this.ckAnimacao.TabIndex = 7;
            this.ckAnimacao.Text = "Animação (-30%)";
            this.ckAnimacao.UseVisualStyleBackColor = true;
            this.ckAnimacao.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // gbAtracaoRepulsao
            // 
            this.gbAtracaoRepulsao.Controls.Add(this.ckSempreAtiva);
            this.gbAtracaoRepulsao.Controls.Add(this.rbAtracaoRepulsao);
            this.gbAtracaoRepulsao.Controls.Add(this.rbRepulsao);
            this.gbAtracaoRepulsao.Controls.Add(this.rbAtracao);
            this.gbAtracaoRepulsao.Location = new System.Drawing.Point(482, 150);
            this.gbAtracaoRepulsao.Name = "gbAtracaoRepulsao";
            this.gbAtracaoRepulsao.Size = new System.Drawing.Size(286, 107);
            this.gbAtracaoRepulsao.TabIndex = 55;
            this.gbAtracaoRepulsao.TabStop = false;
            this.gbAtracaoRepulsao.Text = "Campo de Atração/Repulsão";
            this.gbAtracaoRepulsao.Visible = false;
            // 
            // ckSempreAtiva
            // 
            this.ckSempreAtiva.AutoSize = true;
            this.ckSempreAtiva.Location = new System.Drawing.Point(6, 84);
            this.ckSempreAtiva.Name = "ckSempreAtiva";
            this.ckSempreAtiva.Size = new System.Drawing.Size(121, 17);
            this.ckSempreAtiva.TabIndex = 60;
            this.ckSempreAtiva.Text = "Sempre Ativa (-20%)";
            this.ckSempreAtiva.UseVisualStyleBackColor = true;
            this.ckSempreAtiva.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAtracaoRepulsao
            // 
            this.rbAtracaoRepulsao.AutoSize = true;
            this.rbAtracaoRepulsao.Location = new System.Drawing.Point(6, 61);
            this.rbAtracaoRepulsao.Name = "rbAtracaoRepulsao";
            this.rbAtracaoRepulsao.Size = new System.Drawing.Size(151, 17);
            this.rbAtracaoRepulsao.TabIndex = 59;
            this.rbAtracaoRepulsao.TabStop = true;
            this.rbAtracaoRepulsao.Text = "Atração e Repulsão (-30%)";
            this.rbAtracaoRepulsao.UseVisualStyleBackColor = true;
            this.rbAtracaoRepulsao.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbRepulsao
            // 
            this.rbRepulsao.AutoSize = true;
            this.rbRepulsao.Location = new System.Drawing.Point(6, 40);
            this.rbRepulsao.Name = "rbRepulsao";
            this.rbRepulsao.Size = new System.Drawing.Size(102, 17);
            this.rbRepulsao.TabIndex = 58;
            this.rbRepulsao.TabStop = true;
            this.rbRepulsao.Text = "Repulsão (-60%)";
            this.rbRepulsao.UseVisualStyleBackColor = true;
            this.rbRepulsao.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbAtracao
            // 
            this.rbAtracao.AutoSize = true;
            this.rbAtracao.Location = new System.Drawing.Point(6, 19);
            this.rbAtracao.Name = "rbAtracao";
            this.rbAtracao.Size = new System.Drawing.Size(94, 17);
            this.rbAtracao.TabIndex = 57;
            this.rbAtracao.TabStop = true;
            this.rbAtracao.Text = "Atração (-60%)";
            this.rbAtracao.UseVisualStyleBackColor = true;
            this.rbAtracao.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // groupBox14
            // 
            this.groupBox14.Controls.Add(this.ckEmanacao);
            this.groupBox14.Controls.Add(this.rbArea1);
            this.groupBox14.Controls.Add(this.rbArea4);
            this.groupBox14.Controls.Add(this.rbArea3);
            this.groupBox14.Controls.Add(this.rbArea2);
            this.groupBox14.Controls.Add(this.rbSemEfeito);
            this.groupBox14.Location = new System.Drawing.Point(256, 150);
            this.groupBox14.Name = "groupBox14";
            this.groupBox14.Size = new System.Drawing.Size(220, 157);
            this.groupBox14.TabIndex = 56;
            this.groupBox14.TabStop = false;
            this.groupBox14.Text = "Efeito de Área";
            // 
            // ckEmanacao
            // 
            this.ckEmanacao.AutoSize = true;
            this.ckEmanacao.Enabled = false;
            this.ckEmanacao.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.ckEmanacao.Location = new System.Drawing.Point(6, 126);
            this.ckEmanacao.Name = "ckEmanacao";
            this.ckEmanacao.Size = new System.Drawing.Size(109, 17);
            this.ckEmanacao.TabIndex = 50;
            this.ckEmanacao.Text = "Emanação (-20%)";
            this.ckEmanacao.UseVisualStyleBackColor = true;
            // 
            // rbArea1
            // 
            this.rbArea1.AutoSize = true;
            this.rbArea1.Location = new System.Drawing.Point(6, 40);
            this.rbArea1.Name = "rbArea1";
            this.rbArea1.Size = new System.Drawing.Size(117, 17);
            this.rbArea1.TabIndex = 4;
            this.rbArea1.Text = "Raio de 2 m (+50%)";
            this.rbArea1.UseVisualStyleBackColor = true;
            this.rbArea1.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbArea4
            // 
            this.rbArea4.AutoSize = true;
            this.rbArea4.Location = new System.Drawing.Point(6, 103);
            this.rbArea4.Name = "rbArea4";
            this.rbArea4.Size = new System.Drawing.Size(129, 17);
            this.rbArea4.TabIndex = 3;
            this.rbArea4.Text = "Raio de 16 m (+200%)";
            this.rbArea4.UseVisualStyleBackColor = true;
            this.rbArea4.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbArea3
            // 
            this.rbArea3.AutoSize = true;
            this.rbArea3.Location = new System.Drawing.Point(6, 82);
            this.rbArea3.Name = "rbArea3";
            this.rbArea3.Size = new System.Drawing.Size(123, 17);
            this.rbArea3.TabIndex = 2;
            this.rbArea3.Text = "Raio de 8 m (+150%)";
            this.rbArea3.UseVisualStyleBackColor = true;
            this.rbArea3.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbArea2
            // 
            this.rbArea2.AutoSize = true;
            this.rbArea2.Location = new System.Drawing.Point(6, 61);
            this.rbArea2.Name = "rbArea2";
            this.rbArea2.Size = new System.Drawing.Size(123, 17);
            this.rbArea2.TabIndex = 1;
            this.rbArea2.Text = "Raio de 4 m (+100%)";
            this.rbArea2.UseVisualStyleBackColor = true;
            this.rbArea2.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // rbSemEfeito
            // 
            this.rbSemEfeito.AutoSize = true;
            this.rbSemEfeito.Checked = true;
            this.rbSemEfeito.Location = new System.Drawing.Point(6, 19);
            this.rbSemEfeito.Name = "rbSemEfeito";
            this.rbSemEfeito.Size = new System.Drawing.Size(145, 17);
            this.rbSemEfeito.TabIndex = 0;
            this.rbSemEfeito.TabStop = true;
            this.rbSemEfeito.Text = "Sem Efeito de Área (+0%)";
            this.rbSemEfeito.UseVisualStyleBackColor = true;
            this.rbSemEfeito.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // gbPoltergeist
            // 
            this.gbPoltergeist.Controls.Add(this.ckEfeitoPoltergeist);
            this.gbPoltergeist.Location = new System.Drawing.Point(482, 259);
            this.gbPoltergeist.Name = "gbPoltergeist";
            this.gbPoltergeist.Size = new System.Drawing.Size(286, 48);
            this.gbPoltergeist.TabIndex = 61;
            this.gbPoltergeist.TabStop = false;
            this.gbPoltergeist.Text = "Efeito Poltergeist";
            this.gbPoltergeist.Visible = false;
            // 
            // ckEfeitoPoltergeist
            // 
            this.ckEfeitoPoltergeist.AutoSize = true;
            this.ckEfeitoPoltergeist.Location = new System.Drawing.Point(7, 20);
            this.ckEfeitoPoltergeist.Name = "ckEfeitoPoltergeist";
            this.ckEfeitoPoltergeist.Size = new System.Drawing.Size(231, 17);
            this.ckEfeitoPoltergeist.TabIndex = 60;
            this.ckEfeitoPoltergeist.Text = "Apenas Inconsciente + Incontrolável (-50%)";
            this.ckEfeitoPoltergeist.UseVisualStyleBackColor = true;
            this.ckEfeitoPoltergeist.CheckedChanged += new System.EventHandler(this.ckMagnetica_CheckedChanged);
            // 
            // FormTelecineseMB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 371);
            this.Controls.Add(this.gbPoltergeist);
            this.Controls.Add(this.gbAtracaoRepulsao);
            this.Controls.Add(this.gbObjetos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gbLimitacoesEspeciais);
            this.Controls.Add(this.groupBox14);
            this.Controls.Add(this.gbAlcanceReduzido);
            this.Controls.Add(this.gbAlcanceAmpliado);
            this.Controls.Add(this.lblTituloDistancia);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblCustoBasico);
            this.Controls.Add(this.nudNivel);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTelecineseMB";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Telecinese (Módulo Básico)";
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            this.gbAlcanceReduzido.ResumeLayout(false);
            this.gbAlcanceReduzido.PerformLayout();
            this.gbAlcanceAmpliado.ResumeLayout(false);
            this.gbAlcanceAmpliado.PerformLayout();
            this.gbLimitacoesEspeciais.ResumeLayout(false);
            this.gbLimitacoesEspeciais.PerformLayout();
            this.gbObjetos.ResumeLayout(false);
            this.gbObjetos.PerformLayout();
            this.gbAtracaoRepulsao.ResumeLayout(false);
            this.gbAtracaoRepulsao.PerformLayout();
            this.groupBox14.ResumeLayout(false);
            this.groupBox14.PerformLayout();
            this.gbPoltergeist.ResumeLayout(false);
            this.gbPoltergeist.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.Label lblCustoBasico;
        private System.Windows.Forms.GroupBox gbAlcanceReduzido;
        private System.Windows.Forms.RadioButton rbAlcanceReduzido30;
        private System.Windows.Forms.RadioButton rbAlcanceReduzido20;
        private System.Windows.Forms.RadioButton rbAlcanceReduzido10;
        private System.Windows.Forms.RadioButton rbSemAlcanceReduzido;
        private System.Windows.Forms.GroupBox gbAlcanceAmpliado;
        private System.Windows.Forms.RadioButton rbSemAlcanceAmpliado;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado60;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado50;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado40;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado30;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado20;
        private System.Windows.Forms.RadioButton rbAlcanceAmpliado10;
        private System.Windows.Forms.Label lblTituloDistancia;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.GroupBox gbLimitacoesEspeciais;
        private System.Windows.Forms.CheckBox ckPsicocinetica;
        private System.Windows.Forms.CheckBox ckManifestacaoVisivel;
        private System.Windows.Forms.CheckBox ckMagnetica;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbObjetos;
        private System.Windows.Forms.CheckBox ckIndependente;
        private System.Windows.Forms.CheckBox ckApenasAnimacao;
        private System.Windows.Forms.CheckBox ckAnimacao;
        private System.Windows.Forms.GroupBox gbAtracaoRepulsao;
        private System.Windows.Forms.GroupBox groupBox14;
        private System.Windows.Forms.CheckBox ckEmanacao;
        private System.Windows.Forms.RadioButton rbArea1;
        private System.Windows.Forms.RadioButton rbArea4;
        private System.Windows.Forms.RadioButton rbArea3;
        private System.Windows.Forms.RadioButton rbArea2;
        private System.Windows.Forms.RadioButton rbSemEfeito;
        private System.Windows.Forms.CheckBox ckSempreAtiva;
        private System.Windows.Forms.RadioButton rbAtracaoRepulsao;
        private System.Windows.Forms.RadioButton rbRepulsao;
        private System.Windows.Forms.RadioButton rbAtracao;
        private System.Windows.Forms.GroupBox gbPoltergeist;
        private System.Windows.Forms.CheckBox ckEfeitoPoltergeist;
    }
}
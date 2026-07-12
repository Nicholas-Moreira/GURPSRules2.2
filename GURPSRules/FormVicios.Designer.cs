namespace GURPSRules
{
    partial class FormVicios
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
            this.cbxCusto = new System.Windows.Forms.ComboBox();
            this.cbxEfeitos = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxLegalidade = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudRecursos = new System.Windows.Forms.NumericUpDown();
            this.lblLegalidade = new System.Windows.Forms.Label();
            this.lblEfeitos = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.ckAlucinogena = new System.Windows.Forms.CheckBox();
            this.lblExplicacaoCusto = new System.Windows.Forms.Label();
            this.lblCustoFinal = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblEquivalencia = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecursos)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Custo (dia)";
            // 
            // cbxCusto
            // 
            this.cbxCusto.FormattingEnabled = true;
            this.cbxCusto.Items.AddRange(new object[] {
            "Barato (até 0,1% da média dos recursos iniciais) [-5]",
            "Caro (até 0,5% da média dos recursos iniciais) [-10]",
            "Muito caro (mais que 0,5% da média dos recursos iniciais) [-20]",
            "Atividade maníaca sem custo, na qual possa sucumbir em qualquer lugar [-5]",
            "Atividade maníaca sem custo, na qual precise de um foco muito específico [-10]"});
            this.cbxCusto.Location = new System.Drawing.Point(75, 41);
            this.cbxCusto.Name = "cbxCusto";
            this.cbxCusto.Size = new System.Drawing.Size(482, 21);
            this.cbxCusto.TabIndex = 1;
            // 
            // cbxEfeitos
            // 
            this.cbxEfeitos.FormattingEnabled = true;
            this.cbxEfeitos.Items.AddRange(new object[] {
            "Leve (Falhar na detox provoca ansiedade, não enfermidade; ex. cafeína, tabagismo " +
                "leve) [0]",
            "Altamente viciante (-5 no teste de desintoxicação) [-5]",
            "Totalmente viciante (-10 no teste de desintoxicação) [-10]"});
            this.cbxEfeitos.Location = new System.Drawing.Point(75, 105);
            this.cbxEfeitos.Name = "cbxEfeitos";
            this.cbxEfeitos.Size = new System.Drawing.Size(482, 21);
            this.cbxEfeitos.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Efeitos";
            // 
            // cbxLegalidade
            // 
            this.cbxLegalidade.FormattingEnabled = true;
            this.cbxLegalidade.Items.AddRange(new object[] {
            "Ilegal [0]",
            "Legal [+5]"});
            this.cbxLegalidade.Location = new System.Drawing.Point(75, 132);
            this.cbxLegalidade.Name = "cbxLegalidade";
            this.cbxLegalidade.Size = new System.Drawing.Size(482, 21);
            this.cbxLegalidade.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Legalidade";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Recursos Iniciais do Personagem";
            // 
            // nudRecursos
            // 
            this.nudRecursos.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudRecursos.Location = new System.Drawing.Point(182, 12);
            this.nudRecursos.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudRecursos.Name = "nudRecursos";
            this.nudRecursos.Size = new System.Drawing.Size(70, 20);
            this.nudRecursos.TabIndex = 7;
            this.nudRecursos.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblLegalidade
            // 
            this.lblLegalidade.AutoSize = true;
            this.lblLegalidade.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblLegalidade.Location = new System.Drawing.Point(563, 135);
            this.lblLegalidade.Name = "lblLegalidade";
            this.lblLegalidade.Size = new System.Drawing.Size(13, 13);
            this.lblLegalidade.TabIndex = 10;
            this.lblLegalidade.Text = "0";
            // 
            // lblEfeitos
            // 
            this.lblEfeitos.AutoSize = true;
            this.lblEfeitos.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblEfeitos.Location = new System.Drawing.Point(563, 108);
            this.lblEfeitos.Name = "lblEfeitos";
            this.lblEfeitos.Size = new System.Drawing.Size(13, 13);
            this.lblEfeitos.TabIndex = 9;
            this.lblEfeitos.Text = "0";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCusto.Location = new System.Drawing.Point(563, 44);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(13, 13);
            this.lblCusto.TabIndex = 8;
            this.lblCusto.Text = "0";
            // 
            // ckAlucinogena
            // 
            this.ckAlucinogena.AutoSize = true;
            this.ckAlucinogena.Location = new System.Drawing.Point(15, 174);
            this.ckAlucinogena.Name = "ckAlucinogena";
            this.ckAlucinogena.Size = new System.Drawing.Size(191, 17);
            this.ckAlucinogena.TabIndex = 11;
            this.ckAlucinogena.Text = "Incapacitante ou alucinógena [-10]";
            this.ckAlucinogena.UseVisualStyleBackColor = true;
            // 
            // lblExplicacaoCusto
            // 
            this.lblExplicacaoCusto.AutoSize = true;
            this.lblExplicacaoCusto.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblExplicacaoCusto.Location = new System.Drawing.Point(74, 65);
            this.lblExplicacaoCusto.Name = "lblExplicacaoCusto";
            this.lblExplicacaoCusto.Size = new System.Drawing.Size(13, 13);
            this.lblExplicacaoCusto.TabIndex = 12;
            this.lblExplicacaoCusto.Text = "0";
            // 
            // lblCustoFinal
            // 
            this.lblCustoFinal.AutoSize = true;
            this.lblCustoFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoFinal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCustoFinal.Location = new System.Drawing.Point(65, 236);
            this.lblCustoFinal.Name = "lblCustoFinal";
            this.lblCustoFinal.Size = new System.Drawing.Size(14, 13);
            this.lblCustoFinal.TabIndex = 13;
            this.lblCustoFinal.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblExplicacaoCusto);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ckAlucinogena);
            this.panel1.Controls.Add(this.cbxCusto);
            this.panel1.Controls.Add(this.lblLegalidade);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblEfeitos);
            this.panel1.Controls.Add(this.cbxEfeitos);
            this.panel1.Controls.Add(this.lblCusto);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudRecursos);
            this.panel1.Controls.Add(this.cbxLegalidade);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(602, 205);
            this.panel1.TabIndex = 14;
            // 
            // lblEquivalencia
            // 
            this.lblEquivalencia.AutoSize = true;
            this.lblEquivalencia.Location = new System.Drawing.Point(111, 236);
            this.lblEquivalencia.Name = "lblEquivalencia";
            this.lblEquivalencia.Size = new System.Drawing.Size(0, 13);
            this.lblEquivalencia.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 236);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Custo";
            // 
            // FormVicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(625, 269);
            this.Controls.Add(this.lblEquivalencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblCustoFinal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimizeBox = false;
            this.Name = "FormVicios";
            this.ShowIcon = false;
            this.Text = "Calculadora de Vícios";
            ((System.ComponentModel.ISupportInitialize)(this.nudRecursos)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxCusto;
        private System.Windows.Forms.ComboBox cbxEfeitos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxLegalidade;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudRecursos;
        private System.Windows.Forms.Label lblLegalidade;
        private System.Windows.Forms.Label lblEfeitos;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.CheckBox ckAlucinogena;
        private System.Windows.Forms.Label lblExplicacaoCusto;
        private System.Windows.Forms.Label lblCustoFinal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblEquivalencia;
        private System.Windows.Forms.Label label5;
    }
}
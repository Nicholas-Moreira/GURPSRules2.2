namespace GURPSRules
{
    partial class FormFogoContinuo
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
            this.nudRco = new System.Windows.Forms.NumericUpDown();
            this.nudCdt = new System.Windows.Forms.NumericUpDown();
            this.gbArma = new System.Windows.Forms.GroupBox();
            this.lblExplicacaoCdt = new System.Windows.Forms.Label();
            this.gbAtaque = new System.Windows.Forms.GroupBox();
            this.lblDescAlvos = new System.Windows.Forms.Label();
            this.ckAlvoImovel = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRecuos = new System.Windows.Forms.Label();
            this.lblPerdas = new System.Windows.Forms.Label();
            this.nudAlvos = new System.Windows.Forms.NumericUpDown();
            this.lblBonus = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudDisparos = new System.Windows.Forms.NumericUpDown();
            this.pnDistancias = new System.Windows.Forms.Panel();
            this.lblPerdidos = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nudDistancias = new System.Windows.Forms.NumericUpDown();
            this.gbRequisitos = new System.Windows.Forms.GroupBox();
            this.ckTripe = new System.Windows.Forms.CheckBox();
            this.lblExecucao = new System.Windows.Forms.RichTextBox();
            this.gbArmas = new System.Windows.Forms.GroupBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblExpRetencao = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudRco)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCdt)).BeginInit();
            this.gbArma.SuspendLayout();
            this.gbAtaque.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlvos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDisparos)).BeginInit();
            this.pnDistancias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancias)).BeginInit();
            this.gbRequisitos.SuspendLayout();
            this.gbArmas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "CdT";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Rco";
            // 
            // nudRco
            // 
            this.nudRco.Location = new System.Drawing.Point(105, 49);
            this.nudRco.Name = "nudRco";
            this.nudRco.Size = new System.Drawing.Size(36, 20);
            this.nudRco.TabIndex = 3;
            this.nudRco.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudRco.ValueChanged += new System.EventHandler(this.nudRolagem_ValueChanged);
            // 
            // nudCdt
            // 
            this.nudCdt.Location = new System.Drawing.Point(105, 23);
            this.nudCdt.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudCdt.Name = "nudCdt";
            this.nudCdt.Size = new System.Drawing.Size(36, 20);
            this.nudCdt.TabIndex = 4;
            this.nudCdt.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudCdt.ValueChanged += new System.EventHandler(this.nudCdt_ValueChanged);
            // 
            // gbArma
            // 
            this.gbArma.Controls.Add(this.lblExplicacaoCdt);
            this.gbArma.Controls.Add(this.label1);
            this.gbArma.Controls.Add(this.label2);
            this.gbArma.Controls.Add(this.nudRco);
            this.gbArma.Controls.Add(this.lblBonus);
            this.gbArma.Controls.Add(this.nudCdt);
            this.gbArma.Controls.Add(this.label4);
            this.gbArma.Controls.Add(this.nudDisparos);
            this.gbArma.Location = new System.Drawing.Point(7, 156);
            this.gbArma.Name = "gbArma";
            this.gbArma.Size = new System.Drawing.Size(1039, 108);
            this.gbArma.TabIndex = 7;
            this.gbArma.TabStop = false;
            this.gbArma.Text = "Informações da Arma";
            // 
            // lblExplicacaoCdt
            // 
            this.lblExplicacaoCdt.AutoSize = true;
            this.lblExplicacaoCdt.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblExplicacaoCdt.Location = new System.Drawing.Point(147, 25);
            this.lblExplicacaoCdt.Name = "lblExplicacaoCdt";
            this.lblExplicacaoCdt.Size = new System.Drawing.Size(196, 13);
            this.lblExplicacaoCdt.TabIndex = 7;
            this.lblExplicacaoCdt.Text = "Permite atingir apenas um alvo por turno";
            // 
            // gbAtaque
            // 
            this.gbAtaque.Controls.Add(this.lblDescAlvos);
            this.gbAtaque.Controls.Add(this.ckAlvoImovel);
            this.gbAtaque.Controls.Add(this.panel1);
            this.gbAtaque.Controls.Add(this.nudAlvos);
            this.gbAtaque.Controls.Add(this.pnDistancias);
            this.gbAtaque.Location = new System.Drawing.Point(7, 270);
            this.gbAtaque.Name = "gbAtaque";
            this.gbAtaque.Size = new System.Drawing.Size(521, 142);
            this.gbAtaque.TabIndex = 8;
            this.gbAtaque.TabStop = false;
            this.gbAtaque.Text = "Ataque por Fogo Contínuo";
            // 
            // lblDescAlvos
            // 
            this.lblDescAlvos.AutoSize = true;
            this.lblDescAlvos.Location = new System.Drawing.Point(317, 21);
            this.lblDescAlvos.Name = "lblDescAlvos";
            this.lblDescAlvos.Size = new System.Drawing.Size(150, 13);
            this.lblDescAlvos.TabIndex = 7;
            this.lblDescAlvos.Text = "Informe a quantidade de alvos";
            // 
            // ckAlvoImovel
            // 
            this.ckAlvoImovel.AutoSize = true;
            this.ckAlvoImovel.Location = new System.Drawing.Point(14, 20);
            this.ckAlvoImovel.Name = "ckAlvoImovel";
            this.ckAlvoImovel.Size = new System.Drawing.Size(244, 17);
            this.ckAlvoImovel.TabIndex = 11;
            this.ckAlvoImovel.Text = "Alvo imóvel e sem redutor por distância ou MT";
            this.ckAlvoImovel.UseVisualStyleBackColor = true;
            this.ckAlvoImovel.CheckedChanged += new System.EventHandler(this.nudDistancias_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblRecuos);
            this.panel1.Controls.Add(this.lblPerdas);
            this.panel1.Location = new System.Drawing.Point(12, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 55);
            this.panel1.TabIndex = 12;
            // 
            // lblRecuos
            // 
            this.lblRecuos.AutoSize = true;
            this.lblRecuos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecuos.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRecuos.Location = new System.Drawing.Point(3, 32);
            this.lblRecuos.Name = "lblRecuos";
            this.lblRecuos.Size = new System.Drawing.Size(44, 13);
            this.lblRecuos.TabIndex = 10;
            this.lblRecuos.Text = "Recuos";
            // 
            // lblPerdas
            // 
            this.lblPerdas.AutoSize = true;
            this.lblPerdas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerdas.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPerdas.Location = new System.Drawing.Point(3, 8);
            this.lblPerdas.Name = "lblPerdas";
            this.lblPerdas.Size = new System.Drawing.Size(40, 13);
            this.lblPerdas.TabIndex = 9;
            this.lblPerdas.Text = "Perdas";
            // 
            // nudAlvos
            // 
            this.nudAlvos.Location = new System.Drawing.Point(470, 19);
            this.nudAlvos.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAlvos.Name = "nudAlvos";
            this.nudAlvos.Size = new System.Drawing.Size(36, 20);
            this.nudAlvos.TabIndex = 8;
            this.nudAlvos.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudAlvos.ValueChanged += new System.EventHandler(this.nudTirosAtaque_ValueChanged);
            // 
            // lblBonus
            // 
            this.lblBonus.AutoSize = true;
            this.lblBonus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBonus.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblBonus.Location = new System.Drawing.Point(147, 77);
            this.lblBonus.Name = "lblBonus";
            this.lblBonus.Size = new System.Drawing.Size(120, 13);
            this.lblBonus.TabIndex = 6;
            this.lblBonus.Text = "+0 na jogada de ataque";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Disparos no turno";
            // 
            // nudDisparos
            // 
            this.nudDisparos.Location = new System.Drawing.Point(105, 75);
            this.nudDisparos.Name = "nudDisparos";
            this.nudDisparos.Size = new System.Drawing.Size(36, 20);
            this.nudDisparos.TabIndex = 4;
            this.nudDisparos.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nudDisparos.ValueChanged += new System.EventHandler(this.nudTirosAtaque_ValueChanged);
            // 
            // pnDistancias
            // 
            this.pnDistancias.Controls.Add(this.lblPerdidos);
            this.pnDistancias.Controls.Add(this.label5);
            this.pnDistancias.Controls.Add(this.nudDistancias);
            this.pnDistancias.Location = new System.Drawing.Point(5, 43);
            this.pnDistancias.Name = "pnDistancias";
            this.pnDistancias.Size = new System.Drawing.Size(508, 33);
            this.pnDistancias.TabIndex = 12;
            // 
            // lblPerdidos
            // 
            this.lblPerdidos.AutoSize = true;
            this.lblPerdidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerdidos.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPerdidos.Location = new System.Drawing.Point(328, 9);
            this.lblPerdidos.Name = "lblPerdidos";
            this.lblPerdidos.Size = new System.Drawing.Size(78, 13);
            this.lblPerdidos.TabIndex = 13;
            this.lblPerdidos.Text = "Serão perdidos";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(272, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Informe a soma das distâncias entre os alvos (em hexes)";
            // 
            // nudDistancias
            // 
            this.nudDistancias.Location = new System.Drawing.Point(286, 7);
            this.nudDistancias.Name = "nudDistancias";
            this.nudDistancias.Size = new System.Drawing.Size(36, 20);
            this.nudDistancias.TabIndex = 11;
            this.nudDistancias.ValueChanged += new System.EventHandler(this.nudDistancias_ValueChanged);
            // 
            // gbRequisitos
            // 
            this.gbRequisitos.Controls.Add(this.lblExpRetencao);
            this.gbRequisitos.Controls.Add(this.lblExecucao);
            this.gbRequisitos.Controls.Add(this.ckTripe);
            this.gbRequisitos.Location = new System.Drawing.Point(534, 270);
            this.gbRequisitos.Name = "gbRequisitos";
            this.gbRequisitos.Size = new System.Drawing.Size(512, 142);
            this.gbRequisitos.TabIndex = 10;
            this.gbRequisitos.TabStop = false;
            this.gbRequisitos.Text = "Ataque por Fogo de Retenção";
            // 
            // ckTripe
            // 
            this.ckTripe.AutoSize = true;
            this.ckTripe.Location = new System.Drawing.Point(9, 51);
            this.ckTripe.Name = "ckTripe";
            this.ckTripe.Size = new System.Drawing.Size(223, 17);
            this.ckTripe.TabIndex = 2;
            this.ckTripe.Text = "Arma montada em tripé ou sobre veículo?";
            this.ckTripe.UseVisualStyleBackColor = true;
            this.ckTripe.CheckedChanged += new System.EventHandler(this.nudCdt_ValueChanged);
            // 
            // lblExecucao
            // 
            this.lblExecucao.BackColor = System.Drawing.SystemColors.Control;
            this.lblExecucao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExecucao.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExecucao.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblExecucao.Location = new System.Drawing.Point(9, 76);
            this.lblExecucao.Name = "lblExecucao";
            this.lblExecucao.Size = new System.Drawing.Size(485, 55);
            this.lblExecucao.TabIndex = 11;
            this.lblExecucao.Text = "";
            // 
            // gbArmas
            // 
            this.gbArmas.Controls.Add(this.dgv);
            this.gbArmas.Location = new System.Drawing.Point(7, 3);
            this.gbArmas.Name = "gbArmas";
            this.gbArmas.Size = new System.Drawing.Size(1039, 147);
            this.gbArmas.TabIndex = 87;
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
            this.dgv.Size = new System.Drawing.Size(1013, 115);
            this.dgv.TabIndex = 77;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // lblExpRetencao
            // 
            this.lblExpRetencao.AutoSize = true;
            this.lblExpRetencao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpRetencao.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblExpRetencao.Location = new System.Drawing.Point(6, 20);
            this.lblExpRetencao.Name = "lblExpRetencao";
            this.lblExpRetencao.Size = new System.Drawing.Size(185, 13);
            this.lblExpRetencao.TabIndex = 12;
            this.lblExpRetencao.Text = "Explicacoes sobre Fogo de Retencao";
            // 
            // FormFogoContinuo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 424);
            this.Controls.Add(this.gbArmas);
            this.Controls.Add(this.gbRequisitos);
            this.Controls.Add(this.gbAtaque);
            this.Controls.Add(this.gbArma);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormFogoContinuo";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Fogo Contínuo ou de Retenção";
            ((System.ComponentModel.ISupportInitialize)(this.nudRco)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCdt)).EndInit();
            this.gbArma.ResumeLayout(false);
            this.gbArma.PerformLayout();
            this.gbAtaque.ResumeLayout(false);
            this.gbAtaque.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlvos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDisparos)).EndInit();
            this.pnDistancias.ResumeLayout(false);
            this.pnDistancias.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancias)).EndInit();
            this.gbRequisitos.ResumeLayout(false);
            this.gbRequisitos.PerformLayout();
            this.gbArmas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudRco;
        private System.Windows.Forms.NumericUpDown nudCdt;
        private System.Windows.Forms.GroupBox gbArma;
        private System.Windows.Forms.GroupBox gbAtaque;
        private System.Windows.Forms.Label lblBonus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDisparos;
        private System.Windows.Forms.Label lblExplicacaoCdt;
        private System.Windows.Forms.Label lblPerdas;
        private System.Windows.Forms.Label lblDescAlvos;
        private System.Windows.Forms.NumericUpDown nudAlvos;
        private System.Windows.Forms.Panel pnDistancias;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudDistancias;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblRecuos;
        private System.Windows.Forms.CheckBox ckAlvoImovel;
        private System.Windows.Forms.Label lblPerdidos;
        private System.Windows.Forms.GroupBox gbRequisitos;
        private System.Windows.Forms.CheckBox ckTripe;
        private System.Windows.Forms.RichTextBox lblExecucao;
        private System.Windows.Forms.GroupBox gbArmas;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblExpRetencao;
    }
}
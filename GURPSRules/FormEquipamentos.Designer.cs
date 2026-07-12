namespace GURPSRules
{
    partial class FormEquipamentos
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
            this.cbTipoEquipamento = new System.Windows.Forms.ComboBox();
            this.pn1 = new System.Windows.Forms.Panel();
            this.rbPericiaOutra = new System.Windows.Forms.RadioButton();
            this.rbPericiaTecnologica = new System.Windows.Forms.RadioButton();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.rbMuito = new System.Windows.Forms.RadioButton();
            this.rbPouco = new System.Windows.Forms.RadioButton();
            this.rbRazoavel = new System.Windows.Forms.RadioButton();
            this.lblModEquip = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudItem = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblObs = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbEquipamentoBasico = new System.Windows.Forms.GroupBox();
            this.pn1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudItem)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbEquipamentoBasico.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbTipoEquipamento
            // 
            this.cbTipoEquipamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipoEquipamento.FormattingEnabled = true;
            this.cbTipoEquipamento.Location = new System.Drawing.Point(6, 62);
            this.cbTipoEquipamento.Name = "cbTipoEquipamento";
            this.cbTipoEquipamento.Size = new System.Drawing.Size(320, 21);
            this.cbTipoEquipamento.TabIndex = 0;
            this.cbTipoEquipamento.SelectedIndexChanged += new System.EventHandler(this.somaMod);
            // 
            // pn1
            // 
            this.pn1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn1.Controls.Add(this.rbPericiaOutra);
            this.pn1.Controls.Add(this.rbPericiaTecnologica);
            this.pn1.Location = new System.Drawing.Point(5, 2);
            this.pn1.Name = "pn1";
            this.pn1.Size = new System.Drawing.Size(321, 54);
            this.pn1.TabIndex = 1;
            // 
            // rbPericiaOutra
            // 
            this.rbPericiaOutra.AutoSize = true;
            this.rbPericiaOutra.Checked = true;
            this.rbPericiaOutra.Location = new System.Drawing.Point(5, 29);
            this.rbPericiaOutra.Name = "rbPericiaOutra";
            this.rbPericiaOutra.Size = new System.Drawing.Size(87, 17);
            this.rbPericiaOutra.TabIndex = 1;
            this.rbPericiaOutra.TabStop = true;
            this.rbPericiaOutra.Text = "Outra perícia";
            this.rbPericiaOutra.UseVisualStyleBackColor = true;
            this.rbPericiaOutra.CheckedChanged += new System.EventHandler(this.cbTipoEquipamento_SelectedIndexChanged);
            // 
            // rbPericiaTecnologica
            // 
            this.rbPericiaTecnologica.AutoSize = true;
            this.rbPericiaTecnologica.Location = new System.Drawing.Point(5, 6);
            this.rbPericiaTecnologica.Name = "rbPericiaTecnologica";
            this.rbPericiaTecnologica.Size = new System.Drawing.Size(117, 17);
            this.rbPericiaTecnologica.TabIndex = 0;
            this.rbPericiaTecnologica.Text = "Perícia tecnológica";
            this.rbPericiaTecnologica.UseVisualStyleBackColor = true;
            this.rbPericiaTecnologica.CheckedChanged += new System.EventHandler(this.cbTipoEquipamento_SelectedIndexChanged);
            // 
            // rbNormal
            // 
            this.rbNormal.AutoSize = true;
            this.rbNormal.Checked = true;
            this.rbNormal.Location = new System.Drawing.Point(6, 43);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(175, 17);
            this.rbNormal.TabIndex = 7;
            this.rbNormal.TabStop = true;
            this.rbNormal.Text = "Equipamento não danificado (0)";
            this.rbNormal.UseVisualStyleBackColor = true;
            this.rbNormal.CheckedChanged += new System.EventHandler(this.somaMod);
            // 
            // rbMuito
            // 
            this.rbMuito.AutoSize = true;
            this.rbMuito.Location = new System.Drawing.Point(6, 112);
            this.rbMuito.Name = "rbMuito";
            this.rbMuito.Size = new System.Drawing.Size(185, 17);
            this.rbMuito.TabIndex = 4;
            this.rbMuito.Text = "Equipamento muito danificado (-3)";
            this.rbMuito.UseVisualStyleBackColor = true;
            this.rbMuito.CheckedChanged += new System.EventHandler(this.somaMod);
            // 
            // rbPouco
            // 
            this.rbPouco.AutoSize = true;
            this.rbPouco.Location = new System.Drawing.Point(6, 66);
            this.rbPouco.Name = "rbPouco";
            this.rbPouco.Size = new System.Drawing.Size(207, 17);
            this.rbPouco.TabIndex = 3;
            this.rbPouco.Text = "Equipamento um pouco danificado (-1)";
            this.rbPouco.UseVisualStyleBackColor = true;
            this.rbPouco.CheckedChanged += new System.EventHandler(this.somaMod);
            // 
            // rbRazoavel
            // 
            this.rbRazoavel.AutoSize = true;
            this.rbRazoavel.Location = new System.Drawing.Point(6, 89);
            this.rbRazoavel.Name = "rbRazoavel";
            this.rbRazoavel.Size = new System.Drawing.Size(157, 17);
            this.rbRazoavel.TabIndex = 2;
            this.rbRazoavel.Text = "Equipamento danificado (-2)";
            this.rbRazoavel.UseVisualStyleBackColor = true;
            this.rbRazoavel.CheckedChanged += new System.EventHandler(this.somaMod);
            // 
            // lblModEquip
            // 
            this.lblModEquip.AutoSize = true;
            this.lblModEquip.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModEquip.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblModEquip.Location = new System.Drawing.Point(313, 65);
            this.lblModEquip.Name = "lblModEquip";
            this.lblModEquip.Size = new System.Drawing.Size(13, 13);
            this.lblModEquip.TabIndex = 3;
            this.lblModEquip.Text = "0";
            // 
            // lblMod
            // 
            this.lblMod.AutoSize = true;
            this.lblMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMod.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMod.Location = new System.Drawing.Point(79, 12);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(13, 13);
            this.lblMod.TabIndex = 4;
            this.lblMod.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Modificador:";
            // 
            // nudItem
            // 
            this.nudItem.Location = new System.Drawing.Point(6, 19);
            this.nudItem.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudItem.Name = "nudItem";
            this.nudItem.Size = new System.Drawing.Size(35, 20);
            this.nudItem.TabIndex = 8;
            this.nudItem.ValueChanged += new System.EventHandler(this.somaMod);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Itens faltantes no equipamento (-1/item)";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblObs);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblMod);
            this.panel1.Location = new System.Drawing.Point(6, 233);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(321, 41);
            this.panel1.TabIndex = 4;
            // 
            // lblObs
            // 
            this.lblObs.AutoSize = true;
            this.lblObs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObs.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblObs.Location = new System.Drawing.Point(142, 12);
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(65, 13);
            this.lblObs.TabIndex = 9;
            this.lblObs.Text = "Modificador:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(111, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Obs:";
            // 
            // gbEquipamentoBasico
            // 
            this.gbEquipamentoBasico.Controls.Add(this.nudItem);
            this.gbEquipamentoBasico.Controls.Add(this.label2);
            this.gbEquipamentoBasico.Controls.Add(this.rbRazoavel);
            this.gbEquipamentoBasico.Controls.Add(this.rbPouco);
            this.gbEquipamentoBasico.Controls.Add(this.rbNormal);
            this.gbEquipamentoBasico.Controls.Add(this.rbMuito);
            this.gbEquipamentoBasico.Location = new System.Drawing.Point(5, 89);
            this.gbEquipamentoBasico.Name = "gbEquipamentoBasico";
            this.gbEquipamentoBasico.Size = new System.Drawing.Size(322, 138);
            this.gbEquipamentoBasico.TabIndex = 10;
            this.gbEquipamentoBasico.TabStop = false;
            this.gbEquipamentoBasico.Text = "Modificadores para Equipamento Básico ou Superior";
            // 
            // FormEquipamentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 282);
            this.Controls.Add(this.gbEquipamentoBasico);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pn1);
            this.Controls.Add(this.cbTipoEquipamento);
            this.Controls.Add(this.lblModEquip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEquipamentos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Modificadores para Equipamentos em Testes de Habilidade";
            this.pn1.ResumeLayout(false);
            this.pn1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudItem)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbEquipamentoBasico.ResumeLayout(false);
            this.gbEquipamentoBasico.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbTipoEquipamento;
        private System.Windows.Forms.Panel pn1;
        private System.Windows.Forms.RadioButton rbPericiaOutra;
        private System.Windows.Forms.RadioButton rbPericiaTecnologica;
        private System.Windows.Forms.RadioButton rbMuito;
        private System.Windows.Forms.RadioButton rbPouco;
        private System.Windows.Forms.RadioButton rbRazoavel;
        private System.Windows.Forms.Label lblModEquip;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.RadioButton rbNormal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbEquipamentoBasico;
        private System.Windows.Forms.Label lblObs;
        private System.Windows.Forms.Label label3;
    }
}
namespace GURPSRules
{
    partial class FormEsforco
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
            this.nudAumento = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudFadiga = new System.Windows.Forms.NumericUpDown();
            this.ckFracasso = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudST = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRedutor = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.cbxSituacao = new System.Windows.Forms.ComboBox();
            this.lblGanho = new System.Windows.Forms.Label();
            this.tbxObs = new System.Windows.Forms.TextBox();
            this.tbxCk = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudAumento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFadiga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudAumento
            // 
            this.nudAumento.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudAumento.Location = new System.Drawing.Point(151, 10);
            this.nudAumento.Name = "nudAumento";
            this.nudAumento.Size = new System.Drawing.Size(43, 20);
            this.nudAumento.TabIndex = 0;
            this.nudAumento.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAumento.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Aumento nas capacidades";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(194, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "%";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Fadiga já perdida";
            // 
            // nudFadiga
            // 
            this.nudFadiga.Location = new System.Drawing.Point(151, 63);
            this.nudFadiga.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFadiga.Name = "nudFadiga";
            this.nudFadiga.Size = new System.Drawing.Size(43, 20);
            this.nudFadiga.TabIndex = 3;
            this.nudFadiga.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // ckFracasso
            // 
            this.ckFracasso.AutoSize = true;
            this.ckFracasso.Location = new System.Drawing.Point(311, 42);
            this.ckFracasso.Name = "ckFracasso";
            this.ckFracasso.Size = new System.Drawing.Size(15, 14);
            this.ckFracasso.TabIndex = 5;
            this.ckFracasso.UseVisualStyleBackColor = true;
            this.ckFracasso.CheckedChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "ST, DX ou NH do teste";
            // 
            // nudST
            // 
            this.nudST.Location = new System.Drawing.Point(151, 36);
            this.nudST.Name = "nudST";
            this.nudST.Size = new System.Drawing.Size(43, 20);
            this.nudST.TabIndex = 6;
            this.nudST.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudST.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblRedutor);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(8, 89);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(597, 49);
            this.panel1.TabIndex = 8;
            // 
            // lblRedutor
            // 
            this.lblRedutor.AutoSize = true;
            this.lblRedutor.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRedutor.Location = new System.Drawing.Point(212, 16);
            this.lblRedutor.Name = "lblRedutor";
            this.lblRedutor.Size = new System.Drawing.Size(55, 13);
            this.lblRedutor.TabIndex = 1;
            this.lblRedutor.Text = "lblRedutor";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(196, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Modificador no teste de Vontade:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbxDesc);
            this.groupBox1.Controls.Add(this.cbxSituacao);
            this.groupBox1.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox1.Location = new System.Drawing.Point(8, 144);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(597, 175);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "O Esforço Adicional possível varia de acordo com cada situação. Confira abaixo os" +
    " tipos mais comuns:";
            // 
            // tbxDesc
            // 
            this.tbxDesc.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Monotype Corsiva", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(7, 46);
            this.tbxDesc.Multiline = true;
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(584, 122);
            this.tbxDesc.TabIndex = 35;
            // 
            // cbxSituacao
            // 
            this.cbxSituacao.FormattingEnabled = true;
            this.cbxSituacao.Items.AddRange(new object[] {
            "Arremesso",
            "Caminhada",
            "Corrida",
            "Escavação",
            "Levantar e Mover Objetos",
            "Natação",
            "Salto",
            "Defesa Exaltada",
            "Rajada de Golpes",
            "Golpe Poderoso"});
            this.cbxSituacao.Location = new System.Drawing.Point(7, 19);
            this.cbxSituacao.Name = "cbxSituacao";
            this.cbxSituacao.Size = new System.Drawing.Size(237, 21);
            this.cbxSituacao.TabIndex = 0;
            this.cbxSituacao.SelectedIndexChanged += new System.EventHandler(this.cbxSituacao_SelectedIndexChanged);
            // 
            // lblGanho
            // 
            this.lblGanho.AutoSize = true;
            this.lblGanho.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblGanho.Location = new System.Drawing.Point(200, 38);
            this.lblGanho.Name = "lblGanho";
            this.lblGanho.Size = new System.Drawing.Size(49, 13);
            this.lblGanho.TabIndex = 9;
            this.lblGanho.Text = "lblGanho";
            // 
            // tbxObs
            // 
            this.tbxObs.BackColor = System.Drawing.SystemColors.Control;
            this.tbxObs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxObs.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxObs.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.tbxObs.Location = new System.Drawing.Point(8, 322);
            this.tbxObs.Multiline = true;
            this.tbxObs.Name = "tbxObs";
            this.tbxObs.Size = new System.Drawing.Size(597, 104);
            this.tbxObs.TabIndex = 10;
            // 
            // tbxCk
            // 
            this.tbxCk.BackColor = System.Drawing.SystemColors.Control;
            this.tbxCk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxCk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxCk.ForeColor = System.Drawing.SystemColors.WindowText;
            this.tbxCk.Location = new System.Drawing.Point(332, 12);
            this.tbxCk.Multiline = true;
            this.tbxCk.Name = "tbxCk";
            this.tbxCk.Size = new System.Drawing.Size(273, 66);
            this.tbxCk.TabIndex = 11;
            // 
            // FormEsforco
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 427);
            this.Controls.Add(this.tbxCk);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbxObs);
            this.Controls.Add(this.lblGanho);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudST);
            this.Controls.Add(this.ckFracasso);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudFadiga);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudAumento);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormEsforco";
            this.Text = "Modificadores em Teste de Vontade para ganho de Esforço Adicional";
            ((System.ComponentModel.ISupportInitialize)(this.nudAumento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFadiga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudAumento;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudFadiga;
        private System.Windows.Forms.CheckBox ckFracasso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudST;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblRedutor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblGanho;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbxSituacao;
        private System.Windows.Forms.TextBox tbxObs;
        private System.Windows.Forms.TextBox tbxCk;
    }
}
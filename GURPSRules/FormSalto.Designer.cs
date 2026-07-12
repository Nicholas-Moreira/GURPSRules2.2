namespace GURPSRules
{
    partial class formSalto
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
            this.cbxGravidade = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.cbxSaltoCarga = new System.Windows.Forms.ComboBox();
            this.label46 = new System.Windows.Forms.Label();
            this.lblAlturaSalto = new System.Windows.Forms.Label();
            this.lblDistanciaSalto = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudDeslBasico = new System.Windows.Forms.NumericUpDown();
            this.nudSalto = new System.Windows.Forms.NumericUpDown();
            this.nudSuperSalto = new System.Windows.Forms.NumericUpDown();
            this.nudDeslAmpliado = new System.Windows.Forms.NumericUpDown();
            this.nudImpulso = new System.Windows.Forms.NumericUpDown();
            this.lblDBDA = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblNHDA = new System.Windows.Forms.Label();
            this.lblGravidade = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslBasico)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSuperSalto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudImpulso)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbxGravidade
            // 
            this.cbxGravidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGravidade.FormattingEnabled = true;
            this.cbxGravidade.Items.AddRange(new object[] {
            "Terra",
            "Lua",
            "Marte"});
            this.cbxGravidade.Location = new System.Drawing.Point(175, 182);
            this.cbxGravidade.Name = "cbxGravidade";
            this.cbxGravidade.Size = new System.Drawing.Size(92, 21);
            this.cbxGravidade.TabIndex = 45;
            this.cbxGravidade.SelectedIndexChanged += new System.EventHandler(this.cbxGravidade_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(305, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 13);
            this.label5.TabIndex = 44;
            this.label5.Text = "G";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(18, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 13);
            this.label6.TabIndex = 42;
            this.label6.Text = "Gravidade";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 13);
            this.label2.TabIndex = 40;
            this.label2.Text = "Nível em Desl. Ampliado";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 13);
            this.label1.TabIndex = 38;
            this.label1.Text = "Nível em Super Salto";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(226, 139);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(15, 13);
            this.label49.TabIndex = 37;
            this.label49.Text = "m";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label48.Location = new System.Drawing.Point(18, 139);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(136, 13);
            this.label48.TabIndex = 35;
            this.label48.Text = "Distância para Impulso";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.Location = new System.Drawing.Point(18, 162);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(93, 13);
            this.label47.TabIndex = 34;
            this.label47.Text = "Nível de Carga";
            // 
            // cbxSaltoCarga
            // 
            this.cbxSaltoCarga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSaltoCarga.FormattingEnabled = true;
            this.cbxSaltoCarga.Items.AddRange(new object[] {
            "Nenhuma",
            "Leve",
            "Média",
            "Pesada",
            "M. Pesada"});
            this.cbxSaltoCarga.Location = new System.Drawing.Point(175, 159);
            this.cbxSaltoCarga.Name = "cbxSaltoCarga";
            this.cbxSaltoCarga.Size = new System.Drawing.Size(121, 21);
            this.cbxSaltoCarga.TabIndex = 33;
            this.cbxSaltoCarga.SelectedIndexChanged += new System.EventHandler(this.cbxSaltoCarga_SelectedIndexChanged);
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(278, 30);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(19, 13);
            this.label46.TabIndex = 32;
            this.label46.Text = "ou";
            // 
            // lblAlturaSalto
            // 
            this.lblAlturaSalto.AutoSize = true;
            this.lblAlturaSalto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAlturaSalto.Location = new System.Drawing.Point(60, 38);
            this.lblAlturaSalto.Name = "lblAlturaSalto";
            this.lblAlturaSalto.Size = new System.Drawing.Size(68, 13);
            this.lblAlturaSalto.TabIndex = 31;
            this.lblAlturaSalto.Text = "lblAlturaSalto";
            // 
            // lblDistanciaSalto
            // 
            this.lblDistanciaSalto.AutoSize = true;
            this.lblDistanciaSalto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDistanciaSalto.Location = new System.Drawing.Point(80, 12);
            this.lblDistanciaSalto.Name = "lblDistanciaSalto";
            this.lblDistanciaSalto.Size = new System.Drawing.Size(85, 13);
            this.lblDistanciaSalto.TabIndex = 30;
            this.lblDistanciaSalto.Text = "lblDistanciaSalto";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(303, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = "Usando o NH em Salto";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(199, 13);
            this.label8.TabIndex = 26;
            this.label8.Text = "Deslocamento Básico, usando DX";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.tbxDesc);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblAlturaSalto);
            this.panel1.Controls.Add(this.lblDistanciaSalto);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 209);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(629, 263);
            this.panel1.TabIndex = 46;
            // 
            // tbxDesc
            // 
            this.tbxDesc.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Monotype Corsiva", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tbxDesc.Location = new System.Drawing.Point(13, 61);
            this.tbxDesc.Multiline = true;
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(602, 188);
            this.tbxDesc.TabIndex = 34;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 33;
            this.label3.Text = "Altura:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 32;
            this.label4.Text = "Distância:";
            // 
            // nudDeslBasico
            // 
            this.nudDeslBasico.Location = new System.Drawing.Point(215, 28);
            this.nudDeslBasico.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.nudDeslBasico.Name = "nudDeslBasico";
            this.nudDeslBasico.Size = new System.Drawing.Size(48, 20);
            this.nudDeslBasico.TabIndex = 47;
            this.nudDeslBasico.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudDeslBasico.ValueChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // nudSalto
            // 
            this.nudSalto.Location = new System.Drawing.Point(445, 28);
            this.nudSalto.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudSalto.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudSalto.Name = "nudSalto";
            this.nudSalto.Size = new System.Drawing.Size(48, 20);
            this.nudSalto.TabIndex = 48;
            this.nudSalto.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudSalto.ValueChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // nudSuperSalto
            // 
            this.nudSuperSalto.Location = new System.Drawing.Point(175, 91);
            this.nudSuperSalto.Name = "nudSuperSalto";
            this.nudSuperSalto.Size = new System.Drawing.Size(48, 20);
            this.nudSuperSalto.TabIndex = 49;
            this.nudSuperSalto.ValueChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // nudDeslAmpliado
            // 
            this.nudDeslAmpliado.Location = new System.Drawing.Point(175, 114);
            this.nudDeslAmpliado.Name = "nudDeslAmpliado";
            this.nudDeslAmpliado.Size = new System.Drawing.Size(48, 20);
            this.nudDeslAmpliado.TabIndex = 50;
            this.nudDeslAmpliado.ValueChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // nudImpulso
            // 
            this.nudImpulso.DecimalPlaces = 2;
            this.nudImpulso.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.nudImpulso.Location = new System.Drawing.Point(175, 137);
            this.nudImpulso.Name = "nudImpulso";
            this.nudImpulso.Size = new System.Drawing.Size(48, 20);
            this.nudImpulso.TabIndex = 51;
            this.nudImpulso.ValueChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // lblDBDA
            // 
            this.lblDBDA.AutoSize = true;
            this.lblDBDA.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblDBDA.Location = new System.Drawing.Point(215, 51);
            this.lblDBDA.Name = "lblDBDA";
            this.lblDBDA.Size = new System.Drawing.Size(47, 13);
            this.lblDBDA.TabIndex = 52;
            this.lblDBDA.Text = "lblDBDA";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblNHDA);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lblDBDA);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label46);
            this.groupBox1.Controls.Add(this.nudDeslBasico);
            this.groupBox1.Controls.Add(this.nudSalto);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(605, 69);
            this.groupBox1.TabIndex = 53;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Para efetuar um salto, uma das seguintes opções deve ser utilizada";
            // 
            // lblNHDA
            // 
            this.lblNHDA.AutoSize = true;
            this.lblNHDA.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblNHDA.Location = new System.Drawing.Point(442, 51);
            this.lblNHDA.Name = "lblNHDA";
            this.lblNHDA.Size = new System.Drawing.Size(48, 13);
            this.lblNHDA.TabIndex = 53;
            this.lblNHDA.Text = "lblNHDA";
            // 
            // lblGravidade
            // 
            this.lblGravidade.AutoSize = true;
            this.lblGravidade.Location = new System.Drawing.Point(274, 185);
            this.lblGravidade.Name = "lblGravidade";
            this.lblGravidade.Size = new System.Drawing.Size(13, 13);
            this.lblGravidade.TabIndex = 54;
            this.lblGravidade.Text = "1";
            this.lblGravidade.TextChanged += new System.EventHandler(this.tbxDeslBasSalto_TextChanged);
            // 
            // formSalto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(629, 472);
            this.Controls.Add(this.lblGravidade);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nudImpulso);
            this.Controls.Add(this.nudDeslAmpliado);
            this.Controls.Add(this.nudSuperSalto);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbxGravidade);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label49);
            this.Controls.Add(this.label48);
            this.Controls.Add(this.label47);
            this.Controls.Add(this.cbxSaltoCarga);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formSalto";
            this.ShowIcon = false;
            this.Text = "Salto e SuperSalto";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslBasico)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSuperSalto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeslAmpliado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudImpulso)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxGravidade;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.ComboBox cbxSaltoCarga;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label lblAlturaSalto;
        private System.Windows.Forms.Label lblDistanciaSalto;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDeslBasico;
        private System.Windows.Forms.NumericUpDown nudSalto;
        private System.Windows.Forms.NumericUpDown nudSuperSalto;
        private System.Windows.Forms.NumericUpDown nudDeslAmpliado;
        private System.Windows.Forms.NumericUpDown nudImpulso;
        private System.Windows.Forms.Label lblDBDA;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblNHDA;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.Label lblGravidade;
    }
}
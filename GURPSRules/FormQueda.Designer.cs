namespace GURPSRules
{
    partial class FormQueda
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
            this.label41 = new System.Windows.Forms.Label();
            this.lblGravidade = new System.Windows.Forms.Label();
            this.lblVelocidadeTerminal = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.nudAltura = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxGravidade = new System.Windows.Forms.ComboBox();
            this.btnDanoEstrutural = new System.Windows.Forms.Button();
            this.nudRDObjeto = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudPVObjeto = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.nudRDElastico = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudPV = new System.Windows.Forms.NumericUpDown();
            this.label34 = new System.Windows.Forms.Label();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbDuro = new System.Windows.Forms.RadioButton();
            this.rbMole = new System.Windows.Forms.RadioButton();
            this.rbElastico = new System.Windows.Forms.RadioButton();
            this.rbDestrutivel = new System.Windows.Forms.RadioButton();
            this.pnRigido = new System.Windows.Forms.Panel();
            this.pnElastico = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRDObjeto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPVObjeto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRDElastico)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.pnRigido.SuspendLayout();
            this.pnElastico.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.Location = new System.Drawing.Point(31, 51);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(34, 13);
            this.label41.TabIndex = 4;
            this.label41.Text = "Altura";
            // 
            // lblGravidade
            // 
            this.lblGravidade.AutoSize = true;
            this.lblGravidade.Location = new System.Drawing.Point(159, 79);
            this.lblGravidade.Name = "lblGravidade";
            this.lblGravidade.Size = new System.Drawing.Size(13, 13);
            this.lblGravidade.TabIndex = 61;
            this.lblGravidade.Text = "1";
            this.lblGravidade.TextChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // lblVelocidadeTerminal
            // 
            this.lblVelocidadeTerminal.AutoSize = true;
            this.lblVelocidadeTerminal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVelocidadeTerminal.ForeColor = System.Drawing.Color.Maroon;
            this.lblVelocidadeTerminal.Location = new System.Drawing.Point(159, 51);
            this.lblVelocidadeTerminal.Name = "lblVelocidadeTerminal";
            this.lblVelocidadeTerminal.Size = new System.Drawing.Size(110, 13);
            this.lblVelocidadeTerminal.TabIndex = 3;
            this.lblVelocidadeTerminal.Text = "lblVelocidadeTerminal";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(126, 51);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(15, 13);
            this.label42.TabIndex = 6;
            this.label42.Text = "m";
            // 
            // nudAltura
            // 
            this.nudAltura.Location = new System.Drawing.Point(71, 49);
            this.nudAltura.Maximum = new decimal(new int[] {
            112,
            0,
            0,
            0});
            this.nudAltura.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAltura.Name = "nudAltura";
            this.nudAltura.Size = new System.Drawing.Size(48, 20);
            this.nudAltura.TabIndex = 51;
            this.nudAltura.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            this.nudAltura.ValueChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 46;
            this.label6.Text = "Gravidade";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(183, 79);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 13);
            this.label5.TabIndex = 48;
            this.label5.Text = "G";
            // 
            // cbxGravidade
            // 
            this.cbxGravidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGravidade.FormattingEnabled = true;
            this.cbxGravidade.Items.AddRange(new object[] {
            "Terra",
            "Lua",
            "Marte"});
            this.cbxGravidade.Location = new System.Drawing.Point(71, 76);
            this.cbxGravidade.Name = "cbxGravidade";
            this.cbxGravidade.Size = new System.Drawing.Size(82, 21);
            this.cbxGravidade.TabIndex = 49;
            this.cbxGravidade.SelectedIndexChanged += new System.EventHandler(this.cbxGravidade_SelectedIndexChanged);
            // 
            // btnDanoEstrutural
            // 
            this.btnDanoEstrutural.Location = new System.Drawing.Point(332, 15);
            this.btnDanoEstrutural.Name = "btnDanoEstrutural";
            this.btnDanoEstrutural.Size = new System.Drawing.Size(91, 42);
            this.btnDanoEstrutural.TabIndex = 59;
            this.btnDanoEstrutural.Text = "Exemplos de Materiais";
            this.btnDanoEstrutural.UseVisualStyleBackColor = true;
            this.btnDanoEstrutural.Click += new System.EventHandler(this.btnDanoEstrutural_Click);
            // 
            // nudRDObjeto
            // 
            this.nudRDObjeto.Location = new System.Drawing.Point(278, 41);
            this.nudRDObjeto.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudRDObjeto.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRDObjeto.Name = "nudRDObjeto";
            this.nudRDObjeto.Size = new System.Drawing.Size(48, 20);
            this.nudRDObjeto.TabIndex = 58;
            this.nudRDObjeto.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudRDObjeto.ValueChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(243, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 13);
            this.label4.TabIndex = 57;
            this.label4.Text = "RD";
            // 
            // nudPVObjeto
            // 
            this.nudPVObjeto.Location = new System.Drawing.Point(278, 15);
            this.nudPVObjeto.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudPVObjeto.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPVObjeto.Name = "nudPVObjeto";
            this.nudPVObjeto.Size = new System.Drawing.Size(48, 20);
            this.nudPVObjeto.TabIndex = 56;
            this.nudPVObjeto.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudPVObjeto.ValueChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(245, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(21, 13);
            this.label3.TabIndex = 55;
            this.label3.Text = "PV";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Bahnschrift Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(197, 28);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(475, 23);
            this.textBox1.TabIndex = 61;
            this.textBox1.Text = "Dica: Um colchão teria RD 2, enquanto uma rede de proteção, trampolim ou airbag t" +
    "eriam RD 10";
            // 
            // nudRDElastico
            // 
            this.nudRDElastico.Location = new System.Drawing.Point(143, 27);
            this.nudRDElastico.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudRDElastico.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRDElastico.Name = "nudRDElastico";
            this.nudRDElastico.Size = new System.Drawing.Size(48, 20);
            this.nudRDElastico.TabIndex = 60;
            this.nudRDElastico.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudRDElastico.ValueChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.label7.Location = new System.Drawing.Point(75, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 59;
            this.label7.Text = "RD elástica";
            // 
            // nudPV
            // 
            this.nudPV.Location = new System.Drawing.Point(71, 23);
            this.nudPV.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudPV.Name = "nudPV";
            this.nudPV.Size = new System.Drawing.Size(48, 20);
            this.nudPV.TabIndex = 66;
            this.nudPV.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPV.ValueChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(44, 25);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(21, 13);
            this.label34.TabIndex = 63;
            this.label34.Text = "PV";
            // 
            // tbxDesc
            // 
            this.tbxDesc.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Bahnschrift Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(8, 267);
            this.tbxDesc.Multiline = true;
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(723, 135);
            this.tbxDesc.TabIndex = 70;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbxGravidade);
            this.groupBox2.Controls.Add(this.label34);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label41);
            this.groupBox2.Controls.Add(this.nudPV);
            this.groupBox2.Controls.Add(this.lblGravidade);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.lblVelocidadeTerminal);
            this.groupBox2.Controls.Add(this.nudAltura);
            this.groupBox2.Controls.Add(this.label42);
            this.groupBox2.Location = new System.Drawing.Point(8, 10);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(314, 112);
            this.groupBox2.TabIndex = 66;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Objeto em queda";
            // 
            // rbDuro
            // 
            this.rbDuro.AutoSize = true;
            this.rbDuro.Checked = true;
            this.rbDuro.Location = new System.Drawing.Point(328, 21);
            this.rbDuro.Name = "rbDuro";
            this.rbDuro.Size = new System.Drawing.Size(380, 17);
            this.rbDuro.TabIndex = 71;
            this.rbDuro.TabStop = true;
            this.rbDuro.Text = "Queda contra objeto estacionário e duro, como chão, montanha ou iceberg";
            this.rbDuro.UseVisualStyleBackColor = true;
            this.rbDuro.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // rbMole
            // 
            this.rbMole.AutoSize = true;
            this.rbMole.Location = new System.Drawing.Point(328, 46);
            this.rbMole.Name = "rbMole";
            this.rbMole.Size = new System.Drawing.Size(314, 17);
            this.rbMole.TabIndex = 72;
            this.rbMole.Text = "Queda contra objeto estacionário e mole, como água ou feno";
            this.rbMole.UseVisualStyleBackColor = true;
            this.rbMole.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // rbElastico
            // 
            this.rbElastico.AutoSize = true;
            this.rbElastico.Location = new System.Drawing.Point(328, 96);
            this.rbElastico.Name = "rbElastico";
            this.rbElastico.Size = new System.Drawing.Size(402, 17);
            this.rbElastico.TabIndex = 73;
            this.rbElastico.Text = "Queda contra objeto estacionário e elástico, como colchão ou rede de proteção";
            this.rbElastico.UseVisualStyleBackColor = true;
            this.rbElastico.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // rbDestrutivel
            // 
            this.rbDestrutivel.AutoSize = true;
            this.rbDestrutivel.Location = new System.Drawing.Point(328, 71);
            this.rbDestrutivel.Name = "rbDestrutivel";
            this.rbDestrutivel.Size = new System.Drawing.Size(231, 17);
            this.rbDestrutivel.TabIndex = 74;
            this.rbDestrutivel.Text = "Queda contra obstáculo rígido e destrutível";
            this.rbDestrutivel.UseVisualStyleBackColor = true;
            this.rbDestrutivel.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // pnRigido
            // 
            this.pnRigido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnRigido.Controls.Add(this.btnDanoEstrutural);
            this.pnRigido.Controls.Add(this.label3);
            this.pnRigido.Controls.Add(this.nudPVObjeto);
            this.pnRigido.Controls.Add(this.label4);
            this.pnRigido.Controls.Add(this.nudRDObjeto);
            this.pnRigido.Location = new System.Drawing.Point(8, 128);
            this.pnRigido.Name = "pnRigido";
            this.pnRigido.Size = new System.Drawing.Size(723, 76);
            this.pnRigido.TabIndex = 75;
            this.pnRigido.Visible = false;
            // 
            // pnElastico
            // 
            this.pnElastico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnElastico.Controls.Add(this.textBox1);
            this.pnElastico.Controls.Add(this.label7);
            this.pnElastico.Controls.Add(this.nudRDElastico);
            this.pnElastico.Location = new System.Drawing.Point(8, 128);
            this.pnElastico.Name = "pnElastico";
            this.pnElastico.Size = new System.Drawing.Size(723, 76);
            this.pnElastico.TabIndex = 76;
            this.pnElastico.Visible = false;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.lblDano);
            this.panel2.Location = new System.Drawing.Point(8, 210);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(723, 51);
            this.panel2.TabIndex = 76;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(17, 15);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 13);
            this.label13.TabIndex = 62;
            this.label13.Text = "Dano:";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDano.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDano.Location = new System.Drawing.Point(64, 15);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(43, 13);
            this.lblDano.TabIndex = 6;
            this.lblDano.Text = "lblDano";
            // 
            // FormQueda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 416);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnRigido);
            this.Controls.Add(this.rbDestrutivel);
            this.Controls.Add(this.rbElastico);
            this.Controls.Add(this.rbMole);
            this.Controls.Add(this.rbDuro);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.tbxDesc);
            this.Controls.Add(this.pnElastico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormQueda";
            this.Text = "Queda";
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRDObjeto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPVObjeto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRDElastico)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.pnRigido.ResumeLayout(false);
            this.pnRigido.PerformLayout();
            this.pnElastico.ResumeLayout(false);
            this.pnElastico.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label lblGravidade;
        private System.Windows.Forms.Label lblVelocidadeTerminal;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.NumericUpDown nudAltura;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxGravidade;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.NumericUpDown nudRDElastico;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudPVObjeto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudPV;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.NumericUpDown nudRDObjeto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.Button btnDanoEstrutural;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbDuro;
        private System.Windows.Forms.RadioButton rbMole;
        private System.Windows.Forms.RadioButton rbElastico;
        private System.Windows.Forms.RadioButton rbDestrutivel;
        private System.Windows.Forms.Panel pnRigido;
        private System.Windows.Forms.Panel pnElastico;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblDano;
    }
}
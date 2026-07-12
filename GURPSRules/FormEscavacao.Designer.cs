namespace GURPSRules
{
    partial class formEscavacao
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
            this.lblBC = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rbtnMetal = new System.Windows.Forms.RadioButton();
            this.rbtnMadeira = new System.Windows.Forms.RadioButton();
            this.rbtnImprovisado = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.nudProfundidade = new System.Windows.Forms.NumericUpDown();
            this.nudLargura = new System.Windows.Forms.NumericUpDown();
            this.nudAltura = new System.Windows.Forms.NumericUpDown();
            this.lblVolume = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTerraFofa = new System.Windows.Forms.Label();
            this.lblSoloComumPa = new System.Windows.Forms.Label();
            this.lblSoloComumPicareta = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTerraDura = new System.Windows.Forms.Label();
            this.lblTerraDuraUmHomem = new System.Windows.Forms.Label();
            this.lblRochaDura = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nudST = new System.Windows.Forms.NumericUpDown();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProfundidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLargura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBC
            // 
            this.lblBC.AutoSize = true;
            this.lblBC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBC.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblBC.Location = new System.Drawing.Point(94, 15);
            this.lblBC.Name = "lblBC";
            this.lblBC.Size = new System.Drawing.Size(31, 13);
            this.lblBC.TabIndex = 14;
            this.lblBC.Text = "lblBC";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "ST";
            // 
            // rbtnMetal
            // 
            this.rbtnMetal.AutoSize = true;
            this.rbtnMetal.Checked = true;
            this.rbtnMetal.Location = new System.Drawing.Point(12, 30);
            this.rbtnMetal.Name = "rbtnMetal";
            this.rbtnMetal.Size = new System.Drawing.Size(126, 17);
            this.rbtnMetal.TabIndex = 16;
            this.rbtnMetal.TabStop = true;
            this.rbtnMetal.Text = "Ferramentas de metal";
            this.rbtnMetal.UseVisualStyleBackColor = true;
            this.rbtnMetal.CheckedChanged += new System.EventHandler(this.rbtnMetal_CheckedChanged);
            // 
            // rbtnMadeira
            // 
            this.rbtnMadeira.AutoSize = true;
            this.rbtnMadeira.Location = new System.Drawing.Point(164, 30);
            this.rbtnMadeira.Name = "rbtnMadeira";
            this.rbtnMadeira.Size = new System.Drawing.Size(138, 17);
            this.rbtnMadeira.TabIndex = 17;
            this.rbtnMadeira.Text = "Ferramentas de madeira";
            this.rbtnMadeira.UseVisualStyleBackColor = true;
            this.rbtnMadeira.CheckedChanged += new System.EventHandler(this.rbtnMetal_CheckedChanged);
            // 
            // rbtnImprovisado
            // 
            this.rbtnImprovisado.AutoSize = true;
            this.rbtnImprovisado.Location = new System.Drawing.Point(328, 30);
            this.rbtnImprovisado.Name = "rbtnImprovisado";
            this.rbtnImprovisado.Size = new System.Drawing.Size(334, 17);
            this.rbtnImprovisado.TabIndex = 18;
            this.rbtnImprovisado.Text = "Ferramentas improvisadas (mãos nuas, utensílios de cozinha, etc)";
            this.rbtnImprovisado.UseVisualStyleBackColor = true;
            this.rbtnImprovisado.CheckedChanged += new System.EventHandler(this.rbtnMetal_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.nudProfundidade);
            this.groupBox1.Controls.Add(this.nudLargura);
            this.groupBox1.Controls.Add(this.nudAltura);
            this.groupBox1.Controls.Add(this.lblVolume);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(679, 60);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buraco a ser feito";
            // 
            // nudProfundidade
            // 
            this.nudProfundidade.Location = new System.Drawing.Point(334, 27);
            this.nudProfundidade.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudProfundidade.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProfundidade.Name = "nudProfundidade";
            this.nudProfundidade.Size = new System.Drawing.Size(50, 20);
            this.nudProfundidade.TabIndex = 42;
            this.nudProfundidade.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudProfundidade.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // nudLargura
            // 
            this.nudLargura.Location = new System.Drawing.Point(173, 28);
            this.nudLargura.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudLargura.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudLargura.Name = "nudLargura";
            this.nudLargura.Size = new System.Drawing.Size(50, 20);
            this.nudLargura.TabIndex = 41;
            this.nudLargura.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudLargura.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // nudAltura
            // 
            this.nudAltura.Location = new System.Drawing.Point(46, 27);
            this.nudAltura.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAltura.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAltura.Name = "nudAltura";
            this.nudAltura.Size = new System.Drawing.Size(50, 20);
            this.nudAltura.TabIndex = 40;
            this.nudAltura.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudAltura.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // lblVolume
            // 
            this.lblVolume.AutoSize = true;
            this.lblVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolume.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblVolume.Location = new System.Drawing.Point(460, 30);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(30, 13);
            this.lblVolume.TabIndex = 25;
            this.lblVolume.Text = "0 m3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(394, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Altura                     m       Largura                      m       Profundid" +
    "ade                      m";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 178);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 13);
            this.label4.TabIndex = 25;
            this.label4.Text = "Terra fofa, areia, etc:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 204);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 13);
            this.label5.TabIndex = 26;
            this.label5.Text = "Solo comum:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 256);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Terra dura ou argila:";
            // 
            // lblTerraFofa
            // 
            this.lblTerraFofa.AutoSize = true;
            this.lblTerraFofa.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTerraFofa.Location = new System.Drawing.Point(147, 178);
            this.lblTerraFofa.Name = "lblTerraFofa";
            this.lblTerraFofa.Size = new System.Drawing.Size(63, 13);
            this.lblTerraFofa.TabIndex = 30;
            this.lblTerraFofa.Text = "lblTerraFofa";
            // 
            // lblSoloComumPa
            // 
            this.lblSoloComumPa.AutoSize = true;
            this.lblSoloComumPa.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSoloComumPa.Location = new System.Drawing.Point(97, 204);
            this.lblSoloComumPa.Name = "lblSoloComumPa";
            this.lblSoloComumPa.Size = new System.Drawing.Size(86, 13);
            this.lblSoloComumPa.TabIndex = 31;
            this.lblSoloComumPa.Text = "lblSoloComumPa";
            // 
            // lblSoloComumPicareta
            // 
            this.lblSoloComumPicareta.AutoSize = true;
            this.lblSoloComumPicareta.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSoloComumPicareta.Location = new System.Drawing.Point(13, 229);
            this.lblSoloComumPicareta.Name = "lblSoloComumPicareta";
            this.lblSoloComumPicareta.Size = new System.Drawing.Size(112, 13);
            this.lblSoloComumPicareta.TabIndex = 32;
            this.lblSoloComumPicareta.Text = "lblSoloComumPicareta";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 308);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 13);
            this.label9.TabIndex = 34;
            this.label9.Text = "Rocha dura:";
            // 
            // lblTerraDura
            // 
            this.lblTerraDura.AutoSize = true;
            this.lblTerraDura.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTerraDura.Location = new System.Drawing.Point(141, 256);
            this.lblTerraDura.Name = "lblTerraDura";
            this.lblTerraDura.Size = new System.Drawing.Size(65, 13);
            this.lblTerraDura.TabIndex = 35;
            this.lblTerraDura.Text = "lblTerraDura";
            // 
            // lblTerraDuraUmHomem
            // 
            this.lblTerraDuraUmHomem.AutoSize = true;
            this.lblTerraDuraUmHomem.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTerraDuraUmHomem.Location = new System.Drawing.Point(13, 282);
            this.lblTerraDuraUmHomem.Name = "lblTerraDuraUmHomem";
            this.lblTerraDuraUmHomem.Size = new System.Drawing.Size(117, 13);
            this.lblTerraDuraUmHomem.TabIndex = 36;
            this.lblTerraDuraUmHomem.Text = "lblTerraDuraUmHomem";
            // 
            // lblRochaDura
            // 
            this.lblRochaDura.AutoSize = true;
            this.lblRochaDura.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRochaDura.Location = new System.Drawing.Point(95, 308);
            this.lblRochaDura.Name = "lblRochaDura";
            this.lblRochaDura.Size = new System.Drawing.Size(72, 13);
            this.lblRochaDura.TabIndex = 37;
            this.lblRochaDura.Text = "lblRochaDura";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbtnMetal);
            this.groupBox2.Controls.Add(this.rbtnMadeira);
            this.groupBox2.Controls.Add(this.rbtnImprovisado);
            this.groupBox2.Location = new System.Drawing.Point(12, 104);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(679, 62);
            this.groupBox2.TabIndex = 38;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Ferramentas";
            // 
            // nudST
            // 
            this.nudST.Location = new System.Drawing.Point(38, 12);
            this.nudST.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudST.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudST.Name = "nudST";
            this.nudST.Size = new System.Drawing.Size(50, 20);
            this.nudST.TabIndex = 39;
            this.nudST.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudST.ValueChanged += new System.EventHandler(this.tbxST_TextChanged);
            // 
            // formEscavacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 337);
            this.Controls.Add(this.nudST);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblRochaDura);
            this.Controls.Add(this.lblTerraDuraUmHomem);
            this.Controls.Add(this.lblTerraDura);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblSoloComumPicareta);
            this.Controls.Add(this.lblSoloComumPa);
            this.Controls.Add(this.lblTerraFofa);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblBC);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formEscavacao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Calculadora de Escavação";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProfundidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLargura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbtnMetal;
        private System.Windows.Forms.RadioButton rbtnMadeira;
        private System.Windows.Forms.RadioButton rbtnImprovisado;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRochaDura;
        private System.Windows.Forms.Label lblTerraDuraUmHomem;
        private System.Windows.Forms.Label lblTerraDura;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblSoloComumPicareta;
        private System.Windows.Forms.Label lblSoloComumPa;
        private System.Windows.Forms.Label lblTerraFofa;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown nudST;
        private System.Windows.Forms.NumericUpDown nudProfundidade;
        private System.Windows.Forms.NumericUpDown nudLargura;
        private System.Windows.Forms.NumericUpDown nudAltura;
    }
}
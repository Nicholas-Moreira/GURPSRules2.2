namespace GURPSRules
{
    partial class FormColisao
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
            this.pnColisao = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblKmO = new System.Windows.Forms.Label();
            this.lblAngulo = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nudVelocidadeAngulo = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.nudPVObstaculo = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nudPV = new System.Windows.Forms.NumericUpDown();
            this.label44 = new System.Windows.Forms.Label();
            this.lblKm = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.nudVelocidade = new System.Windows.Forms.NumericUpDown();
            this.label34 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbxDesc2 = new System.Windows.Forms.RichTextBox();
            this.lblDanoTraseiro = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDanoMaximo = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbxDesc = new System.Windows.Forms.RichTextBox();
            this.label1234 = new System.Windows.Forms.Label();
            this.lblDanoLateral = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDanoFrontal = new System.Windows.Forms.Label();
            this.pnColisao.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidadeAngulo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPVObstaculo)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnColisao
            // 
            this.pnColisao.Controls.Add(this.groupBox3);
            this.pnColisao.Controls.Add(this.groupBox2);
            this.pnColisao.Controls.Add(this.panel1);
            this.pnColisao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnColisao.Location = new System.Drawing.Point(0, 0);
            this.pnColisao.Name = "pnColisao";
            this.pnColisao.Size = new System.Drawing.Size(817, 471);
            this.pnColisao.TabIndex = 7;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblKmO);
            this.groupBox3.Controls.Add(this.lblAngulo);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.nudVelocidadeAngulo);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.nudPVObstaculo);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Location = new System.Drawing.Point(346, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(459, 80);
            this.groupBox3.TabIndex = 67;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Veículo 2 ou Obstáculo";
            // 
            // lblKmO
            // 
            this.lblKmO.AutoSize = true;
            this.lblKmO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKmO.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblKmO.Location = new System.Drawing.Point(156, 49);
            this.lblKmO.Name = "lblKmO";
            this.lblKmO.Size = new System.Drawing.Size(40, 13);
            this.lblKmO.TabIndex = 65;
            this.lblKmO.Text = "lblKmO";
            // 
            // lblAngulo
            // 
            this.lblAngulo.AutoSize = true;
            this.lblAngulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAngulo.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblAngulo.Location = new System.Drawing.Point(6, 49);
            this.lblAngulo.Name = "lblAngulo";
            this.lblAngulo.Size = new System.Drawing.Size(60, 13);
            this.lblAngulo.TabIndex = 53;
            this.lblAngulo.Text = "Velocidade";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkCyan;
            this.label8.Location = new System.Drawing.Point(45, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(21, 13);
            this.label8.TabIndex = 57;
            this.label8.Text = "PV";
            // 
            // nudVelocidadeAngulo
            // 
            this.nudVelocidadeAngulo.Location = new System.Drawing.Point(72, 47);
            this.nudVelocidadeAngulo.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudVelocidadeAngulo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudVelocidadeAngulo.Name = "nudVelocidadeAngulo";
            this.nudVelocidadeAngulo.Size = new System.Drawing.Size(48, 20);
            this.nudVelocidadeAngulo.TabIndex = 55;
            this.nudVelocidadeAngulo.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudVelocidadeAngulo.ValueChanged += new System.EventHandler(this.tbxPVColisao_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(126, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 21);
            this.button1.TabIndex = 64;
            this.button1.Text = "PVs de Objetos";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // nudPVObstaculo
            // 
            this.nudPVObstaculo.Location = new System.Drawing.Point(72, 21);
            this.nudPVObstaculo.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudPVObstaculo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPVObstaculo.Name = "nudPVObstaculo";
            this.nudPVObstaculo.Size = new System.Drawing.Size(48, 20);
            this.nudPVObstaculo.TabIndex = 58;
            this.nudPVObstaculo.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudPVObstaculo.ValueChanged += new System.EventHandler(this.tbxPVColisao_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.DarkCyan;
            this.label9.Location = new System.Drawing.Point(123, 49);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(25, 13);
            this.label9.TabIndex = 54;
            this.label9.Text = "m/s";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nudPV);
            this.groupBox2.Controls.Add(this.label44);
            this.groupBox2.Controls.Add(this.lblKm);
            this.groupBox2.Controls.Add(this.label45);
            this.groupBox2.Controls.Add(this.nudVelocidade);
            this.groupBox2.Controls.Add(this.label34);
            this.groupBox2.Location = new System.Drawing.Point(12, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(328, 80);
            this.groupBox2.TabIndex = 66;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Veículo 1";
            // 
            // nudPV
            // 
            this.nudPV.Location = new System.Drawing.Point(79, 21);
            this.nudPV.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudPV.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPV.Name = "nudPV";
            this.nudPV.Size = new System.Drawing.Size(48, 20);
            this.nudPV.TabIndex = 50;
            this.nudPV.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPV.ValueChanged += new System.EventHandler(this.tbxPVColisao_TextChanged);
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(130, 49);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(25, 13);
            this.label44.TabIndex = 11;
            this.label44.Text = "m/s";
            // 
            // lblKm
            // 
            this.lblKm.AutoSize = true;
            this.lblKm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKm.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblKm.Location = new System.Drawing.Point(164, 49);
            this.lblKm.Name = "lblKm";
            this.lblKm.Size = new System.Drawing.Size(32, 13);
            this.lblKm.TabIndex = 63;
            this.lblKm.Text = "lblKm";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.Location = new System.Drawing.Point(13, 49);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(60, 13);
            this.label45.TabIndex = 9;
            this.label45.Text = "Velocidade";
            // 
            // nudVelocidade
            // 
            this.nudVelocidade.Location = new System.Drawing.Point(79, 47);
            this.nudVelocidade.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudVelocidade.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudVelocidade.Name = "nudVelocidade";
            this.nudVelocidade.Size = new System.Drawing.Size(48, 20);
            this.nudVelocidade.TabIndex = 52;
            this.nudVelocidade.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudVelocidade.ValueChanged += new System.EventHandler(this.tbxPVColisao_TextChanged);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(52, 23);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(21, 13);
            this.label34.TabIndex = 0;
            this.label34.Text = "PV";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.lblDanoTraseiro);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblDanoMaximo);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.label1234);
            this.panel1.Controls.Add(this.lblDanoLateral);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblDanoFrontal);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 89);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(817, 382);
            this.panel1.TabIndex = 12;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbxDesc2);
            this.groupBox1.Location = new System.Drawing.Point(10, 254);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(799, 114);
            this.groupBox1.TabIndex = 64;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Parada repentina e colisão";
            // 
            // tbxDesc2
            // 
            this.tbxDesc2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc2.Font = new System.Drawing.Font("Bahnschrift Condensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc2.Location = new System.Drawing.Point(6, 19);
            this.tbxDesc2.Name = "tbxDesc2";
            this.tbxDesc2.ReadOnly = true;
            this.tbxDesc2.Size = new System.Drawing.Size(787, 89);
            this.tbxDesc2.TabIndex = 0;
            this.tbxDesc2.Text = "";
            // 
            // lblDanoTraseiro
            // 
            this.lblDanoTraseiro.AutoSize = true;
            this.lblDanoTraseiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanoTraseiro.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDanoTraseiro.Location = new System.Drawing.Point(170, 69);
            this.lblDanoTraseiro.Name = "lblDanoTraseiro";
            this.lblDanoTraseiro.Size = new System.Drawing.Size(81, 13);
            this.lblDanoTraseiro.TabIndex = 63;
            this.lblDanoTraseiro.Text = "lblDanoTraseiro";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 13);
            this.label2.TabIndex = 62;
            this.label2.Text = "Dano em colisão traseira:";
            // 
            // lblDanoMaximo
            // 
            this.lblDanoMaximo.AutoSize = true;
            this.lblDanoMaximo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanoMaximo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDanoMaximo.Location = new System.Drawing.Point(13, 96);
            this.lblDanoMaximo.Name = "lblDanoMaximo";
            this.lblDanoMaximo.Size = new System.Drawing.Size(79, 13);
            this.lblDanoMaximo.TabIndex = 61;
            this.lblDanoMaximo.Text = "lblDanoMaximo";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tbxDesc);
            this.groupBox4.Location = new System.Drawing.Point(10, 121);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(799, 127);
            this.groupBox4.TabIndex = 59;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Atropelamento";
            // 
            // tbxDesc
            // 
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Bahnschrift Condensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(6, 19);
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(787, 102);
            this.tbxDesc.TabIndex = 0;
            this.tbxDesc.Text = "";
            // 
            // label1234
            // 
            this.label1234.AutoSize = true;
            this.label1234.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1234.Location = new System.Drawing.Point(13, 42);
            this.label1234.Name = "label1234";
            this.label1234.Size = new System.Drawing.Size(144, 13);
            this.label1234.TabIndex = 9;
            this.label1234.Text = "Dano em colisão lateral:";
            // 
            // lblDanoLateral
            // 
            this.lblDanoLateral.AutoSize = true;
            this.lblDanoLateral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanoLateral.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDanoLateral.Location = new System.Drawing.Point(163, 42);
            this.lblDanoLateral.Name = "lblDanoLateral";
            this.lblDanoLateral.Size = new System.Drawing.Size(75, 13);
            this.lblDanoLateral.TabIndex = 8;
            this.lblDanoLateral.Text = "lblDanoLateral";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Dano em colisão frontal:";
            // 
            // lblDanoFrontal
            // 
            this.lblDanoFrontal.AutoSize = true;
            this.lblDanoFrontal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanoFrontal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDanoFrontal.Location = new System.Drawing.Point(164, 15);
            this.lblDanoFrontal.Name = "lblDanoFrontal";
            this.lblDanoFrontal.Size = new System.Drawing.Size(75, 13);
            this.lblDanoFrontal.TabIndex = 2;
            this.lblDanoFrontal.Text = "lblDanoFrontal";
            // 
            // FormColisao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 471);
            this.Controls.Add(this.pnColisao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormColisao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Colisão e Atropelamento";
            this.pnColisao.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidadeAngulo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPVObstaculo)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidade)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnColisao;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label lblDanoFrontal;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudVelocidade;
        private System.Windows.Forms.NumericUpDown nudPV;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblAngulo;
        private System.Windows.Forms.NumericUpDown nudVelocidadeAngulo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudPVObstaculo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1234;
        private System.Windows.Forms.Label lblDanoLateral;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDanoTraseiro;
        private System.Windows.Forms.Label lblDanoMaximo;
        private System.Windows.Forms.Label lblKmO;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblKm;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox tbxDesc2;
        private System.Windows.Forms.RichTextBox tbxDesc;
    }
}
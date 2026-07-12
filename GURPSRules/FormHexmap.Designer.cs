namespace GURPSRules
{
    partial class formHexmap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnGerar = new System.Windows.Forms.Button();
            this.btnCarregarFundo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudTamanhoLado = new System.Windows.Forms.NumericUpDown();
            this.nudAltura = new System.Windows.Forms.NumericUpDown();
            this.nudLargura = new System.Windows.Forms.NumericUpDown();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnCorGrid = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanhoLado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLargura)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(823, 267);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(130, 30);
            this.btnSalvar.TabIndex = 2;
            this.btnSalvar.Text = "Salvar Imagem";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Location = new System.Drawing.Point(823, 231);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(130, 30);
            this.btnImprimir.TabIndex = 4;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnGerar
            // 
            this.btnGerar.Location = new System.Drawing.Point(820, 55);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(130, 30);
            this.btnGerar.TabIndex = 1;
            this.btnGerar.Text = "Gerar Grid";
            this.btnGerar.UseVisualStyleBackColor = true;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            // 
            // btnCarregarFundo
            // 
            this.btnCarregarFundo.Location = new System.Drawing.Point(820, 16);
            this.btnCarregarFundo.Name = "btnCarregarFundo";
            this.btnCarregarFundo.Size = new System.Drawing.Size(130, 30);
            this.btnCarregarFundo.TabIndex = 3;
            this.btnCarregarFundo.Text = "Carregar Fundo";
            this.btnCarregarFundo.UseVisualStyleBackColor = true;
            this.btnCarregarFundo.Click += new System.EventHandler(this.btnCarregarFundo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(820, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Lado do Hex";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(820, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Altura";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(820, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Largura";
            // 
            // nudTamanhoLado
            // 
            this.nudTamanhoLado.Location = new System.Drawing.Point(894, 91);
            this.nudTamanhoLado.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudTamanhoLado.Name = "nudTamanhoLado";
            this.nudTamanhoLado.Size = new System.Drawing.Size(56, 20);
            this.nudTamanhoLado.TabIndex = 11;
            this.nudTamanhoLado.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // nudAltura
            // 
            this.nudAltura.Location = new System.Drawing.Point(894, 121);
            this.nudAltura.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.nudAltura.Name = "nudAltura";
            this.nudAltura.Size = new System.Drawing.Size(56, 20);
            this.nudAltura.TabIndex = 12;
            this.nudAltura.Value = new decimal(new int[] {
            600,
            0,
            0,
            0});
            // 
            // nudLargura
            // 
            this.nudLargura.Location = new System.Drawing.Point(894, 151);
            this.nudLargura.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.nudLargura.Name = "nudLargura";
            this.nudLargura.Size = new System.Drawing.Size(56, 20);
            this.nudLargura.TabIndex = 13;
            this.nudLargura.Value = new decimal(new int[] {
            800,
            0,
            0,
            0});
            // 
            // btnCorGrid
            // 
            this.btnCorGrid.Location = new System.Drawing.Point(823, 177);
            this.btnCorGrid.Name = "btnCorGrid";
            this.btnCorGrid.Size = new System.Drawing.Size(130, 30);
            this.btnCorGrid.TabIndex = 14;
            this.btnCorGrid.Text = "Escolher a cor do Grid";
            this.btnCorGrid.UseVisualStyleBackColor = true;
            this.btnCorGrid.Click += new System.EventHandler(this.btnCorGrid_Click);
            // 
            // formHexmap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 622);
            this.Controls.Add(this.btnCorGrid);
            this.Controls.Add(this.nudLargura);
            this.Controls.Add(this.nudAltura);
            this.Controls.Add(this.nudTamanhoLado);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnCarregarFundo);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnGerar);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formHexmap";
            this.ShowIcon = false;
            this.Text = "Gerador de Hexmapa";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanhoLado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAltura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLargura)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.Button btnCarregarFundo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTamanhoLado;
        private System.Windows.Forms.NumericUpDown nudAltura;
        private System.Windows.Forms.NumericUpDown nudLargura;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnCorGrid;
    }
}

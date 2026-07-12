namespace GURPSRules
{
    partial class FormVerde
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
            this.pnParaleloDistante = new System.Windows.Forms.Panel();
            this.btnGerar = new System.Windows.Forms.Button();
            this.tbxAmbiente = new System.Windows.Forms.TextBox();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.nudTamanhoMaximo = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxBiomas = new System.Windows.Forms.ComboBox();
            this.nudAmbientes = new System.Windows.Forms.NumericUpDown();
            this.pnParaleloDistante.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanhoMaximo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmbientes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnParaleloDistante
            // 
            this.pnParaleloDistante.Controls.Add(this.btnGerar);
            this.pnParaleloDistante.Controls.Add(this.tbxAmbiente);
            this.pnParaleloDistante.Controls.Add(this.pictureBox);
            this.pnParaleloDistante.Controls.Add(this.nudTamanhoMaximo);
            this.pnParaleloDistante.Controls.Add(this.label1);
            this.pnParaleloDistante.Controls.Add(this.label2);
            this.pnParaleloDistante.Controls.Add(this.label4);
            this.pnParaleloDistante.Controls.Add(this.cbxBiomas);
            this.pnParaleloDistante.Controls.Add(this.nudAmbientes);
            this.pnParaleloDistante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnParaleloDistante.Location = new System.Drawing.Point(0, 0);
            this.pnParaleloDistante.Name = "pnParaleloDistante";
            this.pnParaleloDistante.Size = new System.Drawing.Size(865, 500);
            this.pnParaleloDistante.TabIndex = 53;
            // 
            // btnGerar
            // 
            this.btnGerar.Location = new System.Drawing.Point(177, 6);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(139, 47);
            this.btnGerar.TabIndex = 0;
            this.btnGerar.Text = "Gerar!";
            this.btnGerar.UseVisualStyleBackColor = true;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            // 
            // tbxAmbiente
            // 
            this.tbxAmbiente.Location = new System.Drawing.Point(12, 86);
            this.tbxAmbiente.Multiline = true;
            this.tbxAmbiente.Name = "tbxAmbiente";
            this.tbxAmbiente.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbxAmbiente.Size = new System.Drawing.Size(304, 406);
            this.tbxAmbiente.TabIndex = 53;
            // 
            // pictureBox
            // 
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox.Location = new System.Drawing.Point(322, 6);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(535, 486);
            this.pictureBox.TabIndex = 62;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDoubleClick);
            // 
            // nudTamanhoMaximo
            // 
            this.nudTamanhoMaximo.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTamanhoMaximo.Location = new System.Drawing.Point(124, 33);
            this.nudTamanhoMaximo.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudTamanhoMaximo.Name = "nudTamanhoMaximo";
            this.nudTamanhoMaximo.Size = new System.Drawing.Size(47, 20);
            this.nudTamanhoMaximo.TabIndex = 64;
            this.nudTamanhoMaximo.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Bioma do Verde:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 13);
            this.label2.TabIndex = 63;
            this.label2.Text = "Tamanho máximo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(49, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ambientes:";
            // 
            // cbxBiomas
            // 
            this.cbxBiomas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBiomas.FormattingEnabled = true;
            this.cbxBiomas.Items.AddRange(new object[] {
            "Oa",
            "Litoral Sul",
            "Cerrano",
            "Desértica",
            "Pradarias",
            "Tundra",
            "Antu",
            "Montanhas"});
            this.cbxBiomas.Location = new System.Drawing.Point(124, 59);
            this.cbxBiomas.Name = "cbxBiomas";
            this.cbxBiomas.Size = new System.Drawing.Size(192, 21);
            this.cbxBiomas.TabIndex = 35;
            this.cbxBiomas.SelectedIndexChanged += new System.EventHandler(this.cbxQuantum_SelectedIndexChanged);
            // 
            // nudAmbientes
            // 
            this.nudAmbientes.Location = new System.Drawing.Point(124, 6);
            this.nudAmbientes.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.nudAmbientes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAmbientes.Name = "nudAmbientes";
            this.nudAmbientes.Size = new System.Drawing.Size(47, 20);
            this.nudAmbientes.TabIndex = 61;
            this.nudAmbientes.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudAmbientes.ValueChanged += new System.EventHandler(this.nudAmbientes_ValueChanged);
            // 
            // FormVerde
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 500);
            this.Controls.Add(this.pnParaleloDistante);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "FormVerde";
            this.Text = "Cenas aleatórias no Verde";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormVerde_FormClosing);
            this.pnParaleloDistante.ResumeLayout(false);
            this.pnParaleloDistante.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTamanhoMaximo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmbientes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnParaleloDistante;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxBiomas;
        private System.Windows.Forms.NumericUpDown nudAmbientes;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.NumericUpDown nudTamanhoMaximo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxAmbiente;
    }
}
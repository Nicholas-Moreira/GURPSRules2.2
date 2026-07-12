namespace GURPSRules
{
    partial class FormAnagramas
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
            this.lbxAnagramas = new System.Windows.Forms.ListBox();
            this.lblResultados = new System.Windows.Forms.Label();
            this.lbxResultados = new System.Windows.Forms.ListBox();
            this.lblAnagramas = new System.Windows.Forms.Label();
            this.tbxPalavra = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxBusca = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbxAnagramas
            // 
            this.lbxAnagramas.FormattingEnabled = true;
            this.lbxAnagramas.Location = new System.Drawing.Point(12, 63);
            this.lbxAnagramas.Name = "lbxAnagramas";
            this.lbxAnagramas.Size = new System.Drawing.Size(120, 303);
            this.lbxAnagramas.TabIndex = 0;
            // 
            // lblResultados
            // 
            this.lblResultados.AutoSize = true;
            this.lblResultados.Location = new System.Drawing.Point(341, 63);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(13, 13);
            this.lblResultados.TabIndex = 1;
            this.lblResultados.Text = "0";
            // 
            // lbxResultados
            // 
            this.lbxResultados.FormattingEnabled = true;
            this.lbxResultados.Location = new System.Drawing.Point(215, 63);
            this.lbxResultados.Name = "lbxResultados";
            this.lbxResultados.Size = new System.Drawing.Size(120, 303);
            this.lbxResultados.TabIndex = 2;
            // 
            // lblAnagramas
            // 
            this.lblAnagramas.AutoSize = true;
            this.lblAnagramas.Location = new System.Drawing.Point(138, 63);
            this.lblAnagramas.Name = "lblAnagramas";
            this.lblAnagramas.Size = new System.Drawing.Size(13, 13);
            this.lblAnagramas.TabIndex = 3;
            this.lblAnagramas.Text = "0";
            // 
            // tbxPalavra
            // 
            this.tbxPalavra.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbxPalavra.Location = new System.Drawing.Point(12, 25);
            this.tbxPalavra.Name = "tbxPalavra";
            this.tbxPalavra.Size = new System.Drawing.Size(120, 20);
            this.tbxPalavra.TabIndex = 4;
            this.tbxPalavra.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Palavra (max. de 8 caracteres)";
            // 
            // tbxBusca
            // 
            this.tbxBusca.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbxBusca.Location = new System.Drawing.Point(215, 25);
            this.tbxBusca.Name = "tbxBusca";
            this.tbxBusca.Size = new System.Drawing.Size(120, 20);
            this.tbxBusca.TabIndex = 6;
            this.tbxBusca.TextChanged += new System.EventHandler(this.tbxBusca_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(212, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Busca de Resultados";
            // 
            // FormAnagramas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(388, 386);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbxBusca);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxPalavra);
            this.Controls.Add(this.lblAnagramas);
            this.Controls.Add(this.lbxResultados);
            this.Controls.Add(this.lblResultados);
            this.Controls.Add(this.lbxAnagramas);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAnagramas";
            this.ShowIcon = false;
            this.Text = "Gerador de Anagramas";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbxAnagramas;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.ListBox lbxResultados;
        private System.Windows.Forms.Label lblAnagramas;
        private System.Windows.Forms.TextBox tbxPalavra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxBusca;
        private System.Windows.Forms.Label label2;
    }
}
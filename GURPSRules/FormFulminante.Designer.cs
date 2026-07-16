namespace GURPSRules
{
    partial class FormFulminante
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.nudResultado = new System.Windows.Forms.NumericUpDown();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResultado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.AutoSize = true;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.nudResultado);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(730, 481);
            this.panel2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(269, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Selecione o resultado rolado e confira o que aconteceu";
            // 
            // nudResultado
            // 
            this.nudResultado.Location = new System.Drawing.Point(286, 11);
            this.nudResultado.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudResultado.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudResultado.Name = "nudResultado";
            this.nudResultado.Size = new System.Drawing.Size(39, 20);
            this.nudResultado.TabIndex = 0;
            this.nudResultado.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudResultado.ValueChanged += new System.EventHandler(this.nudResultado_ValueChanged);
            // 
            // dgvResultados
            // 
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvResultados.Location = new System.Drawing.Point(0, 38);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.Size = new System.Drawing.Size(730, 443);
            this.dgvResultados.TabIndex = 0;
            // 
            // FormFulminante
            // 
            this.ClientSize = new System.Drawing.Size(730, 481);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormFulminante";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Golpes Fulminates, Falhas Críticas e Ferimentos Especiais";
            this.Load += new System.EventHandler(this.FormFulminante_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResultado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudRolagem;
        private System.Windows.Forms.DataGridView dgvFulminante;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudResultado;
    }
}
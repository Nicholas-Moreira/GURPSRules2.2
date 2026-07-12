namespace GURPSRules
{
    partial class FormDorCronica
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
            this.lblCusto = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFrequencia = new System.Windows.Forms.Label();
            this.cbxFrequencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblIntervalo = new System.Windows.Forms.Label();
            this.cbxIntervalo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblGravidade = new System.Windows.Forms.Label();
            this.cbxGravidade = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(51, 101);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(18, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "-5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Location = new System.Drawing.Point(440, 69);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(18, 13);
            this.lblFrequencia.TabIndex = 19;
            this.lblFrequencia.Text = "x1";
            // 
            // cbxFrequencia
            // 
            this.cbxFrequencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFrequencia.FormattingEnabled = true;
            this.cbxFrequencia.Items.AddRange(new object[] {
            "O ataque ocorre com um resultado menor ou igual a 15 (x3)",
            "O ataque ocorre com um resultado menor ou igual a 12 (x2)",
            "O ataque ocorre com um resultado menor ou igual a 9 (x1)",
            "O ataque ocorre com um resultado menor ou igual a 6 (x0,5)"});
            this.cbxFrequencia.Location = new System.Drawing.Point(71, 66);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(363, 21);
            this.cbxFrequencia.TabIndex = 18;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxGravidade_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Frequência";
            // 
            // lblIntervalo
            // 
            this.lblIntervalo.AutoSize = true;
            this.lblIntervalo.Location = new System.Drawing.Point(440, 42);
            this.lblIntervalo.Name = "lblIntervalo";
            this.lblIntervalo.Size = new System.Drawing.Size(18, 13);
            this.lblIntervalo.TabIndex = 16;
            this.lblIntervalo.Text = "x1";
            // 
            // cbxIntervalo
            // 
            this.cbxIntervalo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIntervalo.FormattingEnabled = true;
            this.cbxIntervalo.Items.AddRange(new object[] {
            "1 hora (x0,5)",
            "2 horas (x1)",
            "4 horas (x1,5)",
            "8 horas (x2)"});
            this.cbxIntervalo.Location = new System.Drawing.Point(71, 39);
            this.cbxIntervalo.Name = "cbxIntervalo";
            this.cbxIntervalo.Size = new System.Drawing.Size(363, 21);
            this.cbxIntervalo.TabIndex = 15;
            this.cbxIntervalo.DropDownClosed += new System.EventHandler(this.cbxGravidade_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Intervalo";
            // 
            // lblGravidade
            // 
            this.lblGravidade.AutoSize = true;
            this.lblGravidade.Location = new System.Drawing.Point(440, 15);
            this.lblGravidade.Name = "lblGravidade";
            this.lblGravidade.Size = new System.Drawing.Size(16, 13);
            this.lblGravidade.TabIndex = 13;
            this.lblGravidade.Text = "-5";
            // 
            // cbxGravidade
            // 
            this.cbxGravidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGravidade.FormattingEnabled = true;
            this.cbxGravidade.Items.AddRange(new object[] {
            "Moderada: Penalidade de -2 nos testes de DX, IQ e Autocontrole (-5)",
            "Grave: Penalidade de -4 nos testes de DX, IQ e Autocontrole (-10)",
            "Excruciante: Penalidade de -6 nos testes de DX, IQ e Autocontrole (-15)"});
            this.cbxGravidade.Location = new System.Drawing.Point(71, 12);
            this.cbxGravidade.Name = "cbxGravidade";
            this.cbxGravidade.Size = new System.Drawing.Size(363, 21);
            this.cbxGravidade.TabIndex = 12;
            this.cbxGravidade.DropDownClosed += new System.EventHandler(this.cbxGravidade_DropDownClosed);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Gravidade";
            // 
            // FormDorCronica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 135);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblIntervalo);
            this.Controls.Add(this.cbxIntervalo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblGravidade);
            this.Controls.Add(this.cbxGravidade);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDorCronica";
            this.ShowIcon = false;
            this.Text = "Calculadora de Dor Crônica";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblIntervalo;
        private System.Windows.Forms.ComboBox cbxIntervalo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblGravidade;
        private System.Windows.Forms.ComboBox cbxGravidade;
        private System.Windows.Forms.Label label1;
    }
}
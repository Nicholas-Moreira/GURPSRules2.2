namespace GURPSRules
{
    partial class FormDependencia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDependencia));
            this.lblCusto = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFrequencia = new System.Windows.Forms.Label();
            this.cbxFrequencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblRaridade = new System.Windows.Forms.Label();
            this.cbxRaridade = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ckIlegal = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ckEnvelhecimento = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(52, 11);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 34;
            this.lblCusto.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 33;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Location = new System.Drawing.Point(585, 63);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(18, 13);
            this.lblFrequencia.TabIndex = 32;
            this.lblFrequencia.Text = "x1";
            // 
            // cbxFrequencia
            // 
            this.cbxFrequencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFrequencia.FormattingEnabled = true;
            this.cbxFrequencia.Items.AddRange(new object[] {
            "Constante: Perda de 1 PV/min sem o item (x5)",
            "De hora em hora: Perda de 1 PV a cada 10 min sem a dose horária do item (x4)",
            "Diária: Perda de 1 PV/hora sem a dose diária do item (x3)",
            "Semanal: Perda de 1 PV a cada 6 horas sem a dose semanal (x2)",
            "Mensal: Perda de 1 PV/dia sem a dose mensal (x1)",
            "Trimestral: Perda de 1 PV a cada 3 dias sem a dose trimestral (x1/3, ignore fraçõ" +
                "es)",
            "Anual: Perda de 1 PV a cada duas semanas sem a dose anual) (x1/10, ignore frações" +
                ")"});
            this.cbxFrequencia.Location = new System.Drawing.Point(75, 60);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(506, 21);
            this.cbxFrequencia.TabIndex = 31;
            this.cbxFrequencia.SelectedIndexChanged += new System.EventHandler(this.cbxRaridade_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 30;
            this.label5.Text = "Frequência";
            // 
            // lblRaridade
            // 
            this.lblRaridade.AutoSize = true;
            this.lblRaridade.Location = new System.Drawing.Point(587, 9);
            this.lblRaridade.Name = "lblRaridade";
            this.lblRaridade.Size = new System.Drawing.Size(16, 13);
            this.lblRaridade.TabIndex = 26;
            this.lblRaridade.Text = "-5";
            // 
            // cbxRaridade
            // 
            this.cbxRaridade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxRaridade.FormattingEnabled = true;
            this.cbxRaridade.Items.AddRange(new object[] {
            "Rara: Não pode ser comprado; deve ser encontrado ou fabricado [-30]",
            "Ocasional: Muito caro ou difícil de encontrar [-20]",
            "Comum: Caro e de certa forma difícil de encontrar [-10]",
            "Muito Comum: Disponível quase em todo lugar [-5]"});
            this.cbxRaridade.Location = new System.Drawing.Point(75, 6);
            this.cbxRaridade.Name = "cbxRaridade";
            this.cbxRaridade.Size = new System.Drawing.Size(506, 21);
            this.cbxRaridade.TabIndex = 25;
            this.cbxRaridade.SelectedIndexChanged += new System.EventHandler(this.cbxRaridade_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "Raridade";
            // 
            // ckIlegal
            // 
            this.ckIlegal.AutoSize = true;
            this.ckIlegal.Location = new System.Drawing.Point(75, 33);
            this.ckIlegal.Name = "ckIlegal";
            this.ckIlegal.Size = new System.Drawing.Size(159, 17);
            this.ckIlegal.TabIndex = 37;
            this.ckIlegal.Text = "Item ilegal na campanha (-5)";
            this.ckIlegal.UseVisualStyleBackColor = true;
            this.ckIlegal.CheckedChanged += new System.EventHandler(this.cbxRaridade_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label3.Location = new System.Drawing.Point(72, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(557, 52);
            this.label3.TabIndex = 38;
            this.label3.Text = resources.GetString("label3.Text");
            // 
            // ckEnvelhecimento
            // 
            this.ckEnvelhecimento.AutoSize = true;
            this.ckEnvelhecimento.Location = new System.Drawing.Point(75, 139);
            this.ckEnvelhecimento.Name = "ckEnvelhecimento";
            this.ckEnvelhecimento.Size = new System.Drawing.Size(401, 17);
            this.ckEnvelhecimento.TabIndex = 39;
            this.ckEnvelhecimento.Text = "Envelhecimento: A cada 1 PV perdido, perde-se também 2 anos de vida (+30%)";
            this.ckEnvelhecimento.UseVisualStyleBackColor = true;
            this.ckEnvelhecimento.CheckedChanged += new System.EventHandler(this.cbxRaridade_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblCusto);
            this.panel1.Location = new System.Drawing.Point(15, 175);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(609, 37);
            this.panel1.TabIndex = 40;
            // 
            // FormDependencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 228);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ckEnvelhecimento);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ckIlegal);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblRaridade);
            this.Controls.Add(this.cbxRaridade);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDependencia";
            this.ShowIcon = false;
            this.Text = "Calculadora de Dependência";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRaridade;
        private System.Windows.Forms.ComboBox cbxRaridade;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckIlegal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ckEnvelhecimento;
        private System.Windows.Forms.Panel panel1;
    }
}
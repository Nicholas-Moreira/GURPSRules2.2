namespace GURPSRules
{
    partial class FormCombateDesarmado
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbxDesarmados = new System.Windows.Forms.ComboBox();
            this.cbxAgarrar = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxAgarrado = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pnDesarmado = new System.Windows.Forms.Panel();
            this.rtb = new System.Windows.Forms.RichTextBox();
            this.pnAgarrar = new System.Windows.Forms.Panel();
            this.rtbAgarrado = new System.Windows.Forms.RichTextBox();
            this.rtbAgarrar = new System.Windows.Forms.RichTextBox();
            this.pnDesarmado.SuspendLayout();
            this.pnAgarrar.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecione a opção";
            // 
            // cbxDesarmados
            // 
            this.cbxDesarmados.FormattingEnabled = true;
            this.cbxDesarmados.Items.AddRange(new object[] {
            "Golpear",
            "Segurar",
            "Agarrar",
            "Encontrão",
            "Encontrão com Veículo ou Montaria",
            "Voadora",
            "Acometida",
            "Arremetida com Escudo",
            "Empurrão"});
            this.cbxDesarmados.Location = new System.Drawing.Point(11, 28);
            this.cbxDesarmados.Name = "cbxDesarmados";
            this.cbxDesarmados.Size = new System.Drawing.Size(234, 21);
            this.cbxDesarmados.TabIndex = 1;
            this.cbxDesarmados.SelectedIndexChanged += new System.EventHandler(this.cbxDesarmados_SelectedIndexChanged);
            // 
            // cbxAgarrar
            // 
            this.cbxAgarrar.FormattingEnabled = true;
            this.cbxAgarrar.Items.AddRange(new object[] {
            "Derrubar",
            "Imobilizar",
            "Asfixiar ou Estrangular",
            "Aplicar Mata-Leão",
            "Aplicar Chave de Braço",
            "Aplicar Torção de Pescoço ou Membro",
            "Morder",
            "Usar Golpeador C ou C,1",
            "Realizar uma Ação Livre"});
            this.cbxAgarrar.Location = new System.Drawing.Point(11, 27);
            this.cbxAgarrar.Name = "cbxAgarrar";
            this.cbxAgarrar.Size = new System.Drawing.Size(234, 21);
            this.cbxAgarrar.TabIndex = 3;
            this.cbxAgarrar.SelectedIndexChanged += new System.EventHandler(this.cbxAgarrar_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ações após Agarrar";
            // 
            // cbxAgarrado
            // 
            this.cbxAgarrado.FormattingEnabled = true;
            this.cbxAgarrado.Items.AddRange(new object[] {
            "Atacar ou Ataque Total",
            "Preparar",
            "Desvancilhar-se"});
            this.cbxAgarrado.Location = new System.Drawing.Point(11, 165);
            this.cbxAgarrado.Name = "cbxAgarrado";
            this.cbxAgarrado.Size = new System.Drawing.Size(234, 21);
            this.cbxAgarrado.TabIndex = 5;
            this.cbxAgarrado.SelectedIndexChanged += new System.EventHandler(this.cbxAgarrado_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ações após ser Agarrado";
            // 
            // pnDesarmado
            // 
            this.pnDesarmado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnDesarmado.Controls.Add(this.rtb);
            this.pnDesarmado.Controls.Add(this.cbxDesarmados);
            this.pnDesarmado.Controls.Add(this.label1);
            this.pnDesarmado.Location = new System.Drawing.Point(12, 12);
            this.pnDesarmado.Name = "pnDesarmado";
            this.pnDesarmado.Size = new System.Drawing.Size(776, 259);
            this.pnDesarmado.TabIndex = 9;
            // 
            // rtb
            // 
            this.rtb.Location = new System.Drawing.Point(11, 55);
            this.rtb.Name = "rtb";
            this.rtb.Size = new System.Drawing.Size(759, 199);
            this.rtb.TabIndex = 7;
            this.rtb.Text = "";
            // 
            // pnAgarrar
            // 
            this.pnAgarrar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnAgarrar.Controls.Add(this.rtbAgarrado);
            this.pnAgarrar.Controls.Add(this.rtbAgarrar);
            this.pnAgarrar.Controls.Add(this.cbxAgarrar);
            this.pnAgarrar.Controls.Add(this.label2);
            this.pnAgarrar.Controls.Add(this.label3);
            this.pnAgarrar.Controls.Add(this.cbxAgarrado);
            this.pnAgarrar.Location = new System.Drawing.Point(12, 277);
            this.pnAgarrar.Name = "pnAgarrar";
            this.pnAgarrar.Size = new System.Drawing.Size(776, 289);
            this.pnAgarrar.TabIndex = 10;
            this.pnAgarrar.Visible = false;
            // 
            // rtbAgarrado
            // 
            this.rtbAgarrado.Location = new System.Drawing.Point(11, 192);
            this.rtbAgarrado.Name = "rtbAgarrado";
            this.rtbAgarrado.Size = new System.Drawing.Size(758, 87);
            this.rtbAgarrado.TabIndex = 9;
            this.rtbAgarrado.Text = "";
            // 
            // rtbAgarrar
            // 
            this.rtbAgarrar.Location = new System.Drawing.Point(11, 52);
            this.rtbAgarrar.Name = "rtbAgarrar";
            this.rtbAgarrar.Size = new System.Drawing.Size(758, 87);
            this.rtbAgarrar.TabIndex = 8;
            this.rtbAgarrar.Text = "";
            // 
            // FormCombateDesarmado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 579);
            this.Controls.Add(this.pnAgarrar);
            this.Controls.Add(this.pnDesarmado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormCombateDesarmado";
            this.ShowIcon = false;
            this.Text = "Combate Desarmado";
            this.pnDesarmado.ResumeLayout(false);
            this.pnDesarmado.PerformLayout();
            this.pnAgarrar.ResumeLayout(false);
            this.pnAgarrar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxDesarmados;
        private System.Windows.Forms.ComboBox cbxAgarrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxAgarrado;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnDesarmado;
        private System.Windows.Forms.Panel pnAgarrar;
        private System.Windows.Forms.RichTextBox rtb;
        private System.Windows.Forms.RichTextBox rtbAgarrar;
        private System.Windows.Forms.RichTextBox rtbAgarrado;
    }
}
namespace GURPSRules
{
    partial class FormInimigos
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
            this.cbxPoder = new System.Windows.Forms.ComboBox();
            this.lblPoder = new System.Windows.Forms.Label();
            this.lblIntencao = new System.Windows.Forms.Label();
            this.cbxIntencao = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFrequencia = new System.Windows.Forms.Label();
            this.cbxFrequencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Poder";
            // 
            // cbxPoder
            // 
            this.cbxPoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPoder.FormattingEnabled = true;
            this.cbxPoder.Items.AddRange(new object[] {
            "Inimigo com 50% dos pontos do PdJ (-5)",
            "Inimigo com 100% dos pontos do PdJ (-10)",
            "Inimigo com 150% dos pontos do PdJ (-20)",
            "Grupo de 3 a 5 Inimigos comuns (-10)",
            "Grupo de 6 a 20 Inimigos comuns (-20)",
            "Grupo de 21 a 1000 Inimigos comuns (-30)",
            "Grupo de 6 a 20 Inimigos formidáveis (-30)",
            "Inimigo é um Governo ou Supergrupo (-40)"});
            this.cbxPoder.Location = new System.Drawing.Point(69, 11);
            this.cbxPoder.Name = "cbxPoder";
            this.cbxPoder.Size = new System.Drawing.Size(255, 21);
            this.cbxPoder.TabIndex = 1;
            this.cbxPoder.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // lblPoder
            // 
            this.lblPoder.AutoSize = true;
            this.lblPoder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoder.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblPoder.Location = new System.Drawing.Point(330, 16);
            this.lblPoder.Name = "lblPoder";
            this.lblPoder.Size = new System.Drawing.Size(18, 13);
            this.lblPoder.TabIndex = 2;
            this.lblPoder.Text = "-5";
            // 
            // lblIntencao
            // 
            this.lblIntencao.AutoSize = true;
            this.lblIntencao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIntencao.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblIntencao.Location = new System.Drawing.Point(330, 43);
            this.lblIntencao.Name = "lblIntencao";
            this.lblIntencao.Size = new System.Drawing.Size(20, 13);
            this.lblIntencao.TabIndex = 5;
            this.lblIntencao.Text = "x1";
            // 
            // cbxIntencao
            // 
            this.cbxIntencao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIntencao.FormattingEnabled = true;
            this.cbxIntencao.Items.AddRange(new object[] {
            "Observador (x1/4)",
            "Rival (x1/2)",
            "Perseguidor (x1)"});
            this.cbxIntencao.Location = new System.Drawing.Point(69, 38);
            this.cbxIntencao.Name = "cbxIntencao";
            this.cbxIntencao.Size = new System.Drawing.Size(255, 21);
            this.cbxIntencao.TabIndex = 4;
            this.cbxIntencao.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Intenção";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrequencia.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblFrequencia.Location = new System.Drawing.Point(330, 70);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(20, 13);
            this.lblFrequencia.TabIndex = 8;
            this.lblFrequencia.Text = "x1";
            // 
            // cbxFrequencia
            // 
            this.cbxFrequencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFrequencia.FormattingEnabled = true;
            this.cbxFrequencia.Items.AddRange(new object[] {
            "Constantemente (sem teste) (x4)",
            "Quase todo o tempo (15 ou menos) (x3)",
            "Bastante frequência (12 ou menos) (x2)",
            "Com frequência (9 ou menos) (x1)",
            "Esporadicamente (6 ou menos) (x1/2)"});
            this.cbxFrequencia.Location = new System.Drawing.Point(69, 65);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(255, 21);
            this.cbxFrequencia.TabIndex = 7;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Frequência";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Custo:";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(61, 129);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(18, 13);
            this.lblCusto.TabIndex = 10;
            this.lblCusto.Text = "-5";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cbxPoder);
            this.panel1.Controls.Add(this.lblPoder);
            this.panel1.Controls.Add(this.lblFrequencia);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbxFrequencia);
            this.panel1.Controls.Add(this.cbxIntencao);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblIntencao);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(377, 98);
            this.panel1.TabIndex = 11;
            // 
            // FormInimigos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 164);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormInimigos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Calculadora de Inimigos";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxPoder;
        private System.Windows.Forms.Label lblPoder;
        private System.Windows.Forms.Label lblIntencao;
        private System.Windows.Forms.ComboBox cbxIntencao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Panel panel1;
    }
}
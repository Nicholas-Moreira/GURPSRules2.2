namespace GURPSRules
{
    partial class FormReputacao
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
            this.cbxReacao = new System.Windows.Forms.ComboBox();
            this.lblReacao = new System.Windows.Forms.Label();
            this.cbxPessoas = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPessoas = new System.Windows.Forms.Label();
            this.cbxFrequencia = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFrequencia = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Modificador de Reação";
            // 
            // cbxReacao
            // 
            this.cbxReacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReacao.FormattingEnabled = true;
            this.cbxReacao.Items.AddRange(new object[] {
            "+4",
            "+3",
            "+2",
            "+1",
            "0",
            "-1",
            "-2",
            "-3",
            "-4"});
            this.cbxReacao.Location = new System.Drawing.Point(176, 11);
            this.cbxReacao.Name = "cbxReacao";
            this.cbxReacao.Size = new System.Drawing.Size(45, 21);
            this.cbxReacao.TabIndex = 1;
            this.cbxReacao.DropDownClosed += new System.EventHandler(this.cbxReacao_DropDownClosed);
            // 
            // lblReacao
            // 
            this.lblReacao.AutoSize = true;
            this.lblReacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReacao.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblReacao.Location = new System.Drawing.Point(227, 14);
            this.lblReacao.Name = "lblReacao";
            this.lblReacao.Size = new System.Drawing.Size(21, 13);
            this.lblReacao.TabIndex = 2;
            this.lblReacao.Text = "10";
            // 
            // cbxPessoas
            // 
            this.cbxPessoas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPessoas.FormattingEnabled = true;
            this.cbxPessoas.Items.AddRange(new object[] {
            "Quase todas as pessoas do cenário (menos indivíduos de outros universos) (x1)",
            "Todas as pessoas do cenário, exceto um grupo grande (ex.: todos, exceto os france" +
                "ses ou elfos) (x2/3)",
            "Um grupo grande de pessoas (ex.: todos de uma seita, todos os mercadores, todos o" +
                "s mercenários) (x1/2)",
            "Um grupo pequeno (todos os sacerdotes de Wazoo, todos os alfabetizados da Inglate" +
                "rra do sec. XII) (x1/3)",
            "Grupo pequeno demais, ou quase sem chances de ser visto durante a aventura (x0)"});
            this.cbxPessoas.Location = new System.Drawing.Point(176, 38);
            this.cbxPessoas.Name = "cbxPessoas";
            this.cbxPessoas.Size = new System.Drawing.Size(525, 21);
            this.cbxPessoas.TabIndex = 4;
            this.cbxPessoas.DropDownClosed += new System.EventHandler(this.cbxReacao_DropDownClosed);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Pessoas Afetadas";
            // 
            // lblPessoas
            // 
            this.lblPessoas.AutoSize = true;
            this.lblPessoas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPessoas.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblPessoas.Location = new System.Drawing.Point(707, 41);
            this.lblPessoas.Name = "lblPessoas";
            this.lblPessoas.Size = new System.Drawing.Size(20, 13);
            this.lblPessoas.TabIndex = 5;
            this.lblPessoas.Text = "x1";
            // 
            // cbxFrequencia
            // 
            this.cbxFrequencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFrequencia.FormattingEnabled = true;
            this.cbxFrequencia.Items.AddRange(new object[] {
            "O tempo todo (x1)",
            "De vez em quando (resultado menor ou igual a 10) (x1/2)",
            "Ocasionalmente (resultado menor ou igual a 7) (x1/3)"});
            this.cbxFrequencia.Location = new System.Drawing.Point(176, 66);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(525, 21);
            this.cbxFrequencia.TabIndex = 7;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxReacao_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Frq. de Reconhecimento";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(55, 118);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(21, 13);
            this.lblCusto.TabIndex = 23;
            this.lblCusto.Text = "10";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrequencia.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblFrequencia.Location = new System.Drawing.Point(707, 69);
            this.lblFrequencia.Name = "lblFrequencia";
            this.lblFrequencia.Size = new System.Drawing.Size(20, 13);
            this.lblFrequencia.TabIndex = 24;
            this.lblFrequencia.Text = "x1";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblFrequencia);
            this.panel1.Controls.Add(this.cbxReacao);
            this.panel1.Controls.Add(this.lblReacao);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxFrequencia);
            this.panel1.Controls.Add(this.cbxPessoas);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblPessoas);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(744, 96);
            this.panel1.TabIndex = 25;
            // 
            // FormReputacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 149);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormReputacao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Calculadora de Reputações";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxReacao;
        private System.Windows.Forms.Label lblReacao;
        private System.Windows.Forms.ComboBox cbxPessoas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPessoas;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.Panel panel1;
    }
}
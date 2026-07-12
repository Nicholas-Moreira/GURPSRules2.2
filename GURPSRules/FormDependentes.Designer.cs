namespace GURPSRules
{
    partial class FormDependentes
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
            this.lblIntencao = new System.Windows.Forms.Label();
            this.cbxImportancia = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPoder = new System.Windows.Forms.Label();
            this.cbxPoder = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(55, 95);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(18, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "-5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Location = new System.Drawing.Point(336, 60);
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
            "Constantemente (sem teste) (x4)",
            "Quase todo o tempo (15 ou menos) (x3)",
            "Bastante frequência (12 ou menos) (x2)",
            "Com frequência (9 ou menos) (x1)",
            "Esporadicamente (6 ou menos) (x1/2)"});
            this.cbxFrequencia.Location = new System.Drawing.Point(75, 60);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(255, 21);
            this.cbxFrequencia.TabIndex = 18;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxFrequencia_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Frequência";
            // 
            // lblIntencao
            // 
            this.lblIntencao.AutoSize = true;
            this.lblIntencao.Location = new System.Drawing.Point(336, 33);
            this.lblIntencao.Name = "lblIntencao";
            this.lblIntencao.Size = new System.Drawing.Size(18, 13);
            this.lblIntencao.TabIndex = 16;
            this.lblIntencao.Text = "x1";
            // 
            // cbxImportancia
            // 
            this.cbxImportancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxImportancia.FormattingEnabled = true;
            this.cbxImportancia.Items.AddRange(new object[] {
            "Empregado ou Conhecido (x1/2)",
            "Amigo (x1)",
            "Ser Amado (x2)"});
            this.cbxImportancia.Location = new System.Drawing.Point(75, 33);
            this.cbxImportancia.Name = "cbxImportancia";
            this.cbxImportancia.Size = new System.Drawing.Size(255, 21);
            this.cbxImportancia.TabIndex = 15;
            this.cbxImportancia.DropDownClosed += new System.EventHandler(this.cbxFrequencia_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Importância";
            // 
            // lblPoder
            // 
            this.lblPoder.AutoSize = true;
            this.lblPoder.Location = new System.Drawing.Point(336, 6);
            this.lblPoder.Name = "lblPoder";
            this.lblPoder.Size = new System.Drawing.Size(16, 13);
            this.lblPoder.TabIndex = 13;
            this.lblPoder.Text = "-5";
            // 
            // cbxPoder
            // 
            this.cbxPoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPoder.FormattingEnabled = true;
            this.cbxPoder.Items.AddRange(new object[] {
            "Dependente com até 100% dos pontos do PdJ (-1)",
            "Dependente com até 75% dos pontos do PdJ (-2)",
            "Dependente com até 50% dos pontos do PdJ (-5)",
            "Dependente com até 25% dos pontos do PdJ (-10)",
            "Dependente com 0 ponto ou menos (-15)"});
            this.cbxPoder.Location = new System.Drawing.Point(75, 6);
            this.cbxPoder.Name = "cbxPoder";
            this.cbxPoder.Size = new System.Drawing.Size(255, 21);
            this.cbxPoder.TabIndex = 12;
            this.cbxPoder.DropDownClosed += new System.EventHandler(this.cbxFrequencia_DropDownClosed);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Poder";
            // 
            // FormDependentes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 127);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblIntencao);
            this.Controls.Add(this.cbxImportancia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPoder);
            this.Controls.Add(this.cbxPoder);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDependentes";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Calculadora de Dependentes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFrequencia;
        private System.Windows.Forms.ComboBox cbxFrequencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblIntencao;
        private System.Windows.Forms.ComboBox cbxImportancia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPoder;
        private System.Windows.Forms.ComboBox cbxPoder;
        private System.Windows.Forms.Label label1;
    }
}
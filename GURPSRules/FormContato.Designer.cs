namespace GURPSRules
{
    partial class FormContato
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
            this.cbxConfiabilidade = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPoder = new System.Windows.Forms.Label();
            this.cbxNH = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ckSobrenatural = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCusto.Location = new System.Drawing.Point(52, 94);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 21;
            this.lblCusto.Text = "1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Custo:";
            // 
            // lblFrequencia
            // 
            this.lblFrequencia.AutoSize = true;
            this.lblFrequencia.Location = new System.Drawing.Point(333, 59);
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
            this.cbxFrequencia.Location = new System.Drawing.Point(88, 59);
            this.cbxFrequencia.Name = "cbxFrequencia";
            this.cbxFrequencia.Size = new System.Drawing.Size(239, 21);
            this.cbxFrequencia.TabIndex = 18;
            this.cbxFrequencia.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Frequência";
            // 
            // lblIntencao
            // 
            this.lblIntencao.AutoSize = true;
            this.lblIntencao.Location = new System.Drawing.Point(697, 35);
            this.lblIntencao.Name = "lblIntencao";
            this.lblIntencao.Size = new System.Drawing.Size(18, 13);
            this.lblIntencao.TabIndex = 16;
            this.lblIntencao.Text = "x1";
            // 
            // cbxConfiabilidade
            // 
            this.cbxConfiabilidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxConfiabilidade.FormattingEnabled = true;
            this.cbxConfiabilidade.Items.AddRange(new object[] {
            "100% confiável! Numa Falha Crítica, ele dirá \"Não sei\"; numa falha comum, consegu" +
                "irá a informação em 1d dias. (x3)",
            "Razoavelmente confiável. Numa Falha Crítica, ele mentirá; numa falha comum, repit" +
                "a o teste pode em 1d dias. (x2)",
            "Meio confiável. Numa falha comum, não sabe de nada; numa Falha Crítica, mentirá e" +
                " provocará problemas. (x1)",
            "Não confiável. Reduza em 2 pontos o NH do Contato. Numa falha comum, mentirá; num" +
                "a Falha Crítica, provocará problemas. (x1/2)"});
            this.cbxConfiabilidade.Location = new System.Drawing.Point(88, 32);
            this.cbxConfiabilidade.Name = "cbxConfiabilidade";
            this.cbxConfiabilidade.Size = new System.Drawing.Size(603, 21);
            this.cbxConfiabilidade.TabIndex = 15;
            this.cbxConfiabilidade.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Confiabilidade";
            // 
            // lblPoder
            // 
            this.lblPoder.AutoSize = true;
            this.lblPoder.Location = new System.Drawing.Point(333, 8);
            this.lblPoder.Name = "lblPoder";
            this.lblPoder.Size = new System.Drawing.Size(13, 13);
            this.lblPoder.TabIndex = 13;
            this.lblPoder.Text = "1";
            // 
            // cbxNH
            // 
            this.cbxNH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNH.FormattingEnabled = true;
            this.cbxNH.Items.AddRange(new object[] {
            "NH 12 (1)",
            "NH 15 (2)",
            "NH 18 (3)",
            "NH 20 (4)"});
            this.cbxNH.Location = new System.Drawing.Point(88, 5);
            this.cbxNH.Name = "cbxNH";
            this.cbxNH.Size = new System.Drawing.Size(239, 21);
            this.cbxNH.TabIndex = 12;
            this.cbxNH.DropDownClosed += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "NH efetivo";
            // 
            // ckSobrenatural
            // 
            this.ckSobrenatural.AutoSize = true;
            this.ckSobrenatural.Location = new System.Drawing.Point(389, 7);
            this.ckSobrenatural.Name = "ckSobrenatural";
            this.ckSobrenatural.Size = new System.Drawing.Size(323, 17);
            this.ckSobrenatural.TabIndex = 22;
            this.ckSobrenatural.Text = "Pode obter informações por meio de talentos sobrenaturais (+1)";
            this.ckSobrenatural.UseVisualStyleBackColor = true;
            this.ckSobrenatural.CheckedChanged += new System.EventHandler(this.cbxPoder_DropDownClosed);
            // 
            // FormContato
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 113);
            this.Controls.Add(this.ckSobrenatural);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFrequencia);
            this.Controls.Add(this.cbxFrequencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblIntencao);
            this.Controls.Add(this.cbxConfiabilidade);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPoder);
            this.Controls.Add(this.cbxNH);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormContato";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Contato";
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
        private System.Windows.Forms.ComboBox cbxConfiabilidade;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPoder;
        private System.Windows.Forms.ComboBox cbxNH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckSobrenatural;
    }
}
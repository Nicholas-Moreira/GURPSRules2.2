namespace GURPSRules
{
    partial class FormGemasEnergia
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
            this.cbxEnergizar = new System.Windows.Forms.ComboBox();
            this.pnEntrada = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckUmaEscola = new System.Windows.Forms.CheckBox();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.rbDedicada = new System.Windows.Forms.RadioButton();
            this.rbExclusiva = new System.Windows.Forms.RadioButton();
            this.rbGemaEnergia = new System.Windows.Forms.RadioButton();
            this.rbGemaMana = new System.Windows.Forms.RadioButton();
            this.lblCusto = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTempo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxValorGema = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCustoFinal = new System.Windows.Forms.Label();
            this.lblCustoEnergia = new System.Windows.Forms.Label();
            this.lblValorIntrinseco = new System.Windows.Forms.Label();
            this.lblLabor = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblObs = new System.Windows.Forms.Label();
            this.pnEntrada.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbxEnergizar
            // 
            this.cbxEnergizar.FormattingEnabled = true;
            this.cbxEnergizar.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "12",
            "15",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100"});
            this.cbxEnergizar.Location = new System.Drawing.Point(98, 6);
            this.cbxEnergizar.Name = "cbxEnergizar";
            this.cbxEnergizar.Size = new System.Drawing.Size(52, 21);
            this.cbxEnergizar.TabIndex = 9;
            this.cbxEnergizar.SelectedIndexChanged += new System.EventHandler(this.cbxEnergizar_SelectedIndexChanged);
            // 
            // pnEntrada
            // 
            this.pnEntrada.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnEntrada.Controls.Add(this.lblValorIntrinseco);
            this.pnEntrada.Controls.Add(this.tbxValorGema);
            this.pnEntrada.Controls.Add(this.label2);
            this.pnEntrada.Controls.Add(this.groupBox1);
            this.pnEntrada.Controls.Add(this.rbGemaEnergia);
            this.pnEntrada.Controls.Add(this.rbGemaMana);
            this.pnEntrada.Controls.Add(this.lblCusto);
            this.pnEntrada.Controls.Add(this.cbxEnergizar);
            this.pnEntrada.Controls.Add(this.label1);
            this.pnEntrada.Controls.Add(this.label3);
            this.pnEntrada.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnEntrada.Location = new System.Drawing.Point(0, 0);
            this.pnEntrada.Name = "pnEntrada";
            this.pnEntrada.Size = new System.Drawing.Size(495, 234);
            this.pnEntrada.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ckUmaEscola);
            this.groupBox1.Controls.Add(this.rbNormal);
            this.groupBox1.Controls.Add(this.rbDedicada);
            this.groupBox1.Controls.Add(this.rbExclusiva);
            this.groupBox1.Location = new System.Drawing.Point(10, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(473, 115);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo de Gema";
            // 
            // ckUmaEscola
            // 
            this.ckUmaEscola.AutoSize = true;
            this.ckUmaEscola.Location = new System.Drawing.Point(12, 88);
            this.ckUmaEscola.Name = "ckUmaEscola";
            this.ckUmaEscola.Size = new System.Drawing.Size(266, 17);
            this.ckUmaEscola.TabIndex = 15;
            this.ckUmaEscola.Text = "Uma Escola apenas (12 PF/Ponto de Capacidade)";
            this.ckUmaEscola.UseVisualStyleBackColor = true;
            this.ckUmaEscola.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged_1);
            // 
            // rbNormal
            // 
            this.rbNormal.AutoSize = true;
            this.rbNormal.Checked = true;
            this.rbNormal.Location = new System.Drawing.Point(12, 19);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(237, 17);
            this.rbNormal.TabIndex = 14;
            this.rbNormal.TabStop = true;
            this.rbNormal.Text = "Normal (entrega 1 PE/Ponto de Capacidade)";
            this.rbNormal.UseVisualStyleBackColor = true;
            this.rbNormal.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged);
            // 
            // rbDedicada
            // 
            this.rbDedicada.AutoSize = true;
            this.rbDedicada.Location = new System.Drawing.Point(12, 42);
            this.rbDedicada.Name = "rbDedicada";
            this.rbDedicada.Size = new System.Drawing.Size(250, 17);
            this.rbDedicada.TabIndex = 12;
            this.rbDedicada.Text = "Dedicada (entrega 2 PE/Ponto de Capacidade)";
            this.rbDedicada.UseVisualStyleBackColor = true;
            this.rbDedicada.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged);
            // 
            // rbExclusiva
            // 
            this.rbExclusiva.AutoSize = true;
            this.rbExclusiva.Location = new System.Drawing.Point(12, 65);
            this.rbExclusiva.Name = "rbExclusiva";
            this.rbExclusiva.Size = new System.Drawing.Size(249, 17);
            this.rbExclusiva.TabIndex = 13;
            this.rbExclusiva.Text = "Exclusiva (entrega 3 PE/Ponto de Capacidade)";
            this.rbExclusiva.UseVisualStyleBackColor = true;
            this.rbExclusiva.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged);
            // 
            // rbGemaEnergia
            // 
            this.rbGemaEnergia.AutoSize = true;
            this.rbGemaEnergia.Checked = true;
            this.rbGemaEnergia.Location = new System.Drawing.Point(10, 56);
            this.rbGemaEnergia.Name = "rbGemaEnergia";
            this.rbGemaEnergia.Size = new System.Drawing.Size(252, 17);
            this.rbGemaEnergia.TabIndex = 16;
            this.rbGemaEnergia.TabStop = true;
            this.rbGemaEnergia.Text = "Gema de Energia (20 PF/Ponto de Capacidade)";
            this.rbGemaEnergia.UseVisualStyleBackColor = true;
            this.rbGemaEnergia.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged);
            // 
            // rbGemaMana
            // 
            this.rbGemaMana.AutoSize = true;
            this.rbGemaMana.Location = new System.Drawing.Point(10, 79);
            this.rbGemaMana.Name = "rbGemaMana";
            this.rbGemaMana.Size = new System.Drawing.Size(237, 17);
            this.rbGemaMana.TabIndex = 15;
            this.rbGemaMana.Text = "Gema de Mana (5 PF/Ponto de Capacidade)";
            this.rbGemaMana.UseVisualStyleBackColor = true;
            this.rbGemaMana.CheckedChanged += new System.EventHandler(this.ckUmaEscola_CheckedChanged);
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.Location = new System.Drawing.Point(165, 9);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 11;
            this.lblCusto.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Capacidade";
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Font = new System.Drawing.Font("Aharoni", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.Location = new System.Drawing.Point(9, 275);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(102, 14);
            this.lblTempo.TabIndex = 12;
            this.lblTempo.Text = "Tempo para Criar";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Valor da Gema";
            // 
            // tbxValorGema
            // 
            this.tbxValorGema.Location = new System.Drawing.Point(98, 31);
            this.tbxValorGema.Name = "tbxValorGema";
            this.tbxValorGema.Size = new System.Drawing.Size(52, 20);
            this.tbxValorGema.TabIndex = 18;
            this.tbxValorGema.Text = "200";
            this.tbxValorGema.TextChanged += new System.EventHandler(this.tbxValorGema_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(85, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "$";
            // 
            // lblCustoFinal
            // 
            this.lblCustoFinal.AutoSize = true;
            this.lblCustoFinal.Font = new System.Drawing.Font("Aharoni", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoFinal.Location = new System.Drawing.Point(9, 247);
            this.lblCustoFinal.Name = "lblCustoFinal";
            this.lblCustoFinal.Size = new System.Drawing.Size(86, 14);
            this.lblCustoFinal.TabIndex = 14;
            this.lblCustoFinal.Text = "Custo Total ($)";
            // 
            // lblCustoEnergia
            // 
            this.lblCustoEnergia.AutoSize = true;
            this.lblCustoEnergia.Font = new System.Drawing.Font("Aharoni", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoEnergia.Location = new System.Drawing.Point(156, 275);
            this.lblCustoEnergia.Name = "lblCustoEnergia";
            this.lblCustoEnergia.Size = new System.Drawing.Size(105, 14);
            this.lblCustoEnergia.TabIndex = 15;
            this.lblCustoEnergia.Text = "Custo em Energia";
            // 
            // lblValorIntrinseco
            // 
            this.lblValorIntrinseco.AutoSize = true;
            this.lblValorIntrinseco.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorIntrinseco.Location = new System.Drawing.Point(165, 34);
            this.lblValorIntrinseco.Name = "lblValorIntrinseco";
            this.lblValorIntrinseco.Size = new System.Drawing.Size(14, 13);
            this.lblValorIntrinseco.TabIndex = 20;
            this.lblValorIntrinseco.Text = "0";
            // 
            // lblLabor
            // 
            this.lblLabor.AutoSize = true;
            this.lblLabor.Font = new System.Drawing.Font("Aharoni", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLabor.Location = new System.Drawing.Point(156, 247);
            this.lblLabor.Name = "lblLabor";
            this.lblLabor.Size = new System.Drawing.Size(56, 14);
            this.lblLabor.TabIndex = 16;
            this.lblLabor.Text = "Labor ($)";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblObs);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 302);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(495, 116);
            this.panel1.TabIndex = 17;
            // 
            // lblObs
            // 
            this.lblObs.AutoSize = true;
            this.lblObs.Location = new System.Drawing.Point(9, 14);
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(13, 13);
            this.lblObs.TabIndex = 18;
            this.lblObs.Text = "0";
            // 
            // FormGemasEnergia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 418);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblLabor);
            this.Controls.Add(this.lblCustoEnergia);
            this.Controls.Add(this.lblCustoFinal);
            this.Controls.Add(this.lblTempo);
            this.Controls.Add(this.pnEntrada);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormGemasEnergia";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Gemas de Energia (Powerstones and Manastones)";
            this.pnEntrada.ResumeLayout(false);
            this.pnEntrada.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxEnergizar;
        private System.Windows.Forms.Panel pnEntrada;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbGemaEnergia;
        private System.Windows.Forms.RadioButton rbGemaMana;
        private System.Windows.Forms.RadioButton rbDedicada;
        private System.Windows.Forms.RadioButton rbExclusiva;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbNormal;
        private System.Windows.Forms.CheckBox ckUmaEscola;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.TextBox tbxValorGema;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCustoFinal;
        private System.Windows.Forms.Label lblCustoEnergia;
        private System.Windows.Forms.Label lblValorIntrinseco;
        private System.Windows.Forms.Label lblLabor;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblObs;
    }
}
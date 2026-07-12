namespace GURPSRules
{
    partial class formQueimadura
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
            this.pnQueimadura = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.lblModFrio = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxVestimentas = new System.Windows.Forms.ComboBox();
            this.nudTemperatura = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.lblRoupaMolhada = new System.Windows.Forms.Label();
            this.ckRoupasMolhadas = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblQueima = new System.Windows.Forms.Label();
            this.cbxMateriais = new System.Windows.Forms.ComboBox();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxTipoQueimadura = new System.Windows.Forms.ComboBox();
            this.pnQueimadura.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperatura)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnQueimadura
            // 
            this.pnQueimadura.Controls.Add(this.groupBox3);
            this.pnQueimadura.Controls.Add(this.groupBox2);
            this.pnQueimadura.Controls.Add(this.tbxDesc);
            this.pnQueimadura.Controls.Add(this.panel1);
            this.pnQueimadura.Controls.Add(this.label1);
            this.pnQueimadura.Controls.Add(this.cbxTipoQueimadura);
            this.pnQueimadura.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnQueimadura.Location = new System.Drawing.Point(0, 0);
            this.pnQueimadura.Name = "pnQueimadura";
            this.pnQueimadura.Size = new System.Drawing.Size(415, 455);
            this.pnQueimadura.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblTemperatura);
            this.groupBox3.Controls.Add(this.panel4);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.cbxVestimentas);
            this.groupBox3.Controls.Add(this.nudTemperatura);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.lblRoupaMolhada);
            this.groupBox3.Controls.Add(this.ckRoupasMolhadas);
            this.groupBox3.Location = new System.Drawing.Point(9, 321);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(396, 125);
            this.groupBox3.TabIndex = 75;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Modificadores no teste de HT para Frio";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblTemperatura.Location = new System.Drawing.Point(167, 54);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(13, 13);
            this.lblTemperatura.TabIndex = 79;
            this.lblTemperatura.Text = "0";
            this.lblTemperatura.TextChanged += new System.EventHandler(this.cbxVestimentas_SelectedIndexChanged);
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.lblModFrio);
            this.panel4.Location = new System.Drawing.Point(9, 81);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(373, 33);
            this.panel4.TabIndex = 78;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(10, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 13);
            this.label9.TabIndex = 4;
            this.label9.Text = "Modificador";
            // 
            // lblModFrio
            // 
            this.lblModFrio.AutoSize = true;
            this.lblModFrio.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblModFrio.Location = new System.Drawing.Point(89, 8);
            this.lblModFrio.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblModFrio.Name = "lblModFrio";
            this.lblModFrio.Size = new System.Drawing.Size(25, 13);
            this.lblModFrio.TabIndex = 1;
            this.lblModFrio.Text = "000";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 77;
            this.label5.Text = "Vestimentas";
            // 
            // cbxVestimentas
            // 
            this.cbxVestimentas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVestimentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxVestimentas.FormattingEnabled = true;
            this.cbxVestimentas.Items.AddRange(new object[] {
            "Roupa nenhuma ou leve (-5)",
            "Roupas normais de inverno (0)",
            "Roupas polares (+5)",
            "Traje aquecido (+10)"});
            this.cbxVestimentas.Location = new System.Drawing.Point(112, 19);
            this.cbxVestimentas.Name = "cbxVestimentas";
            this.cbxVestimentas.Size = new System.Drawing.Size(269, 21);
            this.cbxVestimentas.TabIndex = 76;
            this.cbxVestimentas.SelectedIndexChanged += new System.EventHandler(this.cbxVestimentas_SelectedIndexChanged);
            // 
            // nudTemperatura
            // 
            this.nudTemperatura.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTemperatura.Location = new System.Drawing.Point(112, 52);
            this.nudTemperatura.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            -2147483648});
            this.nudTemperatura.Minimum = new decimal(new int[] {
            98,
            0,
            0,
            -2147483648});
            this.nudTemperatura.Name = "nudTemperatura";
            this.nudTemperatura.Size = new System.Drawing.Size(39, 20);
            this.nudTemperatura.TabIndex = 24;
            this.nudTemperatura.Value = new decimal(new int[] {
            18,
            0,
            0,
            -2147483648});
            this.nudTemperatura.ValueChanged += new System.EventHandler(this.nudTemperatura_ValueChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 54);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(161, 13);
            this.label13.TabIndex = 23;
            this.label13.Text = "Temperatura efetiva                °C";
            // 
            // lblRoupaMolhada
            // 
            this.lblRoupaMolhada.AutoSize = true;
            this.lblRoupaMolhada.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRoupaMolhada.Location = new System.Drawing.Point(365, 55);
            this.lblRoupaMolhada.Name = "lblRoupaMolhada";
            this.lblRoupaMolhada.Size = new System.Drawing.Size(16, 13);
            this.lblRoupaMolhada.TabIndex = 22;
            this.lblRoupaMolhada.Text = "-5";
            // 
            // ckRoupasMolhadas
            // 
            this.ckRoupasMolhadas.AutoSize = true;
            this.ckRoupasMolhadas.Location = new System.Drawing.Point(257, 53);
            this.ckRoupasMolhadas.Name = "ckRoupasMolhadas";
            this.ckRoupasMolhadas.Size = new System.Drawing.Size(111, 17);
            this.ckRoupasMolhadas.TabIndex = 21;
            this.ckRoupasMolhadas.Text = "Roupas molhadas";
            this.ckRoupasMolhadas.UseVisualStyleBackColor = true;
            this.ckRoupasMolhadas.CheckedChanged += new System.EventHandler(this.cbxVestimentas_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel3);
            this.groupBox2.Controls.Add(this.cbxMateriais);
            this.groupBox2.Location = new System.Drawing.Point(9, 225);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(396, 90);
            this.groupBox2.TabIndex = 74;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Queima de materiais";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.lblQueima);
            this.panel3.Location = new System.Drawing.Point(9, 46);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(373, 36);
            this.panel3.TabIndex = 76;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(289, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Pontos de dano necessários para iniciar a queima";
            // 
            // lblQueima
            // 
            this.lblQueima.AutoSize = true;
            this.lblQueima.ForeColor = System.Drawing.Color.Red;
            this.lblQueima.Location = new System.Drawing.Point(305, 10);
            this.lblQueima.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblQueima.Name = "lblQueima";
            this.lblQueima.Size = new System.Drawing.Size(25, 13);
            this.lblQueima.TabIndex = 1;
            this.lblQueima.Text = "000";
            // 
            // cbxMateriais
            // 
            this.cbxMateriais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMateriais.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxMateriais.FormattingEnabled = true;
            this.cbxMateriais.Items.AddRange(new object[] {
            "Superinflamáveis, como pólvora negra e éter",
            "Altamente inflamáveis, como álcool e papel",
            "Inflamáveis, como madeira seca, gravetos e óleo",
            "Resistentes ao fogo, como madeiraenvelhecida, roupas, cordas e couro",
            "Altamente resistentes ao fogo, como madeira fresca e carne",
            "Não-inflamáveis, como tijolo, metal, rochas e tecidos sintéticos à prova de fogo"});
            this.cbxMateriais.Location = new System.Drawing.Point(9, 19);
            this.cbxMateriais.Name = "cbxMateriais";
            this.cbxMateriais.Size = new System.Drawing.Size(373, 20);
            this.cbxMateriais.TabIndex = 75;
            this.cbxMateriais.SelectedIndexChanged += new System.EventHandler(this.cbxMateriais_SelectedIndexChanged);
            // 
            // tbxDesc
            // 
            this.tbxDesc.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxDesc.Font = new System.Drawing.Font("Bahnschrift Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(9, 94);
            this.tbxDesc.Multiline = true;
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(396, 125);
            this.tbxDesc.TabIndex = 71;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblDano);
            this.panel1.Location = new System.Drawing.Point(9, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(396, 36);
            this.panel1.TabIndex = 6;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Dano";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDano.Location = new System.Drawing.Point(49, 10);
            this.lblDano.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(25, 13);
            this.lblDano.TabIndex = 1;
            this.lblDano.Text = "000";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Situações dignas de nota";
            // 
            // cbxTipoQueimadura
            // 
            this.cbxTipoQueimadura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTipoQueimadura.FormattingEnabled = true;
            this.cbxTipoQueimadura.Items.AddRange(new object[] {
            "Passar parte do turno passando ou correndo por um hex em chamas",
            "Passar um turno inteiro numa fogueira moderada",
            "Passar um turno inteiro numa fogueira intensa",
            "Pegar fogo",
            "Adentrar metal fundido ou uma fornalha",
            "Causar 10 ou mais pontos de dano num escudo de madeira",
            "Passar um dia inteiro sob o sol quente, sendo caucasiano",
            "Passar um dia inteiro sob o sol quente, sendo albino",
            "Passar um dia inteiro sob o sol quente, tendo a pele escura",
            "Calor intenso",
            "Frio intenso",
            "Choque térmico"});
            this.cbxTipoQueimadura.Location = new System.Drawing.Point(9, 25);
            this.cbxTipoQueimadura.Name = "cbxTipoQueimadura";
            this.cbxTipoQueimadura.Size = new System.Drawing.Size(396, 21);
            this.cbxTipoQueimadura.TabIndex = 0;
            this.cbxTipoQueimadura.SelectedIndexChanged += new System.EventHandler(this.cbxTipoQueimadura_SelectedIndexChanged);
            // 
            // formQueimadura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 455);
            this.Controls.Add(this.pnQueimadura);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formQueimadura";
            this.ShowIcon = false;
            this.Text = "Calor e Frio";
            this.pnQueimadura.ResumeLayout(false);
            this.pnQueimadura.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperatura)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnQueimadura;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.ComboBox cbxTipoQueimadura;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbxMateriais;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblQueima;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cbxVestimentas;
        private System.Windows.Forms.NumericUpDown nudTemperatura;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblRoupaMolhada;
        private System.Windows.Forms.CheckBox ckRoupasMolhadas;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblModFrio;
        private System.Windows.Forms.Label lblTemperatura;
    }
}
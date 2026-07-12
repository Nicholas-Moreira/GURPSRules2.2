namespace GURPSRules
{
    partial class FormAudicao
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.ckDuro = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxDist = new System.Windows.Forms.ComboBox();
            this.ckDiscriminat = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCusto = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.nudAudicaoParabolica = new System.Windows.Forms.NumericUpDown();
            this.nudAudicaoAgucada = new System.Windows.Forms.NumericUpDown();
            this.lblParabolica = new System.Windows.Forms.Label();
            this.lblAgucada = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAudicaoParabolica)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAudicaoAgucada)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(11, 49);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(736, 260);
            this.dgv.TabIndex = 0;
            this.dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_CellFormatting);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nivel de Audição Parabólica";
            // 
            // ckDuro
            // 
            this.ckDuro.AutoSize = true;
            this.ckDuro.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ckDuro.Location = new System.Drawing.Point(240, 131);
            this.ckDuro.Name = "ckDuro";
            this.ckDuro.Size = new System.Drawing.Size(125, 17);
            this.ckDuro.TabIndex = 3;
            this.ckDuro.Text = "Duro de Ouvido [-10]";
            this.ckDuro.UseVisualStyleBackColor = true;
            this.ckDuro.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.SeaGreen;
            this.label2.Location = new System.Drawing.Point(6, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(214, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Distância do que é escutado                     m";
            // 
            // cbxDist
            // 
            this.cbxDist.FormattingEnabled = true;
            this.cbxDist.Location = new System.Drawing.Point(153, 22);
            this.cbxDist.Name = "cbxDist";
            this.cbxDist.Size = new System.Drawing.Size(49, 21);
            this.cbxDist.TabIndex = 5;
            this.cbxDist.SelectedIndexChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // ckDiscriminat
            // 
            this.ckDiscriminat.AutoSize = true;
            this.ckDiscriminat.Location = new System.Drawing.Point(11, 131);
            this.ckDiscriminat.Name = "ckDiscriminat";
            this.ckDiscriminat.Size = new System.Drawing.Size(157, 17);
            this.ckDiscriminat.TabIndex = 7;
            this.ckDiscriminat.Text = "Audição Discriminatória [15]";
            this.ckDiscriminat.UseVisualStyleBackColor = true;
            this.ckDiscriminat.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Nivel de Audição Aguçada";
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCusto.Location = new System.Drawing.Point(57, 173);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(14, 13);
            this.lblCusto.TabIndex = 23;
            this.lblCusto.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Custo:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.nudAudicaoParabolica);
            this.groupBox1.Controls.Add(this.nudAudicaoAgucada);
            this.groupBox1.Controls.Add(this.lblParabolica);
            this.groupBox1.Controls.Add(this.lblAgucada);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.ckDuro);
            this.groupBox1.Controls.Add(this.ckDiscriminat);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(8, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(751, 159);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Vantagens e Desvantagens Auditivas";
            // 
            // nudAudicaoParabolica
            // 
            this.nudAudicaoParabolica.Location = new System.Drawing.Point(149, 50);
            this.nudAudicaoParabolica.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAudicaoParabolica.Name = "nudAudicaoParabolica";
            this.nudAudicaoParabolica.Size = new System.Drawing.Size(49, 20);
            this.nudAudicaoParabolica.TabIndex = 31;
            this.nudAudicaoParabolica.ValueChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // nudAudicaoAgucada
            // 
            this.nudAudicaoAgucada.Location = new System.Drawing.Point(149, 25);
            this.nudAudicaoAgucada.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAudicaoAgucada.Name = "nudAudicaoAgucada";
            this.nudAudicaoAgucada.Size = new System.Drawing.Size(49, 20);
            this.nudAudicaoAgucada.TabIndex = 30;
            this.nudAudicaoAgucada.ValueChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // lblParabolica
            // 
            this.lblParabolica.AutoSize = true;
            this.lblParabolica.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblParabolica.Location = new System.Drawing.Point(204, 52);
            this.lblParabolica.Name = "lblParabolica";
            this.lblParabolica.Size = new System.Drawing.Size(19, 13);
            this.lblParabolica.TabIndex = 29;
            this.lblParabolica.Text = "[0]";
            // 
            // lblAgucada
            // 
            this.lblAgucada.AutoSize = true;
            this.lblAgucada.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblAgucada.Location = new System.Drawing.Point(204, 27);
            this.lblAgucada.Name = "lblAgucada";
            this.lblAgucada.Size = new System.Drawing.Size(19, 13);
            this.lblAgucada.TabIndex = 28;
            this.lblAgucada.Text = "[0]";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.radioButton5);
            this.panel2.Controls.Add(this.radioButton3);
            this.panel2.Controls.Add(this.radioButton2);
            this.panel2.Location = new System.Drawing.Point(133, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(612, 22);
            this.panel2.TabIndex = 27;
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(371, 6);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(221, 17);
            this.radioButton5.TabIndex = 24;
            this.radioButton5.Text = "Sons acima de 20 KHz e sons normais [5]";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Checked = true;
            this.radioButton3.Location = new System.Drawing.Point(13, 4);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(115, 17);
            this.radioButton3.TabIndex = 22;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "Sem Superaudição";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(171, 6);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(185, 17);
            this.radioButton2.TabIndex = 20;
            this.radioButton2.Text = "Apenas sons acima de 20 KHz [0]";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 80);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(99, 13);
            this.label8.TabIndex = 18;
            this.label8.Text = "Audição Subsônica";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.radioButton1);
            this.panel1.Controls.Add(this.radioButton6);
            this.panel1.Controls.Add(this.radioButton4);
            this.panel1.Location = new System.Drawing.Point(133, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(614, 22);
            this.panel1.TabIndex = 26;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(171, 5);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(181, 17);
            this.radioButton1.TabIndex = 19;
            this.radioButton1.Text = "Apenas sons abaixo de 40 Hz [0]";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(371, 5);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(217, 17);
            this.radioButton6.TabIndex = 23;
            this.radioButton6.Text = "Sons abaixo de 40 Hz e sons normais [5]";
            this.radioButton6.UseVisualStyleBackColor = true;
            this.radioButton6.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Checked = true;
            this.radioButton4.Location = new System.Drawing.Point(13, 3);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(141, 17);
            this.radioButton4.TabIndex = 21;
            this.radioButton4.TabStop = true;
            this.radioButton4.Text = "Sem Audição Subsônica";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.tbxNivel_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 104);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 17;
            this.label7.Text = "Superaudição";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label6.Location = new System.Drawing.Point(235, 52);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(227, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Obs.: É preciso escolher uma direção ao utilizar";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label5.Location = new System.Drawing.Point(235, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Obs.: Sempre ativa";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblMod);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.cbxDist);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.dgv);
            this.groupBox2.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBox2.Location = new System.Drawing.Point(8, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(751, 320);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Demonstrativo de modificadores por som e distância";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(269, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 13);
            this.label9.TabIndex = 6;
            this.label9.Text = "Modificador: ";
            // 
            // lblMod
            // 
            this.lblMod.AutoSize = true;
            this.lblMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMod.Location = new System.Drawing.Point(333, 25);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(14, 13);
            this.lblMod.TabIndex = 7;
            this.lblMod.Text = "0";
            // 
            // FormAudicao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 531);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAudicao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Audição";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAudicaoParabolica)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAudicaoAgucada)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckDuro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxDist;
        private System.Windows.Forms.CheckBox ckDiscriminat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblParabolica;
        private System.Windows.Forms.Label lblAgucada;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown nudAudicaoAgucada;
        private System.Windows.Forms.NumericUpDown nudAudicaoParabolica;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.Label label9;
    }
}
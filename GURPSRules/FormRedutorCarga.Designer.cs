namespace GURPSRules
{
    partial class FormRedutorCarga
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
            this.nudST = new System.Windows.Forms.NumericUpDown();
            this.nudCarga = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRedutor = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudSTLevantamento = new System.Windows.Forms.NumericUpDown();
            this.lblCusto = new System.Windows.Forms.Label();
            this.lblCustoST = new System.Windows.Forms.Label();
            this.lblCustoFinal = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSTLevantamento)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudST
            // 
            this.nudST.Location = new System.Drawing.Point(125, 13);
            this.nudST.Name = "nudST";
            this.nudST.Size = new System.Drawing.Size(53, 20);
            this.nudST.TabIndex = 0;
            this.nudST.Value = new decimal(new int[] {
            11,
            0,
            0,
            0});
            this.nudST.ValueChanged += new System.EventHandler(this.nudCarga_ValueChanged);
            // 
            // nudCarga
            // 
            this.nudCarga.DecimalPlaces = 2;
            this.nudCarga.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCarga.Location = new System.Drawing.Point(125, 61);
            this.nudCarga.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudCarga.Name = "nudCarga";
            this.nudCarga.Size = new System.Drawing.Size(68, 20);
            this.nudCarga.TabIndex = 1;
            this.nudCarga.ThousandsSeparator = true;
            this.nudCarga.Value = new decimal(new int[] {
            75,
            0,
            0,
            0});
            this.nudCarga.ValueChanged += new System.EventHandler(this.nudCarga_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OrangeRed;
            this.label1.Location = new System.Drawing.Point(99, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "ST";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(54, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Carga em Kg";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Redutor";
            // 
            // lblRedutor
            // 
            this.lblRedutor.AutoSize = true;
            this.lblRedutor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedutor.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRedutor.Location = new System.Drawing.Point(100, 149);
            this.lblRedutor.Name = "lblRedutor";
            this.lblRedutor.Size = new System.Drawing.Size(13, 13);
            this.lblRedutor.TabIndex = 5;
            this.lblRedutor.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "ST de Levantamento";
            // 
            // nudSTLevantamento
            // 
            this.nudSTLevantamento.Location = new System.Drawing.Point(125, 37);
            this.nudSTLevantamento.Name = "nudSTLevantamento";
            this.nudSTLevantamento.Size = new System.Drawing.Size(53, 20);
            this.nudSTLevantamento.TabIndex = 6;
            this.nudSTLevantamento.ValueChanged += new System.EventHandler(this.nudSTLevantamento_ValueChanged);
            // 
            // lblCusto
            // 
            this.lblCusto.AutoSize = true;
            this.lblCusto.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCusto.Location = new System.Drawing.Point(184, 39);
            this.lblCusto.Name = "lblCusto";
            this.lblCusto.Size = new System.Drawing.Size(19, 13);
            this.lblCusto.TabIndex = 8;
            this.lblCusto.Text = "[0]";
            // 
            // lblCustoST
            // 
            this.lblCustoST.AutoSize = true;
            this.lblCustoST.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCustoST.Location = new System.Drawing.Point(184, 16);
            this.lblCustoST.Name = "lblCustoST";
            this.lblCustoST.Size = new System.Drawing.Size(19, 13);
            this.lblCustoST.TabIndex = 9;
            this.lblCustoST.Text = "[0]";
            // 
            // lblCustoFinal
            // 
            this.lblCustoFinal.AutoSize = true;
            this.lblCustoFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoFinal.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCustoFinal.Location = new System.Drawing.Point(100, 122);
            this.lblCustoFinal.Name = "lblCustoFinal";
            this.lblCustoFinal.Size = new System.Drawing.Size(13, 13);
            this.lblCustoFinal.TabIndex = 11;
            this.lblCustoFinal.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(25, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Custo final";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.nudST);
            this.panel1.Controls.Add(this.nudCarga);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblCustoST);
            this.panel1.Controls.Add(this.nudSTLevantamento);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblCusto);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(304, 95);
            this.panel1.TabIndex = 12;
            // 
            // FormRedutorCarga
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(328, 180);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblCustoFinal);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblRedutor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimizeBox = false;
            this.Name = "FormRedutorCarga";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Redutor de Carga por ST de Levantamento";
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSTLevantamento)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudST;
        private System.Windows.Forms.NumericUpDown nudCarga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRedutor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudSTLevantamento;
        private System.Windows.Forms.Label lblCusto;
        private System.Windows.Forms.Label lblCustoST;
        private System.Windows.Forms.Label lblCustoFinal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
    }
}
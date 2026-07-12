namespace GURPSRules
{
    partial class FormSucessoFalha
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
            this.pnSucesso = new System.Windows.Forms.Panel();
            this.lblSucesso = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nuNH = new System.Windows.Forms.NumericUpDown();
            this.btnTabelas = new System.Windows.Forms.Button();
            this.lblFalha = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnSucesso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuNH)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnSucesso
            // 
            this.pnSucesso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnSucesso.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnSucesso.Controls.Add(this.panel1);
            this.pnSucesso.Controls.Add(this.label1);
            this.pnSucesso.Controls.Add(this.nuNH);
            this.pnSucesso.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnSucesso.Location = new System.Drawing.Point(0, 0);
            this.pnSucesso.Name = "pnSucesso";
            this.pnSucesso.Size = new System.Drawing.Size(372, 97);
            this.pnSucesso.TabIndex = 0;
            // 
            // lblSucesso
            // 
            this.lblSucesso.AutoSize = true;
            this.lblSucesso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucesso.ForeColor = System.Drawing.Color.Green;
            this.lblSucesso.Location = new System.Drawing.Point(103, 12);
            this.lblSucesso.Name = "lblSucesso";
            this.lblSucesso.Size = new System.Drawing.Size(43, 13);
            this.lblSucesso.TabIndex = 3;
            this.lblSucesso.Text = "3 ou 4";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Sucesso Decisivo:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "NH Efetivo (NH final após aplicados os modificadores)";
            // 
            // nuNH
            // 
            this.nuNH.Location = new System.Drawing.Point(307, 18);
            this.nuNH.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nuNH.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nuNH.Name = "nuNH";
            this.nuNH.Size = new System.Drawing.Size(51, 20);
            this.nuNH.TabIndex = 0;
            this.nuNH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nuNH.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nuNH.ValueChanged += new System.EventHandler(this.nuNH_ValueChanged);
            // 
            // btnTabelas
            // 
            this.btnTabelas.Location = new System.Drawing.Point(17, 103);
            this.btnTabelas.Name = "btnTabelas";
            this.btnTabelas.Size = new System.Drawing.Size(336, 53);
            this.btnTabelas.TabIndex = 2;
            this.btnTabelas.Text = "Clique para abrir a tabela de Sucessos Decisivos e Falhas Críticas";
            this.btnTabelas.UseVisualStyleBackColor = true;
            this.btnTabelas.Click += new System.EventHandler(this.btnTabelas_Click);
            // 
            // lblFalha
            // 
            this.lblFalha.AutoSize = true;
            this.lblFalha.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFalha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFalha.Location = new System.Drawing.Point(270, 12);
            this.lblFalha.Name = "lblFalha";
            this.lblFalha.Size = new System.Drawing.Size(57, 13);
            this.lblFalha.TabIndex = 3;
            this.lblFalha.Text = "17 ou 18";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(203, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Falha Crítica:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblSucesso);
            this.panel1.Controls.Add(this.lblFalha);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(10, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(353, 42);
            this.panel1.TabIndex = 4;
            // 
            // FormSucessoFalha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 168);
            this.Controls.Add(this.btnTabelas);
            this.Controls.Add(this.pnSucesso);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSucessoFalha";
            this.ShowIcon = false;
            this.Text = "Rolagens de Sucesso Decisivo e Falha Crítica";
            this.pnSucesso.ResumeLayout(false);
            this.pnSucesso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuNH)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnSucesso;
        private System.Windows.Forms.Label lblSucesso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nuNH;
        private System.Windows.Forms.Button btnTabelas;
        private System.Windows.Forms.Label lblFalha;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
    }
}
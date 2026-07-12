namespace GURPSRules
{
    partial class FormPVObjetos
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
            this.rbComplexoNaoVivo = new System.Windows.Forms.RadioButton();
            this.rbSolidoHomogeneo = new System.Windows.Forms.RadioButton();
            this.tbxPeso = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPV = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Peso";
            // 
            // rbComplexoNaoVivo
            // 
            this.rbComplexoNaoVivo.AutoSize = true;
            this.rbComplexoNaoVivo.Checked = true;
            this.rbComplexoNaoVivo.Location = new System.Drawing.Point(15, 35);
            this.rbComplexoNaoVivo.Name = "rbComplexoNaoVivo";
            this.rbComplexoNaoVivo.Size = new System.Drawing.Size(157, 17);
            this.rbComplexoNaoVivo.TabIndex = 1;
            this.rbComplexoNaoVivo.TabStop = true;
            this.rbComplexoNaoVivo.Text = "Objeto complexo e não-vivo";
            this.rbComplexoNaoVivo.UseVisualStyleBackColor = true;
            this.rbComplexoNaoVivo.CheckedChanged += new System.EventHandler(this.rbComplexoNaoVivo_CheckedChanged);
            // 
            // rbSolidoHomogeneo
            // 
            this.rbSolidoHomogeneo.AutoSize = true;
            this.rbSolidoHomogeneo.Location = new System.Drawing.Point(15, 58);
            this.rbSolidoHomogeneo.Name = "rbSolidoHomogeneo";
            this.rbSolidoHomogeneo.Size = new System.Drawing.Size(154, 17);
            this.rbSolidoHomogeneo.TabIndex = 2;
            this.rbSolidoHomogeneo.Text = "Objeto sólido e homogêneo";
            this.rbSolidoHomogeneo.UseVisualStyleBackColor = true;
            this.rbSolidoHomogeneo.CheckedChanged += new System.EventHandler(this.rbComplexoNaoVivo_CheckedChanged);
            // 
            // tbxPeso
            // 
            this.tbxPeso.Location = new System.Drawing.Point(49, 6);
            this.tbxPeso.Name = "tbxPeso";
            this.tbxPeso.Size = new System.Drawing.Size(51, 20);
            this.tbxPeso.TabIndex = 3;
            this.tbxPeso.Text = "32";
            this.tbxPeso.TextChanged += new System.EventHandler(this.rbComplexoNaoVivo_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(106, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Kg";
            // 
            // lblPV
            // 
            this.lblPV.AutoSize = true;
            this.lblPV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPV.Location = new System.Drawing.Point(12, 108);
            this.lblPV.Name = "lblPV";
            this.lblPV.Size = new System.Drawing.Size(23, 13);
            this.lblPV.TabIndex = 5;
            this.lblPV.Text = "PV";
            // 
            // FormPVObjetos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(218, 153);
            this.Controls.Add(this.lblPV);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbxPeso);
            this.Controls.Add(this.rbSolidoHomogeneo);
            this.Controls.Add(this.rbComplexoNaoVivo);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPVObjetos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Pontos de Vida de Objetos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbComplexoNaoVivo;
        private System.Windows.Forms.RadioButton rbSolidoHomogeneo;
        private System.Windows.Forms.TextBox tbxPeso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPV;
    }
}
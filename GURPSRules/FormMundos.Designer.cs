namespace GURPSRules
{
    partial class FormMundos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pn2 = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pn1 = new System.Windows.Forms.Panel();
            this.rbTodos = new System.Windows.Forms.RadioButton();
            this.rbLinhaBase = new System.Windows.Forms.RadioButton();
            this.rbCentrum = new System.Windows.Forms.RadioButton();
            this.lbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbProcura = new System.Windows.Forms.TextBox();
            this.lblClasse = new System.Windows.Forms.Label();
            this.rbInfiniteWorlds = new System.Windows.Forms.RadioButton();
            this.rbPyramid = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pn2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pn1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn2
            // 
            this.pn2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pn2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn2.Controls.Add(this.dgv);
            this.pn2.Location = new System.Drawing.Point(0, 98);
            this.pn2.Name = "pn2";
            this.pn2.Size = new System.Drawing.Size(1172, 559);
            this.pn2.TabIndex = 2;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(1170, 557);
            this.dgv.TabIndex = 1;
            this.dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_CellFormatting);
            // 
            // pn1
            // 
            this.pn1.Controls.Add(this.lbl);
            this.pn1.Controls.Add(this.panel1);
            this.pn1.Controls.Add(this.rbPyramid);
            this.pn1.Controls.Add(this.rbInfiniteWorlds);
            this.pn1.Controls.Add(this.rbTodos);
            this.pn1.Controls.Add(this.rbLinhaBase);
            this.pn1.Controls.Add(this.rbCentrum);
            this.pn1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn1.Location = new System.Drawing.Point(0, 0);
            this.pn1.Name = "pn1";
            this.pn1.Size = new System.Drawing.Size(1172, 92);
            this.pn1.TabIndex = 4;
            // 
            // rbTodos
            // 
            this.rbTodos.AutoSize = true;
            this.rbTodos.Checked = true;
            this.rbTodos.Location = new System.Drawing.Point(12, 50);
            this.rbTodos.Name = "rbTodos";
            this.rbTodos.Size = new System.Drawing.Size(55, 17);
            this.rbTodos.TabIndex = 8;
            this.rbTodos.TabStop = true;
            this.rbTodos.Text = "Todos";
            this.rbTodos.UseVisualStyleBackColor = true;
            this.rbTodos.CheckedChanged += new System.EventHandler(this.rbTodos_CheckedChanged);
            // 
            // rbLinhaBase
            // 
            this.rbLinhaBase.AutoSize = true;
            this.rbLinhaBase.Location = new System.Drawing.Point(12, 4);
            this.rbLinhaBase.Name = "rbLinhaBase";
            this.rbLinhaBase.Size = new System.Drawing.Size(148, 17);
            this.rbLinhaBase.TabIndex = 7;
            this.rbLinhaBase.Text = "Acessíveis da Linha Base";
            this.rbLinhaBase.UseVisualStyleBackColor = true;
            this.rbLinhaBase.CheckedChanged += new System.EventHandler(this.rbLinhaBase_CheckedChanged);
            // 
            // rbCentrum
            // 
            this.rbCentrum.AutoSize = true;
            this.rbCentrum.Location = new System.Drawing.Point(12, 27);
            this.rbCentrum.Name = "rbCentrum";
            this.rbCentrum.Size = new System.Drawing.Size(134, 17);
            this.rbCentrum.TabIndex = 6;
            this.rbCentrum.Text = "Acessíveis do Centrum";
            this.rbCentrum.UseVisualStyleBackColor = true;
            this.rbCentrum.CheckedChanged += new System.EventHandler(this.rbCentrum_CheckedChanged);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(12, 75);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(13, 13);
            this.lbl.TabIndex = 5;
            this.lbl.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(395, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Localizar                                                                       (" +
    "apenas por Nome, IC e NT)";
            // 
            // tbProcura
            // 
            this.tbProcura.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbProcura.Location = new System.Drawing.Point(58, 24);
            this.tbProcura.Name = "tbProcura";
            this.tbProcura.Size = new System.Drawing.Size(195, 20);
            this.tbProcura.TabIndex = 9;
            this.tbProcura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbProcura_KeyPress);
            // 
            // lblClasse
            // 
            this.lblClasse.AutoSize = true;
            this.lblClasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClasse.ForeColor = System.Drawing.Color.Green;
            this.lblClasse.Location = new System.Drawing.Point(5, 8);
            this.lblClasse.Name = "lblClasse";
            this.lblClasse.Size = new System.Drawing.Size(508, 13);
            this.lblClasse.TabIndex = 11;
            this.lblClasse.Text = "Dica: Passe o mouse sobre a Classificação da Infinity (IC) ou Zona Centrum (ZC) p" +
    "ara maiores informações";
            // 
            // rbInfiniteWorlds
            // 
            this.rbInfiniteWorlds.AutoSize = true;
            this.rbInfiniteWorlds.Location = new System.Drawing.Point(165, 4);
            this.rbInfiniteWorlds.Name = "rbInfiniteWorlds";
            this.rbInfiniteWorlds.Size = new System.Drawing.Size(207, 17);
            this.rbInfiniteWorlds.TabIndex = 12;
            this.rbInfiniteWorlds.Text = "Mundos do Suplemento Infinite Worlds";
            this.rbInfiniteWorlds.UseVisualStyleBackColor = true;
            this.rbInfiniteWorlds.CheckedChanged += new System.EventHandler(this.rbInfiniteWorlds_CheckedChanged);
            // 
            // rbPyramid
            // 
            this.rbPyramid.AutoSize = true;
            this.rbPyramid.Location = new System.Drawing.Point(165, 27);
            this.rbPyramid.Name = "rbPyramid";
            this.rbPyramid.Size = new System.Drawing.Size(221, 17);
            this.rbPyramid.TabIndex = 13;
            this.rbPyramid.Text = "Mundos publicados na Pyramid Magazine";
            this.rbPyramid.UseVisualStyleBackColor = true;
            this.rbPyramid.CheckedChanged += new System.EventHandler(this.rbPyramid_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tbProcura);
            this.panel1.Controls.Add(this.lblClasse);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(392, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(528, 55);
            this.panel1.TabIndex = 14;
            // 
            // FormMundos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1172, 659);
            this.Controls.Add(this.pn1);
            this.Controls.Add(this.pn2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMundos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Mundos por Quantum";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pn2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pn1.ResumeLayout(false);
            this.pn1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pn2;
        private System.Windows.Forms.Panel pn1;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.RadioButton rbTodos;
        private System.Windows.Forms.RadioButton rbLinhaBase;
        private System.Windows.Forms.RadioButton rbCentrum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbProcura;
        private System.Windows.Forms.Label lblClasse;
        private System.Windows.Forms.RadioButton rbPyramid;
        private System.Windows.Forms.RadioButton rbInfiniteWorlds;
        private System.Windows.Forms.Panel panel1;
    }
}
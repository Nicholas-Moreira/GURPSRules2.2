namespace GURPSRules
{
    partial class FormDemolicao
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
            this.lblDescricao = new System.Windows.Forms.Label();
            this.tbxQt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxExplosivo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblQuantidade = new System.Windows.Forms.Label();
            this.rbQtdDano = new System.Windows.Forms.RadioButton();
            this.rbQtdExplosivo = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.gbxDano = new System.Windows.Forms.GroupBox();
            this.lblTamanho = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.gbxDano.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new System.Drawing.Point(12, 77);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(489, 13);
            this.lblDescricao.TabIndex = 0;
            this.lblDescricao.Text = "Quantidade de dano que se deseja provocar (PV+RD da estrutura, Tab. de Dano Estru" +
    "tural, pag. 558)";
            // 
            // tbxQt
            // 
            this.tbxQt.Location = new System.Drawing.Point(506, 74);
            this.tbxQt.Name = "tbxQt";
            this.tbxQt.Size = new System.Drawing.Size(44, 20);
            this.tbxQt.TabIndex = 1;
            this.tbxQt.Text = "200";
            this.tbxQt.TextChanged += new System.EventHandler(this.tbxDanoEstrutural_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tipo de Explosivo";
            // 
            // cbxExplosivo
            // 
            this.cbxExplosivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxExplosivo.FormattingEnabled = true;
            this.cbxExplosivo.Items.AddRange(new object[] {
            "NT3 - Pólvora de Serpentina: Pólvora padrão, pré-1600",
            "NT4 - Nitrato de Amônio: Explosivo improvisado comum",
            "NT4 - Pólvora Negra: Pólvora padrão, 1600-1850",
            "NT5 - Pólvora Negra: Pólvora padrão, 1850-1890",
            "NT6 - Óleo Diesel/Fertilizante de Nitrato: Explosivo improvisado comum",
            "NT6 - Dinamite: Disponível comercialmente para mineração e demolição",
            "NT6 - TNT(trinitrotoluneno): É o explosivo básico; estável e poderoso",
            "NT6 - Amatol: Nitrato de Amônio + TNT; usado em bombas e cartuchos na 2a. Guerra",
            "NT6 - Nitroglicerina: Instável! Se cair no chão, detona com 13+, provocando 3d de" +
                " dano",
            "NT7 - Tetril: Comum em munições e cartuchos menores",
            "NT7 - Composto B: Outra mistura comum usada em explosivos",
            "NT7 - Explosivo Plástico C4: Explosivo padrão militar e de operações secretas",
            "NT9 - Octanitrocubano: Explosivo avançado teórico",
            "NT10 - Hidrogênio Metálico Estabilizado: Explosivo exótico de ficção científica"});
            this.cbxExplosivo.Location = new System.Drawing.Point(109, 100);
            this.cbxExplosivo.Name = "cbxExplosivo";
            this.cbxExplosivo.Size = new System.Drawing.Size(441, 21);
            this.cbxExplosivo.TabIndex = 3;
            this.cbxExplosivo.DropDownClosed += new System.EventHandler(this.tbxDanoEstrutural_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Dano rolável mínimo:";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDano.Location = new System.Drawing.Point(119, 27);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(41, 13);
            this.lblDano.TabIndex = 5;
            this.lblDano.Text = "6dx10";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(181, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantidade de explosivo necessária:";
            // 
            // lblQuantidade
            // 
            this.lblQuantidade.AutoSize = true;
            this.lblQuantidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantidade.Location = new System.Drawing.Point(193, 53);
            this.lblQuantidade.Name = "lblQuantidade";
            this.lblQuantidade.Size = new System.Drawing.Size(36, 13);
            this.lblQuantidade.TabIndex = 7;
            this.lblQuantidade.Text = "10Kg";
            // 
            // rbQtdDano
            // 
            this.rbQtdDano.AutoSize = true;
            this.rbQtdDano.Checked = true;
            this.rbQtdDano.Location = new System.Drawing.Point(72, 35);
            this.rbQtdDano.Name = "rbQtdDano";
            this.rbQtdDano.Size = new System.Drawing.Size(188, 17);
            this.rbQtdDano.TabIndex = 8;
            this.rbQtdDano.TabStop = true;
            this.rbQtdDano.Text = "Por quantidade de Dano Estrutural";
            this.rbQtdDano.UseVisualStyleBackColor = true;
            this.rbQtdDano.CheckedChanged += new System.EventHandler(this.rbQtdDano_CheckedChanged);
            // 
            // rbQtdExplosivo
            // 
            this.rbQtdExplosivo.AutoSize = true;
            this.rbQtdExplosivo.Location = new System.Drawing.Point(309, 35);
            this.rbQtdExplosivo.Name = "rbQtdExplosivo";
            this.rbQtdExplosivo.Size = new System.Drawing.Size(160, 17);
            this.rbQtdExplosivo.TabIndex = 9;
            this.rbQtdExplosivo.Text = "Por quantidade de Explosivo";
            this.rbQtdExplosivo.UseVisualStyleBackColor = true;
            this.rbQtdExplosivo.CheckedChanged += new System.EventHandler(this.rbQtdDano_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.rbQtdDano);
            this.panel1.Controls.Add(this.rbQtdExplosivo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(559, 62);
            this.panel1.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(174, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(263, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Tipo de cálculo de Demolição a ser realizado";
            // 
            // gbxDano
            // 
            this.gbxDano.Controls.Add(this.lblTamanho);
            this.gbxDano.Controls.Add(this.label6);
            this.gbxDano.Controls.Add(this.label3);
            this.gbxDano.Controls.Add(this.lblDano);
            this.gbxDano.Controls.Add(this.lblQuantidade);
            this.gbxDano.Controls.Add(this.label4);
            this.gbxDano.Location = new System.Drawing.Point(12, 127);
            this.gbxDano.Name = "gbxDano";
            this.gbxDano.Size = new System.Drawing.Size(538, 108);
            this.gbxDano.TabIndex = 11;
            this.gbxDano.TabStop = false;
            this.gbxDano.Text = "Resultados";
            // 
            // lblTamanho
            // 
            this.lblTamanho.AutoSize = true;
            this.lblTamanho.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTamanho.Location = new System.Drawing.Point(164, 79);
            this.lblTamanho.Name = "lblTamanho";
            this.lblTamanho.Size = new System.Drawing.Size(48, 13);
            this.lblTamanho.TabIndex = 9;
            this.lblTamanho.Text = "200 PV";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(153, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Tamanho máximo da explosão:";
            // 
            // FormDemolicao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 245);
            this.Controls.Add(this.gbxDano);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbxExplosivo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbxQt);
            this.Controls.Add(this.lblDescricao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDemolicao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Demolição";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbxDano.ResumeLayout(false);
            this.gbxDano.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox tbxQt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxExplosivo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblQuantidade;
        private System.Windows.Forms.RadioButton rbQtdDano;
        private System.Windows.Forms.RadioButton rbQtdExplosivo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gbxDano;
        private System.Windows.Forms.Label lblTamanho;
        private System.Windows.Forms.Label label6;
    }
}
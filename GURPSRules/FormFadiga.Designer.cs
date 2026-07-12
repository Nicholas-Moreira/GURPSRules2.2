namespace GURPSRules
{
    partial class formFadiga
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
            this.lblDescricao = new System.Windows.Forms.Label();
            this.cbxItem = new System.Windows.Forms.ComboBox();
            this.tbxDesc = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblEsquivaOriginal = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblDanoOriginal = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lblDeslOriginal = new System.Windows.Forms.Label();
            this.lblVBOriginal = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSituacao = new System.Windows.Forms.Label();
            this.nudPFPerda = new System.Windows.Forms.NumericUpDown();
            this.lblEsquiva = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblDano = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lblDesl = new System.Windows.Forms.Label();
            this.lblVB = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.lblPer = new System.Windows.Forms.Label();
            this.lblVont = new System.Windows.Forms.Label();
            this.lblPV = new System.Windows.Forms.Label();
            this.lblHT = new System.Windows.Forms.Label();
            this.lblIQ = new System.Windows.Forms.Label();
            this.lblDX = new System.Windows.Forms.Label();
            this.lblST = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.nudPF = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudPer = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudVont = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudPV = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudHT = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudIQ = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudDX = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudST = new System.Windows.Forms.NumericUpDown();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPFPerda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVont)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIQ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Informações sobre gastos de Fadiga";
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new System.Drawing.Point(3, 49);
            this.lblDescricao.MaximumSize = new System.Drawing.Size(396, 0);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(0, 13);
            this.lblDescricao.TabIndex = 9;
            // 
            // cbxItem
            // 
            this.cbxItem.Items.AddRange(new object[] {
            "-- Pontos de Fadiga perdidos --",
            "Menos de 1/3 do PF",
            "PF 0 ou menos",
            "PF x -1",
            "-- Custos -- ",
            "Em batalha",
            "Caminhada",
            "Estafa",
            "Esforço Adicional",
            "Corrida ou Natação",
            "-- Fome e Desidratação --",
            "Fome",
            "Desidratação",
            "-- Sono Perdido --",
            "Dormir tarde",
            "Acordar cedo",
            "-- Recuperação --",
            "Recuperação da Fadiga"});
            this.cbxItem.Location = new System.Drawing.Point(3, 25);
            this.cbxItem.Name = "cbxItem";
            this.cbxItem.Size = new System.Drawing.Size(396, 21);
            this.cbxItem.TabIndex = 8;
            this.cbxItem.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbxItem_DrawItem);
            this.cbxItem.SelectedIndexChanged += new System.EventHandler(this.cbxItem_SelectedIndexChanged);
            // 
            // tbxDesc
            // 
            this.tbxDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbxDesc.Font = new System.Drawing.Font("Monotype Corsiva", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxDesc.Location = new System.Drawing.Point(3, 49);
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.ReadOnly = true;
            this.tbxDesc.Size = new System.Drawing.Size(396, 278);
            this.tbxDesc.TabIndex = 14;
            this.tbxDesc.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblEsquivaOriginal);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.lblDanoOriginal);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.lblDeslOriginal);
            this.groupBox1.Controls.Add(this.lblVBOriginal);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.nudPF);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.nudPer);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.nudVont);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.nudPV);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.nudHT);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.nudIQ);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.nudDX);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.nudST);
            this.groupBox1.Location = new System.Drawing.Point(405, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(356, 317);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Exemplo de personagem";
            // 
            // lblEsquivaOriginal
            // 
            this.lblEsquivaOriginal.AutoSize = true;
            this.lblEsquivaOriginal.Location = new System.Drawing.Point(260, 78);
            this.lblEsquivaOriginal.Name = "lblEsquivaOriginal";
            this.lblEsquivaOriginal.Size = new System.Drawing.Size(45, 13);
            this.lblEsquivaOriginal.TabIndex = 35;
            this.lblEsquivaOriginal.Text = "Esquiva";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(209, 78);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(45, 13);
            this.label21.TabIndex = 34;
            this.label21.Text = "Esquiva";
            // 
            // lblDanoOriginal
            // 
            this.lblDanoOriginal.AutoSize = true;
            this.lblDanoOriginal.Location = new System.Drawing.Point(260, 104);
            this.lblDanoOriginal.Name = "lblDanoOriginal";
            this.lblDanoOriginal.Size = new System.Drawing.Size(22, 13);
            this.lblDanoOriginal.TabIndex = 33;
            this.lblDanoOriginal.Text = "DB";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(188, 104);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(68, 13);
            this.label23.TabIndex = 32;
            this.label23.Text = "Dano Básico";
            // 
            // lblDeslOriginal
            // 
            this.lblDeslOriginal.AutoSize = true;
            this.lblDeslOriginal.Location = new System.Drawing.Point(260, 52);
            this.lblDeslOriginal.Name = "lblDeslOriginal";
            this.lblDeslOriginal.Size = new System.Drawing.Size(22, 13);
            this.lblDeslOriginal.TabIndex = 31;
            this.lblDeslOriginal.Text = "DB";
            // 
            // lblVBOriginal
            // 
            this.lblVBOriginal.AutoSize = true;
            this.lblVBOriginal.Location = new System.Drawing.Point(260, 26);
            this.lblVBOriginal.Name = "lblVBOriginal";
            this.lblVBOriginal.Size = new System.Drawing.Size(21, 13);
            this.lblVBOriginal.TabIndex = 30;
            this.lblVBOriginal.Text = "VB";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(188, 52);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(66, 13);
            this.label18.TabIndex = 18;
            this.label18.Text = "Desl. Básico";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(194, 26);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(60, 13);
            this.label19.TabIndex = 17;
            this.label19.Text = "Vel. Básica";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.nudPFPerda);
            this.groupBox2.Controls.Add(this.lblEsquiva);
            this.groupBox2.Controls.Add(this.label22);
            this.groupBox2.Controls.Add(this.lblDano);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.lblDesl);
            this.groupBox2.Controls.Add(this.lblVB);
            this.groupBox2.Controls.Add(this.label27);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Controls.Add(this.lblPer);
            this.groupBox2.Controls.Add(this.lblVont);
            this.groupBox2.Controls.Add(this.lblPV);
            this.groupBox2.Controls.Add(this.lblHT);
            this.groupBox2.Controls.Add(this.lblIQ);
            this.groupBox2.Controls.Add(this.lblDX);
            this.groupBox2.Controls.Add(this.lblST);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Location = new System.Drawing.Point(8, 137);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(342, 174);
            this.groupBox2.TabIndex = 16;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Altere PF para visualizar a mudança na situação efetiva";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblSituacao);
            this.panel1.Location = new System.Drawing.Point(11, 134);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(321, 30);
            this.panel1.TabIndex = 45;
            // 
            // lblSituacao
            // 
            this.lblSituacao.AutoSize = true;
            this.lblSituacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSituacao.ForeColor = System.Drawing.Color.Navy;
            this.lblSituacao.Location = new System.Drawing.Point(129, 8);
            this.lblSituacao.Name = "lblSituacao";
            this.lblSituacao.Size = new System.Drawing.Size(70, 13);
            this.lblSituacao.TabIndex = 44;
            this.lblSituacao.Text = "Consciente";
            // 
            // nudPFPerda
            // 
            this.nudPFPerda.BackColor = System.Drawing.SystemColors.Window;
            this.nudPFPerda.Location = new System.Drawing.Point(121, 103);
            this.nudPFPerda.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPFPerda.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPFPerda.Name = "nudPFPerda";
            this.nudPFPerda.Size = new System.Drawing.Size(44, 20);
            this.nudPFPerda.TabIndex = 42;
            this.nudPFPerda.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPFPerda.ValueChanged += new System.EventHandler(this.nudPFPerda_ValueChanged);
            // 
            // lblEsquiva
            // 
            this.lblEsquiva.AutoSize = true;
            this.lblEsquiva.ForeColor = System.Drawing.Color.Navy;
            this.lblEsquiva.Location = new System.Drawing.Point(252, 79);
            this.lblEsquiva.Name = "lblEsquiva";
            this.lblEsquiva.Size = new System.Drawing.Size(45, 13);
            this.lblEsquiva.TabIndex = 41;
            this.lblEsquiva.Text = "Esquiva";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(201, 79);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(45, 13);
            this.label22.TabIndex = 40;
            this.label22.Text = "Esquiva";
            // 
            // lblDano
            // 
            this.lblDano.AutoSize = true;
            this.lblDano.ForeColor = System.Drawing.Color.Navy;
            this.lblDano.Location = new System.Drawing.Point(252, 105);
            this.lblDano.Name = "lblDano";
            this.lblDano.Size = new System.Drawing.Size(22, 13);
            this.lblDano.TabIndex = 39;
            this.lblDano.Text = "DB";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(178, 105);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(68, 13);
            this.label24.TabIndex = 38;
            this.label24.Text = "Dano Básico";
            // 
            // lblDesl
            // 
            this.lblDesl.AutoSize = true;
            this.lblDesl.ForeColor = System.Drawing.Color.Navy;
            this.lblDesl.Location = new System.Drawing.Point(252, 53);
            this.lblDesl.Name = "lblDesl";
            this.lblDesl.Size = new System.Drawing.Size(22, 13);
            this.lblDesl.TabIndex = 37;
            this.lblDesl.Text = "DB";
            // 
            // lblVB
            // 
            this.lblVB.AutoSize = true;
            this.lblVB.ForeColor = System.Drawing.Color.Navy;
            this.lblVB.Location = new System.Drawing.Point(252, 27);
            this.lblVB.Name = "lblVB";
            this.lblVB.Size = new System.Drawing.Size(21, 13);
            this.lblVB.TabIndex = 36;
            this.lblVB.Text = "VB";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(180, 53);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(66, 13);
            this.label27.TabIndex = 35;
            this.label27.Text = "Desl. Básico";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(186, 27);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(60, 13);
            this.label28.TabIndex = 34;
            this.label28.Text = "Vel. Básica";
            // 
            // lblPer
            // 
            this.lblPer.AutoSize = true;
            this.lblPer.ForeColor = System.Drawing.Color.Navy;
            this.lblPer.Location = new System.Drawing.Point(124, 79);
            this.lblPer.Name = "lblPer";
            this.lblPer.Size = new System.Drawing.Size(23, 13);
            this.lblPer.TabIndex = 30;
            this.lblPer.Text = "Per";
            // 
            // lblVont
            // 
            this.lblVont.AutoSize = true;
            this.lblVont.ForeColor = System.Drawing.Color.Navy;
            this.lblVont.Location = new System.Drawing.Point(124, 53);
            this.lblVont.Name = "lblVont";
            this.lblVont.Size = new System.Drawing.Size(29, 13);
            this.lblVont.TabIndex = 29;
            this.lblVont.Text = "Vont";
            // 
            // lblPV
            // 
            this.lblPV.AutoSize = true;
            this.lblPV.ForeColor = System.Drawing.Color.Navy;
            this.lblPV.Location = new System.Drawing.Point(124, 27);
            this.lblPV.Name = "lblPV";
            this.lblPV.Size = new System.Drawing.Size(21, 13);
            this.lblPV.TabIndex = 28;
            this.lblPV.Text = "PV";
            // 
            // lblHT
            // 
            this.lblHT.AutoSize = true;
            this.lblHT.ForeColor = System.Drawing.Color.Navy;
            this.lblHT.Location = new System.Drawing.Point(33, 105);
            this.lblHT.Name = "lblHT";
            this.lblHT.Size = new System.Drawing.Size(22, 13);
            this.lblHT.TabIndex = 27;
            this.lblHT.Text = "HT";
            // 
            // lblIQ
            // 
            this.lblIQ.AutoSize = true;
            this.lblIQ.ForeColor = System.Drawing.Color.Navy;
            this.lblIQ.Location = new System.Drawing.Point(33, 79);
            this.lblIQ.Name = "lblIQ";
            this.lblIQ.Size = new System.Drawing.Size(18, 13);
            this.lblIQ.TabIndex = 26;
            this.lblIQ.Text = "IQ";
            // 
            // lblDX
            // 
            this.lblDX.AutoSize = true;
            this.lblDX.ForeColor = System.Drawing.Color.Navy;
            this.lblDX.Location = new System.Drawing.Point(33, 53);
            this.lblDX.Name = "lblDX";
            this.lblDX.Size = new System.Drawing.Size(22, 13);
            this.lblDX.TabIndex = 25;
            this.lblDX.Text = "DX";
            // 
            // lblST
            // 
            this.lblST.AutoSize = true;
            this.lblST.ForeColor = System.Drawing.Color.Navy;
            this.lblST.Location = new System.Drawing.Point(33, 27);
            this.lblST.Name = "lblST";
            this.lblST.Size = new System.Drawing.Size(21, 13);
            this.lblST.TabIndex = 24;
            this.lblST.Text = "ST";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(98, 105);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(22, 13);
            this.label10.TabIndex = 23;
            this.label10.Text = "PF";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(96, 79);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(23, 13);
            this.label11.TabIndex = 22;
            this.label11.Text = "Per";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(90, 53);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(29, 13);
            this.label12.TabIndex = 21;
            this.label12.Text = "Vont";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(98, 27);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(21, 13);
            this.label13.TabIndex = 20;
            this.label13.Text = "PV";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 105);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(22, 13);
            this.label14.TabIndex = 19;
            this.label14.Text = "HT";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 79);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(18, 13);
            this.label15.TabIndex = 18;
            this.label15.Text = "IQ";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(6, 53);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(22, 13);
            this.label16.TabIndex = 17;
            this.label16.Text = "DX";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 27);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(21, 13);
            this.label17.TabIndex = 16;
            this.label17.Text = "ST";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(97, 104);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(20, 13);
            this.label9.TabIndex = 15;
            this.label9.Text = "PF";
            // 
            // nudPF
            // 
            this.nudPF.Location = new System.Drawing.Point(124, 97);
            this.nudPF.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPF.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPF.Name = "nudPF";
            this.nudPF.Size = new System.Drawing.Size(44, 20);
            this.nudPF.TabIndex = 14;
            this.nudPF.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPF.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(95, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(23, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Per";
            // 
            // nudPer
            // 
            this.nudPer.Location = new System.Drawing.Point(124, 71);
            this.nudPer.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPer.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPer.Name = "nudPer";
            this.nudPer.Size = new System.Drawing.Size(44, 20);
            this.nudPer.TabIndex = 12;
            this.nudPer.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPer.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(89, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 13);
            this.label7.TabIndex = 11;
            this.label7.Text = "Vont";
            // 
            // nudVont
            // 
            this.nudVont.Location = new System.Drawing.Point(124, 45);
            this.nudVont.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudVont.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudVont.Name = "nudVont";
            this.nudVont.Size = new System.Drawing.Size(44, 20);
            this.nudVont.TabIndex = 10;
            this.nudVont.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudVont.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(97, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "PV";
            // 
            // nudPV
            // 
            this.nudPV.Location = new System.Drawing.Point(124, 19);
            this.nudPV.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPV.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPV.Name = "nudPV";
            this.nudPV.Size = new System.Drawing.Size(44, 20);
            this.nudPV.TabIndex = 8;
            this.nudPV.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPV.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(5, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(22, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "HT";
            // 
            // nudHT
            // 
            this.nudHT.Location = new System.Drawing.Point(32, 97);
            this.nudHT.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudHT.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHT.Name = "nudHT";
            this.nudHT.Size = new System.Drawing.Size(44, 20);
            this.nudHT.TabIndex = 6;
            this.nudHT.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudHT.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "IQ";
            // 
            // nudIQ
            // 
            this.nudIQ.Location = new System.Drawing.Point(32, 71);
            this.nudIQ.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudIQ.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudIQ.Name = "nudIQ";
            this.nudIQ.Size = new System.Drawing.Size(44, 20);
            this.nudIQ.TabIndex = 4;
            this.nudIQ.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudIQ.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "DX";
            // 
            // nudDX
            // 
            this.nudDX.Location = new System.Drawing.Point(32, 45);
            this.nudDX.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudDX.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDX.Name = "nudDX";
            this.nudDX.Size = new System.Drawing.Size(44, 20);
            this.nudDX.TabIndex = 2;
            this.nudDX.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudDX.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ST";
            // 
            // nudST
            // 
            this.nudST.Location = new System.Drawing.Point(32, 19);
            this.nudST.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudST.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudST.Name = "nudST";
            this.nudST.Size = new System.Drawing.Size(44, 20);
            this.nudST.TabIndex = 0;
            this.nudST.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudST.ValueChanged += new System.EventHandler(this.nudHT_ValueChanged);
            // 
            // formFadiga
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(768, 339);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbxDesc);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.cbxItem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formFadiga";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Fadiga";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPFPerda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVont)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIQ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudST)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.ComboBox cbxItem;
        private System.Windows.Forms.RichTextBox tbxDesc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDeslOriginal;
        private System.Windows.Forms.Label lblVBOriginal;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblPer;
        private System.Windows.Forms.Label lblVont;
        private System.Windows.Forms.Label lblPV;
        private System.Windows.Forms.Label lblHT;
        private System.Windows.Forms.Label lblIQ;
        private System.Windows.Forms.Label lblDX;
        private System.Windows.Forms.Label lblST;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudPF;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudPer;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudVont;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudPV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudHT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudIQ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudDX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudST;
        private System.Windows.Forms.Label lblDanoOriginal;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lblDano;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lblDesl;
        private System.Windows.Forms.Label lblVB;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lblEsquivaOriginal;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblEsquiva;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.NumericUpDown nudPFPerda;
        private System.Windows.Forms.Label lblSituacao;
        private System.Windows.Forms.Panel panel1;
    }
}
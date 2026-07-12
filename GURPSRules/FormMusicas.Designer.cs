namespace GURPSRules
{
    partial class FormMusicas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMusicas));
            this.pnTracks = new System.Windows.Forms.Panel();
            this.ckLoopMusicas = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnMusicas = new System.Windows.Forms.Panel();
            this.lblPercVolume = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbVolumeMusicas = new System.Windows.Forms.TrackBar();
            this.pnSounds = new System.Windows.Forms.Panel();
            this.ckLoopSons = new System.Windows.Forms.CheckBox();
            this.pnSons = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.lblPercVolume2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tbVolumeSons = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnTracks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolumeMusicas)).BeginInit();
            this.pnSounds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolumeSons)).BeginInit();
            this.SuspendLayout();
            // 
            // pnTracks
            // 
            this.pnTracks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnTracks.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnTracks.Controls.Add(this.label2);
            this.pnTracks.Controls.Add(this.ckLoopMusicas);
            this.pnTracks.Controls.Add(this.label1);
            this.pnTracks.Controls.Add(this.pnMusicas);
            this.pnTracks.Controls.Add(this.lblPercVolume);
            this.pnTracks.Controls.Add(this.label3);
            this.pnTracks.Controls.Add(this.tbVolumeMusicas);
            this.pnTracks.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTracks.Location = new System.Drawing.Point(0, 0);
            this.pnTracks.Name = "pnTracks";
            this.pnTracks.Size = new System.Drawing.Size(834, 231);
            this.pnTracks.TabIndex = 0;
            this.pnTracks.DoubleClick += new System.EventHandler(this.pnTrack_DoubleClick);
            // 
            // ckLoopMusicas
            // 
            this.ckLoopMusicas.AutoSize = true;
            this.ckLoopMusicas.Checked = true;
            this.ckLoopMusicas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckLoopMusicas.Location = new System.Drawing.Point(551, 195);
            this.ckLoopMusicas.Name = "ckLoopMusicas";
            this.ckLoopMusicas.Size = new System.Drawing.Size(50, 17);
            this.ckLoopMusicas.TabIndex = 24;
            this.ckLoopMusicas.Text = "Loop";
            this.ckLoopMusicas.UseVisualStyleBackColor = true;
            this.ckLoopMusicas.CheckedChanged += new System.EventHandler(this.ckLoopMusicas_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(487, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "Clique sobre a música a ser reproduzida em loop. Clique em qualquer lugar do pain" +
    "el para parar o som.";
            // 
            // pnMusicas
            // 
            this.pnMusicas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnMusicas.AutoScroll = true;
            this.pnMusicas.BackColor = System.Drawing.SystemColors.Control;
            this.pnMusicas.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnMusicas.Location = new System.Drawing.Point(4, 20);
            this.pnMusicas.Name = "pnMusicas";
            this.pnMusicas.Size = new System.Drawing.Size(823, 163);
            this.pnMusicas.TabIndex = 22;
            this.pnMusicas.Click += new System.EventHandler(this.pnMusicas_Click);
            // 
            // lblPercVolume
            // 
            this.lblPercVolume.AutoSize = true;
            this.lblPercVolume.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercVolume.Location = new System.Drawing.Point(464, 192);
            this.lblPercVolume.Name = "lblPercVolume";
            this.lblPercVolume.Size = new System.Drawing.Size(37, 15);
            this.lblPercVolume.TabIndex = 14;
            this.lblPercVolume.Text = "100%";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 15);
            this.label3.TabIndex = 12;
            this.label3.Text = "Volume";
            // 
            // tbVolumeMusicas
            // 
            this.tbVolumeMusicas.Location = new System.Drawing.Point(58, 192);
            this.tbVolumeMusicas.Maximum = 50;
            this.tbVolumeMusicas.Name = "tbVolumeMusicas";
            this.tbVolumeMusicas.Size = new System.Drawing.Size(409, 45);
            this.tbVolumeMusicas.TabIndex = 11;
            this.tbVolumeMusicas.Value = 50;
            this.tbVolumeMusicas.Scroll += new System.EventHandler(this.tbVolume_Scroll);
            // 
            // pnSounds
            // 
            this.pnSounds.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnSounds.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnSounds.Controls.Add(this.label4);
            this.pnSounds.Controls.Add(this.ckLoopSons);
            this.pnSounds.Controls.Add(this.pnSons);
            this.pnSounds.Controls.Add(this.label10);
            this.pnSounds.Controls.Add(this.lblPercVolume2);
            this.pnSounds.Controls.Add(this.label6);
            this.pnSounds.Controls.Add(this.tbVolumeSons);
            this.pnSounds.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnSounds.Location = new System.Drawing.Point(0, 237);
            this.pnSounds.Name = "pnSounds";
            this.pnSounds.Size = new System.Drawing.Size(834, 372);
            this.pnSounds.TabIndex = 1;
            // 
            // ckLoopSons
            // 
            this.ckLoopSons.AutoSize = true;
            this.ckLoopSons.Checked = true;
            this.ckLoopSons.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckLoopSons.Location = new System.Drawing.Point(547, 328);
            this.ckLoopSons.Name = "ckLoopSons";
            this.ckLoopSons.Size = new System.Drawing.Size(50, 17);
            this.ckLoopSons.TabIndex = 25;
            this.ckLoopSons.Text = "Loop";
            this.ckLoopSons.UseVisualStyleBackColor = true;
            this.ckLoopSons.CheckedChanged += new System.EventHandler(this.ckLoopSons_CheckedChanged);
            // 
            // pnSons
            // 
            this.pnSons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnSons.AutoScroll = true;
            this.pnSons.BackColor = System.Drawing.SystemColors.Control;
            this.pnSons.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnSons.Location = new System.Drawing.Point(4, 17);
            this.pnSons.Name = "pnSons";
            this.pnSons.Size = new System.Drawing.Size(823, 305);
            this.pnSons.TabIndex = 21;
            this.pnSons.Click += new System.EventHandler(this.panel7_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1, 1);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(515, 13);
            this.label10.TabIndex = 20;
            this.label10.Text = "Clique sobre o efeito sonoro a ser reproduzido em loop. Clique em qualquer lugar " +
    "do painel para parar o som.";
            // 
            // lblPercVolume2
            // 
            this.lblPercVolume2.AutoSize = true;
            this.lblPercVolume2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercVolume2.Location = new System.Drawing.Point(464, 328);
            this.lblPercVolume2.Name = "lblPercVolume2";
            this.lblPercVolume2.Size = new System.Drawing.Size(37, 15);
            this.lblPercVolume2.TabIndex = 16;
            this.lblPercVolume2.Text = "100%";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 328);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 15);
            this.label6.TabIndex = 14;
            this.label6.Text = "Volume";
            // 
            // tbVolumeSons
            // 
            this.tbVolumeSons.Location = new System.Drawing.Point(58, 328);
            this.tbVolumeSons.Maximum = 50;
            this.tbVolumeSons.Name = "tbVolumeSons";
            this.tbVolumeSons.Size = new System.Drawing.Size(409, 45);
            this.tbVolumeSons.TabIndex = 12;
            this.tbVolumeSons.Value = 50;
            this.tbVolumeSons.Scroll += new System.EventHandler(this.tbVolumeSons_Scroll);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(496, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(302, 13);
            this.label2.TabIndex = 25;
            this.label2.Text = "Dê clique duplo para esconder o painel de Músicas.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(518, 1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(345, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "Dê clique duplo para esconder o painel de Efeitos Sonoros.";
            // 
            // FormMusicas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 609);
            this.Controls.Add(this.pnSounds);
            this.Controls.Add(this.pnTracks);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormMusicas";
            this.Text = "Músicas e Efeitos Sonoros";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMusicas_FormClosing);
            this.Load += new System.EventHandler(this.FormMusicas_Load);
            this.pnTracks.ResumeLayout(false);
            this.pnTracks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolumeMusicas)).EndInit();
            this.pnSounds.ResumeLayout(false);
            this.pnSounds.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolumeSons)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnTracks;
        private System.Windows.Forms.Panel pnSounds;
        private System.Windows.Forms.TrackBar tbVolumeMusicas;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblPercVolume;
        private System.Windows.Forms.Label lblPercVolume2;
        private System.Windows.Forms.Panel pnSons;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TrackBar tbVolumeSons;
        private System.Windows.Forms.Panel pnMusicas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckLoopMusicas;
        private System.Windows.Forms.CheckBox ckLoopSons;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}
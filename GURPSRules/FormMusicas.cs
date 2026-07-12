using System.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace GURPSRules
{
    public partial class FormMusicas : Form
    {
        WMPLib.WindowsMediaPlayer tocador = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer tocador2 = new WMPLib.WindowsMediaPlayer();
        String lastdirCenas, lastdirEventos;
        List<String> sonsSituacoes = new List<String>();
        List<String> sonsMusicas = new List<String>();
        Button lastBtn, lastBtn2 = null;

        public FormMusicas()
        {
            InitializeComponent();

            tocador.settings.setMode("loop", true);
            tocador2.settings.setMode("loop", true);

            lastdirCenas = "musicas";
            lastdirEventos = "sons";

            sonsMusicas = Directory.GetFiles(lastdirCenas, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList();
            sonsSituacoes = Directory.GetFiles(lastdirEventos, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList();

            // Situacoes, eventos de jogo

            int top = 5;
            int left = 5;
            int coluna = 1;
            int i = 1;

            foreach (string strSituacao in sonsSituacoes)
            {
                string situacao = Path.GetFileNameWithoutExtension(strSituacao);
                Button button = new Button();
                button.Font = new Font(button.Font.FontFamily, 7);
                button.Name = "btnES" + i;
                button.Size = new Size(120, 23);
                button.Text = situacao;
                button.Left = left;
                button.Top = top;
                pnSons.Controls.Add(button);

                button.Click += new EventHandler(DynamicButton_Click);

                top += button.Height + 2;
                if (i % 11 == 0)
                {
                    top = 5;
                    left = (button.Width * coluna) + 5;
                    coluna++;
                }
                i++;
            }

            // Musicas

            top = 5;
            left = 5;
            coluna = 1;
            i = 1;

            foreach (string strMusicas in sonsMusicas)
            {
                string musica = Path.GetFileNameWithoutExtension(strMusicas);
                Button button = new Button();
                button.Font = new Font(button.Font.FontFamily, 7);
                button.Name = "btnCS" + i;
                button.Text = musica;
                button.Size = new Size(200, 23);
                button.Left = left;
                button.Top = top;
                pnMusicas.Controls.Add(button);

                button.Click += new EventHandler(DynamicButton2_Click);

                top += button.Height + 2;
                if (i % 6 == 0)
                {
                    top = 5;
                    left = (button.Width * coluna) + 5;
                    coluna++;
                }
                i++;
            }

        }

        private void DynamicButton_Click(object sender, EventArgs e)
        {
            if (lastBtn != null)
                lastBtn.BackColor = SystemColors.Control;

            lastBtn = (sender as Button);

            string padrao = (sender as Button).Text;
            string som = Directory.GetFiles(lastdirEventos, "*"+ padrao +"*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList()[0];
            //List<string> filesInDir = new List<string>(Directory.EnumerateFiles("sons", "*" + arquivo + "*", SearchOption.AllDirectories).Where(s => s.EndsWith(".mp3") || s.EndsWith(".wav")));

            (sender as Button).BackColor = Color.LightYellow;
            tocador2.URL = som;
            tocador2.controls.play();
        }

        private void DynamicButton2_Click(object sender, EventArgs e)
        {
            if (lastBtn2 != null)
                lastBtn2.BackColor = SystemColors.Control;

            lastBtn2 = (sender as Button);

            string padrao = (sender as Button).Text;
            string som = Directory.GetFiles(lastdirCenas, "*" + padrao + "*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList()[0];

            (sender as Button).BackColor = Color.LightYellow;
            tocador.URL = som;
            tocador.controls.play();
        }


        private void tbVolume_Scroll(object sender, EventArgs e)
        {
            tocador.settings.volume = tbVolumeMusicas.Value;
            lblPercVolume.Text = (tocador.settings.volume*2).ToString() + "%";
        }


        private void FormMusicas_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                tocador.controls.stop();
                tocador2.controls.stop();
            }
            catch { }
        }

        private void pnMusicas_Click(object sender, EventArgs e)
        {
            if (lastBtn2 != null)
                lastBtn2.BackColor = SystemColors.Control;
            tocador.controls.stop();
        }

        private void FormMusicas_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Forma de se utilizar o reprodutor:\n\n1)Deposite os efeitos sonoros a serem utilizados na campanha no diretório SONS;\n\n2) Renomeie esses arquivos (sem alterar a extensão!) para os nomes reais dos efeitos sonoros;\n\n3) Deposite os arquivos de músicas a serem utilizados nas cenas do jogo na pasta MUSICAS;\n\n4) Como no caso dos efeitos sonoros, renomeie os arquivos para o nome das cenas -- se indexar os arquivos, colocando 1, 2, 3... antes do nome, o sistema criará os botões na ordem que você preferir).\n\nATENÇÃO!\n\na) São aceitos apenas arquivos MP3 e WAV pelo sistema;\n\nb)Não apague os diretórios.\n\nBom jogo!");
        }

        private void ckLoopMusicas_CheckedChanged(object sender, EventArgs e)
        {
            tocador.settings.setMode("loop", ckLoopMusicas.Checked);
        }

        private void ckLoopSons_CheckedChanged(object sender, EventArgs e)
        {
            tocador2.settings.setMode("loop", ckLoopSons.Checked);
        }

        private void pnTrack_DoubleClick(object sender, EventArgs e)
        {

        }

        private void tbVolumeSons_Scroll(object sender, EventArgs e)
        {
            tocador2.settings.volume = tbVolumeSons.Value;
            lblPercVolume2.Text = (tocador2.settings.volume * 2).ToString() + "%";
        }

        private void panel7_Click(object sender, EventArgs e)
        {
            if (lastBtn != null)
                lastBtn.BackColor = SystemColors.Control;

            tocador2.controls.stop();
        }
    }
}

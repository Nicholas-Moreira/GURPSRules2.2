using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WMPLib;

namespace GURPSRules.Managers
{
    public class SoundManager
    {
        private readonly WindowsMediaPlayer musicPlayer;
        private readonly WindowsMediaPlayer sfxPlayer;
        private Button _ultimoBotaoMusica;

        public List<string> Musicas { get; private set; } = new List<string>();
        public List<string> Sons { get; private set; } = new List<string>();

        public string MusicasDir { get; private set; } = "musicas";
        public string SonsDir { get; private set; } = "sons";

        public Button UltimoBotaoMusica { get; private set; }
        public Button UltimoBotaoSom { get; private set; }

        public SoundManager(TrackBar volumeMusica, TrackBar volumeSom)
        {
            musicPlayer = new WindowsMediaPlayer
            {
                settings = { volume = volumeMusica.Value }
            };
            musicPlayer.settings.setMode("loop", true);

            sfxPlayer = new WindowsMediaPlayer
            {
                settings = { volume = volumeSom.Value }
            };
            sfxPlayer.settings.setMode("loop", false);

            CarregarArquivos();
        }

        private void CarregarArquivos()
        {
            try
            {
                Musicas = Directory.GetFiles(MusicasDir, "*.*", SearchOption.TopDirectoryOnly)
                            .Where(s => s.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                                        s.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                            .ToList();

                Sons = Directory.GetFiles(SonsDir, "*.*", SearchOption.TopDirectoryOnly)
                            .Where(s => s.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                                        s.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                            .ToList();
            }
            catch
            {
                MessageBox.Show("Erro! Um ou os dois diretórios de sons não existem!");
                Application.Exit();
            }
        }

        public void ReproduzirMusica(string nomeArquivo, Button botao)
        {
            musicPlayer.controls.stop();
            AtualizarUltimoBotao(ref _ultimoBotaoMusica, botao);
            var arquivo = BuscarArquivo(MusicasDir, nomeArquivo);
            if (arquivo != null)
            {
                musicPlayer.URL = arquivo;
                musicPlayer.controls.play();
            }
        }

        public void ReproduzirSom(string nomeArquivo, Button botao)
        {
            sfxPlayer.controls.stop();
            AtualizarUltimoBotao(ref _ultimoBotaoMusica, botao);
            var arquivo = BuscarArquivo(SonsDir, nomeArquivo);
            if (arquivo != null)
            {
                sfxPlayer.URL = arquivo;
                sfxPlayer.controls.play();
            }
        }

        public void PararMusica() => musicPlayer.controls.stop();
        public void PararSom() => sfxPlayer.controls.stop();

        public void SetLoopMusica(bool loop) => musicPlayer.settings.setMode("loop", loop);
        public void SetLoopSom(bool loop) => sfxPlayer.settings.setMode("loop", loop);

        public void SetVolumeMusica(int volume) => musicPlayer.settings.volume = volume;
        public void SetVolumeSom(int volume) => sfxPlayer.settings.volume = volume;

        private void AtualizarUltimoBotao(ref Button ultimo, Button novo)
        {
            if (ultimo != null)
                ultimo.BackColor = SystemColors.Control;

            ultimo = novo;
            novo.BackColor = Color.LightYellow;
        }

        private string BuscarArquivo(string pasta, string padrao)
        {
            return Directory.EnumerateFiles(pasta, $"*{padrao}*", SearchOption.TopDirectoryOnly)
                            .FirstOrDefault(f => f.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                                                 f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase));
        }
    }
}

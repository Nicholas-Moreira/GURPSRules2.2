using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GURPSRules.Managers
{
    public static class ImageLoader
    {
        public static bool TentarCarregarImagem(string caminhoRelativo, PictureBox destino)
        {
            string caminhoCompleto = Path.Combine(Path.GetFullPath("mapas"), caminhoRelativo);

            if (!File.Exists(caminhoCompleto))
            {
                MessageBox.Show("Arquivo de mapa não encontrado: " + caminhoCompleto);
                return false;
            }

            try
            {
                Image imagem = new Bitmap(caminhoCompleto);
                destino.Image = imagem;
                destino.ImageLocation = caminhoCompleto;

                destino.SizeMode = imagem.Width > Screen.PrimaryScreen.WorkingArea.Width ||
                                   imagem.Height > Screen.PrimaryScreen.WorkingArea.Height
                                   ? PictureBoxSizeMode.Zoom
                                   : PictureBoxSizeMode.CenterImage;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar o mapa: {ex.Message}");
                return false;
            }
        }

        public static string ObterCaminhoRelativo(string caminhoAbsoluto)
        {
            string diretorioMapas = Path.GetFullPath("mapas");

            if (!diretorioMapas.EndsWith(Path.DirectorySeparatorChar.ToString()))
                diretorioMapas += Path.DirectorySeparatorChar;

            Uri baseUri = new Uri(diretorioMapas);
            Uri caminhoUri = new Uri(caminhoAbsoluto);
            Uri relativo = baseUri.MakeRelativeUri(caminhoUri);

            return Uri.UnescapeDataString(relativo.ToString());
        }

        public static void AplicarEscala(string escalaRelativa, TextBox tbxPixels, TextBox tbxMilhas, Button btnMedida)
        {
            try
            {
                // Formato esperado: caminho^pixels<milhas ou km>
                string[] partes = escalaRelativa.Split('^');
                if (partes.Length != 2) return;

                string[] escala = partes[1].Split(new[] { "px" }, StringSplitOptions.None);
                if (escala.Length != 2) return;

                tbxPixels.Text = escala[0].Trim();

                string medida = escala[1].Trim();
                if (medida.EndsWith("Milhas"))
                {
                    tbxMilhas.Text = medida.Replace("Milhas", "").Trim();
                    btnMedida.Text = "Milhas";
                }
                else if (medida.EndsWith("Km"))
                {
                    tbxMilhas.Text = medida.Replace("Km", "").Trim();
                    btnMedida.Text = "Km";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao processar a escala: {ex.Message}");
            }
        }
    }
}

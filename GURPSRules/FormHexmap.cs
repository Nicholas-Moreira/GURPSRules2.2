using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace GURPSRules
{
    public partial class formHexmap : Form
    {
        Bitmap gradeBitmap;
        Bitmap imagemFundo;
        PrintDocument pd;
        string initialDir, currentDir;
        Color corGrade = Color.Black;
        const int PictureBoxMaxWidth = 800;
        const int PictureBoxMaxHeight = 600;

        public formHexmap()
        {
            InitializeComponent();
            gradeBitmap = new Bitmap(PictureBoxMaxWidth, PictureBoxMaxHeight);
            pictureBox1.Image = gradeBitmap;
            currentDir = Environment.CurrentDirectory;
            initialDir = Directory.Exists("grids") ? "grids" : currentDir;

            nudAltura.ValueChanged += Redesenhar;
            nudLargura.ValueChanged += Redesenhar;
            nudTamanhoLado.ValueChanged += Redesenhar;
        }

        private void Redesenhar(object sender, EventArgs e)
        {
            int altura = (int)nudAltura.Value;
            int largura = (int)nudLargura.Value;
            int lado = (int)nudTamanhoLado.Value;

            if (altura <= 0 || largura <= 0 || lado < 3) return;

            Bitmap mapa = new Bitmap(largura, altura);
            DesenharHexGrid(mapa, lado);
            pictureBox1.Image = mapa;
            AjustarPictureBoxProporcional(mapa.Width, mapa.Height);
        }

        private void AjustarPictureBoxProporcional(int largura, int altura)
        {
            float escalaW = (float)PictureBoxMaxWidth / largura;
            float escalaH = (float)PictureBoxMaxHeight / altura;
            float escala = Math.Min(escalaW, escalaH);

            int finalW = (int)(largura * escala);
            int finalH = (int)(altura * escala);

            pictureBox1.Size = new Size(finalW, finalH);
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            Redesenhar(sender, e);
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog fd = new SaveFileDialog())
            {
                fd.FileName = "HexMap";
                fd.Filter = "PNG Files (*.png)|*.png|JPEG Files (*.jpg)|*.jpg|BMP Files (*.bmp)|*.bmp";
                fd.AddExtension = true;
                fd.InitialDirectory = Path.GetFullPath(initialDir);

                if (fd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image.Save(fd.FileName);
                }
            }
        }

        private void btnCarregarFundo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecionar imagem de fundo";
                ofd.Filter = "Imagens (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    imagemFundo = new Bitmap(ofd.FileName);
                    nudLargura.Value = imagemFundo.Width;
                    nudAltura.Value = imagemFundo.Height;

                    AjustarPictureBoxProporcional(imagemFundo.Width, imagemFundo.Height);
                    Redesenhar(sender, e);
                }
            }
        }

        private void DesenharHexGrid(Bitmap mapa, int lado)
        {
            using (Graphics g = Graphics.FromImage(mapa))
            {
                g.Clear(Color.White);

                if (imagemFundo != null)
                {
                    Bitmap redimensionada = new Bitmap(imagemFundo, mapa.Width, mapa.Height);
                    g.DrawImage(redimensionada, 0, 0);
                }

                float width = 2 * lado;
                float height = (float)(Math.Sqrt(3) * lado);
                float horiz = width * 0.75f;
                float vert = height;

                Pen pen = new Pen(corGrade, 1);

                for (int row = 0; row * vert < mapa.Height + height; row++)
                {
                    for (int col = 0; col * horiz < mapa.Width + width; col++)
                    {
                        float x = col * horiz;
                        float y = row * vert;
                        if (col % 2 == 1) y += vert / 2f;

                        PointF[] hex = CalcularHexagonoFlatTop(x, y, lado);
                        g.DrawPolygon(pen, hex);
                    }
                }
            }
        }

        private PointF[] CalcularHexagonoFlatTop(float cx, float cy, int lado)
        {
            PointF[] pontos = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double angulo = Math.PI / 180 * (60 * i);
                pontos[i] = new PointF(
                    cx + lado * (float)Math.Cos(angulo),
                    cy + lado * (float)Math.Sin(angulo)
                );
            }
            return pontos;
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            pd = new PrintDocument();
            pd.PrintPage += PrintPage;
            pd.OriginAtMargins = true;
            pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            pd.DefaultPageSettings.Landscape = true;

            using (PrintPreviewDialog dlg = new PrintPreviewDialog())
            {
                dlg.Document = pd;
                ((Form)dlg).WindowState = FormWindowState.Maximized;

                if (dlg.ShowDialog() == DialogResult.OK)
                    pd.Print();
            }
        }

        private void btnCorGrid_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                corGrade = colorDialog1.Color;
                Redesenhar(sender, e);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap printMap = new Bitmap(pictureBox1.Image);
            e.Graphics.DrawImage(printMap, new Point(0, 0));
        }
    }
}

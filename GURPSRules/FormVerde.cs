using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using Draw = System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;

namespace GURPSRules
{
    public partial class FormVerde : Form
    {
        Draw.Pen pen = new Draw.Pen(Draw.Color.Blue, 2);
        private List<Draw.Rectangle> rooms = new List<Draw.Rectangle>();
        private List<Draw.Point> connectors = new List<Draw.Point>();
        private List<Draw.Rectangle> corridors = new List<Draw.Rectangle>();
        private Random random = new Random();
        int quartos = 5;
        Draw.Font fonte = new Draw.Font("Arial", 12, Draw.FontStyle.Bold);
        int roomBuffer = 50; // Define a margem de n pixels

        String arquivo = null;
        DataSet ds;
        DataTable dt;
        DataTable tbAmbientes = null, tbPlantas = null, tbInsetos = null, tbPassaros = null, tbAnfibios = null, tbMamiferos = null, tbAmeacas = null;
        List<DataTable> listaDTs = new List<DataTable>();

        private bool q1 = false, q2 = false, q3 = false, q4 = false;

        NumberFormatInfo nfi = new NumberFormatInfo();
        public FormVerde()
        {
            InitializeComponent();

            nfi.NumberGroupSeparator = ",";
            nfi.NumberDecimalSeparator = ".";
            arquivo = string.Format("{0}\\config\\bioma.json", Directory.GetCurrentDirectory());

            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            // Crie um novo DataTable para armazenar todos os dados
            dt = new DataTable();

            // Itera por todas as tabelas no DataSet
            foreach (DataTable tabela in ds.Tables)
            {
                // Copie os dados da tabela atual para a tabela total
                dt.Merge(tabela);
            }

            tbAmbientes = ds.Tables["Ambientes"];
            tbPlantas = ds.Tables["Plantas"];
            tbAmeacas = ds.Tables["Ameacas"];
            tbInsetos = ds.Tables["InsetosAracnideos"];
            tbPassaros = ds.Tables["Passaros"];
            tbAnfibios = ds.Tables["AnfibiosRepteis"];
            tbMamiferos = ds.Tables["Mamiferos"];
            listaDTs.Add(tbPlantas);
            listaDTs.Add(tbInsetos);
            listaDTs.Add(tbMamiferos);
            listaDTs.Add(tbAnfibios);
            listaDTs.Add(tbPassaros);

            cbxBiomas.SelectedIndex = 0;
        }

        private void GenerateRooms(Draw.Graphics g)
        {
            Random rand = new Random();

            for (int i = 0; i < quartos; i++)
            {
                int width = random.Next(20, (int)nudTamanhoMaximo.Value);
                int height = random.Next(20, (int)nudTamanhoMaximo.Value);
                int x, y;

                bool roomOverlaps;

                do
                {
                    // Gere novas coordenadas x e y aleatórias
                    x = random.Next(2, pictureBox.Width - roomBuffer);
                    y = random.Next(2, pictureBox.Height - roomBuffer);

                    // Verifique se o novo quarto se sobrepõe a qualquer quarto existente
                    roomOverlaps = rooms.Any(existingRoom => IsOverlap(existingRoom, new Draw.Rectangle(x, y, width, height)));

                } while (roomOverlaps);

                rooms.Add(new Draw.Rectangle(x, y, width, height));

                if (x <= 100 && y <= 100) q1 = true;
                if (x >= 435 && y <= 100) q2 = true;
                if (x <= 100 && y >= 386) q4 = true;
                if (x >= 435 && y >= 386) q3 = true;

            }

            int r = 1;
            foreach (Draw.Rectangle room in rooms)
            {
                // Calcule o centro do quarto
                int centerX = room.Left + room.Width / 2;
                int centerY = room.Top + room.Height / 2;

                // Desenhe o número no centro do quarto
                //string roomNumber = rooms.IndexOf(room).ToString(); // Número do quarto
                Draw.Font font = new Draw.Font("Arial", 14, Draw.FontStyle.Bold); // Escolha uma fonte adequada
                Draw.Brush brush = Draw.Brushes.White; // Cor do número

                g.DrawRectangle(new Draw.Pen(Draw.Color.Black, 1), room.X, room.Y, room.Width, room.Height);
                g.FillRectangle(Draw.Brushes.DarkGreen, room.X, room.Y, room.Width, room.Height);

                // Desenhe o número no centro do quarto, ou IN se for 1 e OUT se for o último numero
                string infoQuarto;
                if (r == 1) infoQuarto = "IN";
                else if (r == rooms.Count) infoQuarto = "OUT";
                else infoQuarto = r.ToString();
                g.DrawString(infoQuarto, font, brush, centerX, centerY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });

                // Desenho a area do quarto, logo abaixo
                font = new Draw.Font("Arial", 8, Draw.FontStyle.Regular); // Escolha uma fonte adequada
                brush = Draw.Brushes.Red; // Cor da area

                g.DrawString((room.Width).ToString() + " m", font, brush, centerX, room.Bottom + 6, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });

                g.DrawString((room.Height).ToString() + " m", font, brush, room.Right + 15, centerY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });

                if (rand.Next(10)%3 == 0)
                {
                    ConnectRandomPoints(g);
                }

                if (r != 1 && r != nudAmbientes.Value)
                {
                    Random rand2 = new Random(Guid.NewGuid().GetHashCode()); 
                    //usar a classe Random em conjunto com a classe Guid para gerar números pseudoaleatórios. Só o Random não estava dando certo. Só dava certo quando a gente deixava passar um milissegundo
                    DataRow rowAleatoria = null;
                    int indiceAleatorio;

                    //Random rand2 = new Random();

                    if (rand.Next(10) % 3 == 0)
                    {
                        indiceAleatorio = rand2.Next(tbAmeacas.Rows.Count);
                        rowAleatoria = tbAmeacas.Rows[indiceAleatorio];
                    }
                    else
                    {
                        indiceAleatorio = rand2.Next(tbAmbientes.Rows.Count);
                        rowAleatoria = tbAmbientes.Rows[indiceAleatorio];
                    }

                    System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"^\d+\s*-\s*");
                    string novoRow = regex.Replace(rowAleatoria["nome"].ToString(), "");
                    tbxAmbiente.Text = tbxAmbiente.Text + Environment.NewLine + Environment.NewLine + "Ambiente " + r + ": " + novoRow;

                    // Outras especies
                    tbxAmbiente.Text = tbxAmbiente.Text + Environment.NewLine + "Outras espécies animais e vegetais presentes: ";
                    foreach (DataTable dt in listaDTs)
                    {
                        string bioma = cbxBiomas.Text;

                        DataRow[] linhasFiltradas = dt.AsEnumerable()
                            .Where(row => row.Field<string>("Bioma") != null && row.Field<string>("Bioma").IndexOf(bioma, StringComparison.OrdinalIgnoreCase) >= 0)
                            .ToArray();

                        if (linhasFiltradas.Length > 0)
                        {
                            for (int i = 0; i < 1; i++) // Vamos buscar 1 especie aleatória de cada
                            {
                                Random rand3 = new Random(Guid.NewGuid().GetHashCode());
                                indiceAleatorio = rand3.Next(linhasFiltradas.Length);
                                DataRow linhaAleatoria = linhasFiltradas[indiceAleatorio];
                                int indiceDoisPontos = linhaAleatoria["nome"].ToString().IndexOf(":");
                                tbxAmbiente.Text = tbxAmbiente.Text + Environment.NewLine + " - " + linhaAleatoria["nome"].ToString().Substring(0, indiceDoisPontos);
                            }
                        }
                    }
                }

                r++;
            }
        }

        bool IsOverlap(Draw.Rectangle rect1, Draw.Rectangle rect2)
        {
            // Verifique se dois retângulos se sobrepõem
            return rect1.IntersectsWith(rect2);
        }
        private void ConnectRandomPoints(Draw.Graphics g)
        {
            foreach (var room in rooms)
            {
                // Calculo o centro de cada quarto
                int centerX1 = room.Left + room.Width / 2;
                int centerY1 = room.Top + room.Height / 2;

                // Seleciono um quarto aleatório diferente para conectar.
                int randomRoomIndex = random.Next(rooms.Count);
                Draw.Rectangle targetRoom = rooms[randomRoomIndex];

                // Seleciono o centro dentro do quarto de destino.
                int centerX2 = targetRoom.Left + targetRoom.Width / 2;
                int centerY2 = targetRoom.Top + targetRoom.Height / 2;

                // Calculo a distância entre esses dois pontos usando a fórmula da distância euclidiana. Não há problema em se usar o centro dos quartos.
                double distance = Math.Sqrt(Math.Pow(centerX2 - centerX1, 2) + Math.Pow(centerY2 - centerY1, 2));
                int horas = (int)distance / 40; // 40 é o número mágico, que eu resolvi usar para converter pixels para horas de caminhada
                // No futuro, seria ideal perguntar a velocidade do mais lento e calcular o tempo baseado no Deslocamento

                if (distance > 0)
                {
                    g.DrawLine(pen, centerX1, centerY1, centerX2, centerY2);

                    // Calculo o ponto no centro da linha
                    int centerXLine = (centerX1 + centerX2) / 2;
                    int centerYLine = (centerY1 + centerY2) / 2;

                    // Mostro a distância no centro da linha
                    string distanceText = $"{horas} h";
                    Draw.SizeF textSize = g.MeasureString(distanceText, this.Font);
                    g.DrawString(distanceText, fonte, Draw.Brushes.Black, centerXLine - textSize.Width / 2, centerYLine - textSize.Height / 2);
                }
            }
        }

        void rosaDosVentos(Draw.Graphics g, int centerX, int centerY)
        {
            using (g)
            {
                int radius = 30; // Escolha o raio adequado para a sua imagem

                // Calcule as coordenadas dos pontos cardeais
                int northX = centerX;
                int northY = centerY - radius;

                int northeastX = centerX + (int)(radius * Math.Cos(Math.PI / 4));
                int northeastY = centerY - (int)(radius * Math.Sin(Math.PI / 4));

                int eastX = centerX + radius;
                int eastY = centerY;

                int southeastX = centerX + (int)(radius * Math.Cos(Math.PI * 3 / 4));
                int southeastY = centerY + (int)(radius * Math.Sin(Math.PI * 3 / 4));

                int southX = centerX;
                int southY = centerY + radius;

                int southwestX = centerX - (int)(radius * Math.Cos(Math.PI * 3 / 4));
                int southwestY = centerY + (int)(radius * Math.Sin(Math.PI * 3 / 4));

                int westX = centerX - radius;
                int westY = centerY;

                int northwestX = centerX - (int)(radius * Math.Cos(Math.PI / 4));
                int northwestY = centerY - (int)(radius * Math.Sin(Math.PI / 4));

                // Agora, desenhe os pontos cardeais
                Draw.Pen pen = new Draw.Pen(Draw.Color.DarkOliveGreen);
                g.DrawLine(pen, centerX, centerY, northX, northY);
                g.DrawLine(pen, centerX, centerY, northeastX, northeastY);
                g.DrawLine(pen, centerX, centerY, eastX, eastY);
                g.DrawLine(pen, centerX, centerY, southeastX, southeastY);
                g.DrawLine(pen, centerX, centerY, southX, southY);
                g.DrawLine(pen, centerX, centerY, southwestX, southwestY);
                g.DrawLine(pen, centerX, centerY, westX, westY);
                g.DrawLine(pen, centerX, centerY, northwestX, northwestY);

                // Desenhe as letras nos pontos cardeais
                Draw.Font font = new Draw.Font("Curlz MT", 13);
                Draw.SolidBrush brush = new Draw.SolidBrush(Draw.Color.Black);

                g.DrawString("N", font, brush, northX, northY - 9, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("NE", font, brush, northeastX, northeastY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("E", font, brush, eastX + 9, eastY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("SE", font, brush, southeastX, southeastY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("S", font, brush, southX, southY + 9, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("SW", font, brush, southwestX, southwestY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("W", font, brush, westX - 9, westY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
                g.DrawString("NW", font, brush, northwestX, northwestY, new Draw.StringFormat
                {
                    Alignment = Draw.StringAlignment.Center,
                    LineAlignment = Draw.StringAlignment.Center
                });
            }
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            q1 = false; q2 = false; q3 = false; q4 = false;
            tbxAmbiente.Text = "IN: Entrada na floresta <insira sua descrição>";

            rooms = new List<Draw.Rectangle>();
            connectors = new List<Draw.Point>();
            corridors = new List<Draw.Rectangle>();

            roomBuffer = (int)nudTamanhoMaximo.Value;

            Draw.Bitmap dungeonBitmap = new Draw.Bitmap(pictureBox.Width, pictureBox.Height);

            using (Draw.Graphics g = Draw.Graphics.FromImage(dungeonBitmap))
            {
                // Limpe o Bitmap (opcional)
                g.Clear(Draw.Color.YellowGreen); // Substitua por qualquer cor de fundo desejada

                // Desenhe o dungeon no Bitmap
                GenerateRooms(g); // Substitua GenerateDungeon pelo seu código de desenho

                if (q1 == false) rosaDosVentos(g, 50, 50);
                else if (q2 == false) rosaDosVentos(g, 475, 60);
                else if (q3 == false) rosaDosVentos(g, 475, 416);
                else if (q4 == false) rosaDosVentos(g, 60, 416);
            }

            pictureBox.Image = dungeonBitmap;

            tbxAmbiente.Text = tbxAmbiente.Text + Environment.NewLine + Environment.NewLine  + "OUT: Saída da floresta <insira sua descrição>";
            tbxAmbiente.Text = tbxAmbiente.Text + Environment.NewLine + Environment.NewLine + "Obs.: Ambientes isolados ou sem conexão implicam que a única forma de se chegar até eles é mediante um portal ou operação de teleporte, a ser realizada em algum dos outros ambientes.";
        }

        private void nudAmbientes_ValueChanged(object sender, EventArgs e)
        {
            quartos = Convert.ToInt16(nudAmbientes.Value);
        }

        private void pictureBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Verifique se foi um clique duplo (Button = Right é opcional)
            if (e.Button == MouseButtons.Left && e.Clicks == 2)
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    // Defina os filtros de arquivo e outras propriedades do SaveFileDialog
                    saveDialog.Filter = "Arquivos de Imagem|*.png;*.bmp;*.jpg|Todos os Arquivos|*.*";
                    saveDialog.Title = "Salvar Imagem";
                    saveDialog.DefaultExt = "png";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Recupere o bitmap do PictureBox
                            Draw.Bitmap bitmap = new Draw.Bitmap(pictureBox.Width, pictureBox.Height);
                            pictureBox.DrawToBitmap(bitmap, new Draw.Rectangle(0, 0, pictureBox.Width, pictureBox.Height));

                            // Salve o bitmap no arquivo escolhido pelo usuário
                            bitmap.Save(saveDialog.FileName);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao salvar o arquivo: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void cbxQuantum_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void FormVerde_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}


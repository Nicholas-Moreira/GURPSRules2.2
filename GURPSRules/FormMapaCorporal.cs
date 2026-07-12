using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.IO;

namespace GURPSRules
{
    public partial class formMapaCorporal : Form
    {
        private Boolean isDragging = false;
        String maoDir, maoEsq, bracoDir, bracoEsq, pernaDir, pernaEsq, peDir, peEsq;
        List<String> files = new List<String>();
        String initialdir, currentDir;
        FileInfo fimapa;
        System.Drawing.Image imgOriginal;

        // Store the location where the user clicked the control.
        private int clickOffsetX, clickOffsetY;

        public formMapaCorporal()
        {
            InitializeComponent();

            new ToolTip().SetToolTip(pbxMapa, "a. Clique duas vezes para adicionar uma imagem\n\nb. Arraste os labels para identificar as áreas do corpo\n\nc. Clique com o botão direito sobre a imagem para abrir um submenu para imprimir, selecionar cores e fontes de rótulos e outras opções\n");

            tbxPV_TextChanged(null, null);

            currentDir = Environment.CurrentDirectory;
            if (Directory.Exists("personagens"))
            {
                initialdir = "personagens";
            }
            else
            {
                initialdir = currentDir;
            }

            lblCranio.Parent = pbxMapa;
            lblFace.Parent = pbxMapa;
            lblBracoArma.Parent = pbxMapa;
            lblBracoEscudo.Parent = pbxMapa;
            lblMaoDireita.Parent = pbxMapa;
            lblMaoEsquerda.Parent = pbxMapa;
            lblPeDireito.Parent = pbxMapa;
            lblPeEsquerdo.Parent = pbxMapa;
            lblPernaDireita.Parent = pbxMapa;
            lblPernaEsquerda.Parent = pbxMapa;
            lblTronco.Parent = pbxMapa;
            lblVirilha.Parent = pbxMapa;
            lblFerimentos.Parent = pbxMapa;
            lblFerimentos2.Parent = pbxMapa;
            lblPVHT.Parent = pbxMapa;

            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    ctrl.ForeColor = Color.Black;
                }
            }

            foreach (Control ctrl in gbxAreas.Controls)
            {
                if (ctrl is TextBox)
                {
                    TextBox_TextChanged(ctrl, null);
                }
            }

            rbtnBracoDirEsq_CheckedChanged(null, null);
            rbtnMaoDirEsq_CheckedChanged(null, null);
            rbtnPernaDirEsq_CheckedChanged(null, null);
            rbtnPesDirEsq_CheckedChanged(null, null);
        }

        private void label_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            clickOffsetX = e.X;
            clickOffsetY = e.Y;
        }

        private void label_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void label_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging == true)
            {
                int larguraMax = Screen.PrimaryScreen.WorkingArea.Width;
                int alturaMax = Screen.PrimaryScreen.WorkingArea.Height;

                Label lbl;
                PictureBox pbx;

                if (sender is Label)
                {
                    lbl = (Label)sender;
                    lbl.Left = e.X + lbl.Left - clickOffsetX;
                    //if (lbl.Left < pbxMapa.Left) lbl.Left = pbxMapa.Left;
                    //if (lbl.Right > pbxMapa.Right) lbl.Left = pbxMapa.Right - lbl.Size.Width;
                    lbl.Top = e.Y + lbl.Top - clickOffsetY;
                    //if (lbl.Top < pbxMapa.Top) lbl.Top = pbxMapa.Top;
                    //if ((lbl.Top + lbl.Size.Height) > alturaMax) lbl.Top = alturaMax - (lbl.Size.Height + 50);
                }
                else if (sender is PictureBox)
                {
                    pbx = (PictureBox)sender;
                    pbx.Left = e.X + pbx.Left - clickOffsetX;
                    //if (pbx.Left < pbxMapa.Left) pbx.Left = pbxMapa.Left;
                    //if (pbx.Right > pbxMapa.Right) pbx.Left = pbxMapa.Right - pbx.Size.Width;
                    pbx.Top = e.Y + pbx.Top - clickOffsetY;
                    //if (pbx.Top < pbxMapa.Top) pbx.Top = pbxMapa.Top;
                    //if ((pbx.Top + pbx.Size.Height) > alturaMax) pbx.Top = alturaMax - (pbx.Size.Height + 50);
                }
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tbx = (TextBox)sender;

            /*
             * Tentei obter o nome da area cortando o nome do tbx, mas o sistema se ejetava 
             * na hora obter a substring... precisei fazer com if else. :(
             */

            if (tbx.Name == "tbxCranio") lblCranio.Text = "Crânio\nRD: " + tbxCranio.Text;
            else if (tbx.Name == "tbxFace") lblFace.Text = "Face\nRD: " + tbxFace.Text;
            else if (tbx.Name == "tbxBracoArma") lblBracoArma.Text = bracoDir + "\nRD: " + tbxBracoArma.Text;
            else if (tbx.Name == "tbxBracoEscudo") lblBracoEscudo.Text = bracoEsq + "\nRD: " + tbxBracoEscudo.Text;
            else if (tbx.Name == "tbxTronco") lblTronco.Text = "Tronco\nRD: " + tbxTronco.Text;
            else if (tbx.Name == "tbxMaoDireita") lblMaoDireita.Text = maoDir + "\nRD: " + tbxMaoDireita.Text;
            else if (tbx.Name == "tbxMaoEsquerda") lblMaoEsquerda.Text = maoEsq + "\nRD: " + tbxMaoEsquerda.Text;
            else if (tbx.Name == "tbxPeDireito") lblPeDireito.Text = peDir + "\nRD: " + tbxPeDireito.Text;
            else if (tbx.Name == "tbxPeEsquerdo") lblPeEsquerdo.Text = peEsq + "\nRD: " + tbxPeEsquerdo.Text;
            else if (tbx.Name == "tbxVirilha") lblVirilha.Text = "Virilha\nRD: " + tbxVirilha.Text;
            else if (tbx.Name == "tbxPernaDireita") lblPernaDireita.Text = pernaDir + "\nRD: " + tbxPernaDireita.Text;
            else if (tbx.Name == "tbxPernaEsquerda") lblPernaEsquerda.Text = pernaEsq + "\nRD: " + tbxPernaEsquerda.Text;
        }

        private void rbtnBracoDirEsq_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnBracoArmaEscudo.Checked == true)
            {
                bracoDir = "Braço da Arma";
                bracoEsq = "Braço do Escudo";
                lblBracoArma.Visible = true;
            }
            else if (rbtnBracoDirEsq.Checked == true)
            {
                bracoDir = "Braço Direito";
                bracoEsq = "Braço Esquerdo";
                lblBracoArma.Visible = true;
            }
            else
            {
                bracoDir = "Braços";
                bracoEsq = "Braços";
                lblBracoArma.Visible = false;
            }
            TextBox_TextChanged(tbxBracoArma, null);
            TextBox_TextChanged(tbxBracoEscudo, null);
        }

        private void rbtnMaoDirEsq_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnMaoDirEsq.Checked == true)
            {
                maoDir = "Mão Direita";
                maoEsq = "Mão Esquerda";
                lblMaoDireita.Visible = true;
            }
            else if (rbtnMaoHabilInabil.Checked == true)
            {
                maoDir = "Mão Hábil";
                maoEsq = "Mão Inábil";
                lblMaoDireita.Visible = true;
            }
            else
            {
                maoDir = "Mãos";
                maoEsq = "Mãos";
                lblMaoDireita.Visible = false;
            }
            TextBox_TextChanged(tbxMaoDireita, null);
            TextBox_TextChanged(tbxMaoEsquerda, null);
        }

        private void smiSelecionarCor_Click(object sender, EventArgs e)
        {
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    ColorDialog cd = new ColorDialog();
                    if (cd.ShowDialog() == DialogResult.OK)
                    {
                        Label lbl = (Label)sourceControl;
                        lbl.ForeColor = cd.Color;
                    }

                }
            }
        }

        private void smiSelecionarFonte_Click(object sender, EventArgs e)
        {
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    FontDialog fd = new FontDialog();
                    if (fd.ShowDialog() == DialogResult.OK)
                    {
                        Label lbl = (Label)sourceControl;
                        lbl.Font = fd.Font;
                    }

                }
            }
        }

        private void tbxPV_TextChanged(object sender, EventArgs e)
        {
            int pv = Convert.ToInt16(tbxPV.Text);
            int ht = Convert.ToInt16(tbxHT.Text);
            if (pv > 0)
            {
                lblPVHT.Text = "HT " + ht + "\nPV " + pv;
                int majorWound = (pv/2)+1;
                int membro = ((pv / 2) + 1);
                int extremidade = ((pv / 3) + 1);
                
                int choque = (pv/10);
                if (choque == 0) choque = 1;

                lblFerimentos.Text = "Observações sobre PV:\n\n" + 
                    pv + " a " + (pv / 3) + " PV: Atuação normal\n\n" +
                    ((pv / 3)-1) + " a 1 PV: Vel. Básica e Esquiva reduzidos a metade\n(arredondados para cima)\n\n" +
                    "0 a " + ((pv * -1)+1) + " PV: Rolagem de HT a cada turno para evitar desmaiar\n\n" +
                    (pv * -1) + " a " + ((pv * -5)+1) + " PV: Rolagem de HT a cada turno para evitar morrer\n\n" +
                    (pv * -5) + " PV: Morte imediata!\n\n" + 
                    (pv * -10)+ " PV: Destruição total do corpo!";

                lblFerimentos2.Text = "Sangramentos: a partir de " + majorWound + " PV perdidos num único dano\n\n"+
                    "Choque: -1 nas rolagens de DX e IQ a cada "+ choque +" PV perdido(s) (-4 max)\n\n"+
                    "Dano Superior: A partir de " + majorWound + " ou mais PV perdidos,\nou a partir de 1 PV perdido na Cabeça ou Órgãos Vitais.\n"+
                    "Necessária rolagem de HT para evitar Atordoamento!\n"+
                    "(Modificadores: -5 para Orgãos Vitais, Rosto ou Virilha;\n-10 para Crânio ou Olho; +3 para Hipoalgia; -4 para Hiperalgia)\n\n"+
                    "Inutilização:\n- Braços e Pernas: a partir de " + ((pv/2)+1) + " PV perdidos\n      (dano max. de "+ membro +" PV; desmembramento: dano de "+ (membro*2) +" PV)\n"+
                    "- Mãos e Pés: a partir de " + ((pv / 3) + 1) + " PV perdidos\n      (dano max. de " + extremidade + " PV; desmembramento: dano de " + (extremidade * 2) + " PV)\n" +
                    "- Olhos: a partir de " + (pv/10)+1 + " PV perdidos";
            }
        }

        private void pbxMapa_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Abrir arquivo de imagem";
            if (Directory.Exists("templates")) openFileDialog.InitialDirectory = Path.GetFullPath("templates");
            openFileDialog.DefaultExt = "jpg";
            openFileDialog.Filter = "All Files (*.*)|*.*|JPEG Files (*.jpg)|*.jpg|BMP Files (*.bmp)|*.bmp|GIF Files (*.gif)|*.gif|PNG Files (*.png)|*.png";
            openFileDialog.FilterIndex = 1;
            openFileDialog.Multiselect = false;
            openFileDialog.ShowDialog();
            try
            {
                if (openFileDialog.FileName != "")
                {
                    Width = Screen.PrimaryScreen.WorkingArea.Width;
                    Height = Screen.PrimaryScreen.WorkingArea.Height;
                    pbxMapa.Width = Width;

                    pbxMapa.Image = new Bitmap(openFileDialog.FileName);
                    fimapa = new FileInfo(openFileDialog.FileName);
                    files = Directory.GetFiles(fimapa.Directory.FullName, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".jpeg") || s.ToLower().EndsWith(".jpg") || s.ToLower().EndsWith(".bmp") || s.ToLower().EndsWith(".gif") || s.ToLower().EndsWith(".png")).ToList();

                    pbxMapa.SizeMode = PictureBoxSizeMode.Zoom;

                    var wfactor = (double)pbxMapa.Image.Width / pbxMapa.ClientSize.Width;
                    var hfactor = (double)pbxMapa.Image.Height / pbxMapa.ClientSize.Height;

                    var resizeFactor = Math.Max(wfactor, hfactor);
                    //var imageSize = new Size((int)(pbxMapa.Image.Width / resizeFactor), (int)(pbxMapa.Image.Height / resizeFactor)); // Tamanho da imagem com zoom
                    pbxMapa.Width = (int)(pbxMapa.Image.Width / resizeFactor); // Obtem o tamanho da imagem no zoom, para ajustar o picturebox
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível abrir " + openFileDialog.FileName + "\n\n" + ex);
            }
        }

        private void formMapaCorporal_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;
            pbxMapa.Width = Width;

            string atributo, mapa;
            char[] charSeparators = new char[] { ':' };
            String ini = "gurps.ini";

            try
            {
                foreach (string linha in File.ReadLines(ini))
                {
                    atributo = linha.Split('=')[0].Trim();
                    mapa = linha.Split('=')[1].Trim();

                    if (atributo == "mapacorporal")
                    {
                        if (mapa != "")
                        {
                            if (!mapa.Contains("|"))
                            {
                                pbxMapa.Image = new Bitmap(mapa);
                                fimapa = new FileInfo(mapa);

                                pbxMapa.SizeMode = PictureBoxSizeMode.Zoom;

                                var wfactor = (double)pbxMapa.Image.Width / pbxMapa.ClientSize.Width;
                                var hfactor = (double)pbxMapa.Image.Height / pbxMapa.ClientSize.Height;

                                var resizeFactor = Math.Max(wfactor, hfactor);
                                //var imageSize = new Size((int)(pbxMapa.Image.Width / resizeFactor), (int)(pbxMapa.Image.Height / resizeFactor)); // Tamanho da imagem com zoom
                                pbxMapa.Width = (int)(pbxMapa.Image.Width / resizeFactor); // Obtem o tamanho da imagem no zoom, para ajustar o picturebox
                            }
                            else
                            {
                                String atr = mapa.Split('|')[0].Trim().ToUpper();
                                String valor = mapa.Split('|')[1].Trim();

                                if (atr == "PV") tbxPV.Text = valor;
                                else if (atr == "HT") tbxHT.Text = valor;
                                else if (atr == "CRANIO") tbxCranio.Text = valor;
                                else if (atr == "FACE") tbxFace.Text = valor;
                                else if (atr == "TRONCO") tbxTronco.Text = valor;
                                else if (atr == "BRACOD") tbxBracoArma.Text = valor;
                                else if (atr == "BRACOE") tbxBracoEscudo.Text = valor;
                                else if (atr == "MAOD") tbxMaoDireita.Text = valor;
                                else if (atr == "MAOE") tbxMaoEsquerda.Text = valor;
                                else if (atr == "VIRILHA") tbxVirilha.Text = valor;
                                else if (atr == "PERNAD") tbxPernaDireita.Text = valor;
                                else if (atr == "PERNAE") tbxPernaEsquerda.Text = valor;
                                else if (atr == "PED") tbxPeDireito.Text = valor;
                                else if (atr == "PEE") tbxPeEsquerdo.Text = valor;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void formMapaCorporal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (fimapa != null)
                {
                    string fullDirectory = fimapa.Directory.FullName;
                    string fullFile = fimapa.FullName;
                    string relPath;

                    if (!fullFile.StartsWith(currentDir))
                    {
                        relPath = fimapa.FullName;
                    }
                    else
                    {
                        relPath = fullFile.Substring(currentDir.Length + 1);
                    }

                    string line = null;

                    using (StreamReader reader = new StreamReader(currentDir + "\\gurps.ini"))
                    {
                        using (StreamWriter writer = new StreamWriter("tmp"))
                        {
                            while ((line = reader.ReadLine()) != null)
                            {
                                if (line.Contains("mapacorporal="))
                                {
                                    String newline = "";
                                    if (line.ToUpper().Contains("CRANIO")) newline = "mapacorporal=Cranio|" + tbxCranio.Text;
                                    else if (line.ToUpper().Contains("FACE")) newline = "mapacorporal=Face|" + tbxFace.Text;
                                    else if (line.ToUpper().Contains("PV")) newline = "mapacorporal=PV|" + tbxPV.Text;
                                    else if (line.ToUpper().Contains("HT")) newline = "mapacorporal=HT|" + tbxHT.Text;
                                    else if (line.ToUpper().Contains("TRONCO")) newline = "mapacorporal=Tronco|" + tbxTronco.Text;
                                    else if (line.ToUpper().Contains("BRACOD")) newline = "mapacorporal=BracoD|" + tbxBracoArma.Text;
                                    else if (line.ToUpper().Contains("BRACOE")) newline = "mapacorporal=BracoE|" + tbxBracoEscudo.Text;
                                    else if (line.ToUpper().Contains("MAOD")) newline = "mapacorporal=MaoD|" + tbxMaoDireita.Text;
                                    else if (line.ToUpper().Contains("MAOE")) newline = "mapacorporal=MaoE|" + tbxMaoEsquerda.Text;
                                    else if (line.ToUpper().Contains("VIRILHA")) newline = "mapacorporal=Virilha|" + tbxVirilha.Text;
                                    else if (line.ToUpper().Contains("PERNAD")) newline = "mapacorporal=PernaD|" + tbxPernaDireita.Text;
                                    else if (line.ToUpper().Contains("PERNAE")) newline = "mapacorporal=PernaE|" + tbxPernaEsquerda.Text;
                                    else if (line.ToUpper().Contains("PED")) newline = "mapacorporal=PeD|" + tbxPeDireito.Text;
                                    else if (line.ToUpper().Contains("PEE")) newline = "mapacorporal=PeE|" + tbxPeEsquerdo.Text;
                                    else
                                    {
                                        newline = "mapacorporal=" + relPath;
                                    }
                                    writer.WriteLine(newline);
                                }
                                else
                                {
                                    writer.WriteLine(line);
                                }
                            }
                        }
                    }
                    File.Replace(currentDir + "\\tmp", currentDir + "\\gurps.ini", currentDir + "\\gurps.ini.bak");
                }
            }
            catch { }
        }

        private void smiOcultar_Click(object sender, EventArgs e)
        {
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    Control sourceControl = owner.SourceControl;
                    Label lbl = (Label)sourceControl;
                    lbl.Visible = false;
                }
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            String filename = fimapa.FullName;
            String path = fimapa.Directory.FullName;
            files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories).Where(s => s.ToLower().EndsWith(".jpeg") || s.ToLower().EndsWith(".jpg") || s.ToLower().EndsWith(".bmp") || s.ToLower().EndsWith(".gif") || s.ToLower().EndsWith(".png")).ToList();

            int i = files.IndexOf(filename);
            if (i >= 0)
            {
                i--;
                if (i < 0) i = files.Count - 1;

                filename = files[i];
                pbxMapa.Image = new Bitmap(filename);
                fimapa = new FileInfo(filename);
            }
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            String filename = fimapa.FullName;
            String path = fimapa.Directory.FullName;
            files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories).Where(s => s.ToLower().EndsWith(".jpeg") || s.ToLower().EndsWith(".jpg") || s.ToLower().EndsWith(".bmp") || s.ToLower().EndsWith(".gif") || s.ToLower().EndsWith(".png")).ToList();

            int i = files.IndexOf(filename);
            if (i >= 0)
            {
                i++;
                if (i >= files.Count) i = 0;

                filename = files[i];
                pbxMapa.Image = new Bitmap(filename);
                fimapa = new FileInfo(filename);
            }
        }

        private void rbtnPernaDirEsq_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnPernaDirEsq.Checked == true)
            {
                pernaDir = "Perna Direita";
                pernaEsq = "Perna Esquerda";
                lblPernaDireita.Visible = true;
            }
            else
            {
                pernaDir = "Pernas";
                pernaEsq = "Pernas";
                lblPernaDireita.Visible = false;
            }
            TextBox_TextChanged(tbxPernaDireita, null);
            TextBox_TextChanged(tbxPernaEsquerda, null);
        }

        private void rbtnPesDirEsq_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnPesDirEsq.Checked == true)
            {
                peDir = "Pé Direito";
                peEsq = "Pé Esquerdo";
                lblPeDireito.Visible = true;
            }
            else
            {
                peDir = "Pés";
                peEsq = "Pés";
                lblPeDireito.Visible = false;
            }
            TextBox_TextChanged(tbxPeEsquerdo, null);
            TextBox_TextChanged(tbxPeDireito, null);
        }

        private void smiRestaurarRotulos_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    Label lbl = (Label)ctrl;
                    lbl.Visible = true;
                    lbl.ForeColor = Color.Black;
                    lbl.Font = new Font("Arial", 9.75F, FontStyle.Bold);
                    rbtnMaoDirEsq.Checked = true;
                    rbtnBracoDirEsq.Checked = true;
                    rbtnPernaDirEsq.Checked = true;
                    rbtnPesDirEsq.Checked = true;
                }
            }
        }

        private void pnMapa_Paint(object sender, PaintEventArgs e)
        {
            MessageBox.Show("Esse módulo gera uma imagem do seu personagem com informações sobre as regiões corporais.\n\nModo de usar:\n\na. Clique duas vezes para adicionar uma imagem\n\nb. Arraste os labels para identificar as áreas do corpo\n\nc. Clique com o botão direito sobre a imagem para imprimir, selecionar cores e fontes de rótulos e outras opções\n");
        }

        private void smiSelecionarCorTodos_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                foreach (Control ctrl in pbxMapa.Controls)
                {
                    if (ctrl is Label)
                    {
                        Label lbl = (Label)ctrl;
                        lbl.ForeColor = cd.Color;
                    }
                }
            }
        }

        private void smiSelecionarFonteTodos_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            if (fd.ShowDialog() == DialogResult.OK)
            {
                foreach (Control ctrl in pbxMapa.Controls)
                {
                    if (ctrl is Label)
                    {
                        Label lbl = (Label)ctrl;
                        lbl.Font = fd.Font;
                    }
                }
            }
        }

        private void smiMostrarTodos_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    Label lbl = (Label)ctrl;
                    lbl.Visible = true;
                }
            }
        }

        private void smiOcultarTodos_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    Label lbl = (Label)ctrl;
                    lbl.Visible = false;
                }
            }
        }

        private void imprimir(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PrintPage;
            pd.OriginAtMargins = true;
            pd.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
            if ((sender as ToolStripMenuItem).Name.Contains("foto"))
                pd.DefaultPageSettings.Landscape = false;
            else
                pd.DefaultPageSettings.Landscape = true;
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ((Form)dlg).WindowState = FormWindowState.Maximized;
            dlg.Document = pd;
            if (dlg.ShowDialog() == DialogResult.OK) pd.Print();
        }

        private void PrintPage(object o, PrintPageEventArgs e)
        {
            // O comentado funciona em algumas situações, outras não... O codigo abaixo ajusta bem a imagem ao papel, mas não os labels

            /*
             * Calculate the scaling ratio that would make the image fit the page width
             * Calculate the scaling ratio that would make the image fit the page height
             * Select the smaller of those ratios - the one that maximises one dimension without exceeding the other dimension
             * Apply that scaling ratio to the height and width to get the drawing rectangle
             * Use that rectangle in the DrawImage method.
             */
            /*
            int ImgY, ImgX;
            int PSizeX;
            int PSizeY;
            int ScaleX;
            int ScaleY;
            int RecX;
            int RecY;
            int ScaleM;

            ImgX = pbxMapa.Image.Height;
            ImgY = pbxMapa.Image.Width;
            if (e.PageSettings.Landscape == false) // foto
            {
                PSizeX = e.PageSettings.PaperSize.Height;
                PSizeY = e.PageSettings.PaperSize.Width;
            }
            else // paisagem
            {
                PSizeX = e.PageSettings.PaperSize.Width;
                PSizeY = e.PageSettings.PaperSize.Height;
            }

            ScaleX = PSizeX / ImgX;
            ScaleY = PSizeY / ImgY;

            if (ScaleX < ScaleY)
                ScaleM = ScaleX;
            else
                ScaleM = ScaleY;

            RecY = ImgY * ScaleM;
            RecX = ImgX * ScaleM;
            e.Graphics.DrawImage(pbxMapa.Image, 0, 0, RecY, RecX);

            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    if (ctrl.Visible == true)
                    {
                        SolidBrush b = new SolidBrush(ctrl.ForeColor);
                        if (e.PageSettings.Landscape == true)
                            e.Graphics.DrawString(ctrl.Text, ctrl.Font, b, ctrl.Location.X * ScaleX, ctrl.Location.Y * ScaleY); // Preciso arrumar algo aqui que funcione para landscape
                        else
                            e.Graphics.DrawString(ctrl.Text, ctrl.Font, b, ctrl.Location.X * ScaleX, ctrl.Location.Y * ScaleY); // Funciona para foto, mas nao para landscape
                    }
                }
            }
            */

            Point ponto = new Point(0, 0);
            e.Graphics.Clear(Color.White);

            // Foi a única maneira que encontrei, até agora...
            if (e.PageSettings.Landscape == true)
                e.Graphics.DrawImage(pbxMapa.Image,e.Graphics.VisibleClipBounds.Location); // Funciona melhor para landscape
            else
                e.Graphics.DrawImage(pbxMapa.Image, new Rectangle(0, 0, pbxMapa.Width, pbxMapa.Height), // Funciona melhor para foto
                    new Rectangle(0, 0, pbxMapa.Image.Width, pbxMapa.Image.Height), GraphicsUnit.Pixel);

            foreach (Control ctrl in pbxMapa.Controls)
            {
                if (ctrl is Label)
                {
                    if (ctrl.Visible == true)
                    {
                        SolidBrush b = new SolidBrush(ctrl.ForeColor);
                        if (e.PageSettings.Landscape == true)
                            e.Graphics.DrawString(ctrl.Text, ctrl.Font, b, ctrl.Location.X, ctrl.Location.Y); // Preciso arrumar algo aqui que funcione para landscape
                        else
                            e.Graphics.DrawString(ctrl.Text, ctrl.Font, b, ctrl.Location.X, ctrl.Location.Y); // Funciona para foto, mas nao para landscape
                    }
                }
            }
        }

        private void smiSalvarComoImagem_Click(object sender, EventArgs e)
        {
            if ((pbxMapa.Height > 0) && (pbxMapa.Width > 0))
            {
                var wfactor = (double)pbxMapa.Image.Width / pbxMapa.ClientSize.Width;
                var hfactor = (double)pbxMapa.Image.Height / pbxMapa.ClientSize.Height;

                var resizeFactor = Math.Max(wfactor, hfactor);
                Bitmap map = new Bitmap((int)(pbxMapa.Image.Width / resizeFactor), (int)(pbxMapa.Image.Height / resizeFactor)); // Area geral da imagem

                Point ponto = new Point(0, 0);
                Graphics g = Graphics.FromImage(map);
                g.Clear(Color.White);

                g.DrawImage(pbxMapa.Image, new Rectangle(0, 0, pbxMapa.Width, pbxMapa.Height),
                    new Rectangle(0, 0, pbxMapa.Image.Width, pbxMapa.Image.Height), GraphicsUnit.Pixel);

                foreach (Control ctrl in pbxMapa.Controls)
                {
                    if (ctrl is Label)
                    {
                        if (ctrl.Visible == true)
                        {
                            SolidBrush b = new SolidBrush(ctrl.ForeColor);
                            g.DrawString(ctrl.Text, ctrl.Font, b, ctrl.Location.X, ctrl.Location.Y);
                        }
                    }
                }

                var fd = new SaveFileDialog();
                fd.FileName = "MapaCorporal";
                fd.Filter = "Bitmap Files (*.BMP)|*.bmp|JPEG Files (*.JPG)|*.jpg|PNG Files (*.PNG)|*.png";
                fd.AddExtension = true;
                fd.InitialDirectory = Path.GetFullPath(initialdir);
                if (fd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    switch (Path.GetExtension(fd.FileName).ToUpper())
                    {
                        case ".BMP":
                            map.Save(fd.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
                            break;
                        case ".JPG":
                            map.Save(fd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                        case ".PNG":
                            map.Save(fd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            ContextMenuStrip cms = sender as ContextMenuStrip;
            if (cms != null)
            {
                Control sourceControl = cms.SourceControl;
                if (sourceControl is PictureBox)
                {
                    smiSelecionarCor.Visible = false;
                    smiSelecionarFonte.Visible = false;
                    smiOcultar.Visible = false;
                    tss1.Visible = false;
                    tss3.Visible = true;

                    smiImprimir.Visible = true;
                    smiSalvarComoImagem.Visible = true;
                }
                else if (sourceControl is Label)
                {
                    smiSelecionarCor.Visible = true;
                    smiSelecionarFonte.Visible = true;
                    smiOcultar.Visible = true;
                    tss1.Visible = true;
                    tss3.Visible = false;

                    smiImprimir.Visible = false;
                    smiSalvarComoImagem.Visible = false;
                }
            }
        }

        private void pbxMapa_Click(object sender, EventArgs e)
        {

        }
    }
}

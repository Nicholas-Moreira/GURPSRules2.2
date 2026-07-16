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
    public partial class FormPrincipal : Form
    {
        List<String> files = new List<String>();
        private Stack<Point> points = new Stack<Point>(); // Os pontos que formarão a linha
        double fator = 0;
        FileInfo fi;
        String currentDir;

        WMPLib.WindowsMediaPlayer tocador = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer tocador2 = new WMPLib.WindowsMediaPlayer();
        String lastdirCenas, lastdirEventos;
        List<String> sonsSituacoes = new List<String>();
        List<String> sonsMusicas = new List<String>();
        Button lastBtn, lastBtn2 = null;

        public FormPrincipal()
        {
            InitializeComponent();
            fi = new FileInfo("gurps.ini");
            currentDir = Environment.CurrentDirectory;

            try
            {
                fator = (Convert.ToDouble(tbxMilhas.Text) / Convert.ToDouble(tbxPixels.Text));
            }
            catch { fator = 1.111111F; }

            new ToolTip().SetToolTip(pbxMapa, "Clique para a esquerda ou direita para buscar a próxima imagem do diretório.");

            inicializarTocadores();

            OpenChildForms();
        }

        private void OpenChildForms()
        {
            // Cria e abre a primeira janela filha
        }

        private void inicializarTocadores()
        {
            tocador.settings.setMode("loop", true);
            tocador.settings.volume = tbVolumeMusicas.Value;
            tocador2.settings.setMode("loop", false);
            tocador2.settings.volume = tbVolumeSons.Value;

            lastdirCenas = "musicas";
            lastdirEventos = "sons";
            try
            {
                sonsMusicas = Directory.GetFiles(lastdirCenas, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList();
                sonsSituacoes = Directory.GetFiles(lastdirEventos, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList();
            }
            catch
            {
                MessageBox.Show("Erro! Um ou os dois diretórios de sons não existem!");
                Application.Exit();
            }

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
            string som = Directory.GetFiles(lastdirEventos, "*" + padrao + "*", SearchOption.TopDirectoryOnly).Where(s => s.ToLower().EndsWith(".mp3") || s.ToLower().EndsWith(".wav")).ToList()[0];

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
            lblPercVolume.Text = (tocador.settings.volume).ToString() + "%";
        }

        private void pnMusicas_Click(object sender, EventArgs e)
        {
            if (lastBtn2 != null)
                lastBtn2.BackColor = SystemColors.Control;
            tocador.controls.stop();
        }

        private void ckLoopMusicas_CheckedChanged(object sender, EventArgs e)
        {
            tocador.settings.setMode("loop", ckLoopMusicas.Checked);
        }

        private void ckLoopSons_CheckedChanged(object sender, EventArgs e)
        {
            tocador2.settings.setMode("loop", ckLoopSons.Checked);
        }

        private void tbVolumeSons_Scroll(object sender, EventArgs e)
        {
            tocador2.settings.volume = tbVolumeSons.Value;
            lblPercVolume2.Text = (tocador2.settings.volume).ToString() + "%";
        }

        private void panel7_Click(object sender, EventArgs e)
        {
            if (lastBtn != null)
                lastBtn.BackColor = SystemColors.Control;

            tocador2.controls.stop();
        }

        //-----------------------------------------------
        // Inicio dos modulos
        //-----------------------------------------------

        private void caminhadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formCaminhada formCaminhada = new formCaminhada();
            formCaminhada.ShowDialog();
        }

        private void saltoEmAlturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formSalto formSalto = new formSalto();
            formSalto.ShowDialog();
        }

        private void combateÀDistânciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formAtaque formAtaque = new formAtaque();
            formAtaque.ShowDialog();
        }

        private void modificadorParaDefesaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDefesasAtivas form = new FormDefesasAtivas();
            form.Owner = this;
            form.Show();
        }

        private void fadigaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formFadiga frm = new formFadiga();
            frm.ShowDialog();
        }

        private void sobreOGURPSRulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox formulario = new AboutBox();
            formulario.ShowDialog();
        }

        private void arremessoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formArremesso formulario = new formArremesso();
            formulario.ShowDialog();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;

            int x = Screen.PrimaryScreen.WorkingArea.Width - (btnOcultarImagem.Size.Width + 20);
            btnOcultarImagem.Location = new Point(x, 30);

            x = Screen.PrimaryScreen.WorkingArea.Width - (btnOcultarSons.Size.Width + 20);
            btnOcultarSons.Location = new Point(x, 70);

            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gurps.ini");

            if (File.Exists(iniPath))
            {
                // Ler todas as linhas do arquivo INI
                var lines = File.ReadAllLines(iniPath);
                string caminhoRelativo = null;
                string escalaRelativa = null;

                // Procurar pela linha com a chave "principal" para obter o caminho do mapa
                foreach (var line in lines)
                {
                    if (line.StartsWith("principal="))
                    {
                        caminhoRelativo = line.Substring("principal=".Length).Trim();
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(caminhoRelativo))
                {
                    // Combina o diretório "mapas" com o caminho relativo
                    string caminhoCompleto = Path.Combine(Path.GetFullPath("mapas"), caminhoRelativo);

                    // Verifica se o arquivo de imagem existe
                    if (File.Exists(caminhoCompleto))
                    {
                        try
                        {
                            // Carregar a imagem no PictureBox
                            pbxMapa.Image = new Bitmap(caminhoCompleto);
                            pbxMapa.ImageLocation = caminhoCompleto;

                            if (pbxMapa.Image.Size.Height > Screen.PrimaryScreen.WorkingArea.Height ||
                                pbxMapa.Image.Size.Width > Screen.PrimaryScreen.WorkingArea.Width)
                            {
                                pbxMapa.SizeMode = PictureBoxSizeMode.Zoom;
                            }
                            else
                            {
                                pbxMapa.SizeMode = PictureBoxSizeMode.CenterImage;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Erro ao carregar o mapa: {ex.Message}");
                        }

                        // Agora procurar pela escala do mapa carregado
                        foreach (var line in lines)
                        {
                            if (line.StartsWith("escala=") && line.Contains(caminhoRelativo))
                            {
                                escalaRelativa = line.Substring("escala=".Length).Trim();
                                break;
                            }
                        }

                        if (!string.IsNullOrEmpty(escalaRelativa))
                        {
                            try
                            {
                                // Padrão da escala: mapas\Amet-Su\Map.png-<tbxPixels.Text>px<tbxMilhas.Text><btnEscala.Text>
                                string[] escalaPartes = escalaRelativa.Split('^');
                                if (escalaPartes.Length > 1)
                                {
                                    // A parte após o primeiro "-" contém as informações de pixels, milhas e escala
                                    string[] escalaDetalhes = escalaPartes[1].Split(new[] { "px" }, StringSplitOptions.None);

                                    // Atribuir valores a tbxPixels, tbxMilhas e btnEscala
                                    if (escalaDetalhes.Length > 1)
                                    {
                                        tbxPixels.Text = escalaDetalhes[0];

                                        // Verificar se a escala é em milhas ou km
                                        string medida = escalaDetalhes[1];
                                        if (medida.EndsWith("Milhas"))
                                        {
                                            tbxMilhas.Text = medida.Replace("Milhas", "").Trim();
                                            btnMedida.Text = "Milhas";
                                        }
                                        else
                                        {
                                            tbxMilhas.Text = medida.Replace("Km", "").Trim();
                                            btnMedida.Text = "Km";
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Erro ao processar a escala: {ex.Message}");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Escala para o mapa atual não foi encontrada.");
                        }

                        // Atualizar ou criar a entrada da escala no arquivo INI
                        string novaEscala = $"{caminhoRelativo}^{tbxPixels.Text}px{tbxMilhas.Text}{btnMedida.Text}";
                        AtualizarArquivoINI("escala", novaEscala);
                    }
                    else
                    {
                        MessageBox.Show("Arquivo de mapa não encontrado: " + caminhoCompleto);
                    }
                }
                else
                {
                    MessageBox.Show("Caminho para o mapa principal não foi encontrado no arquivo INI.");
                }
            }
            else
            {
                MessageBox.Show("Arquivo de configuração (gurps.ini) não encontrado.");
            }
        }


        private void btnOcultar_Click(object sender, EventArgs e)
        {
            if (pbxMapa.Visible == true)
            {
                btnOcultarImagem.Text = "Mostrar Imagem";
                pbxMapa.Visible = false;
            }
            else
            {
                btnOcultarImagem.Text = "Ocultar Imagem";
                pbxMapa.Visible = true;
            }
        }

        private void escavaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formEscavacao formulario = new formEscavacao();
            formulario.ShowDialog();
        }

        private void mapaHexagonalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formHexmap formulario = new formHexmap();
            formulario.ShowDialog();
        }

        private void FormPrincipal_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void iniciativaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormIniciativa form = new FormIniciativa();
            form.ShowDialog();
        }
                
        private void golpesFulminantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFulminante form = new FormFulminante();
            form.ShowDialog();
        }

        private void partesDoCorpoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPartesCorpo form = new FormPartesCorpo();
            form.ShowDialog();
        }

        private void posturasEPartesDoCorpoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPosturas form = new FormPosturas();
            form.ShowDialog();
        }

        private void quedaLivreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQueda formulario = new FormQueda();
            formulario.ShowDialog();
        }

        private void danoPorColisãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormColisao formColisao = new FormColisao();
            formColisao.ShowDialog();
        }

        private void danoPorQueimaduraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formQueimadura formQueimadura = new formQueimadura();
            formQueimadura.ShowDialog();
        }

        private void danoPorExplosãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormExplosoes form = new FormExplosoes();
            form.ShowDialog();
        }

        private void danoPorObjetosArremessadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formArremesso form = new formArremesso();
            form.ShowDialog();
        }

        private void pVDeObjetosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPVObjetos form = new FormPVObjetos();
            form.ShowDialog();
        }

        private void calculadoraDeDemoliçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDemolicao form = new FormDemolicao();
            form.ShowDialog();
        }

        private void primeirosSocorrosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormSocorros form = new FormSocorros();
            form.ShowDialog();
        }

        private void tabelaDeDanoEstruturalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDanoEstrutural form = new FormDanoEstrutural();
            form.ShowDialog();
        }

        private void tabelaDeRDDeCoberturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRDCoberturas form = new FormRDCoberturas();
            form.ShowDialog();
        }
        
        private void projeçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProjecao form = new FormProjecao();
            form.ShowDialog();
        }

        private void pbxMapa_Click(object sender, EventArgs e)
        {
        }

        private void pbxMapa_MouseDown(object sender, MouseEventArgs e)
        {
            points.Clear();
            points.Push(e.Location);

            lblDist.Left = (pbxMapa.Width - lblDist.Width) / 2;
            lblDist.Top = (pbxMapa.Height - lblDist.Height) / 2;
        }

        private void pbxMapa_MouseMove(object sender, MouseEventArgs e)
        {
            if (points.Count > 1)
            {
                points.Pop();
            }
            
            if (points.Count > 0 && e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                points.Push(e.Location);
                pbxMapa.Invalidate();
            }
        }

        private void roladorDeDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process pProcess = new System.Diagnostics.Process();
            pProcess.StartInfo.FileName = @"Rolador de Dados.exe";
            pProcess.Start();
        }

        private void sucessoDecidivoEFalhaCríticaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSucessoFalha form = new FormSucessoFalha();
            form.ShowDialog();
        }

        private void geradorDeAnagramasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAnagramas form = new FormAnagramas();
            form.ShowDialog();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Forma de se utilizar o reprodutor:\n\n1)Deposite os efeitos sonoros a serem utilizados na campanha no diretório SONS;\n\n2) Renomeie esses arquivos (sem alterar a extensão!) para os nomes reais dos efeitos sonoros;\n\n3) Deposite os arquivos de músicas a serem utilizados nas cenas do jogo na pasta MUSICAS;\n\n4) Como no caso dos efeitos sonoros, renomeie os arquivos para o nome das cenas -- se indexar os arquivos, colocando 1, 2, 3... antes do nome, o sistema criará os botões na ordem que você preferir).\n\nATENÇÃO!\n\na) São aceitos apenas arquivos MP3 e WAV pelo sistema;\n\nb)Não apague os diretórios.");
        }

        private void mostrarPaineisDeEfeitosSonorosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnEfeitosSonoros.Visible = true;
            pnMusica.Visible = true;
        }

        private void pnMusica_DoubleClick(object sender, EventArgs e)
        {
            pnMusica.Visible = false;
        }

        private void pnEfeitosSonoros_DoubleClick(object sender, EventArgs e)
        {
            pnEfeitosSonoros.Visible = false;
        }

        private void btnOcultarSons_Click(object sender, EventArgs e)
        {
            if (pnEfeitosSonoros.Visible == true || pnMusica.Visible == true)
            {
                pnEfeitosSonoros.Visible = false;
                pnMusica.Visible = false;
                btnOcultarSons.Text = "Mostrar Sons";
                lblDescMilhas.Visible = true;
            }
            else
            {
                pnEfeitosSonoros.Visible = true;
                pnMusica.Visible = true;
                btnOcultarSons.Text = "Ocultar Sons";
                lblDescMilhas.Visible = false;
            }
        }

        private void rapidFireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFogoContinuo form = new FormFogoContinuo();
            form.ShowDialog();
        }

        private void espingardasEMúltiplosProjéteisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEspingarda form = new FormEspingarda();
            form.ShowDialog();
        }

        private void pDMsNPCsAleatóriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormNPCsAleatorios form = new FormNPCsAleatorios();
            form.ShowDialog();
        }

        private void geradorDeMundosAleatóriosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormGeradorMundos form = new FormGeradorMundos();
            form.ShowDialog();
        }

        private void mundosPorQuantumToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormMundos form = new FormMundos();
            form.ShowDialog();
        }

        private void utilizaçãoDeProjetoresParacrônicosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDeslocamentoQuantico form = new FormDeslocamentoQuantico();
            form.ShowDialog();
        }

        private void testesDeReaçãoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormReacao form = new FormReacao();
            form.ShowDialog();
        }

        private void verificaçãoDePânicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPanico form = new FormPanico();
            form.ShowDialog();
        }

        private void calculadoraParacrônicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormParacronica form = new FormParacronica();
            form.ShowDialog();
        }

        private void somadorDeAtributosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSomadorAtributos form = new FormSomadorAtributos();
            form.ShowDialog();
        }

        private void magiaSintáticaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMagiaSintatica form = new FormMagiaSintatica();
            form.Show();
        }

        private void réguaVelocidadeXDistânciaParaAtaquesÀDistânciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReguaVelocidadeDistancia form = new FormReguaVelocidadeDistancia();
            form.Owner = this;
            form.Show();
        }

        private void esforçoAmpliadoNovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEsforco form = new FormEsforco();
            form.Show();
        }

        private void colisãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormColisao formulario = new FormColisao();
            formulario.ShowDialog();
        }

        private void tabelaDeObjetosVivosENãoVivosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPontosVida form = new FormPontosVida();
            form.ShowDialog();
        }

        private void pontosDeVidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPV form = new FormPV();
            form.ShowDialog();
        }

        private void explicaçãoDosPontosDeFadigaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formFadiga formFadiga = new formFadiga();
            formFadiga.ShowDialog();
        }

        private void aleatorizaçãoNoVerdeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVerde form = new FormVerde();
            form.ShowDialog();
        }

        private void opanAIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAI form = new FormAI();
            form.ShowDialog();
        }

        private void geradorDeNomesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process pProcess = new System.Diagnostics.Process();
            pProcess.StartInfo.FileName = @"Amet-Su Randon Names Generator 1.0.exe";
            pProcess.Start();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FormRiquezaStatus formulario = new FormRiquezaStatus();
            formulario.ShowDialog();
        }

        private void constituiçãoFísicaPorTipoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConstituicao form = new FormConstituicao();
            form.ShowDialog();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            FormAliados form = new FormAliados();
            form.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            FormAptidaoMagica form = new FormAptidaoMagica();
            form.ShowDialog();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            FormAtaqueInato form = new FormAtaqueInato();
            form.ShowDialog();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            formAtribulacao formAtribulacao = new formAtribulacao();
            formAtribulacao.ShowDialog();
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            FormCrescimento form = new FormCrescimento();
            form.ShowDialog();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            FormContato form = new FormContato();
            form.ShowDialog();
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            FormDeficienciaFisica form = new FormDeficienciaFisica();
            form.ShowDialog();
        }

        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            FormDeficienciaFisica form = new FormDeficienciaFisica();
            form.ShowDialog();
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            FormDependencia form = new FormDependencia();
            form.ShowDialog();
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            FormDependentes form = new FormDependentes();
            form.ShowDialog();
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            FormDobra form = new FormDobra();
            form.ShowDialog();
        }

        private void toolStripMenuItem16_Click(object sender, EventArgs e)
        {
            FormDorCronica form = new FormDorCronica();
            form.ShowDialog();
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            FormEncolhimento form = new FormEncolhimento();
            form.ShowDialog();
        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            FormInimigos form = new FormInimigos();
            form.ShowDialog();
        }

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            FormMetamorfose form = new FormMetamorfose();
            form.ShowDialog();
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            FormPatrono form = new FormPatrono();
            form.ShowDialog();
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            FormReputacao form = new FormReputacao();
            form.ShowDialog();
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {
            FormVicios form = new FormVicios();
            form.ShowDialog();
        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            FormVoo form = new FormVoo();
            form.ShowDialog();
        }

        private void toolStripMenuItem12_Click_1(object sender, EventArgs e)
        {
            FormAudicao form = new FormAudicao();
            form.ShowDialog();
        }

        private void redutorDeCargaPorSTDeLevantamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRedutorCarga form = new FormRedutorCarga();
            form.ShowDialog();
        }

        private void gemasDeEnergiaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormGemasEnergia formulario = new FormGemasEnergia();
            formulario.ShowDialog();
        }

        private void itensMágicosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormItensMagicos formulario = new FormItensMagicos();
            formulario.ShowDialog();
        }

        private void magiaCerimonialToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormMagiaCerimonial form = new FormMagiaCerimonial();
            form.ShowDialog();
        }

        private void alterarPlanoDeFundoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Abrir arquivo de imagem";
                openFileDialog.InitialDirectory = Path.GetFullPath("mapas");
                openFileDialog.DefaultExt = "jpg";
                openFileDialog.Filter = "All Files (*.*)|*.*|JPEG Files (*.jpg)|*.jpg|BMP Files (*.bmp)|*.bmp|GIF Files (*.gif)|*.gif|PNG Files (*.png)|*.png";
                openFileDialog.FilterIndex = 1;
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
                {
                    try
                    {
                        // Carregar a nova imagem no PictureBox
                        Image novaImagem = new Bitmap(openFileDialog.FileName);
                        pbxMapa.Image = novaImagem;

                        if (novaImagem.Size.Height > Screen.PrimaryScreen.WorkingArea.Height ||
                            novaImagem.Size.Width > Screen.PrimaryScreen.WorkingArea.Width)
                        {
                            pbxMapa.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        else
                        {
                            pbxMapa.SizeMode = PictureBoxSizeMode.CenterImage;
                        }

                        // Armazenar o caminho da imagem selecionada
                        pbxMapa.ImageLocation = openFileDialog.FileName;

                        string caminhoRelativo = ObterCaminhoRelativo(openFileDialog.FileName);
                        AtualizarListaArquivos(openFileDialog.FileName);

                        // Atualiza o arquivo INI com o caminho relativo da nova imagem (chave principal)
                        AtualizarArquivoINI("principal", caminhoRelativo);

                        // Verifica se já existe uma escala para o mapa no arquivo INI
                        string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gurps.ini");

                        if (File.Exists(iniPath))
                        {
                            var lines = File.ReadAllLines(iniPath);

                            foreach (var line in lines)
                            {
                                if (line.StartsWith("escala=") && line.Contains(caminhoRelativo))
                                {
                                    // Se uma escala correspondente ao mapa for encontrada
                                    string escalaRelativa = line.Substring("escala=".Length).Trim();

                                    // Exemplo de escala: mapas\Amet-Su\Map.png^56px1120Km
                                    string[] escalaPartes = escalaRelativa.Split('^'); // Separar o nome do mapa da escala

                                    if (escalaPartes.Length == 2)
                                    {
                                        // Agora dividir a escala em pixels e medida usando "px" como separador
                                        string[] detalhesEscala = escalaPartes[1].Split(new[] { "px" }, StringSplitOptions.None);

                                        if (detalhesEscala.Length == 2)
                                        {
                                            tbxPixels.Text = detalhesEscala[0].Trim(); // Preenche tbxPixels
                                            string medida = detalhesEscala[1].Trim();

                                            // Verifica se a medida é em milhas ou quilômetros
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
                                    }

                                    break; // Escala encontrada, interrompe o loop
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Arquivo de configuração (gurps.ini) não encontrado.");
                        }

                        btnOcultarImagem.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Não foi possível abrir o arquivo. Erro: {ex.Message}");
                    }
                }
            }
        }


        private void AtualizarListaArquivos(string caminhoArquivo)
        {
            FileInfo fimapa = new FileInfo(caminhoArquivo);
            files = Directory.GetFiles(fimapa.Directory.FullName, "*.*", SearchOption.AllDirectories)
                    .Where(s => s.ToLower().EndsWith(".jpeg") || s.ToLower().EndsWith(".jpg") || s.ToLower().EndsWith(".bmp")
                             || s.ToLower().EndsWith(".gif") || s.ToLower().EndsWith(".png"))
                    .ToList();
        }

        private string ObterCaminhoRelativo(string caminhoAbsoluto)
        {
            string diretorioMapas = Path.GetFullPath("mapas");

            // Garante que o diretório base termina com uma barra
            if (!diretorioMapas.EndsWith(Path.DirectorySeparatorChar.ToString()))
            {
                diretorioMapas += Path.DirectorySeparatorChar;
            }

            // Converte os caminhos em URIs para garantir que o path relativo seja calculado corretamente
            Uri diretorioMapasUri = new Uri(diretorioMapas);
            Uri arquivoUri = new Uri(caminhoAbsoluto);

            // Obter o caminho relativo
            Uri caminhoRelativoUri = diretorioMapasUri.MakeRelativeUri(arquivoUri);
            string caminhoRelativo = Uri.UnescapeDataString(caminhoRelativoUri.ToString());

            return caminhoRelativo;
        }

        private void AtualizarArquivoINI(string chave, string valor)
        {
            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gurps.ini");

            if (File.Exists(iniPath))
            {
                var lines = File.ReadAllLines(iniPath).ToList();
                bool chaveEncontrada = false;

                if (chave == "principal")
                {
                    // Se for a chave "principal", sempre substituir
                    for (int i = 0; i < lines.Count; i++)
                    {
                        if (lines[i].StartsWith("principal="))
                        {
                            lines[i] = $"principal={valor}"; // Substitui o valor da chave "principal"
                            chaveEncontrada = true;
                            break;
                        }
                    }

                    if (!chaveEncontrada)
                    {
                        // Adiciona "principal" se não existir
                        lines.Add($"principal={valor}");
                    }
                }
                else if (chave == "escala")
                {
                    // Se for a chave "escala", pode haver múltiplas escalas, uma por mapa
                    string mapa = valor.Split('^')[0]; // Extrai o nome do mapa a partir do valor

                    for (int i = 0; i < lines.Count; i++)
                    {
                        // Verifica se a linha contém "escala=" e está associada ao mesmo mapa
                        if (lines[i].StartsWith("escala=") && lines[i].Contains(mapa))
                        {
                            lines[i] = $"escala={valor}"; // Substitui a escala do mapa
                            chaveEncontrada = true;
                            break;
                        }
                    }

                    if (!chaveEncontrada)
                    {
                        // Se a escala para o mapa não for encontrada, adiciona uma nova entrada
                        lines.Add($"escala={valor}");
                    }
                }

                // Reescreve o arquivo INI, preservando as outras chaves
                File.WriteAllLines(iniPath, lines);
            }
            else
            {
                // Se o arquivo não existir, cria um novo
                File.WriteAllText(iniPath, $"{chave}={valor}");
            }
        }

        private void alterarEscalaDoPlanoDeFundoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnEscala.Visible = true;
        }

        private void mapaDeAtributosDePersonagemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formMapaCorporal formulario = new formMapaCorporal();
            formulario.ShowDialog();
        }

        private void tabelasDeEquipamentosToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            FormTabelas formulario = new FormTabelas();
            formulario.ShowDialog();
        }

        private void redutoresPorSituaçãoDeEquipamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEquipamentos form = new FormEquipamentos();
            form.ShowDialog();
        }

        private void danoPorQuedaNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQueda formulario = new FormQueda();
            formulario.ShowDialog();
        }

        private void ampliaçõesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormAmpliacoes form = new FormAmpliacoes();
            form.ShowDialog();
        }

        private void modificadoresParaAtaqueADistânciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAtaqueDistancia form = new FormAtaqueDistancia();
            form.Owner = this;
            form.Show();
        }

        private void modificadoresParaAtaquesCorpoACorpoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAtaqueCorpoACorpo form = new FormAtaqueCorpoACorpo();
            form.Owner = this;
            form.Show();
        }

        private void tolerânciaATemperaturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formToleranciaTemperatura form = new formToleranciaTemperatura();
            form.ShowDialog();
        }
    
        private void limitaçõesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormLimitacoes form = new FormLimitacoes();
            form.ShowDialog();
        }

        private void velBásicaDeslocamentoEEsquivaComAmpliaçõesParaTerraÁguaEArToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVelocidadeBasica form = new FormVelocidadeBasica();
            form.ShowDialog();
        }

        private void FormPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                FormSomadorAtributos form = new FormSomadorAtributos();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.I)
            {
                FormIniciativa form = new FormIniciativa();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                FormAtaqueDistancia form = new FormAtaqueDistancia();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                FormAtaqueCorpoACorpo form = new FormAtaqueCorpoACorpo();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                FormFulminante form = new FormFulminante();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.R)
            {
                FormReacao form = new FormReacao();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.P)
            {
                FormPanico form = new FormPanico();
                form.Owner = this;
                form.Show();
            }
            else if (e.Control && e.KeyCode == Keys.D)
            {
                FormDefesasAtivas form = new FormDefesasAtivas();
                form.Owner = this;
                form.Show();
            }
        }
        private void btnMedida_Click(object sender, EventArgs e)
        {
            if (btnMedida.Text == "Milhas")
                btnMedida.Text = "Km";
            else
                btnMedida.Text = "Milhas";
        }
        private void btnAceitar_Click(object sender, EventArgs e)
        {
            pnEscala.Visible = false;

            if (!string.IsNullOrEmpty(pbxMapa.ImageLocation))
            {
                // Obter o caminho relativo a partir da pasta "mapas"
                string caminhoRelativo = ObterCaminhoRelativo(pbxMapa.ImageLocation);

                // Montar a nova entrada de escala usando os valores dos controles do formulário
                string novaEscala = $"{caminhoRelativo}^{tbxPixels.Text}px{tbxMilhas.Text}{btnMedida.Text}";

                // Atualizar o arquivo INI com a nova linha de escala, para o caminho relativo do mapa
                AtualizarArquivoINI("escala", novaEscala);
            }
            else
            {
                MessageBox.Show("Nenhuma imagem foi carregada.");
            }
        }

        private void audiçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAudicao form = new FormAudicao();
            form.Owner = this;
            form.Show();

        }

        private void magiaSintáticaToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FormMagiaSintatica form = new FormMagiaSintatica();
            form.Owner = this;
            form.Show();
        }

        private void combateDesarmadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCombateDesarmado2 form = new FormCombateDesarmado2();
            form.Owner = this;
            form.Show();
        }

        private void tabelasDeSucessosDecisivosFalhasCríticasEFerimentosEspeciaisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFulminante form = new FormFulminante();
            form.ShowDialog();
        }

        private void tbxMilhas_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double pixels = 0, unidades = 0;

                pixels = Convert.ToDouble(tbxPixels.Text);
                unidades = Convert.ToDouble(tbxMilhas.Text);

                if (pixels < 0)
                    pixels = 1;

                if (unidades < 0)
                    unidades = 1;

                if (btnMedida.Text == "Milhas")
                    lblDescMilhas.Text = unidades + "milhas ou " + Math.Round(unidades * 1.60934F, 2).ToString() + " km.";
                else
                    lblDescMilhas.Text = unidades + " km ou " + Math.Round(unidades / 1.60934F, 2).ToString() + " milhas.";

                fator = unidades / pixels;
            }
            catch { fator = 1.111111F; }
        }

        private void pbxMapa_Paint(object sender, PaintEventArgs e)
        {
            if (points.Count > 1)
            {
                lblDist.Visible = true;
                lblDist.Text = "";

                // Desenha as linhas entre os pontos
                e.Graphics.DrawLines(Pens.Black, points.ToArray());

                // Calcula a distância em pixels entre os dois primeiros pontos
                double dist = Math.Sqrt(Math.Pow(points.ToArray()[0].X - points.ToArray()[1].X, 2) + Math.Pow(points.ToArray()[0].Y - points.ToArray()[1].Y, 2));

                // Aplica o fator de conversão para a distância real
                double distconv = Math.Round(dist * fator, 2); // Conversão em milhas ou km, dependendo da unidade
                double distconvkm = Math.Round(distconv * 1.60934F, 2); // Conversão para km

                // Verifica qual é a unidade selecionada e atualiza o label de acordo
                if (btnMedida.Text == "Milhas")
                {
                    // Se a unidade for milhas, mostra a conversão para quilômetros
                    lblDist.Text = $"{distconv} milhas\n{distconvkm} km\n({Math.Round(dist)} pixels)";
                }
                else
                {
                    // Se a unidade for quilômetros, converte a distância para milhas
                    distconvkm = Math.Round(distconv / 1.60934F, 2); // Converte de km para milhas
                    lblDist.Text = $"{distconv} km\n{distconvkm} milhas\n({Math.Round(dist)} pixels)";
                }
            }
            else
            {
                lblDist.Visible = false;
            }
        }
    }
}

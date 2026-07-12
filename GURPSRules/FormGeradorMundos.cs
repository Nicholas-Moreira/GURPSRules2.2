using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormGeradorMundos : Form
    {
        int nt;
        int contRec;

        public FormGeradorMundos()
        {
            InitializeComponent();
            btnGerar_Click(null, null);
        }

        private int rolagem(int quantidade)
        {
            /*
             * Every time you do new Random() it is initialized using the clock. This means that in a tight loop 
             * you get the same value lots of times. You should keep a single Random instance and keep using 
             * Next on the same instance.
             */
            int soma = 0;
            for (int i = 0; i < quantidade; i++)
            {
                Random rnd = new Random(int.Parse(Guid.NewGuid().ToString().Substring(0, 8), System.Globalization.NumberStyles.HexNumber));
                soma = soma + rnd.Next(1, 6);
            }
            return soma;
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            /*
             * Quantum
             */
            int roll = rolagem(1);
            if (roll == 1) cbxQuantum.SelectedIndex = 0;
            else if (roll == 2) cbxQuantum.SelectedIndex = 1;
            else if (roll == 3) cbxQuantum.SelectedIndex = 2;
            else if ((roll == 4) || (roll == 5)) cbxQuantum.SelectedIndex = 3;
            else if (roll == 6) cbxQuantum.SelectedIndex = 4;

            /*
             * Tipo
             */
            roll = rolagem(1);
            if (roll == 1) cbxTipoMundo.SelectedIndex = 0;
            else if (roll <= 5)
            {
                if (cbxQuantum.SelectedIndex == 3) // Quantum 6
                {
                    int rollQ6 = rolagem(1);
                    if (rollQ6 < 3)
                    {
                        cbxTipoMundo.SelectedIndex = 1;
                    }
                    else // Tipos de Paralelos
                    {
                        int rollPar = rolagem(2);
                        if (rollPar <= 4)
                            cbxTipoMundo.SelectedIndex = 3; // prox
                        else if (rollPar <= 10)
                            cbxTipoMundo.SelectedIndex = 4; // dist
                        else if (rollPar == 11)
                            cbxTipoMundo.SelectedIndex = 5; // inercia
                        else 
                            cbxTipoMundo.SelectedIndex = 6; // mitico
                    }
                }
                else
                {
                    roll = rolagem(1);
                    if (roll <= 3) // Echo
                        cbxTipoMundo.SelectedIndex = 1;
                    else // Paralelo
                    {
                        int rollPar = rolagem(2);
                        if (rollPar <= 4)
                            cbxTipoMundo.SelectedIndex = 3; // prox
                        else if (rollPar <= 10)
                            cbxTipoMundo.SelectedIndex = 4; // dist
                        else if (rollPar == 11)
                            cbxTipoMundo.SelectedIndex = 5; // inercia
                        else
                            cbxTipoMundo.SelectedIndex = 6; // mitico
                    }
                }

                // Ancora: regra do IW pag.88
                if (cbxTipoMundo.SelectedIndex == 1)
                {
                    if (rolagem(3) <= 5) cbxTipoMundo.SelectedIndex = 2;
                }
            }
            else if (roll == 6) cbxTipoMundo.SelectedIndex = 7;
        }

        private void cbxTipoMundo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int roll = rolagem(1);

            if (cbxTipoMundo.SelectedIndex == 0) // Vazio
            {
                pnParalelo.Visible = false;
                pnEco.Visible = false;
                pnVazio.Visible = true;

                roll = rolagem(1);
                if (roll < 5) lblMundoVazio.Text = "Exploração de Recursos Naturais";
                else if (roll == 5) lblMundoVazio.Text = "Colônia da Linha-Base";
                else if (roll == 6) lblMundoVazio.Text = "Mundo Catastrófico";
            }
            else if ((cbxTipoMundo.SelectedIndex == 1) || (cbxTipoMundo.SelectedIndex == 2)) // Eco Ancora
            {
                pnParalelo.Visible = false;
                pnEco.Visible = true;
                pnVazio.Visible = false;

                roll = rolagem(1);
                int roll2 = rolagem(1);
                int roll3 = rolagem(1);
                int roll4 = rolagem(1);
                int roll5 = rolagem(1);
                int ano = 0;

                if (roll == 1) ano = -3400;
                else if (roll == 2) ano = -2500;
                else if (roll == 3) ano = -1600;
                else if (roll == 4) ano = -700;
                else if (roll == 5) ano = 200;
                else if (roll == 6) ano = 1100;

                if (roll2 == 2) ano = ano + 150;
                else if (roll2 == 3) ano = ano + 300;
                else if (roll2 == 4) ano = ano + 450;
                else if (roll2 == 5) ano = ano + 600;
                else if (roll2 == 6) ano = ano + 750;

                if (roll3 == 2) ano = ano + 25;
                else if (roll3 == 3) ano = ano + 50;
                else if (roll3 == 4) ano = ano + 75;
                else if (roll3 == 5) ano = ano + 100;
                else if (roll3 == 6) ano = ano + 125;

                if (roll4 == 2) ano = ano + 4;
                else if (roll4 == 3) ano = ano + 8;
                else if (roll4 == 4) ano = ano + 12;
                else if (roll4 == 5) ano = ano + 16;
                else if (roll4 == 6) ano = ano + 20;

                ano = ano + roll5;

                if (ano < 0)
                {
                    ano = ano * -1; lblAnoEco.Text = ano + " aC";
                }
                else
                {
                    lblAnoEco.Text = ano + " dC";
                }
            }
            else if (cbxTipoMundo.SelectedIndex == 3) // Paralelo Proximo
            {
                pnParalelo.Visible = true;
                pnParaleloProximo.Visible = true;
                pnParaleloDistante.Visible = false;
                pnParaleloMiticoInercia.Visible = false;
                pnEco.Visible = false;
                pnVazio.Visible = false;

                roll = rolagem(1);
                if (roll == 1) lblParaleloProximo.Text = "Cultura Popular";
                else if (roll == 2) lblParaleloProximo.Text = "Alta Cultura";
                else if (roll == 3) lblParaleloProximo.Text = "Economia ou Corporações";
                else if (roll == 4) lblParaleloProximo.Text = "Tecnologia";
                else if (roll == 5) lblParaleloProximo.Text = "Política";
                else if (roll == 6) lblParaleloProximo.Text = "Geopolítica";
            }
            else if (cbxTipoMundo.SelectedIndex == 4) // Paralelo Distante
            {
                pnParalelo.Visible = true;
                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = true;
                pnParaleloMiticoInercia.Visible = false;
                pnEco.Visible = false;
                pnVazio.Visible = false;

                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = true;
                pnParaleloMiticoInercia.Visible = false;

                if (ckHistorico.Checked == false)
                {
                    /*
                     * NT
                     */
                    roll = rolagem(2);
                    if (roll == 3)
                    {
                        int rollNT123 = rolagem(1);
                        if (rollNT123 <= 2)
                        {
                            cbxNT.SelectedIndex = 1;
                        }
                        else if (rollNT123 <= 4)
                        {
                            cbxNT.SelectedIndex = 2;
                        }
                        else
                        {
                            cbxNT.SelectedIndex = 3;
                        }
                    }
                    else if ((roll == 4) || (roll == 5))
                    {
                        cbxNT.SelectedIndex = 4;
                    }
                    else if (roll == 6) cbxNT.SelectedIndex = 5;
                    else if (roll <= 9) cbxNT.SelectedIndex = 6;
                    else if (roll <= 14) cbxNT.SelectedIndex = 7;
                    else if (roll <= 16) cbxNT.SelectedIndex = 8;
                    else cbxNT.SelectedIndex = 9;
                }
                else
                {
                    roll = rolagem(2);
                    if (roll != 12) cbxNT.SelectedIndex = 0;
                    else
                    {
                        int rollNot0 = rolagem(3);
                        if (rollNot0 <= 9) cbxNT.SelectedIndex = 1;
                        else if (rollNot0 <= 13) cbxNT.SelectedIndex = 2;
                        else if (rollNot0 <= 15) cbxNT.SelectedIndex = 3;
                        if (rollNot0 <= 17) 
                            cbxNT.SelectedIndex = 4;
                        else
                        {
                            int roll789 = rolagem(3);
                            if (roll789 <= 9) cbxNT.SelectedIndex = 5;
                            else if (roll789 <= 13) cbxNT.SelectedIndex = 6;
                            else if (roll789 == 14) cbxNT.SelectedIndex = 7;
                            else if (roll789 == 15) cbxNT.SelectedIndex = 8;
                            else cbxNT.SelectedIndex = 9;
                        }
                    }
                }

                /*
                 * Variantes tecnologicas
                 */
                int rollVT = rolagem(1);
                if (rollVT >= 5)
                {
                    roll = rolagem(2);
                    int nt = Convert.ToInt16(cbxNT.Text.Split(' ')[1].Replace('+', ' '));
                    if (nt > 5)
                        roll = roll + (nt - 5);
                    else
                        roll = roll - (5 - nt);

                    if (roll <= 3) cbxVarianteTecnologica.SelectedIndex = 0;
                    else if (roll <= 5) cbxVarianteTecnologica.SelectedIndex = 1;
                    else if (roll <= 7) cbxVarianteTecnologica.SelectedIndex = 2;
                    else if (roll <= 8) cbxVarianteTecnologica.SelectedIndex = 3;
                    else if (roll <= 9) cbxVarianteTecnologica.SelectedIndex = 4;
                    else cbxVarianteTecnologica.SelectedIndex = 5;
                }
                else
                {
                    cbxVarianteTecnologica.SelectedIndex = 6;
                    lblDetalheVariante.Text = "Variante tecnológica inexistente.";
                }
            }
            else if (cbxTipoMundo.SelectedIndex == 5) // Paralelo Grande Inercia
            {
                pnParalelo.Visible = true;
                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = false;
                pnParaleloMiticoInercia.Visible = true;
                pnEco.Visible = false;
                pnVazio.Visible = false;

                String expl = "Some parallels remain relatively close to Homeline history despite major divergences such as magic or supers, or changepoints centuries\n" +
                              "in the past that should ordinarily have produced much greater variances in history and politics. The classic example is Ezcalli (p. 122),\n" +
                              "which somehow produced an Aztec empire culturally almost identical to that in Homeline’s 15th century, despite a divergence point two\n" +
                              "millennia earlier and massive cultural contamination of Meso-America by European and Near Eastern civilizations. The so-called “United\n" +
                              "States of Lizardia” parallel (p. 148) is another – even though the inhabitants are sentient, evolved dinosaurs!\n\nParachronic theorists\n" +
                              "aren’t sure what to make of high-inertia parallels. Some believe that some forms of magic or superpowered psi have a damping effect on\n" +
                              "temporal change rates. Others consider high-inertia worldlines proof of the “law of very big numbers” and argue that if Ezcalli, for example,\n" +
                              "exists, there must be tens of thousands more parallels than current quantum theory predicts – possibly in a “dimension” perpendicular to the\n" +
                              "standard quantum array. Still others argue that some agency, perhaps time travelers or an unknown dimension-hopping group, has meticulously\n" +
                              "built Ezcalli or other high-inertia parallels for an unguessable purpose. ";
                lblExplicacao.Text = expl;
            }
            else if (cbxTipoMundo.SelectedIndex == 6) // Paralelo Mitico
            {
                pnParalelo.Visible = true;
                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = false;
                pnParaleloMiticoInercia.Visible = true;
                pnEco.Visible = false;
                pnVazio.Visible = false;

                String expl = "These parallels mirror the settings of Homeline fiction, mythology, and folklore. Infinity paraphysicists aren’t sure whether the existence\n" +
                              "of myth parallels means that famous authors are latent psionics who see other worlds in dreams or subconscious clairvoyance, or whether it\n" +
                              "provides powerful evidence for the Williams-Khor Hypothesis (p. 21). Neither explanation is particularly convincing, or particularly comforting,\n" +
                              "and some Homeline theorists believe that myth parallels are built by unknown powerful figures such as Cabalistic magicians or even “gods”.\n\n" +
                              "The GM needs to choose the myth, the version of it the parallel follows, and the degree to which the parallel remains true to literature or\n" +
                              "folklore. The Parallel Civilizations Table can perhaps give the GM a nudge toward a random culture for the parallel’s legendary source, but\n" +
                              "choosing a familiar myth is easier for the GM, and usually more fun for the players. ";
                lblExplicacao.Text = expl;
            }
            else if (cbxTipoMundo.SelectedIndex == 7) // Desafio
            {
                pnParalelo.Visible = true;
                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = false;
                pnParaleloMiticoInercia.Visible = true;
                pnEco.Visible = false;
                pnVazio.Visible = false;

                String exp = "";
                roll = rolagem(3);
                if (roll <= 4)
                    exp = "Doenças\n\n"+
                          "A disease capable of wiping out all of humanity is, evolutionarily speaking, highly unlikely. Although plague worlds such as Attila (p. 110),\n"+
                          "Ariane (p. 128), and the terrifying Gotha-parallels (p. 128) exist, humanity (if not civilization) usually begins recovery within a few\n" +
                          "generations. Such plague worlds are still very dangerous for unprotected outworld visitors, of course, and Infinity maintains strict\n" +
                          "decontamination procedures for returning conveyors, just in case. Plagues that actually eradicate humanity are usually either bioengineered\n" + 
                          "war-plagues or paranormal ones. ";
                else if (roll <= 6)
                    exp = "Catástrofe Cósmica\n\n" +
                          "Although Earth seems to dwell in a pretty safe neighborhood, cosmically speaking, it only takes one asteroid impact to ruin your whole species.\n" +
                          "Most of the Lucifer worlds (p. B528) suffered asteroid or comet impacts (although not all of them are hell worlds; see p. 133). A nearby gamma-ray\n" + 
                          "burster or supernova sterilized Lucifer-3 (p. B528). Solar flares, dark energy, black holes, and any number of other dangers wait out there. ";
                else if (roll <= 8)
                    exp = "Desastre Ecológico\n\n" +
                          "Whether manmade or natural, global climate shifts or extinction events can wipe out civilization in under a century. If the atmosphere dies, it\n" +
                          "can wipe out all multicellular life. A returning Ice Age, runaway global warming, catastrophic species depletion, and catastrophic volcanism are\n" + 
                          "the four most common conditions on ecological hell worlds. Asteroid strikes or uncontrolled sorcery might replicate any of these effects. ";
                else if (roll <= 15)
                    exp = "Guerra Global\n\n" +
                          "To truly endanger the human race, a global war has to be fought at TL7 or higher (or with equivalently deadly magics). Most such wars begin as\n" +
                          "(or include) nuclear wars; almost all of them kill their billions by plague and famine after the bombs have destroyed cities and crops. On some\n" +
                          "worlds, nuclear warfare produces evil mutant supermen (or submen), nuclear winter, or magical manastorms, as well as piles of corpses and\n" + 
                          "charred cities. ";
                else
                    exp = "Desastre Estranho\n\n" +
                          "Unclassifiable or unusual events crop up fairly often in the Infinite Worlds, and some of them doom humanity. Drexler (p. B528) and Leviathan\n" +
                          "(p. 129) are two examples of strange new hells; the GM’s fiendishness and creativity are the only limits to what possible disasters the Scouts might\n" +
                          "encounter. Unleashed demons, angry gods, and powerful Things Man Was Not Meant To Know would fit in this category, although some cosmic catastrophes\n" + 
                          "might be indistinguishable from the return of the Ancient Ones to near-Earth space. ";

                lblExplicacao.Text = exp;
            }
            else // Nada selecionado
            {
                pnParalelo.Visible = false;
                pnParaleloProximo.Visible = false;
                pnParaleloDistante.Visible = false;
                pnParaleloMiticoInercia.Visible = false;
                pnEco.Visible = false;
                pnVazio.Visible = false;
            }
        }

        private void cbxVarianteTecnologica_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
             * Nível de poder padrão para magos, psis e supers
             */
            lblDetalheVariante.Text = "";
            String pontuacaoMedia;
            if ((cbxVarianteTecnologica.SelectedIndex == 0) || (cbxVarianteTecnologica.SelectedIndex == 3) || (cbxVarianteTecnologica.SelectedIndex == 4))
            {
                pontuacaoMedia = (rolagem(1) * 25).ToString();
                lblDetalheVariante.Text = "Pontuação Média: " + pontuacaoMedia + " pontos";
            }
            else
                lblDetalheVariante.Text = "Pontuação Média: default";

            int roll = rolagem(1);
            if (cbxVarianteTecnologica.SelectedIndex == 0) // Magia
            {
                if (roll == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagia aceita teoricamente ou oculta.";
                else if (roll == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagia aberta, porém rara.";
                else if (roll == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagia aberta, porém rara.";
                else if (roll == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagia aberta e comum.";
                else if (roll == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagos dominam a Terra";
                else if (roll == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMagia é um habilidade universal.";

                int rollMana = rolagem(1);
                if (rollMana == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Baixo";
                else if (rollMana == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Normal";
                else if (rollMana == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Normal";
                else if (rollMana == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Normal";
                else if (rollMana == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Alto";
                else if (rollMana == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nNível de Mana: Muito Alto";

            }
            else if (cbxVarianteTecnologica.SelectedIndex == 1) // Tecnologia divergente
            {
                int rolldiv = 1000;
                while (rolldiv != 0)
                    rolldiv = rolagem(1) + (nt-7);
                int div = nt - rolldiv;
                lblDetalheVariante.Text = lblDetalheVariante.Text + "\nDivergente tecnológica em NT " + div + " (NT " + div + "+" + rolldiv + ")";
            }
            else if (cbxVarianteTecnologica.SelectedIndex == 2)
            {
                /*
                 * Split Technology: Roll 1d and apply the result to the indicated field
                 * from p. B511: 1, communications; 2, transportation; 3-4, weapons; 5,
                 * power; 6, medicine. Randomly determine whether the split is “forward”
                 * or “back.” Repeat as desired; if you repeat a result, add airships to your
                 * world’s technology regardless of the TL.
                 */
                if (nt == 0)
                    MessageBox.Show("Opa! Não tem como ter tecnologia dividida aqui!");
                int ntSplit;
                int rollDir = rolagem(1);
                if (rollDir <= 3)
                    ntSplit = nt + 1;
                else
                    ntSplit = nt - 1;

                if (roll == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nComunicações em NT " + ntSplit;
                else if (roll == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nTransporte em NT " + ntSplit;
                else if (roll == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nArmas em NT " + ntSplit;
                else if (roll == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nArmas em NT " + ntSplit;
                else if (roll == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nEnergia em NT " + ntSplit;
                else if (roll == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nMedicina em NT " + ntSplit;

            }
            else if (cbxVarianteTecnologica.SelectedIndex == 3)
            {
                if (roll == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPoderes Psi aceitos teoricamente ou ocultos.";
                else if (roll == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPoderes Psi abertos, mas raros.";
                else if (roll == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPoderes Psi abertos, mas raros.";
                else if (roll == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPoderes Psi abertos e comuns.";
                else if (roll == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPsiônicos dominam a Terra.";
                else if (roll == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nPoderes Psi são habilidades universais.";
            }
            else if (cbxVarianteTecnologica.SelectedIndex == 4)
            {
                if (roll == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos são aceitos teoricamente ou ocultos.";
                else if (roll == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos abertos, mas raros.";
                else if (roll == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos abertos, mas raros.";
                else if (roll == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos abertos e comuns.";
                else if (roll == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos dominam a Terra.";
                else if (roll == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\nSuper-humanos são universais.";
            }
            else if (cbxVarianteTecnologica.SelectedIndex == 5)
            {
                if (roll == 1)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Existência de Antigravidade";
                else if (roll == 2)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Antigravidade";
                else if (roll == 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Campos de Força";
                else if (roll == 4)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Armas de Raios";
                else if (roll == 5)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Energia em Ponto Zero";
                else if (roll == 6)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + "\n(Canais marcianos e drives reaction-less";

                roll = rolagem(1);
                if (roll <= 3)
                    lblDetalheVariante.Text = lblDetalheVariante.Text + " trazido(s) por alienígenas)";
                else
                    lblDetalheVariante.Text = lblDetalheVariante.Text + ")";

            }
            else if (cbxVarianteTecnologica.SelectedIndex == 6)
            {
                lblDetalheVariante.Text = "Mundo default de NT " + nt;
            }
        }

        private void cbxNT_SelectedIndexChanged(object sender, EventArgs e)
        {
            nt = Convert.ToInt16(cbxNT.Text.Split(' ')[1].Replace('+', ' '));
            contRec = 0;

            int rollCiv;
            if ((nt == 1) || (nt == 0))
                rollCiv = rolagem(1);
            else if (nt == 2)
                rollCiv = rolagem(1) + 3;
            else if ((nt == 3) || (nt == 4))
                rollCiv = rolagem(1) + 2;
            else if ((nt == 5) || (nt == 6))
                rollCiv = rolagem(1);
            else
            {
                rollCiv = rolagem(1) - 2;
                if (rollCiv < 1) rollCiv = 1;
            }

            lblCivilizacoes.Text = rollCiv.ToString(); 
            lblCivilizacaoDominante.Text = civilizacao(nt);

            /*
             * Estrutura geopolitica
             */
            int roll = rolagem(2);
            if (lblCivilizacaoDominante.Text.Contains("Jap")) roll = roll-4;
            else if (lblCivilizacaoDominante.Text.Contains("Andean")) roll = roll-4;
            else if (lblCivilizacaoDominante.Text.Contains("Egípci")) roll = roll-2;
            else if (lblCivilizacaoDominante.Text.Contains("Ortodox")) roll = roll-2;
            else if (lblCivilizacaoDominante.Text.Contains("Chines")) roll = roll-1;
            else if (lblCivilizacaoDominante.Text.Contains("Roman")) roll = roll-1;
            else if (lblCivilizacaoDominante.Text.Contains("Isl")) roll = roll+1;
            else if (lblCivilizacaoDominante.Text.Contains("Ocidental")) roll = roll+2;
            else if (lblCivilizacaoDominante.Text.Contains("Bactr")) roll = roll+2;
            else if (lblCivilizacaoDominante.Text.Contains("Hel")) roll = roll+2;
            else if (lblCivilizacaoDominante.Text.Contains("Índic")) roll = roll+2;
            else if (lblCivilizacaoDominante.Text.Contains("Celt")) roll = roll+4;
            else if (lblCivilizacaoDominante.Text.Contains("Nórdic")) roll = roll + 4;
            else { }

            if (roll == 2) lblEstruturaGeopolitica.Text = "Unitária ";
            else if (roll == 3) lblEstruturaGeopolitica.Text = "Império ";
            else if (roll == 4) lblEstruturaGeopolitica.Text = "Império ";
            else if (roll == 5) lblEstruturaGeopolitica.Text = "Império com Estados-Satélites ";
            else if (roll == 6) lblEstruturaGeopolitica.Text = "Império com Estados-Satélites ";
            else if (roll == 7) lblEstruturaGeopolitica.Text = "Imprério com Rivais ";
            else if (roll == 8) lblEstruturaGeopolitica.Text = "Bipolar ";
            else if (roll == 9) lblEstruturaGeopolitica.Text = "Multipolar com " + rolagem(1) + " poderes ";
            else if (roll == 10) lblEstruturaGeopolitica.Text = "Multipolar com " + rolagem(1) + " poderes ";
            else if (roll == 11) lblEstruturaGeopolitica.Text = "Multipolar com " + rolagem(1) + " poderes ";
            else lblEstruturaGeopolitica.Text = "Difusa";

            /*
             * Fragmentacao
             */
            String frag = "";

            if (lblEstruturaGeopolitica.Text != "Difusa")
            {
                roll = rolagem(1);
                if (lblCivilizacaoDominante.Text.Contains("Estepe"))
                {
                    roll = roll+2;
                    if (roll > 6 ) roll = 6;
                }

                if (roll <= 5) frag = "";
                else frag = "(em fragmentação)";

                lblEstruturaGeopolitica.Text = lblEstruturaGeopolitica.Text + frag;
            }

            /*
             * Poder Maior
             */
            String expl = "";
            if (lblCivilizacaoDominante.Text.Contains("Andean"))
                expl = "Chavin, Moche, Tihuanaco, Inca Empire, “Amaru Republic.”";
            else if (lblCivilizacaoDominante.Text.Contains("Bactr"))
                expl = "Ferghana, Sogdia, Bactria, Tocharia, Kushan Empire, Bokhara, Balkh, Samarkand.";
            else if (lblCivilizacaoDominante.Text.Contains("Celt"))
                expl = "Cisalpine Gaul, Galatia, Nervii, Vercingetorix’s league, Icenic confederacy, “Camelot”,\n"+
                       "“Holy Eirish Empire.”";
            else if (lblCivilizacaoDominante.Text.Contains("Chines"))
                expl = "Various Chinese dynasties (Han, Tang, Sui, Song, Yuan, and Ming), Jin, Funan, Champa,\n" +
                       "Korea, Khitai, Manchu Empire, Taiping Holy Empire, Nationalist China,\n" + 
                       "People’s Republic of China, “Hongkong LLC.”";
            else if (lblCivilizacaoDominante.Text.Contains("Egípc"))
                expl = "Khemet (ancient Egypt), Upper and Lower Egypt, Canaan, Keftiu, Kush, “Aigyptos”,\n" + 
                    "“Coptic Sun Kingdom.”";
            else if (lblCivilizacaoDominante.Text.Contains("Helênic"))
                expl = "Athens, Sparta, Syracuse, Thebes, Ionia, Magna Graecia, Macedonian Empire,\n" + 
                    "“Alexandrian Oikoumene,” Seleucid Syria, Ptolemaic Egypt, Greco-Bactria."; 
            else if (lblCivilizacaoDominante.Text.Contains("Hitit"))
                expl = "Old and New Hittite Empires, Hurrian Empire, Mitanni, Aram, Urartu.";
            else if (lblCivilizacaoDominante.Text.Contains("Índica"))
                expl = "Maurya Empire, Malwa, Gupta Empire, Maharashtra, Chola, Delhi, Bengal, Mogul Empire,\n" + 
                    "Mahratta League, Punjab, “United India,” India.";
            else if (lblCivilizacaoDominante.Text.Contains("Vale"))
                expl = "Harappa, Mohenjo-Daro, “Dilmun.”";
            else if (lblCivilizacaoDominante.Text.Contains("Iran"))
                expl = "Elam, Persia, Media, Achaemenid Empire, Scythian Bosporus, Chorasmia, Parthia,\n" + 
                    "Sassanid Empire, Safavid Empire.";
            else if (lblCivilizacaoDominante.Text.Contains("Isl"))
                expl = "Umayyad Caliphate, Abbasid Caliphate, Buwayhid Empire, Ghaznavid Empire, Andalus,\n" +
                    "Almohade Empire, Fatimid Egypt, Khwarizm, Sultanate of Delhi, Ottoman Empire,\n" + 
                    "“Nasserite Union,” Iranian Republic, “Neo-Caliphate.”"; 
            else if (lblCivilizacaoDominante.Text.Contains("Jap"))
                expl = "Tokugawa Shogunate, Japanese Empire, “Greater East Asia Co-Prosperity Sphere”,\n" + 
                    "“Japan, Inc.”";
            else if (lblCivilizacaoDominante.Text.Contains("Mala"))
                expl = "Srivijaya, Majapahit, Javanese Empire, Malacca, Indonesia.";
            else if (lblCivilizacaoDominante.Text.Contains("Mesoam"))
                expl = "Teotihuacan, Zapotecs, Mixtecs, Maya, Toltec Empire, Tenochca (Aztec) Empire.";
            else if (lblCivilizacaoDominante.Text.Contains("Mesopo"))
                expl = "Sumer, Ugarit, Akkad, Amor, Babylon, Assyria, Chaldea (Neo-Babylonia).";
            else if (lblCivilizacaoDominante.Text.Contains("Minoa"))
                expl = "Knossos, Mycenae, Troy";
            else if (lblCivilizacaoDominante.Text.Contains("Mississi"))
                expl = "Adena, Hopewell culture, Tuskegee, Muskogea, Cahokia, Natchez.";
            else if (lblCivilizacaoDominante.Text.Contains("Nórdica"))
                expl = "Norway, Denmark, Sweden, Holmgard, Koenugard, Iceland, “Vinland”, England,\n" + 
                    "Scotland, and Ireland (at times).";
            else if (lblCivilizacaoDominante.Text.Contains("Ort"))
                expl = "Byzantine Empire, Bulgarian Empire, Kievan Rus, Serbian Empire, Muscovy,\n" + 
                    "Russian Empire, Soviet Union, Russian Republic, Ukraine.";
            else if (lblCivilizacaoDominante.Text.Contains("Roman"))
                expl = "Etruria, Roman Republic, “Sertorian Spain,” Roman Empire, Kingdom of Syagrius,\n" + 
                    "“Arthurian” Britain.";
            else if (lblCivilizacaoDominante.Text.Contains("Estepes"))
                expl = "Scythia, Saka, Sarmatia, Yueh-Chih, Hunnic Empire, Khazar Khanate, Seljuk Empire,\n" + 
                    "Mongol Empire, Golden Horde, Timurid Empire.";
            else if (lblCivilizacaoDominante.Text.Contains("Oeste"))
                expl = "Ghana, Mali, Audoghast, Dahomey, Yoruba, Hausa, Kongo.";
            else if (lblCivilizacaoDominante.Text.Contains("Ocidental"))
                expl = "Frankish Empire, Venetian Republic, France, Poland, Crusader states, Portugal,\n" +
                    "Hapsburg Empire, Dutch Republic, Prussia, Great Britain, United States, Mexico,\n" + 
                    "Empire of Brazil, Confederate States, Australia, Nazi Germany, European Union.";
            else
                expl = "Não definido!";

            lblPoderMaior.Text = expl;
        }

        public String civilizacao(int nt)
        {
            contRec = contRec + 1;

            int roll = rolagem(3);
            String civ = "";

            /*
             * Para tentar impedir problema referentes à recursividade
             * evitando a entrada em mais de uma recursividade
             */
            if (contRec > 1)
                roll = roll - 2;
            if (roll < 3) roll = 3;

            if ((nt == 0) || (nt == 1))
            {
                if (roll == 3) civ = "Andeana";
                else if (roll == 4) civ = "Hitita";
                else if (roll == 5) civ = "Hitita";
                else if (roll == 6) civ = "Chinesa";
                else if (roll == 7) civ = "Chinesa";
                else if (roll == 8) civ = "Chinesa";
                else if (roll == 9) civ = "Egípcia";
                else if (roll == 10) civ = "Egípcia";
                else if (roll == 11) civ = "Mesopotâmica";
                else if (roll == 12) civ = "Mesopotâmica";
                else if (roll == 13) civ = "Mesopotâmica";
                else if (roll == 14) civ = "Rio Indo";
                else if (roll == 15) civ = "Minoana";
                else if (roll == 16) civ = "Minoana";
                else if (roll == 17) civ = "Mesoamericana";
                else civ = civilizacao(2) + " (em NT2)";
            }
            else if (nt == 2)
            {
                if (roll == 3) civ = "Mississipiana";
                else if (roll == 4)
                {
                    int r = rolagem(1);
                    if (r <= 2)
                        civ = "Andeana";
                    else if (r <= 4)
                        civ = "Mesoamericana";
                    else
                        civ = "Andeana e Mesoamericana";
                }
                else if (roll == 5) civ = "Celta";
                else if (roll == 6) civ = "Bactriana";
                else if (roll == 7) civ = "Índica";
                else if (roll == 8) civ = "Iraniana";
                else if (roll == 9) civ = "Helênica";
                else if (roll == 10) civ = "Chinesa";
                else if (roll == 11) civ = "Chinesa";
                else if (roll == 12) civ = "Romana";
                else if (roll == 13) civ = "Romana";
                else if (roll == 14) civ = "Estepes";
                else if (roll == 15) civ = "Mesopotâmica";
                else if (roll == 16) civ = "Oeste Africano";
                else if (roll == 17) civ = civilizacao(1) + " (sobrevivente NT1)";
                else civ = civilizacao(0) + " (sobrevivente NT1)";
            }
            else if ((nt == 3) || (nt == 4))
            {
                if (roll == 3)
                {
                    int r = rolagem(1);
                    if (r == 1)
                        civ = "Mississipiana";
                    else if (r == 2)
                        civ = "Mississipiana e Mesoamericana";
                    else if (r == 3)
                        civ = "Mississipiana e Andeana";
                    else if (r == 4)
                        civ = "Andeana";
                    else if (r == 5)
                        civ = "Andeana e Mesoamericana";
                    else
                        civ = "Mesoamericana";
                }
                else if (roll == 4) civ = "Malaia";
                else if (roll == 5) civ = "Japonesa";
                else if (roll == 6) civ = "Nórdica";
                else if (roll == 7) civ = "Índica";
                else if (roll == 8) civ = "Ortodoxa";
                else if (roll == 9) civ = "Chinesa";
                else if (roll == 10) civ = "Chinesa";
                else if (roll == 11) civ = "Islâmica";
                else if (roll == 12) civ = "Ocidental";
                else if (roll == 13) civ = "Ocidental";
                else if (roll == 14) civ = "Estepes";
                else if (roll == 15) civ = "Romana";
                else if (roll == 16) civ = civilizacao(2) + " (sobrevivente NT2)";
                else if (roll == 17) civ = civilizacao(2) + " (sobrevivente NT2)";
                else civ = "Oeste Africano";
            }
            else if ((nt == 5) || (nt == 6))
            {
                if ((roll == 3) || (roll == 4))
                {
                    int r = rolagem(1);
                    if (r <= 3)
                        civ = "Malaia";
                    else
                        civ = "Oeste Africano";
                }
                else if (roll == 5) civ = "Japonesa";
                else if (roll == 6) civ = "Índica";
                else if (roll == 7) civ = "Índica";
                else if (roll == 8) civ = "Chinesa";
                else if (roll == 9) civ = "Chinesa";
                else if (roll == 10) civ = "Ocidental";
                else if (roll == 11) civ = "Ocidental";
                else if (roll == 12) civ = "Ocidental";
                else if (roll == 13) civ = "Islâmica";
                else if (roll == 14) civ = "Ortodoxa";
                else if (roll == 15) civ = "Ortodoxa";
                else if (roll == 16) civ = civilizacao(4) + " (sobrevivente NT" + (nt - 1) + ")";
                else if (roll == 17) civ = civilizacao(4) + " (sobrevivente NT" + (nt - 1) + ")";
                else civ = civilizacao(4) + " (sobrevivente NT" + (nt - 1) + ")";
            }
            else // NT 7+
            {
                if ((roll == 3) || (roll == 4))
                {
                    if ((roll == 3) || (roll == 4))
                    {
                        int r = rolagem(1);
                        if (r <= 3)
                            civ = "Malaia";
                        else
                            civ = "Oeste Africano";
                    }
                }
                else if (roll == 5) civ = "Índica";
                else if (roll == 6) civ = "Índica";
                else if (roll == 7) civ = "Índica";
                else if ((roll == 8) || (roll == 9))
                {
                    int r = rolagem(1);
                    if (r <= 3)
                        civ = "Chinesa";
                    else
                        civ = "Japonesa";
                }
                else if (roll == 10) civ = "Ocidental";
                else if (roll == 11) civ = "Ocidental";
                else if (roll == 12) civ = "Ocidental";
                else if (roll == 13) civ = "Ortodoxa";
                else if (roll == 14) civ = "Islâmica";
                else if (roll == 15) civ = "Islâmica";
                else if (roll == 16) civ = "Islâmica";
                else if (roll == 17) civ = "Islâmica";
                else civ = civilizacao(6) + " (sobrevivente NT" + (nt - 1) + ")";
            }
            return civ;
        }

        private void lblCivilizacoes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("At different TLs, the Earth can “support” (or has room for) a different number of major, independent civilizations, as given in parentheses. Other, lesser, civilizations exist, but don’t affect global affairs (or even regional affairs, sometimes) unless outtimers vault them into the lead, meteors wipe out the other civilizations, or some other catastrophic change occurs. After determining the dominant civilization, pick the others by any method you like: further rolls, geographic proximity (civilizations often have civilized neighbors) or balance (if all your major civilizations are  in Europe, add China or India), or desired world flavor. ");
        }

        private void lblCivilizacaoDominante_Click(object sender, EventArgs e)
        {
            String expl = "";
            if (lblCivilizacaoDominante.Text.Contains("Andean"))
                expl = "A series of increasingly complex cultures in western South America from the Chavin (c. 850 B.C.) to the Inca, who fell to plague and Western conquest in 1533. ";
            else if (lblCivilizacaoDominante.Text.Contains("Bactr"))
                expl = "A polyglot, possibly multiracial, urban trading and horsebreeding civilization arose in the seventh century B.C. in Central Asia and maintained a precarious existence despite numerous conquests until it became the battleground between the Islamic and Chinese civilizations in 750 A.D. ";
            else if (lblCivilizacaoDominante.Text.Contains("Celt"))
                expl = "Celtic civilization (building hill-towns by 550 B.C.) was almost entirely assimilated by the Roman civilization by 100 A.D. Increasingly Westernized outliers survived in Ireland and northern Britain until the 13th century. ";
            else if (lblCivilizacaoDominante.Text.Contains("Chines"))
                expl = "The oldest civilization still in existence, the culture that began with Lao Tzu and Confucius in the seventh and sixth centuries B.C. still predominates in East Asia from Timor to Tibet. ";
            else if (lblCivilizacaoDominante.Text.Contains("Egípc"))
                expl = "Egyptian civilization spread along the Nile from 3100 B.C. until its absorption into the Hellenic civilization by Alexander the Great in 330 B.C. ";
            else if (lblCivilizacaoDominante.Text.Contains("Helênic"))
                expl = "The barbaric successors to Minoan civilization created their own urbanized, adventurous, quarrelsome culture after 800 B.C. that eventually spread from southern Italy to Afghanistan. It fell to the Roman civilization in the second century B.C., but strongly influenced its conquerors. ";
            else if (lblCivilizacaoDominante.Text.Contains("Hitit"))
                expl = "Hittite civilization arose in Anatolia around 1800 B.C. The Hittite Empire fell around 1200 B.C., and the Iranic and Hellenic civilizations absorbed its successor states by 550 B.C. ";
            else if (lblCivilizacaoDominante.Text.Contains("Índica"))
                expl = "After a lengthy period of chaos and religious ferment, a common civilization extended across all of India by 320 B.C. and the rise of the Maurya Empire. It has withstood several invasions by the Islamic civilization, and conquest by the Steppe and Western civilizations.";
            else if (lblCivilizacaoDominante.Text.Contains("Vale"))
                expl = "Very little is known about this civilization, centered on Harappa and Mohenjo-Daro between 2500 and 1500 B.C. It may have traded with Mesopotamia, and may have fallen to barbarian invasion, but neither is certain. ";
            else if (lblCivilizacaoDominante.Text.Contains("Iran"))
                expl = "The same “Arya” barbarian invaders who produced Indic civilization built Iranic civilization in Persia in the sixth century B.C. It rapidly conquered everything from the Nile to the Indus. Although its influences spread even farther, wars with the Hellenic and Roman civilizations reduced it to its core territory until it fell to the Islamic civilization in 640 A.D. Its assimilation remains imperfect to this day. ";
            else if (lblCivilizacaoDominante.Text.Contains("Isl"))
                expl = "Although it began as a puritanical, leveling culture in the seventh century A.D., its conquest of lands from Spain to Bengal produced a sophisticated, even discursive civilization that remains dominant in north Africa, central Asia, and the Middle East today despite Western influences and pressures. ";
            else if (lblCivilizacaoDominante.Text.Contains("Jap"))
                expl = "An outlier of Chinese civilization developed its own combination of aesthetics and brutality in the Heian period (794-1192). Since the mid-19th century, it has been slowly assimilating into Western civilization. ";
            else if (lblCivilizacaoDominante.Text.Contains("Mala"))
                expl = "A vibrant, hybrid trading civilization grew from Chinese, Islamic, and Indic outliers in the Malay peninsula and Indonesia, starting with the kingdom of Srivijaya in 700 A.D. Since the mid-17th century, it has been assimilating into Chinese and Western civilization. ";
            else if (lblCivilizacaoDominante.Text.Contains("Mesoam"))
                expl = "A number of small city-states spread from central Mexico and Yucatan into a common civilization by 200 B.C., but never unified politically. The various Meso-American cultures all fell to Western conquerors during the 16th century. ";
            else if (lblCivilizacaoDominante.Text.Contains("Mesopo"))
                expl = "Urban civilization was born with the Sumerian culture around 3500 B.C. Its ritual and political structures continued (with the occasional dark age) through the Akkadian, Babylonian, Assyrian, and Chaldean cultures that followed until being imperfectly assimilated into the Iranic civilization in the sixth century B.C. Islamic conquest wiped out its last remnants. ";
            else if (lblCivilizacaoDominante.Text.Contains("Minoa"))
                expl = "Little is known about this bull-obsessed civilization centered on Crete. It may have founded the Mycenean pirate kingdoms or been destroyed by them, or both. It flourished between 2600 and 1400 B.C.; the Myceneans themselves fell to barbarians by 1100 B.C. ";
            else if (lblCivilizacaoDominante.Text.Contains("Mississi"))
                expl = "A loose multi-tribal trading network rose along the Mississippi-Ohio Valley in North America by 800 A.D.; it may still have been too diffuse to be a true civilization by the time its main centers collapsed in ecological exhaustion around 1350. Its final outliers fell to Western settlers in the 18th century. For game purposes, the GM can add Algonquin and Siouan confederacies like Pontiac, Tecumseh, or the Iroquois to this civilization. ";
            else if (lblCivilizacaoDominante.Text.Contains("Nórdica"))
                expl = "The last vigorous, expanding pagan civilization probably arose in the sixth century A.D., but became thoroughly Westernized and Christian by 1100. ";
            else if (lblCivilizacaoDominante.Text.Contains("Ort"))
                expl = "The successor state to Roman civilization incubated in its eastern half (Greece, the Balkans, and the Middle East) around 330 A.D. In the 10th century A.D., it successfully spread to Russia, which became its new center after the conquest of its old core by the Islamic civilization. Survives in Russia and the Balkans today. ";
            else if (lblCivilizacaoDominante.Text.Contains("Roman"))
                expl = "Began around 600 B.C. with the Etruscan League of Cities, and built a unified empire and expanded over Europe, northern Africa, and the Middle East. Religious disputes, plagues, and barbarian invasions compounded the stresses of empire, and it collapsed around 450 A.D. ";
            else if (lblCivilizacaoDominante.Text.Contains("Estepes"))
                expl = "Only seldom urbanized, save for caravanserais, the steppe tribes (of many cultures and ethnicities from Scythians to Mongols) shared characteristics (especially military tactics) driven by their nomadic lifestyle and common environment. Independent steppe civilizations existed from 600 B.C. or before; by 1650 the last of them had been subdued by the Orthodox Russians or fully assimilated by their “subject” civilizations in Mogul India and Manchu China. ";
            else if (lblCivilizacaoDominante.Text.Contains("Oeste"))
                expl = "Iron-working, goldmining, industrious traders spread along the Niger, Volta, and Senegal Rivers during the seventh century A.D. By 1700 A.D., their urban centers (which eventually reached the Congo and Sudan) had all fallen to Islamic or Western conquest, although successors resisted assimilation until the late 1880s. ";
            else if (lblCivilizacaoDominante.Text.Contains("Ocidental"))
                expl = "Born by 550 A.D. out of the mix of German invaders and the fallen Roman civilization, Western civilization fought off a series of invasions and then began expanding out of western Europe. By 1100, it had reached the borders of Russia and invaded Asia; by 1500, it was planted in Africa, India, and the Americas. It has dominated the globe since the 19th century. ";
            else
                expl = "Não definido!";

            MessageBox.Show(expl + "\n\nThis is the civilization with local military superiority to the others, with the highest local technology (world TL or TL+1, possibly higher in some areas) the one most emulated by other civilizations, the one with the widest trading links, or the one with the most territory occupied in other civilizations’ areas.\n\nObs.: On a “retrogression” or “survival” result, leave the base TL alone, but advance (or regress) the rolled civilization to fit. For example, a result of “Hellenic survival” while rolling on the TL3-4 table might indicate a TL4 Alexandrian Empire that survived into the Renaissance – or caused it to flower early.");
        }

        private void lblEstruturaGeopolitica_Click(object sender, EventArgs e)
        {
            String expl = "";
            if (lblEstruturaGeopolitica.Text.Contains("Uni"))
                expl = "This civilization consists of one, essentially homogeneous, state. Although powerful and advanced, it has no significant colonies in other civilizations’ territory. The Japanese civilization has usually been unitary, except for a brief period from 1890 to 1945. ";
            else if (lblEstruturaGeopolitica.Text == "Império")
                expl = "This civilization is unified under one state, which has conquered all the other states in this civilization. An empire usually has colonies or military bases in other civilizations’ territory, but not always: the Chinese empire seldom has, except for Tibet and occasional forays into the steppes of Central Asia. ";
            else if (lblEstruturaGeopolitica.Text.Contains("Satélites"))
                expl = "Some of the states under the empire’s umbrella maintain local independence, but do not (or cannot) chart independent foreign policies. The Roman and Soviet empires both used this model. ";
            else if (lblEstruturaGeopolitica.Text.Contains("Rivais"))
                expl = "Although the empire is by far the most powerful state within the civilization, other states retain considerable independence and might conceivably ally against it, or back other civilizations’ empires against it diplomatically or militarily. Imperial states are not necessarily dictatorships; the United States, under this definition, has been a democratic empire with rivals dominating Western civilization since 1945. ";
            else if (lblEstruturaGeopolitica.Text.Contains("Bipolar"))
                expl = "The civilization is divided between two great powers, with lesser states unable to chart separate courses.";
            else if (lblEstruturaGeopolitica.Text.Contains("Multipolar"))
                expl = "There are a number (1d+2) of great power states within this civilization with substantial capacity for independent action against other civilizations, or other lesser states in their own civilization. ";
            else if (lblEstruturaGeopolitica.Text.Contains("Difus"))
                expl = "This civilization has no central concentration of power; its individual states (if any) set their own course and run their own risks. Steppe civilizations, or collections of citystates, usually fluctuate between diffusion and empires. ";
            else
                expl = "Não definido!";

            MessageBox.Show(expl + "\n\nAny degree of unity (except diffuse) may be “fragmenting” – the old order is collapsing, but the new order has not yet defined itself.");
        }

        private void lblPoderMaior_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Each dominant civilization (except diffuse ones) contains at least one great power. (Some multipolar civilizations may have so many local great powers that they don’t actually have a true great power.) A great power is a nation capable of militarily defeating or economically dominating any other nation, except a fellow great power, with minimal effort. Usually, though not always, great powers can project war-winning military force to the farthest extent local technology allows. Deciding on the great powers within a civilization or on a parallel Earth helps add concrete detail and flavor to a game setting. It also provides a handy list of “usual suspects” for high-tech experiments, moon shots, global wars, spy plots, and so forth. Quite often, the divergence point of a parallel (or a place to influence it for your own ends) comes in a great power’s political or military history, or at the contest point between two great powers.\n\nObs.: Fictional powers are in quotes.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace GURPSRules
{
    public partial class FormAmpliacoes : Form
    {
        double mod = 0;
        double _teleguiado = 0;
        double _sintoma = 0;
        double _tempoReduzido = 0;
        double _acurado = 0;
        double _mobilidade = 0;
        double _cone = 0;
        double _baseSensorial = 0;
        double _ciclico = 0;
        double _acom = 0;
        double _fadigaReduzida = 0;
        double _efeitoColateral = 0;
        double _confiavel = 0;
        double _interligado = 0;
        double _bombardeioArea = 0;
        double _bombardeioCone = 0;

        IDictionary<string, int> dicAmpliacoes = new Dictionary<string, int>();

        public FormAmpliacoes()
        {
            InitializeComponent();

            lblDescSintoma.Text = "Informe o custo original da Desvantagem, Atribulação,\nCondição Irritante, Penalidade em Atributo, Vantagem ou Anulação\nde Vantagem (ideal usar em Ataques que causem até 1d de dano): ";
            lblDescAfetaOutros.Text = "Atenção! Essa ampliação NÃO é um ataque,\n"+
                                      "e NÃO tem efeito sobre alvos relutantes.\n"+
                                      "Ela serve para habilidades de movimento e\n"+
                                      "transformações físicas.";
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((CheckBox)sender).Text;

            if (((CheckBox)sender).Checked == true)
            {
                try // Botei esse t/c por conta do Teleguiado
                {
                    if (objeto.Contains("+"))
                        mod = mod + Convert.ToDouble(objeto.Split('+')[1].Split('%')[0]);
                    else if (objeto.Contains("-"))
                        mod = mod - Convert.ToDouble(objeto.Split('-')[1].Split('%')[0]);
                }
                catch { }

                if (((CheckBox)sender).Name == "ckAura")
                {
                    MessageBox.Show("Deve ser comprado com a Limitação Corpo a Corpo [-30%] (Alcance C), sem os -5% de Incapaz de Aparar.");
                }
                else if (((CheckBox)sender).Name == "ckIrresistivel")
                {
                    if (rbAcompanhamento0.Checked == false)
                    {
                        MessageBox.Show("Não pode ser utilizado com outros Modificadores de Penetração, como Acompanhamento!");
                        ckIrresistivel.Checked = false;
                    }
                }
                else if (((CheckBox)sender).Name == "ckPersistente")
                {
                    ckFlutuacaoArea.Enabled = true;
                    gbMobilidade.Enabled = true;
                }
                else if (((CheckBox)sender).Name == "ckLongaDistancia")
                {
                    MessageBox.Show("Limitado a Abafador de Mana, Ampliador de Mana, Cura, Estática Psíquica, Neutralizar e Possessão. Nunca deve ser usado para modificar artilharia corporal (como Golpeadores ou Mordida de Vampiro) ou habilidades que já têm alcance.");
                }
                else if (((CheckBox)sender).Name.Contains("ckFlutuacao"))
                {
                    ckPersistente.Enabled = true;
                    MessageBox.Show("Utilize esta Ampliação para comprar apenas uma habilidade com várias ampliações, ao invés de várias habilidades!");

                    if (nudMobilidade.Value > 0)
                    {
                        MessageBox.Show("Flutuação e Mobilidade são mutuamente excludentes.");
                        ((CheckBox)sender).Checked = false;
                    }
                }
                else if (((CheckBox)sender).Name == "ckAfetaOutros")
                {
                    MessageBox.Show("O personagem pode estender os benefícios de sua vantagem a outros, mediante o toque (uma quantidade limitada de objetivos dispostos; isto é, isto não é um ataque, e não terá efeito sobre alvos relutantes). É necessária uma manobra Preparar para fazer contato com cada participante, que deverá estar ao alcance!");
                }
                else if (((CheckBox)sender).Name.Contains("ckUmaVezAtiva"))
                {
                    MessageBox.Show("Apenas para transformações físicas que sejam canceladas se o personagem for nocauteado ou morto, principalmente Pele Elástica, Forma de Sombra e Metamorfose. O personagem reverterá para sua forma “normal” apenas se escolher fazê-lo conscientemente. O sono, a inconsciência ou a morte não o forçam a mudar.");
                }
                else if (((CheckBox)sender).Name.Contains("ckReflexiva"))
                {
                    MessageBox.Show("Serve para defesas que levam um segundo para serem ativadas, sentidos que exijam um segundo de concentração (por exemplo, Detecção), e qualquer coisa que o Mestre ache que cumpra um papel semelhante, pois permite que a habilidade se ative sozinha – sob ataque, no caso de uma defesa, ou na presença de algo “interessante” no caso de um sentido – sem a necessidade de uma manobra Preparar ou Concentrar. Se normalmente ela exige um teste de habilidade, a ativação exigirá um teste com -4; caso contrário, será automática. Se o personagem estiver adormecido, o sucesso na ativação também o acordará. Conta como um nível de Tempo Reduzido ao usar a habilidade conscientemente.Ela é incompatível com Defesa Ativa, Sempre Ativa e Normalmente Ativa.");
                }
                else if (((CheckBox)sender).Name == "ckErosivo")
                {
                    if (ckAgSangArea.Checked == false && ckAgSangCone.Checked == false && ckAgContatoArea.Checked == false && ckAgContatoCone.Checked == false && ckAgRespArea.Checked == false && ckAgRespCone.Checked == false)
                    {
                        MessageBox.Show("Deve acompanhar Agente Sanguíneo, Agente de Contato ou Agente Respiratório, bem como Efeito de Área ou Cone. O ataque do personagem é um gás que corrói vedações de máscaras de gás, trajes ambientais, etc. Sempre que o usuário de algum equipamento deste tipo for exposto ao gás, deverá fazer um teste da HT do equipamento. Considere a HT como 12, a menos que seja especificado o contrário. Qualquer fracasso significará uma infiltração de gás suficiente para afetar o personagem e reduzir a HT de seu equipamento em 1 (esta perda é cumulativa).");
                        ckErosivo.Checked = false;
                    }
                }
                else if (((CheckBox)sender).Name.Contains("ckAtivadaOuDesativada"))
                {
                    MessageBox.Show("Apenas para características fisiológicas (por exemplo, Garras), defesas, e outras que normalmente sejam “sempre ativas”. Permite ligar ou desligar uma vantagem com uma manobra Preparar. É necessário especificar se ela é ativada, desativada ou permanece no estado atual, seja qual for, quando o personagem é nocauteado. Não é possível incluir Ativada ou Desativada à Vontade em uma vantagem que liste modificadores especiais que capacitam o usuário a ligá-la e desligá-la, independente da habilidade do personagem ter ou não esses modificadores. Se uma vantagem indicar Ativada ou Desativada à Vontade como uma ampliação especial de valor diferente, esse valor deverá ser usado. Ativada ou Desativada à Vontade também não é permitida para metacaracterísticas -- nesse caso, use Forma Alternativa.");
                }
                else if (((CheckBox)sender).Name.Contains("ckNormalmenteAtiva"))
                {
                    MessageBox.Show("Apenas para vantagens “sempre ativas” por definição. A habilidade normalmente está ativa, mas o personagem pode desligá-la com o gasto de 1 PF por segundo. Para vantagens que costumem ficar desativadas por definição, esta é uma limitação; consulte Sempre Ativa.");
                }
                else if (((CheckBox)sender).Name.Contains("ckAgRespiratorio"))
                {
                    MessageBox.Show("Apenas para Atribulações ou Ataques Inatos que causem dano por toxina ou fadiga. Não pode ser combinado com outros penetradores, como Acompanhamento.");
                }
                else if (((CheckBox)sender).Name.Contains("ckTeleguiado"))
                {

                }
            }
            else
            {
                if (objeto.Contains("+"))
                {
                    mod = mod - Convert.ToDouble(objeto.Split('+')[1].Split('%')[0]);
                }
                else if (objeto.Contains("-"))
                {
                    mod = mod + Convert.ToDouble(objeto.Split('-')[1].Split('%')[0]);
                }

                if (((CheckBox)sender).Name == "ckPersistente")
                {
                    ckFlutuacaoArea.Checked = false;
                    ckFlutuacaoArea.Enabled = false;
                    nudMobilidade.Value = 0;
                    gbMobilidade.Enabled = false;
                }

            }

            lblMod.Text = mod + "%";

            montaString();
        }

        private void montaString() // Varre todos os containeres e tenta achar tudo o que foi marcado, para montar uma string
        {
            dicAmpliacoes.Clear();

            TabControl.TabPageCollection pages = tabOutros.TabPages;
            foreach (TabPage page in pages)
            {
                foreach (Control c in page.Controls)
                {
                    /*if (c.Text.Contains("Jato"))
                    {
                        lblAcom.Text = "";
                    }*/

                    if (c is GroupBox) // GroupBoxes principais
                    {
                        string gb = ((GroupBox)c).Text;
                        if (gb.Contains("("))
                        {
                            gb = gb.Split('(')[0].Trim();
                        }

                        foreach (Control c1 in c.Controls)
                        {
                            if (c1 is RadioButton)
                            {
                                if (((RadioButton)c1).Checked == true && !((RadioButton)c1).Text.Contains("[+0%]") && !((RadioButton)c1).Text.Contains("x1"))
                                {
                                    RadioButton obj = ((RadioButton)c1);
                                    string desc = gb + ", " + obj.Text.Split('[')[0].Trim();
                                    string custo = obj.Text.Split('[')[1].Split(']')[0];
                                    if (desc.Contains(":"))
                                        desc = desc.Split(':')[0].Trim();
                                    desc = desc + ", " + custo + "; ";
                                    dicAmpliacoes[desc] = dicAmpliacoes.Count + 1;
                                }
                            }

                            if (c1 is CheckBox)
                            {
                                if (((CheckBox)c1).Checked == true)
                                {
                                    CheckBox obj = ((CheckBox)c1);
                                    string desc = gb + ", " + obj.Text.Split('[')[0].Trim();
                                    string custo = obj.Text.Split('[')[1].Split(']')[0];
                                    //if (desc.Contains(":"))
                                      //  desc = desc.Split(':')[0].Trim();
                                    desc = desc + ", " + custo + "; ";
                                    dicAmpliacoes[desc] = dicAmpliacoes.Count + 1;
                                }
                            }
                        }
                    }
                    else if (c is CheckBox && ((CheckBox)c).Checked == true)
                    {
                        CheckBox obj = ((CheckBox)c);
                        string desc = obj.Text.Replace(" [", ", ").Replace("]", "; ");
                        dicAmpliacoes[desc] = dicAmpliacoes.Count + 1;
                    }
                }
            }

            tbxDesc.Text = "";
            foreach (KeyValuePair<string, int> ampliacao in dicAmpliacoes)
            {
                tbxDesc.Text = tbxDesc.Text + ampliacao.Key;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((RadioButton)sender).Text;

            if (((RadioButton)sender).Checked == true)
            {
                if (objeto.Contains("+"))
                    mod = mod + Convert.ToDouble(objeto.Split('+')[1].Split('%')[0]);
                else // Redutores
                    mod = mod - Convert.ToDouble(objeto.Split('-')[1].Split('%')[0]);

                if (((RadioButton)sender).Name == "rbArea0")
                {
                    ckAgContatoArea.Enabled = false;
                    ckAgContatoArea.Checked = false;
                    ckAgRespArea.Enabled = false;
                    ckAgRespArea.Checked = false;
                    ckAgSangArea.Enabled = false;
                    ckAgSangArea.Checked = false;
                    ckAreaSeletivaArea.Enabled = false;
                    ckAreaSeletivaArea.Checked = false;
                    ckPersistente.Checked = false;
                    ckPersistente.Enabled = false;
                    ckemanacao.Enabled = false;
                    nudBombardeioArea.Value = 0;
                    gbBombardeioArea.Enabled = false;
                }
                else if (((RadioButton)sender).Name == "rbAcompanhamento0")
                {
                    nudAcompanhamento.Value = 0;
                    nudAcompanhamento.Enabled = false;
                }
                else if (((RadioButton)sender).Name == "rbInterligar0")
                {
                    nudInterligar.Value = 2;
                    nudInterligar.Enabled = false;
                }
                else if (((RadioButton)sender).Text.Contains("Jato"))
                {
                    if (nudCone.Value > 0 || ckAura.Checked == true || rbArea0.Checked == false || rbFogoContinuo0.Checked == false)
                    {
                        MessageBox.Show("Incompatível com Acompanhamento, Armas Brancas, Aura, Cone, Efeito de Área e Fogo Contínuo! Se usar Agente Respiratório, não pode usar outro modificador de Penetração, como Acompanhamento!");
                        rbJato0.Checked = true;
                    }

                    if (rbAcompanhamento0.Checked == false && ((RadioButton)sender).Text.Contains("Agente"))
                    {
                        MessageBox.Show("Incompatível com Acompanhamento, Armas Brancas, Aura, Cone, Efeito de Área e Fogo Contínuo! Se usar Agente Respiratório, não pode usar Acompanhamento!");
                        rbJato0.Checked = true;
                    }
                }
                else if (((RadioButton)sender).Text.Contains("Barreira"))
                {
                    if (rbBarreira0.Checked == false && rbArea0.Checked == true && ckPersistente.Checked == false)
                    {
                        MessageBox.Show("Essa modificação só pode ser adquirida com Efeito de Área + Persistente!");
                        rbBarreira0.Checked = true;
                    }
                }
                else if (((RadioButton)sender).Name == "rbAcompanhamento0")
                {
                    nudAcompanhamento.Value = 0;
                    mod = mod - _acom;
                    _acom = 0;

                }
                else if (((RadioButton)sender).Name == "rbRetardo0")
                {
                    ckFlutuacaoRetardo.Enabled = false;
                    ckFlutuacaoRetardo.Checked = false;
                }
                else if (((RadioButton)sender).Name.Contains("Imprecacao"))
                {
                    if (((RadioButton)sender).Name.Contains("0"))
                    {
                        gbBaseSensorial.Text = "Base Sensorial [+150%, +50% por base sensorial além da primeira]";
                    }
                    else
                    {
                        if (rbAcompanhamento0.Checked == false || ckIrresistivel.Checked == true || ckAgContatoArea.Checked == true || ckAgContatoCone.Checked == true || ckAgRespArea.Checked == true || ckAgRespCone.Checked == true || ckAgSangArea.Checked == true || ckAgSangCone.Checked == true || rbDivisorArmadura0.Checked == false)
                        {
                            MessageBox.Show("Não é possível combinar Imprecação com outras Ampliações de Penetração, tais como Irresistível, Agente de Contato ou Divisor de Armadura, por exemplo.");
                            rbImprecacao0.Checked = true;
                            gbBaseSensorial.Text = "Base Sensorial [+150%, +50% por base sensorial além da primeira]";
                        }
                        else // Base sensorial vira Limitação
                        {
                            gbBaseSensorial.Text = "Base Sensorial [-20 se funciona contra apenas 1 sentido, -15 se funciona contra 2 e -10 contra 3]";
                        }
                    }
                }
                else if (((RadioButton)sender).Name.Contains("rbIndependente"))
                {
                    MessageBox.Show("Serve para vantagens que exigem Concentração para serem controladas. A habilidade não exige atenção nenhuma após a manobra Concentrar ou Preparar inicial para ativá-la. Se ela exigir uma jogada de dados, ela durará uma quantidade de minutos igual à margem de sucesso do personagem (ou da margem de vitória, no caso de um habilidade resistível) ou sua du-ração costumeira; o que for menor. Durante esse tempo, ela será autossuficiente. Seus efeitos perdurarão mesmo que o personagem seja incapacitado ou morto.");
                }
                else if (((RadioButton)sender).Name.Contains("rbDivisorArmadura"))
                {
                    if (!((RadioButton)sender).Name.Contains("0"))
                    {
                        if (rbAcompanhamento0.Checked == false || ckAgContatoArea.Checked == true || ckAgContatoCone.Checked == true)
                        {
                            MessageBox.Show("É um modificador de penetração, então não pode ser combinado com Acompanhamento ou Agente de Contato. Apenas para Ataques Inatos e Atribulações!");
                            rbDivisorArmadura0.Checked = true;
                            gbEfeitoColateral.Enabled = false;
                        }
                        else
                        {
                            gbEfeitoColateral.Enabled = true;
                        }
                    }
                    else
                    {
                        gbEfeitoColateral.Enabled = false;
                    }
                }
                else if (((RadioButton)sender).Name.Contains("rbPrazo"))
                {
                    if (rbPrazo0.Checked == false)
                    {
                        if (((RadioButton)sender).Name == "rbPrazoExtendido300")
                        {
                            MessageBox.Show("Não permitir com para Atribulações que concedam Vantagens!");
                        }

                        if (ckAura.Checked == false && rbBarreira0.Checked == true && ckPersistente.Checked == false)
                        {
                            MessageBox.Show("Para adicionar Prazo Estendido a um ataque, ele deve possuir Aura, Barreira ou Persistente!");
                            rbPrazo0.Checked = true;
                        }
                    }
                }
                else if (((RadioButton)sender).Name.Contains("rbAfetaOutros"))
                {
                    if (((RadioButton)sender).Name == "rbAfetaOutros2" && rbArea0.Checked == true)
                    {
                        MessageBox.Show("Essa ampliação requer ao menos um nível de Efeito de Área selecionado!");
                        rbAfetaOutros0.Checked = true;
                    }
                }
                else if (((RadioButton)sender).Name.Contains("rbCarregarObjetos"))
                {
                    if (rbCarregarObjetos0.Checked == false)
                    {
                        MessageBox.Show("Atenção! Para afetar pessoas em que esteja tocando, inclua Afeta Outros. Para estender efeitos defensivos às suas posses, escolha Campo de Força.");
                    }
                }
                else if (((RadioButton)sender).Name.Contains("rbCampoForca"))
                {
                    if (rbCampoForca2.Checked == true)
                    {
                        if (rbArea0.Checked == true || rbAfetaOutros0.Checked == true)
                        {
                            MessageBox.Show("Para poder usar Campo de Força dessa forma, selecione ao menos um nível de Efeito de Área + ao menos um nível de Afeta Outros.");
                            rbCampoForca0.Checked = true;
                        }
                    }
                    else if (rbCampoForca3.Checked == true)
                    {
                        MessageBox.Show("Selecione a Limitação Exige Teste de <Atributo> para produzir essa limitação.");
                    }
                }
                else if (((RadioButton)sender).Name == "rbCiclico0")
                {
                    gbContagio.Enabled = false;
                }

            }
            else
            {
                if (objeto.Contains("+"))
                    mod = mod - Convert.ToDouble(objeto.Split('+')[1].Split('%')[0]);
                else
                    mod = mod + Convert.ToDouble(objeto.Split('-')[1].Split('%')[0]);

                if (((RadioButton)sender).Name == "rbArea0")
                {
                    ckAgContatoArea.Enabled = true;
                    ckAgRespArea.Enabled = true;
                    ckAgSangArea.Enabled = true;
                    ckAreaSeletivaArea.Enabled = true;
                    ckPersistente.Enabled = true;
                    ckemanacao.Enabled = true;
                    gbBombardeioArea.Enabled = true;
                }
                else if (((RadioButton)sender).Name == "rbAcompanhamento0")
                {
                    if (ckIrresistivel.Checked == true || ckAgContatoArea.Checked == true || ckAgContatoCone.Checked == true || ckAgRespArea.Checked == true || ckAgRespCone.Checked == true || ckAgSangArea.Checked == true || ckAgSangCone.Checked == true || rbImprecacao0.Checked == false || rbDivisorArmadura0.Checked == false)
                    {
                        MessageBox.Show("Não é possível combinar com outros Modificadores de Penetração, tais como Irresistível, Agente de Contato ou Divisor de Armadura, por exemplo.");
                        rbAcompanhamento0.Checked = true;
                        nudAcompanhamento.Value = 0;
                    }
                    else
                    {
                        nudAcompanhamento.Enabled = true;
                    }

                }
                else if (((RadioButton)sender).Name == "rbInterligar0")
                {
                    nudInterligar.Enabled = true;
                }
                else if (((RadioButton)sender).Name == "rbRetardo0")
                {
                    ckFlutuacaoRetardo.Enabled = true;
                }
                else if (((RadioButton)sender).Name == "rbCiclico0")
                {
                    MessageBox.Show("Apenas para Ataques Inatos que causam dano por queimadura, corrosão, fadiga ou toxina. Ataques por queimadura ou corrosão não devem ter intervalos superiores a 10 segundos!");
                    gbContagio.Enabled = true;
                }
            }

            lblMod.Text = mod + "%";

            montaString();

        }

        private void BaseSensorial(object sender, EventArgs e)
        {
            if (rbAcompanhamento0.Checked == false)
            {
                MessageBox.Show("Acompanhamento está marcado, e não é possível utilizar Base Sensorial com outros modificadores de penetração, como Acompanhamento -- mas pode ser usado com Imprecação, e aí vira uma limitação!");
                ckBaseAuditiva.Checked = false;
                ckBaseOlfativa.Checked = false;
                ckBaseTactil.Checked = false;
                ckBaseVisual.Checked = false;
            }
            else
            {
                if (rbImprecacao0.Checked == true) // Base Sensorial é Ampliação
                {
                    mod = mod - _baseSensorial;

                    int bases = 0;
                    IEnumerable<CheckBox> checkboxes = gbBaseSensorial.Controls.OfType<CheckBox>();
                    foreach (CheckBox cb in checkboxes)
                    {
                        if (cb.Checked == true && cb.Text.Contains("Base"))
                            bases++;
                    }

                    if (bases == 1)
                        _baseSensorial = 150;
                    else if (bases == 2)
                        _baseSensorial = 200;
                    else if (bases == 3)
                        _baseSensorial = 250;
                    else if (bases == 4)
                        _baseSensorial = 300;
                    else
                        _baseSensorial = 0;

                    mod = mod + _baseSensorial;

                    lblMod.Text = mod + "%";
                }
                else // Base sensorial é uma Limitação
                {
                    mod = mod - _baseSensorial;

                    int bases = 0;
                    IEnumerable<CheckBox> checkboxes = gbBaseSensorial.Controls.OfType<CheckBox>();
                    foreach (CheckBox cb in checkboxes)
                    {
                        if (cb.Checked == true && cb.Text.Contains("Base"))
                            bases++;
                    }

                    if (bases == 1)
                        _baseSensorial = -20;
                    else if (bases == 2)
                        _baseSensorial = -15;
                    else if (bases == 3)
                        _baseSensorial = -10;
                    else if (bases == 4)
                        _baseSensorial = 0;

                    mod = mod + _baseSensorial;

                    lblMod.Text = mod + "%";
                }
            }
        }

        private void nudTempoReduzido_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _tempoReduzido;
            _tempoReduzido = Convert.ToDouble(20 * nudTempoReduzido.Value);
            mod = mod + _tempoReduzido;

            if (nudTempoReduzido.Value > 0)
            {
                lblDescTempoAtivacao.Text = "Tempo de Ativação em 1/" + (nudTempoReduzido.Value + 1);

                if (nudTempoReduzido.Value == 1)
                {
                    MessageBox.Show("Apenas para habilidades que exigem algum tempo para serem ativadas. Cada nível reduz pela metade o tempo necessário para utilizar a habilidade (arredondado para cima). Depois que o tempo é reduzido a um segundo, o próximo nível da ampliação irá torná-la instantânea e ela será utilizada como uma ação livre. Observe que não é possível adicionar Tempo Reduzido a poderes de ataque, pois esses já possuem modificadores especiais para manipular o tempo de ativação, ou à Aptidão Mágica, para reduzir o tempo de conjuração.");
                }
            }
            else
            {
                lblDescTempoAtivacao.Text = "Tempo de Ativação normal";
            }

            lblMod.Text = mod + "%";
        }

        private void nudAcurado_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _acurado;
            _acurado = Convert.ToDouble(5 * nudAcurado.Value);
            mod = mod + _acurado;

            lblDescAcurado.Text = "Prec+" + (nudAcurado.Value);

            lblMod.Text = mod + "%";
        }

        private void nudMobilidade_ValueChanged(object sender, EventArgs e)
        {
            if (ckFlutuacaoArea.Checked == true || ckFlutuacaoRetardo.Checked == true)
            {
                MessageBox.Show("Atenção! Mobilidade e Flutuação são mutuamente excludentes.");
                nudMobilidade.Value = 0;
            }
            else
            {
                mod = mod - _mobilidade;
                _mobilidade = Convert.ToDouble(40 * nudMobilidade.Value);
                mod = mod + _mobilidade;

                lblMobilidade.Text = "Desloca " + nudMobilidade.Value + " hex(es)/seg";

                lblMod.Text = mod + "%";
            }
        }


        private void nudCone_ValueChanged(object sender, EventArgs e)
        {
            if (nudAcurado.Value > 0 || ckAura.Checked == true || rbArea0.Checked == false || rbFogoContinuo0.Checked == false || rbJato0.Checked == false)
            {
                MessageBox.Show("Não é possível combinar Cone com as Ampliações Acurado, Aura, Efeito de Área, Fogo Contínuo e Jato, ou com as Limitações Ataque Corpo a Corpo, Impreciso e Emanação.");
                nudCone.Value = 0;
            }
            else
            {
                mod = mod - _cone;

                if (nudCone.Value > 0)
                {
                    _cone = Convert.ToDouble(50 + 10 * nudCone.Value);
                    mod = mod + _cone;
                    lblDescCone.Text = "Cone com base de " + (nudCone.Value) + " hexes";
                    ckAgContatoCone.Enabled = true;
                    ckAgRespCone.Enabled = true;
                    ckAgSangCone.Enabled = true;
                    ckAreaSeletivaCone.Enabled = true;
                    gbBombardeioCone.Enabled = true;
                }
                else
                {
                    _cone = 0;
                    lblDescCone.Text = "Sem efeito de cone";
                    ckAgContatoCone.Enabled = false;
                    ckAgContatoCone.Checked = false;
                    ckAgRespCone.Enabled = false;
                    ckAgRespCone.Checked = false;
                    ckAgSangCone.Enabled = false;
                    ckAgSangCone.Checked = false;
                    ckAreaSeletivaCone.Enabled = false;
                    ckAreaSeletivaCone.Checked = false;
                    nudBombardeioCone.Value = 0;
                    gbBombardeioCone.Enabled = false;
                }

                lblMod.Text = mod + "%";
            }
        }

        private void nudSintoma_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _sintoma;

            if (rbSintoma12.Checked == true)
            {
                lblSintoma.Text = "[+" + nudSintoma.Value * 2 + "]";
                _sintoma = Convert.ToDouble(nudSintoma.Value * 2);
                mod = mod + Convert.ToDouble(nudSintoma.Value * 2);
            }
            else if (rbSintoma13.Checked == true)
            {
                lblSintoma.Text = "[+" + nudSintoma.Value * 3 + "]";
                _sintoma = Convert.ToDouble(nudSintoma.Value * 3);
                mod = mod + Convert.ToDouble(nudSintoma.Value * 3);
            }
            else if (rbSintoma23.Checked == true)
            {
                lblSintoma.Text = "[+" + nudSintoma.Value + "]";
                _sintoma = Convert.ToDouble(nudSintoma.Value);
                mod = mod + Convert.ToDouble(nudSintoma.Value);
            }

            lblMod.Text = mod + "%";
        }

        private void rbSintoma23_CheckedChanged(object sender, EventArgs e)
        {
            nudSintoma_ValueChanged(null, null);
        }

        private void nudTeleguiado_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _teleguiado;

            if (nudTeleguiado.Value > 0)
            {
                lblTeleguiado.Text = "[" + nudTeleguiado.Value + "%]";
                _teleguiado = Convert.ToDouble(nudTeleguiado.Value);
                mod = mod + Convert.ToDouble(nudTeleguiado.Value);
            }
            else
            {
                lblTeleguiado.Text = "[+0]";
                _teleguiado = 0;
            }

            lblMod.Text = mod + "%";
        }

        private void ckTeleguiado_CheckedChanged(object sender, EventArgs e)
        {
            if (ckTeleguiado.Checked == true)
                nudTeleguiado.Enabled = true;
            else
            {
                nudTeleguiado.Enabled = false;
                nudTeleguiado.Value = 0;
            }

            checkBox5_CheckedChanged(ckTeleguiado, null);
        }

        private void ckCiclicoResistivel_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbCiclico.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbCiclico0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbCiclico.Controls.OfType<RadioButton>())
            {
                string prefixo = rb.Text.Split('[')[0];
                string custo = rb.Text.Split('+')[1].Split('%')[0];

                if (ckCiclicoResistivel.Checked == true)
                {
                    rb.Text = prefixo + "[+" + (Convert.ToInt16(custo) / 2) + "%]";
                }
                else
                {
                    rb.Text = prefixo + "[+" + (Convert.ToInt16(custo) * 2) + "%]";
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }
        }

        private void nudCiclos_ValueChanged(object sender, EventArgs e)
        {
            atualizaRadiobuttons(gbCiclico, nudCiclos, "+");

            if (nudCiclos.Value > 0)
            {
                gbContagio.Enabled = true;
            }
            else
            {
                gbContagio.Enabled = false;
            }
        }

        private void nudAcompanhamento_ValueChanged(object sender, EventArgs e)
        {
            string prefixo = rbAcompanhamento1.Text.Split('[')[0];
            rbAcompanhamento1.Text = prefixo + "[+" + nudAcompanhamento.Value + "%]";
            montaString();

            mod = mod - _acom;
            _acom = Convert.ToDouble(nudAcompanhamento.Value);
            mod = mod + _acom;
            lblMod.Text = mod + "%";
        }

        private void nudFadigaReduzida_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _fadigaReduzida;
            _fadigaReduzida = Convert.ToDouble(20 * nudFadigaReduzida.Value);
            mod = mod + _fadigaReduzida;

            if (nudFadigaReduzida.Value > 0)
            {
                lblFadigaReduzida.Text = "Custo de Fadiga -" + nudFadigaReduzida.Value + " [+" + (nudFadigaReduzida.Value*20) + "%]";
            }
            else
            {
                lblFadigaReduzida.Text = "Sem Fadiga reduzida";
            }

            lblMod.Text = mod + "%";

        }

        private void nudEfeitoColateral_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _efeitoColateral;

            if (nudEfeitoColateral.Value > 0)
            {
                _efeitoColateral = Convert.ToDouble(50 + nudEfeitoColateral.Value);
                mod = mod + _efeitoColateral;
            }
            else
            {
                _efeitoColateral = 0;
            }

            lblMod.Text = mod + "%";
        }

        private void ckPrazoExtendido2x_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbPrazoExtendido.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbPrazo0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbPrazoExtendido.Controls.OfType<RadioButton>())
            {
                string prefixo = rb.Text.Split('[')[0];
                string custo = rb.Text.Split('+')[1].Split('%')[0];

                if (ckPrazoExtendido2x.Checked == true)
                {
                    rb.Text = prefixo + "[+" + (Convert.ToInt16(custo)*2) + "%]";
                }
                else
                {
                    rb.Text = prefixo + "[+" + (Convert.ToInt16(custo)/2) + "%]";
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }
        }

        private void nudConfiavel_ValueChanged(object sender, EventArgs e)
        {
            if (mod == 0 && nudConfiavel.Value == 1)
            {
                MessageBox.Show("Serve para vantagens que costumam estar sujeitas a penalidades grandes (como os -8 para o uso ativo da Precognição). Não está disponível para ataques a distância -- use Acurado (MB pag. 102) para elas.");
            }

            mod = mod - _confiavel;
            _confiavel = Convert.ToDouble(5 * nudConfiavel.Value);
            mod = mod + _confiavel;

            lblDescConfiavel.Text = "NH+" + (nudConfiavel.Value);

            lblMod.Text = mod + "%";
        }

        private void rbTipoDano0_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbAlcanceAmpliado.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbAlcanceAmpliado0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbAlcanceAmpliado.Controls.OfType<RadioButton>())
            {
                string prefixo = rb.Text.Split('[')[0];
                string custo = rb.Text.Split('+')[1].Split('%')[0];

                int valorOriginal = Convert.ToInt16(rb.Name.Replace("rbAlcanceAmpliado", "")); 

                if (rbTipoDano0.Checked == true)
                {
                    rb.Text = prefixo + "[+" + valorOriginal +"%]";
                }
                else
                {
                    rb.Text = prefixo + "[+" + (valorOriginal/2) + "%]";
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }

        }

        private void nudBombardeioArea_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _bombardeioArea;
            _bombardeioArea = Convert.ToDouble(-5 * nudBombardeioArea.Value);
            mod = mod + _bombardeioArea;

            if (nudBombardeioArea.Value == 0)
            {
                lblBombardeioArea.Text = "Sem NH";
            }
            else if (nudBombardeioArea.Value == 1)
            {
                lblBombardeioArea.Text = "NH 14";
            }
            else if (nudBombardeioArea.Value == 2)
            {
                lblBombardeioArea.Text = "NH 12";
            }
            else if (nudBombardeioArea.Value == 3)
            {
                lblBombardeioArea.Text = "NH 10";
            }
            else if (nudBombardeioArea.Value == 4)
            {
                lblBombardeioArea.Text = "NH 8";
            }

            lblMod.Text = mod + "%";
        }

        private void nudBombardeioCone_ValueChanged(object sender, EventArgs e)
        {
            mod = mod - _bombardeioCone;
            _bombardeioCone = Convert.ToDouble(-5 * nudBombardeioCone.Value);
            mod = mod + _bombardeioCone;

            if (nudBombardeioCone.Value == 0)
            {
                lblBombardeioCone.Text = "Sem NH de Bombardeio";
            }
            else if (nudBombardeioCone.Value == 1)
            {
                lblBombardeioCone.Text = "NH 14";
            }
            else if (nudBombardeioCone.Value == 2)
            {
                lblBombardeioCone.Text = "NH 12";
            }
            else if (nudBombardeioCone.Value == 3)
            {
                lblBombardeioCone.Text = "NH 10";
            }
            else if (nudBombardeioCone.Value == 4)
            {
                lblBombardeioCone.Text = "NH 8";
            }

            lblMod.Text = mod + "%";
        }

        private void atualizaRadiobuttons(GroupBox gb, NumericUpDown nud, string op)
        {
            string marcado = "";

            foreach (RadioButton rb in gb.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name.Contains("0"))
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gb.Controls.OfType<RadioButton>())
            {
                string prefixo = "";
                string custo = "";

                prefixo = rb.Text.Split('[')[0];
                if (rb.Text.Contains("+"))
                {
                    custo = rb.Text.Split('+')[1].Split('%')[0];
                }
                else if (rb.Text.Contains("-"))
                {
                    custo = rb.Text.Split('-')[1].Split('%')[0];
                }

                int numeroRb = Convert.ToInt16(Regex.Replace(rb.Name, "[^0-9.]", ""));

                if (op == "+")
                {
                    if (rb.Text.Contains("+"))
                    {
                        rb.Text = prefixo + "[+" + (numeroRb * (nud.Value + 1)) + "%]";
                    }
                    else if (rb.Text.Contains("-"))
                    {
                        rb.Text = prefixo + "[-" + (numeroRb * (nud.Value + 1)) + "%]";
                    }
                }
                else if (op == "x")
                {
                    if (rb.Text.Contains("+"))
                    {
                        rb.Text = prefixo + "[+" + (numeroRb * (nud.Value)) + "%]";
                    }
                    else if (rb.Text.Contains("-"))
                    {
                        rb.Text = prefixo + "[-" + (numeroRb * nud.Value) + "%]";
                    }
                }
                else if (op == "0")
                {
                    if (rb.Text.Contains("+"))
                    {
                        rb.Text = prefixo + "[+" + nud.Value + "%]";
                    }
                    else if (rb.Text.Contains("-"))
                    {
                        rb.Text = prefixo + "[-" + nud.Value + "%]";
                    }
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }
        }

        private void nudInterligar_ValueChanged(object sender, EventArgs e)
        {
            rbInterligar10.Text = "Interligar "+ nudInterligar.Value + " Vantagens de forma permanente [+" + (nudInterligar.Value * 10) + "%]";
            rbInterligar20.Text = "Interligar " + nudInterligar.Value + " Vantagens independentemente [+" + (nudInterligar.Value * 20) + "%]";
            atualizaRadiobuttons(gbInterligacao, nudInterligar, "x");
        }
    }
}

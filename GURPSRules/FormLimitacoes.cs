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
    public partial class FormLimitacoes : Form
    {
        double mod = 0;
        int _resistivel = 0;
        int _desvantagem = 0;
        int _pacto = 0;
        int _efeitoIncomodo = 0;
        int _gastoTempo = 0;
        double _custaFadiga = 0;
        double _custaPV = 0;
        double _glamour = 0;
        double _prec = 0;
        bool _nudResistivel = false;

        public FormLimitacoes()
        {
            InitializeComponent();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((CheckBox)sender).Text;

            if (((CheckBox)sender).Checked == true)
                mod = mod + Convert.ToDouble(objeto.Split('[')[1].Split('%')[0]);
            else
                mod = mod - Convert.ToDouble(objeto.Split('[')[1].Split('%')[0]);

            if (((CheckBox)sender).Checked == true)
            {
                if (((CheckBox)sender).Name == "ckDestreinado")
                {
                    MessageBox.Show("Só pode ser adotada com Cone ou Efeito de Área, e apenas para habilidades que exigem uma perícia para serem utilizadas.\n\nUse como se o NH da perícia fosse igual a 8 ou menor, e com NH max. igual a 10.");
                }
                else if (((CheckBox)sender).Name == "ckDissipacao")
                {
                    MessageBox.Show("Apenas com Cone e Efeito de Área! Quanto mais distante do centro da área ou do vértice do cone, menos eficiente ele será. Vide Ataques de Área e de Propagação no MB pag. 413.");
                }
                else if (((CheckBox)sender).Name == "ckAtaqueTotal")
                {
                    MessageBox.Show("A habilidade do personagem exige uma manobra Ataque Total; ele não pode usá-la com qualquer outra manobra (por exemplo, Deslocamento ou Mudança de Posição). Ela não terá nenhuma defesa ativa ao usá-la. Se ela permitir o deslocamento por mais do que um passo, ele estará limitado a metade de seu Deslocamento ao seguir em frente.\n\nUso Total não serve apenas para habilidades de ataque; ele também pode ser adicionado a qualquer Vantagem que exija uma manobra para ser usada (normalmente Concentrar ou Preparar), substituindo a manobra padrão por Ataque Total. O personagem deve explicar o que está fazendo para ser restringido: concentração profunda, girar em sua posição etc.");
                }
                else if (((CheckBox)sender).Name == "ckSeletiva")
                {
                    MessageBox.Show("A habilidade funciona somente quando o personagem está trabalhando com uma classe específica de tarefas ou atividades relacionadas (por exemplo, esportes, combate, investigação, ou interação social), ou em uma área específica do cotidiano (por exemplo, trabalho, saúde ou vida amorosa). O Mestre tem a última palavra, e pode definir as categorias de maneira tão ampla ou restrita quanto desejar.\n\nSeletiva serve para Intuição, Serendipidade e Vantagens que afetem diretamente as possibilidades de sucesso do personagem em suas tarefas (Sorte, Super Sorte, Visualização etc.). O Mestre pode permiti-la em outras características. Porém, alguns aspectos que podem ser objeto da Seletividade não são úteis mesmo em habilidades normalmente permitidas; por exemplo, a Visualização é tão lenta que Seletiva, Combate a tornaria inútil.");
                }
                else if (((CheckBox)sender).Name == "ckVoluvel")
                {
                    MessageBox.Show("A habilidade é, ou parece ser, senciente, e às vezes reage mal. Faça um teste de Reação sem modificadores cada vez que desejar usá-la. Para um Ataque, esse teste deve ser feito antes de cada uso; para outras habilidades, a Vantagem funcionará até que o personagem precise fazer um teste para ela... e nesse momento, ele deverá fazer um teste de Reação. Por exemplo, Voo exigiria um teste de Reação para tentar um teste de DX para forçar os limites, ou um teste de Acrobacia Aérea ou da perícia Voo; Visão no Escuro exigiria um teste de Reação todas as vezes que o usuário tentasse um teste de PE (Visão) no escuro.\n\nNo caso de uma Reação igual ou superior a Neutra (10+), a habilidade funcionará como o esperado e o personagem poderá tentar sua jogada de ataque, teste de DX, teste de Sentidos etc., conforme aplicável; uma Reação Muito Boa (16-18) concederá +1 ao teste consequente; uma reação Excelente (19+) concederá +2. No caso de uma Reação igual ou inferior a Fraca (9 ou menos), a habilidade falhará; se ela já não estava ativa, se recusará a se ativar; se ela estava ativa, ela se desligará. Normalmente isso não representa um perigo direto para o usuário: Voo desceria o personagem delicadamente, e Insubstancialidade o deixaria em um espaço aberto, mas, obviamente, a perda repentina da RD durante uma batalha, da Visão no Escuro em uma sala sem iluminação e repleta de armadilhas e assim por diante podem ameaçar o personagem indiretamente.\n\nCom uma Reação igual ou inferior a Muito Fraca (3 ou menos), a habilidade deixará o personagem em perigo ou se voltará contra ele de alguma maneira desagradável: Voo o derrubará como uma pedra, Insubstancialidade o deixará preso dentro de uma parede, ou o Ataque dele atingirá a ele mesmo, e assim por diante. O Mestre deverá ser criativo!\n\nO usuário poderá tentar invocar uma habilidade falhada a cada segundo, se desejar, mas o teste de Reação terá uma penalidade cumulativa de -1 por tentativa repetida, conforme a habilidade (ou qualquer força por trás dela) se torna cada vez mais irritada pelas solicitações do personagem -- pra eliminar esta penalidade, o personagem deve passar uma hora inteira sem usar sua habilidade.");
                }
            }
            else
            {

            }

            lblMod.Text = mod + "%";

        }

        private void radioButton22_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((RadioButton)sender).Text;

            if (((RadioButton)sender).Checked == true)
                mod = mod + Convert.ToDouble(objeto.Split('[')[1].Split('%')[0]);
            else
                mod = mod - Convert.ToDouble(objeto.Split('[')[1].Split('%')[0]);

            if (((RadioButton)sender).Checked == true)
            {
                if (((RadioButton)sender).Name == "rbAlcance0")
                {
                    ckNaoPodeAparar.Checked = false;
                    ckNaoPodeAparar.Enabled = false;
                }
                else if (((RadioButton)sender).Name.Contains("rbAgenteContato") && ((RadioButton)sender).Name != ("rbAgenteContato0"))
                {
                    rbAgenteSanguineo0.Checked = true;
                }
                else if (((RadioButton)sender).Name.Contains("rbAgenteSanguineo") && ((RadioButton)sender).Name != ("rbAgenteSanguineo0"))
                {
                    rbAgenteContato0.Checked = true;
                }
                else if (((RadioButton)sender).Name.Contains("rbAlcance") && ((RadioButton)sender).Name != ("rbAlcance0"))
                {
                    MessageBox.Show("Incompatível com Emanação.");
                }
                else if (((RadioButton)sender).Name.Contains("rbInconstante"))
                {
                    if (rbInconstante0.Checked == false && rbMauFuncionamento0.Checked == false)
                    {
                        MessageBox.Show("Essa limitação não pode coexistir com Mau Funcionamento!");
                        rbInconstante0.Checked = true;
                    }
                    else // tenho que arrumar uma forma de só executar essa segunda mensagem se a outra nao for executada
                        MessageBox.Show("Essa limitação independe do NH do Ataque Inato ou dos Atributos do personagem! Se não conseguir ativar a habilidade na primeira tentativa, ele pode tentar novamente a cada segundo, sem qualquer penalidade. Cada tentativa sucessiva custa um PF. Se for reduzido a três PF ou menos, o personagem precisará descansar até recuperar todos os PF antes de tentar usar a habilidade novamente.\n\nSe o poder depende de um objeto ou arma, utilize Mau Funcionamento. ");
                }
                else if (((RadioButton)sender).Name.Contains("rbMauFuncionamento"))
                {
                    if (rbInconstante0.Checked == false && rbMauFuncionamento0.Checked == false)
                    {
                        MessageBox.Show("Essa limitação não pode coexistir com Inconstante!");
                        rbMauFuncionamento0.Checked = true;
                    }
                    else // tenho que arrumar uma forma de só executar essa segunda mensagem se a outra nao for executada
                        MessageBox.Show("Essa limitação independe do NH do Ataque Inato ou dos Atributos do personagem! Se não conseguir ativar a habilidade na primeira tentativa, ele pode tentar novamente a cada segundo, sem qualquer penalidade. Cada tentativa sucessiva custa um PF. Se for reduzido a três PF ou menos, o personagem precisará descansar até recuperar todos os PF antes de tentar usar a habilidade novamente.\n\nFunciona como Inconstante, porém em vez de exigir um teste de ativação, ela apresenta um valor de Mau Funcionamento inferior a 17.");
                }
            }
            else
            {
                if (((RadioButton)sender).Name == "rbIncontrolavel0")
                {
                    MessageBox.Show("A habilidade tende a se manifestar em momentos indesejáveis ou inadequados, sempre que o Mestre determinar que o personagem se encontra em uma situação estressante — incluindo qualquer uma que exija uma Verificação de Pânico ou teste de autocontrole para uma desvantagem mental — ele precisa obter um sucesso em um teste de Vontade para manter sua habilidade sob controle, mesmo que não estivesse pretendendo usá-la!Só é necessário fazer um teste para cada situação estressante.No entanto, um resultado de 14+ sempre resulta em um fracasso, independentemente do valor da Vontade.");
                }
                else if (((RadioButton)sender).Name == "rbAtraso0")
                {
                    MessageBox.Show("Precisa estar obrigatoriamente associado a Acompanhamento, Agente de Contato, Agente Respiratório, Agente Sanguineo ou Imprecação.");
                    ckTempoExposicao.Enabled = true;
                }
                else if (((RadioButton)sender).Name == "rbDivisorArmadura0")
                {
                    MessageBox.Show("Apenas para Ataques Inatos e Atribulações! Além disso, Além disso, alvos que tiverem RD 0 (ex.: pele nua) recebem RD 1 contra os ataques de um personagem com qualquer nível nesta limitação. Lembrando que esse é um modificador de penetração: não pode ser utilizado com outros do mesmo tipo, como Agente de Contato e Acompanhamento, por exemplo.");
                }
                else if (((RadioButton)sender).Name.Contains("rbDuracaoMaxima") && ((RadioButton)sender).Name != "rbDuracaoMaxima7")
                {
                    MessageBox.Show("Somente para habilidades benéficas, que possam ser ativadas à vontade e que normalmente possam ser mantidas “ligadas” indefinidamente (por exemplo, Insubstancialidade). A habilidade do personagem pode funcionar apenas por um período de tempo limitado, e depois disso ela se desligará sem aviso, e não poderá ser reativada por cinco minutos. O valor da limitação dependerá do limite de tempo.");
                }
                else if (((RadioButton)sender).Name.Contains("rbDuracaoMinima"))
                {
                    MessageBox.Show("somente para habilidades que possam ser ativadas e que – na opinião do Mestre – possam ser um inconveniente grave se não for possível desativá-las à vontade. Uma vez ativada, a habilidade deve permanecer “ligada” por um certo período de tempo; não será possível desligá-la antes que esse prazo se esgote.");
                }
                else if (((RadioButton)sender).Name.Contains("rbGatilho0"))
                {
                    MessageBox.Show("É necessário um período de exposição ao Gatilho (uma substância ou droga, ou uma determinada situação, por exemplo) para cada minuto de uso da habilidade!");
                }
                else if (((RadioButton)sender).Name.Contains("rbRequerPreparo0"))
                {
                    MessageBox.Show("Uma habilidade preparada pode ser utilizada normalmente — seja imediatamente ou em um momento posterior. No entanto, só é permitido ter uma Vantagem com esta limitação preparada num dado momento, e ela fica despreparada imediatamente após ser utilizada, independente do sucesso ou fracasso (contudo, se a habilidade tiver efeitos contínuos, eles podem ser mantidos depois de terem sido ativados).");
                }
                else if (((RadioButton)sender).Name.Contains("rbAmbiental0"))
                {
                    MessageBox.Show("A habilidade manipula um item ou uma condição existente que deve estar em contato com o alvo ou cercá-lo. Diferente da Limitação Acesso, isto não afeta a ativação -- o personagem pode ativar sua habilidade em qualquer lugar, porém a habilidade será efetiva apenas se o objetivo estiver em um ambiente específico... e o Mestre poderá alterar seus efeitos se o ambiente que ele estiver tentando manipular for incomum de alguma maneira.");
                }
                else if (((RadioButton)sender).Name.Contains("rbDuracaoMaxima7"))
                {
                    MessageBox.Show("Apenas para habilidades benéficas, que possam ser ativadas à vontade e que normalmente possam ser mantidas ligadas indefinidamente (por exemplo, Insubstancialidade). A habilidade do personagem pode funcionar apenas por um período de tempo limitado, e depois disso, ela se desligará sem aviso e não poderá ser reativada por cinco minutos!");
                }
                else if (((RadioButton)sender).Name.Contains("rbDuracaoMinima1"))
                {
                    MessageBox.Show("Apenas para habilidades que possam ser ativadas e que, na opinião do Mestre, possam ser um inconveniente grave se não for possível desativá-las à vontade. Uma vez ativada, a habilidade deve permanecer ligada por um certo período de tempo, e não será possível desligá-la antes que esse prazo se esgote.\n\nPS: A Duração Mínima jamais pode exceder a Duração Máxima (se houver).");
                }
                else if (((RadioButton)sender).Name.Contains("rbConcentrarPreparar0")) 
                {
                    MessageBox.Show("A habilidade exige uma série de manobras Concentrar ou Preparar para ser mantida. Assumir qualquer outra manobra (como Ataque ou Deslocamento) fará com que ela se desligue. Portanto, o portador poderá se mover apenas um passo por segundo ao usá-la, e não poderá atacar, mirar, etc. Exige Concentrar significa que a habilidade se desliga se o usuário perder a concentração. Não é possível combinar estas limitações uma com a outra, ou com Uso Total.\n\nNormalmente, apenas vantagens que possam ser ativadas e normalmente permaneceriam ligadas sem um esforço ativo podem ter essas Limitações. Uma habilidade passiva sem condições de ativação definidas (por exemplo, Empatia) também pode tê-las; se esse for o caso, ela exigirá a manobra escolhida para ser usada.");
                }
                else if (((RadioButton)sender).Name.Contains("rbCondicao0"))
                {
                    MessageBox.Show("Permitida apenas em habilidades que afetem outros por pelo menos um minuto. Os inimigos do personagem podem interromper os efeitos contínuos de sua habilidade com uma ação simples: beijar o objetivo, dizer três palavras, etc. Se esta condição não for cumprida, os efeitos terão a duração normal.\n\nHabilidades que não possam terminar até que determinada condição tenha sido cumprida têm meramente Prazo Estendido, Permanente (+150%). Essa ampliação já exige uma condição desse tipo; não é possível escolher Condição de Cancelamento separadamente.");
                }
            }

            lblMod.Text = mod + "%";
        }

        private void checkBox24_CheckedChanged(object sender, EventArgs e)
        {
            rbGatilho0.Checked = true; // Para remover a contagem original, se existir

            if (checkBox24.Checked == false)
            {
                rbGatilho10.Text = "Muito comum [-10%]";
                rbGatilho20.Text = "Comum [-20%]";
                rbGatilho30.Text = "Ocasional [-30%]";
                rbGatilho40.Text = "Raro [-40%]";
            }
            else
            {
                rbGatilho10.Text = "Muito comum [-15%]";
                rbGatilho20.Text = "Comum [-30%]";
                rbGatilho30.Text = "Ocasional [-45%]";
                rbGatilho40.Text = "Raro [-60%]";
            }
        }

        private void nudResistivel_ValueChanged(object sender, EventArgs e)
        {
            String modResistivel = "", limitacao = "0";

            if (nudResistivel.Value == -6)
            {
                lblResistivel.Text = "Não-Resistível [-0%]";
                _nudResistivel = false;
            }
            else
            {
                if (nudResistivel.Value > 0)
                {
                    modResistivel = "+" + nudResistivel.Value;
                    if (nudResistivel.Value == 1) limitacao = "-35";
                    else if (nudResistivel.Value == 2) limitacao = "-40";
                    else if (nudResistivel.Value == 3) limitacao = "-45";
                    else if (nudResistivel.Value == 4) limitacao = "-50";
                }
                else if (nudResistivel.Value == 0)
                {
                    modResistivel = "";
                    limitacao = "-30";
                }
                else
                {
                    if (nudResistivel.Value > -6 && _nudResistivel == false)
                    {
                        MessageBox.Show("Apenas para Ataques Inatos que causam dano por Fadiga ou Toxina!\n\nDeve ser combinada com uma das seguintes Ampliações: Acompanhamento, Agente de Contato, Agente Respiratório, Agente Sanguíneo ou Base Sensorial.\n\nSe o ataque também tiver a Ampliação Cíclico (pág. 104), a vítima recebe um teste antes de cada ciclo (inclusive o primeiro) -- um sucesso significa que os efeitos do ataque terminam sem causar mais dano, enquanto um fracasso indica que o alvo sofre o dano normalmente e o efeito persiste.");
                        _nudResistivel = true;
                    }
                    modResistivel = nudResistivel.Value.ToString();
                    if (nudResistivel.Value == -5) limitacao = "-5";
                    else if (nudResistivel.Value == -4) limitacao = "-10";
                    else if (nudResistivel.Value == -3) limitacao = "-15";
                    else if (nudResistivel.Value == -2) limitacao = "-20";
                    else if (nudResistivel.Value == -1) limitacao = "-25";
                }

                lblResistivel.Text = "Resistível por HT" + modResistivel + " [" + limitacao + "%]";
            }

            mod = mod - _resistivel;
            mod = mod + Convert.ToInt16(limitacao);
            _resistivel = Convert.ToInt16(limitacao);

            lblMod.Text = mod + "%";
        }

        private void nudPacto_ValueChanged(object sender, EventArgs e)
        {
            String limitacao = "0";

            decimal valor = ((NumericUpDown)sender).Value;


            if (((NumericUpDown)sender).Name == "nudPacto")
            {
                limitacao = (valor * -1).ToString();
                lblPacto.Text = " [" + limitacao + "%]";
                mod = mod - _pacto;
                mod = mod + Convert.ToInt16(limitacao);
                _pacto = Convert.ToInt16(limitacao);
            }
            else if (((NumericUpDown)sender).Name == "nudDesvantagem")
            {
                if (_desvantagem == 0)
                    MessageBox.Show("A redução causada pela Desvantagem Temporária não pode exceder 80% do valor original da mesma. Ex.: Um personagem adquire Padrão de Tempo Alterado 1 [100] com a DT Hemofílico [-30]; o custo da Limitação DT será -24 (80% do valor original da Desvantagem) e não -30.");
                limitacao = (valor * -1).ToString();
                lblDesvantagem.Text = " [" + limitacao + "%]";
                mod = mod - _desvantagem;
                mod = mod + Convert.ToInt16(limitacao);
                _desvantagem = Convert.ToInt16(limitacao);
            }
            else if (((NumericUpDown)sender).Name == "nudEfeitoIncomodo")
            {
                limitacao = (valor * 5).ToString();
                lblEfeitoIncomodo.Text = " [" + limitacao + "%]";
                mod = mod - _efeitoIncomodo;
                mod = mod + Convert.ToInt16(limitacao);
                _efeitoIncomodo = Convert.ToInt16(limitacao);
            }
            else if (((NumericUpDown)sender).Name == "nudGastoTempo")
            {
                if (_gastoTempo == 0)
                    MessageBox.Show("Para habilidades que exijam uma manobra Preparar ou Concentrar, cada nível desta Limitação dobra o tempo necessário.\n\nNo caso de ataques, o primeiro nível resulta em uma manobra Preparar de 1 seg. Níveis sucessivos dobram o tempo da manobra Preparar.");
                limitacao = (valor * -10).ToString();
                lblGastoTempo.Text = " [" + limitacao + "%]";
                mod = mod - _gastoTempo;
                mod = mod + Convert.ToInt16(limitacao);
                _gastoTempo = Convert.ToInt16(limitacao);
            }
            else if (((NumericUpDown)sender).Name == "nudPrecisao")
            {
                if (_prec == -3)
                    MessageBox.Show("A maioria dos ataques começa com Prec = 3. Cuidado para não deixar Prec < 0!");

                limitacao = (valor * 5).ToString();
                lblImpreciso.Text = " [" + limitacao + "%]";
                mod = mod - _prec;
                mod = mod + Convert.ToInt16(limitacao);
                _prec = Convert.ToInt16(limitacao);
            }

            lblMod.Text = mod + "%";
        }

        private void lblMod_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(lblMod.Text.Replace('%', '\0')) < -80)
            {
                lblMod.ForeColor = Color.Red;
                lblExplicacaoMod.Text = "Limite para utilização: 80%";
            }
            else
            {
                lblMod.ForeColor = Color.Black;
                lblExplicacaoMod.Text = "";
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void nudCustaFadiga_ValueChanged(object sender, EventArgs e)
        {
            double custoOpcao = 0; 
            if (nudCustaFadiga.Value == 0)
            {
                foreach (RadioButton rb in gbCustaFadiga.Controls.OfType<RadioButton>())
                {
                    rb.Enabled = false;
                    rb.Checked = false;
                }
            }
            else
            {
                if (_custaFadiga == 0) rbCustaFadiga1.Checked = true;
                foreach (RadioButton rb in gbCustaFadiga.Controls.OfType<RadioButton>())
                {
                    if (rb.Enabled == false) rb.Enabled = true;
                    if (rb.Checked == true) custoOpcao = Convert.ToDouble(rb.Text.Split('[')[1].Split('%')[0]);
                }
            }
            lblCustaFadiga.Text = "pontos de Fadiga [" + (Convert.ToDouble(nudCustaFadiga.Value) * custoOpcao) + "%]";
        }

        private void rbCustaFadiga1_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((RadioButton)sender).Text;
            string custoOpcao = objeto.Split('[')[1].Split('%')[0];
            lblCustaFadiga.Text = "pontos de Fadiga [" + Convert.ToDouble(custoOpcao) * Convert.ToDouble(nudCustaFadiga.Value) + "%]";
        }

        private void lblCustaFadiga_TextChanged(object sender, EventArgs e)
        {
            mod = mod - _custaFadiga;
            _custaFadiga = Convert.ToDouble(lblCustaFadiga.Text.Split('[')[1].Split('%')[0]);
            mod = mod + _custaFadiga;
            lblMod.Text = mod + "%";
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void ckFracaSemPreparo_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbRequerPreparo.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbRequerPreparo0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbRequerPreparo.Controls.OfType<RadioButton>())
            {
                string prefixo = rb.Text.Split('[')[0];
                string custo = rb.Text.Split('-')[1].Split('%')[0];

                if (ckFracaSemPreparo.Checked == true)
                {
                    rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) / 2) + "%]";
                }
                else
                {
                    rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) * 2) + "%]";
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }
        }

        private void ckMeioDano_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbAlcanceReduzido.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbSemAlcance")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbAlcanceReduzido.Controls.OfType<RadioButton>())
            {
                string prefixo = rb.Text.Split('[')[0];
                string custo = rb.Text.Split('-')[1].Split('%')[0];

                if (rb.Name != "rbSemAlcance")
                {
                    if (ckMeioDano.Checked == true)
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - 5) + "%]";
                    }
                    else
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + 5) + "%]";
                    }
                }

                if (rb.Name == marcado)
                    rb.Checked = true;
            }
        }

        private void nudCustaPV_ValueChanged(object sender, EventArgs e)
        {
            double custoOpcao = 0;
            if (nudCustaPV.Value == 0)
            {
                foreach (RadioButton rb in gbCustaPV.Controls.OfType<RadioButton>())
                {
                    rb.Enabled = false;
                    rb.Checked = false;
                }
            }
            else
            {
                if (_custaPV == 0) rbCustaPV1.Checked = true;
                foreach (RadioButton rb in gbCustaPV.Controls.OfType<RadioButton>())
                {
                    if (rb.Enabled == false) rb.Enabled = true;
                    if (rb.Checked == true) custoOpcao = Convert.ToDouble(rb.Text.Split('[')[1].Split('%')[0]);
                }
            }
            lblCustaPV.Text = "pontos de Vida [" + (Convert.ToDouble(nudCustaPV.Value) * custoOpcao) + "%]";
        }

        private void rbCustaPV1_CheckedChanged(object sender, EventArgs e)
        {
            string objeto = ((RadioButton)sender).Text;
            string custoOpcao = objeto.Split('[')[1].Split('%')[0];
            lblCustaPV.Text = "pontos de PV [" + Convert.ToDouble(custoOpcao) * Convert.ToDouble(nudCustaPV.Value) + "%]";
        }

        private void lblCustaPV_TextChanged(object sender, EventArgs e)
        {
            mod = mod - _custaPV;
            _custaPV = Convert.ToDouble(lblCustaPV.Text.Split('[')[1].Split('%')[0]);
            mod = mod + _custaPV;
            lblMod.Text = mod + "%";
        }

        private void nudGlamour_ValueChanged(object sender, EventArgs e)
        {
            if (nudGlamour.Value == 1 && _glamour == 0)
            {
                MessageBox.Show("Disponível somente para Camaleão, Pele Elástica, Invisibilidade, Metamorfose (com a limitação Cosmética), Silêncio e características similares que alterem a maneira como os outros percebem o usuário. A habilidade do personagem controla a percepção dos outros por meio de sugestão hipnótica persistente, ilusão mental ou compulsão psíquica. Ela não afeta máquinas. Vítimas que sejam seres vivos têm direito a um teste de Vontade para resistir à influência do usuário e percebê-lo normalmente, e indivíduos com Escudo Mental podem adicionar seu nível a este teste.");
            }
            lblGlamour.Text = "[" + (nudGlamour.Value * -5) + "%]";
            string modtemp = (-6 + nudGlamour.Value).ToString();
            if (!modtemp.Contains("-")) modtemp = "+" + modtemp;
            lblDescGlamour.Text = "Teste de Resistência contra Vontade" + modtemp;

            mod = mod - _glamour;
            _glamour = Convert.ToDouble(lblGlamour.Text.Split('[')[1].Split('%')[0]);
            mod = mod + _glamour;
            lblMod.Text = mod + "%";
        }

        private void ckCondicaoDificil_CheckedChanged(object sender, EventArgs e)
        {
            foreach (RadioButton rb in gbCancelamento.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbSemCancelamento")
                {
                    mod = mod - Convert.ToDouble(rb.Text.Split('[')[1].Split('%')[0]);
                }
            }

            if (ckCondicaoDificil.Checked == true)
            {
                rbCondicao1.Text = "Condição arcana que exige pesquisa [-0%]";
                rbCondicao2.Text = "Condição pode ser desvendada com um teste de Perícia [-5%]";
                rbCondicao3.Text = "Condição de conhecimento comum [-10%]";
            }
            else
            {
                rbCondicao1.Text = "Condição arcana que exige pesquisa [-5%]";
                rbCondicao2.Text = "Condição pode ser desvendada com um teste de Perícia [-10%]";
                rbCondicao3.Text = "Condição de conhecimento comum [-20%]";
            }

            foreach (RadioButton rb in gbCancelamento.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbSemCancelamento")
                {
                    mod = mod + Convert.ToDouble(rb.Text.Split('[')[1].Split('%')[0]);
                }
            }

            lblMod.Text = mod + "%";
        }

        private void ckNaoPodeAparar_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbAtaqueCorpoaCorpo.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbPrazo0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbAtaqueCorpoaCorpo.Controls.OfType<RadioButton>())
            {
                if (rb.Name != "rbAlcance0")
                {
                    string prefixo = rb.Text.Split('[')[0];
                    string custo = rb.Text.Split('-')[1].Split('%')[0];

                    if (ckNaoPodeAparar.Checked == true)
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + 5) + "%]";
                    }
                    else
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - 5) + "%]";
                    }

                    if (rb.Name == marcado)
                        rb.Checked = true;
                }
            }
        }

        private void ckTempoExposicao_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbAtraso.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbAtraso0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbAtraso.Controls.OfType<RadioButton>())
            {
                if (rb.Name != "rbAtraso0")
                {
                    string prefixo = rb.Text.Split('[')[0];
                    string custo = rb.Text.Split('-')[1].Split('%')[0];

                    if (ckTempoExposicao.Checked == true)
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + 20) + "%]";
                    }
                    else
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - 20) + "%]";
                    }

                    if (rb.Name == marcado)
                        rb.Checked = true;
                }
            }

            if (ckTempoExposicao.Checked == true)
            {
                MessageBox.Show("Apenas para ataques com Aura ou Persistente! Utilize para representar radioatividade, gases levemente tóxicos, etc. Funciona exatamente como Atraso, exceto que a vítima tem que ficar exposta pelo período inteiro para sofrer o efeito (ou repeti-lo se a exposição continuar).");
            }
        }

        private void ckMitigador1_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            int valor = Convert.ToInt16(((CheckBox)sender).Text.Split('+')[1].Split('%')[0]);

            foreach (RadioButton rb in gbMitigador.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbMitigador0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbMitigador.Controls.OfType<RadioButton>())
            {
                if (rb.Name != "rbMitigador0")
                {
                    string prefixo = rb.Text.Split('[')[0];
                    string custo = rb.Text.Split('-')[1].Split('%')[0];

                    if (((CheckBox)sender).Checked == true)
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - valor) + "%]";
                    }
                    else
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + valor) + "%]";
                    }

                    if (rb.Name == marcado)
                        rb.Checked = true;
                }
            }
        }

        private void rbTempoRecarga0_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbUsoLimitado.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbUsoLimitado0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbUsoLimitado.Controls.OfType<RadioButton>())
            {
                if (rb.Name != "rbUsoLimitado0")
                {
                    string prefixo = rb.Text.Split('[')[0];
                    string custo = rb.Text.Split('-')[1].Split('%')[0];

                    if (((RadioButton)sender).Name == "rbTempoRecarga1")
                    {
                        if (((RadioButton)sender).Checked == true)
                        {
                            rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) / 2) + "%]";
                        }
                        else
                        {
                            rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) * 2) + "%]";
                        }
                    }
                    else if (((RadioButton)sender).Name == "rbTempoRecarga2") // Tem que checar os dois, senão entra no rbTempoRecarga0
                    {
                        if (((RadioButton)sender).Checked == true)
                        {
                            rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - 5) + "%]";
                        }
                        else
                        {
                            rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + 5) + "%]";
                        }
                    }

                    if (rb.Name == marcado)
                        rb.Checked = true;
                }
            }
        }

        private void ckFragil1_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            int valor = Convert.ToInt16(((CheckBox)sender).Text.Split('-')[1].Split('%')[0]);

            foreach (RadioButton rb in gbFragil.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbFragil0")
                {
                    marcado = rb.Name;
                    rb.Checked = false;
                }
            }

            foreach (RadioButton rb in gbFragil.Controls.OfType<RadioButton>())
            {
                if (rb.Name != "rbFragil0")
                {
                    string prefixo = rb.Text.Split('[')[0];
                    string custo = rb.Text.Split('-')[1].Split('%')[0];

                    if (((CheckBox)sender).Checked == true)
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) + valor) + "%]";
                    }
                    else
                    {
                        rb.Text = prefixo + "[-" + (Convert.ToInt16(custo) - valor) + "%]";
                    }

                    if (rb.Name == marcado)
                        rb.Checked = true;
                }
            }
        }

        private void ckRoubado1_CheckedChanged(object sender, EventArgs e)
        {
            string marcado = "";

            foreach (RadioButton rb in gbRoubado.Controls.OfType<RadioButton>())
            {
                if (rb.Checked == true && rb.Name != "rbRoubado0")
                {
                    marcado = rb.Name;
                }
            }

            rbRoubado0.Checked = true;

            //Não achei uma logica para fazer funcionar como nos groupboxes anteriores. Não mexer!
            if (ckRoubado1.Checked == false && ckRoubado2.Checked == false)
            {
                rbRoubado1.Text = "Pode ser roubado por teste de DX sem resistência (ex.: chapéu) [-40%]";
                rbRoubado2.Text = "Pode ser roubado em disputa rápida de DX (ex.: bracelete) ou ST (ex.: varinha) [-25%]";
                rbRoubado3.Text = "Pode ser roubado apenas por furtividade ou enganação (ex.: moeda no bolso) [-20%]";
                rbRoubado4.Text = "Tem que ser retirado à força (ex.: peça de armadura) [-10%]";
            }
            else if (ckRoubado1.Checked == true && ckRoubado2.Checked == false)
            {
                rbRoubado1.Text = "Pode ser roubado por teste de DX sem resistência (ex.: chapéu) [-20%]";
                rbRoubado2.Text = "Pode ser roubado em disputa rápida de DX (ex.: bracelete) ou ST (ex.: varinha) [-12%]";
                rbRoubado3.Text = "Pode ser roubado apenas por furtividade ou enganação (ex.: moeda no bolso) [-10%]";
                rbRoubado4.Text = "Tem que ser retirado à força (ex.: peça de armadura) [-5%]";
            }
            else if (ckRoubado1.Checked == false && ckRoubado2.Checked == true)
            {
                rbRoubado1.Text = "Pode ser roubado por teste de DX sem resistência (ex.: chapéu) [-65%]";
                rbRoubado2.Text = "Pode ser roubado em disputa rápida de DX (ex.: bracelete) ou ST (ex.: varinha) [-50%]";
                rbRoubado3.Text = "Pode ser roubado apenas por furtividade ou enganação (ex.: moeda no bolso) [-45%]";
                rbRoubado4.Text = "Tem que ser retirado à força (ex.: peça de armadura) [-35%]";
            }
            else if (ckRoubado1.Checked == true && ckRoubado2.Checked == true)
            {
                rbRoubado1.Text = "Pode ser roubado por teste de DX sem resistência (ex.: chapéu) [-45%]";
                rbRoubado2.Text = "Pode ser roubado em disputa rápida de DX (ex.: bracelete) ou ST (ex.: varinha) [-37%]";
                rbRoubado3.Text = "Pode ser roubado apenas por furtividade ou enganação (ex.: moeda no bolso) [-35%]";
                rbRoubado4.Text = "Tem que ser retirado à força (ex.: peça de armadura) [-30%]";
            }

            foreach (RadioButton rb in gbRoubado.Controls.OfType<RadioButton>())
            {
                if (rb.Name == marcado)
                {
                    rb.Checked = true;
                }
            }

        }

        private void ckModoPowers_CheckedChanged(object sender, EventArgs e)
        {
            // 1) Descobrir qual RR estava selecionado ANTES da troca
            RadioButton oldSel =
                rbRR2.Checked ? rbRR2 :
                rbRR5.Checked ? rbRR5 :
                rbRR10.Checked ? rbRR10 :
                rbRR16.Checked ? rbRR16 :
                rbRR32.Checked ? rbRR32 : null;

            // 2) Se havia um selecionado, desmarque para disparar o SEU handler e subtrair o valor antigo
            if (oldSel != null)
                oldSel.Checked = false;

            // 3) Ajustar rótulos e visibilidade conforme o modo
            if (ckModoPowers.Checked)
            {
                // ----- MODO POWERS -----
                // Troca /5 -> /4 e /10 -> /8 mantendo os mesmos controles
                rbRR2.Text = "Alcance/2 [-10%]";
                rbRR5.Text = "Alcance/4 [-20%]";
                rbRR10.Text = "Alcance/8 [-30%]";

                rbRR16.Text = "Alcance/16 [-40%]";
                rbRR32.Text = "Alcance/32 [-50%]";

                rbRR16.Visible = true;
                rbRR32.Visible = true;

                // 4) Reaplicar “equivalente” no novo modo
                // Se o usuário estava em /5 (Basic), agora é /4 (mesmo rbRR5). Se estava em /10, agora é /8 (rbRR10).
                // Se estava em /2, permanece /2; se estava em /16 ou /32 (já no Powers), mantém.
                if (oldSel == rbRR5) rbRR5.Checked = true;  // agora representa /4 [-20%]
                else if (oldSel == rbRR10) rbRR10.Checked = true;  // agora representa /8 [-30%]
                else if (oldSel == rbRR16) rbRR16.Checked = true;  // /16 [-40%]
                else if (oldSel == rbRR32) rbRR32.Checked = true;  // /32 [-50%]
                else if (oldSel == rbRR2) rbRR2.Checked = true;  // /2 [-10%]
                                                                 // Se oldSel era null, não marca nada.
            }
            else
            {
                // ----- MODO BASIC -----
                // Volta aos rótulos do Básico
                rbRR2.Text = "Alcance/2 [-10%]";
                rbRR5.Text = "Alcance/5 [-20%]";
                rbRR10.Text = "Alcance/10 [-30%]";

                // Esconde extras
                rbRR16.Visible = false;
                rbRR32.Visible = false;

                // 4) Reaplicar “equivalente” ao voltar para Basic:
                // /4 -> /5 (rbRR5); /8 -> /10 (rbRR10); /16 e /32 recuam para /10 (opção conservadora).
                if (oldSel == rbRR5) rbRR5.Checked = true;  // estava “/4” no Powers, volta como “/5” no Basic
                else if (oldSel == rbRR10) rbRR10.Checked = true;  // estava “/8” no Powers, volta como “/10”
                else if (oldSel == rbRR16) rbRR10.Checked = true;  // /16 -> /10
                else if (oldSel == rbRR32) rbRR10.Checked = true;  // /32 -> /10
                else if (oldSel == rbRR2) rbRR2.Checked = true;  // /2 permanece /2
                                                                 // Se oldSel era null, não marca nada.
            }

            // Observação: não é necessário manipular 'mod' aqui.
            // Seu próprio radioButton22_CheckedChanged fará a subtração ao desmarcar e a soma ao remarcar,
            // usando os percentuais extraídos do texto atualizado.
        }
    }
}

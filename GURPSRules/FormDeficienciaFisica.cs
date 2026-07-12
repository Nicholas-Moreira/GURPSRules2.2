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
    public partial class FormDeficienciaFisica : Form
    {
        decimal custo = 0;
        public FormDeficienciaFisica()
        {
            InitializeComponent();

            foreach (Control c in this.Controls)
            {
                if (c is ComboBox) (c as ComboBox).SelectedIndex = 0;
            }
        }

        private void cbxPernas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxPernas.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxPernas.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "Possui todas as pernas, mas algumas não funcionam direito. Para os humanos, isso significa ter uma perna ruim. O personagem sofre uma penalidade de -3 em todos os testes de habilidade que exigem uso das pernas, o que inclui todas as perícias com armas de combate corpo a corpo e todas as perícias de combate desarmado(as perícias com armas de projétil não são prejudicadas).O Deslocamento Básico deve ser reduzido à metade da Velocidade Básica (arredondado para baixo), mas ele recebe todos os pontos por isso.";
            }
            else if (cbxPernas.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem perdeu alguma(s) — mas não todas — as pernas. Para um ser humano, isso significa que ele só tem uma perna. Ele sofre uma penalidade de - 6 em todos os testes de habilidade que exigem o uso das pernas, mas é capaz em ficar em pé e andar vagarosamente usando muletas ou pernas de pau. Seu Deslocamento Básico é reduzido a 2, mas o personagem recebe todos os pontos por isso. Ele também ainda é capaz de chutar, mas juntando a penalidade de -2 para um chute com a de -6 desta desvantagem, ele chuta com um valor de DX-8. Sem as muletas ou a pernas de pau, o personagem é incapaz de ficar de pé, andar ou chutar.";
            }
            else if (cbxPernas.SelectedIndex == 3)
            {
                tbxDeficiencia.Text = "O personagem perdeu todas as pernas, independente de quantas tinha originalmente. Ele sofre uma penalidade de - 6 em todos os testes de habilidade que exigem o uso das pernas e não consegue ficar em pé, chutar ou sequer andar. O Deslocamento Básico do personagem é reduzido a 0, mas ele recebe todos os pontos por isso.";
            }
            else if (cbxPernas.SelectedIndex == 4)
            {
                tbxDeficiencia.Text = "O personagem possui todas as pernas, mas elas estão paralisadas. Os efeitos e o valor em pontos são idênticos ao caso anterior. Ao contrário de um personagem Sem Pernas, um paraplégico pode ser atingido nas pernas e sofre dano. Isso se baseia no fato de que não é impossível que ele venha a recuperar a utilização de seus membros inferiores (um personagem Sem Pernas simplesmente não conta com essa possibilidade).\n\n";
            }
            else if (cbxPernas.SelectedIndex == 5)
            {
                tbxDeficiencia.Text = "Isso não costuma afetar o Deslocamento, mas ele sofre uma penalidade de -1 na perícia Salto. Esta peculiaridade também pode resultar em uma penalidade de -1 nos testes de reação de pessoas que acham seu modo de andar engraçado.";
            }
            else if (cbxPernas.SelectedIndex == 6)
            {
                tbxDeficiencia.Text = "Penalidade de -1 nos testes de habilidade, atributo ou reação apropriados, nas situações em que sua condição afetaria seu rendimento.";
            }

            string selectedText = cbxPernas.GetItemText(cbxPernas.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblPernas.Text = _custo.ToString();

            if (cbxPernas.SelectedIndex > 0)
            tbxDeficiencia.Text = tbxDeficiencia.Text + " OBS: Uma cadeira de rodas impulsionada pela força dos braços do personagem ou uma plataforma com rodas tem um Deslocamento terrestre de 1/4 do atributo ST do personagem (arredondado para baixo), mas ele não é capaz de passar por portas estreitas, subir escadas ou calçadas com degraus, entrar na maioria dos veículos, etc.";
        }

        private void cbxBracos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxBracos.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxBracos.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "O personagem tem apenas um braço. Ele é incapaz de usar armas de duas mãos, empunhar duas armas ao mesmo tempo (ou uma arma e um escudo) ou realizar qualquer tarefa que exija dois braços. Ele sofre uma penalidade de -4 nas tarefas que podem ser realizadas com um braço só, mas normalmente exigem ambos (ex.: grande parte dos testes de Escalada e Luta Greco-Romana). O personagem não sofre nenhuma penalidades em ações que exigem apenas um braço — o Mestre tem sempre a palavra final. Quando em dúvida, faça uma rápida verificação de realismo, se possível. Se originalmente o personagem tinha dois braços, assuma que perdeu o braço esquerdo se for destro, e vice-versa. Se o personagem é um não-humano que só tem um braço, seu \"braço\" remanescente não precisa ser um braço — pode ser qualquer membro capaz de manipular objetos com precisão. Por exemplo, um papagaio que utiliza o bico e a língua se qualifica como Maneta (mas não Manuseadores Precários).";
            }
            else if (cbxBracos.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem tem apenas um braço. Ele é incapaz de usar armas de duas mãos, empunhar duas armas ao mesmo tempo ou realizar qualquer tarefa que exija dois braços. Porém, ele pode empunhar uma arma e um escudo, ou aparar desarmado com o braço sem mão. Ele sofre uma penalidade de -4 nas tarefas que podem ser realizadas com um braço só, mas normalmente exigem ambos (ex.: grande parte dos testes de Escalada e Luta Greco-Romana). O personagem não sofre nenhuma penalidades em ações que exigem apenas um braço — o Mestre tem sempre a palavra final. Quando em dúvida, faça uma rápida verificação de realismo, se possível. Se originalmente o personagem tinha dois braços, assuma que perdeu o braço esquerdo se for destro, e vice-versa. Se o personagem é um não-humano que só tem um braço, seu \"braço\" remanescente não precisa ser um braço — pode ser qualquer membro capaz de manipular objetos com precisão. Por exemplo, um papagaio que utiliza o bico e a língua se qualifica como Maneta (mas não Manuseadores Precários).";
            }
            else if (cbxBracos.SelectedIndex == 3)
            {
                tbxDeficiencia.Text = "O personagem sofre uma penalidade de -1 na DX da mão em questão (somente).";
            }
            else if (cbxBracos.SelectedIndex == 4)
            {
                tbxDeficiencia.Text = "O personagem sofre uma penalidade de -5 na DX da mão em questão (somente).";
            }
            string selectedText = cbxBracos.GetItemText(cbxBracos.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblBracos.Text = _custo.ToString();
        }

        private void cbxFala_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxFala.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxFala.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "O personagem é capaz de emitir sons vocálicos (vociferar, resmungar, cantar, etc.), mas seus órgãos da fala são incapazes de produzir as modulações sutis necessárias à linguagem. Ele ainda poderia adquirir as vantagens Arremedo ou Voz Melodiosa, ou a desvantagem Voz Irritante (mas não Gagueira). A maioria dos animais tem esta característica.";
            }
            else if (cbxFala.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem não é capaz de emitir sons. Toda comunicação com os outros deve ser feita sem a fala: por escrito, linguagem de sinais, código Morse, telepatia, etc. O tempo gasto para se comunicar dessa maneira conta integralmente para o aperfeiçoamento, por meio do estudo, das perícias relacionadas (v. Capítulo 9). Nenhum teste é preciso (nem permitido) quando o personagem tentar se comunicar com outros PdJs que não conhecem sua linguagem de sinais; interprete isso por sua conta! Não é possível ter quaisquer outras características relacionadas à fala.";
            }
            else if (cbxFala.SelectedIndex == 3)
            {
                tbxDeficiencia.Text = "O personagem é incapaz de sentir o cheiro e o sabor de qualquer coisa e, portanto, é incapaz de detectar certos perigos que as pessoas normais percebem rapidamente. No entanto, essa deficiência tem suas vantagens. O personagem nunca será afetado por gambás e sempre será capaz de comer qualquer coisa que coloquem em sua frente.";
            }
            string selectedText = cbxFala.GetItemText(cbxFala.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblFala.Text = _custo.ToString();
        }

        private void cbxVisao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxVisao.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxVisao.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "O personagem tem apenas um olho bom. Pode ser que ele tenha sofrido um acidente e ficado sem um olho (nesse caso, ele pode usar um olho de vidro ou cobrir o orifício com um tapa-olho), ou talvez essa seja uma característica natural, como acontece com um ciclope. Sua DX sofre uma penalidade de -1 em situações de combate e/ou que envolvam a coordenação entre mãos e olhos, e de -3 em situações que envolvam ataques à distância (a menos que ele realize uma manobra Apontar antes) ou a condução de qualquer veículo mais rápido que um cavalo ou uma charrete. Algumas culturas consideram a aparência dos zarolhos desagradável. Se isso for verdade em sua campanha, a perda de um olho também vai resultar na perda de um nível de aparência (v. Aparência Física, pág. 20). Se o personagem foi criado com esta característica, assuma que a falta de um olho é uma coisa que já foi levada em conta em sua aparência. Não aplique um modificador de reação adicional.";
            }
            else if (cbxVisao.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem tem grandes dificuldades para ler um livro (triplique o tempo normal). Ele sofre uma penalidade de -6 nos testes de Visão para enxergar qualquer coisa que se encontra a menos de um metro de distância e uma penalidade de -3 nos teste de DX para qualquer tarefa manual que exija proximidade, incluindo o combate corporal.";
            }
            else if (cbxVisao.SelectedIndex == 3)
            {
                tbxDeficiencia.Text = "O personagem não é capaz de ler letras pequenas, monitores de computador, etc., a uma distância maior que 30 cm, ou ler placas de estrada, etc., a mais de 10 m. Seus testes de Visão sofrem uma penalidade de -6 para enxergar qualquer coisa que se encontra a mais de um metro de distância. Ele também sofre uma penalidade de -2 nos ataques corpo a corpo. Para ataque à distância, dobre a distância até o alvo quando estiver calculando o modificador de distância.";
            }
            else if (cbxVisao.SelectedIndex == 4)
            {
                tbxDeficiencia.Text = "O personagem não enxerga. Ele precisa caminhar mais devagar e com mais cuidado em terreno desconhecido, ou precisa ser guiado por um companheiro ou animal. Muitas ações são impossíveis para um cego. O Mestre deve usar o bom senso nesses casos. Todas as perícias de combate de um personagem cego sofrem uma penalidade de -6. Ele pode usar armas de combate corpo a corpo, mas não é capaz de dirigir um golpe contra um ponto de impacto específico do corpo do oponente e não pode disparar uma arma de combate à distância (a não ser aleatoriamente ou em direção a um alvo próximo o bastante para ser ouvido). Tudo isso pressupõe que o personagem já está acostumado à sua cegueira. Qualquer um que perca a visão subitamente sofrerá uma penalidade de -10, como se estivesse no escuro. Seja qual for o caso, o personagem não sofre nenhuma outra penalidade por atuar no escuro. Um personagem com Cegueira, não pode comprar uma visão sobre-humana. Se ele enxergar em um espectro diferente do normal, terá a versão de 0 ponto de Infravisão (pág. 65) ou Ultravisão (pág. 96) e não Cegueira mais a versão de 10 pontos dessas vantagens.Observe que o Sentido de Monitoramento(pág. 87) e o Sentido de Vibração(pág. 88) não são um tipo de visão; é possível adquirir qualquer uma dessas características juntamente com Cegueira pelos custos usuais em pontos."; 
            }
            else if (cbxVisao.SelectedIndex == 5)
            {
                tbxDeficiencia.Text = "O personagem tem uma visão noturna limitada. Se a penalidade sobre a visão ou o combate devido à má iluminação estiver entre -1 e -4 para a maioria das pessoas, então a dele será o dobro ou -3, o que for pior. Se a penalidade for de -5 ou pior, então ele deve agir como se fosse completamente cego (v. Cegueira, pág. 125). Se o personagem também tiver Visão Aguçada (pág. 88), esta só se aplica a situações onde não haja penalidade por causa da escuridão. Esta desvantagem é mutuamente excludente com Visão Noturna (pág. 97) e Visão no Escuro (pág. 97).";
            }
            else if (cbxVisao.SelectedIndex == 6)
            {
                tbxDeficiencia.Text = "O personagem não é capaz de distinguir nenhuma cor (isto é, sofre de acromatopsia). Em situações que exigem a identificação de cores (compra de pedras preciosas, identificação de um uniforme ou apertar o botão vermelho para dar partida num motor), o Mestre deve impor as dificuldades adequadas à situação.Além disso, algumas perícias serão sempre mais difíceis para um daltônico. Ele sofre uma penalidade de - 1 nos testes de Comércio, Condução, Pilotagem, Química e Rastreamento.";
            }

            string selectedText = cbxVisao.GetItemText(cbxVisao.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);

            if (ckMitigadorVisao.Checked == true)
            {
                if (cbxVisao.Text.Contains("Hipermetropia") || cbxVisao.Text.Contains("Miopia"))
                    _custo = _custo - _custo * 0.6m;
            }

            lblVisao.Text = Math.Truncate(_custo).ToString();
        }

        private void cbxAudicao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxAudicao.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxAudicao.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "O personagem não é surdo, mas perdeu parte da audição. Ele sofre uma penalidade de -4 em todos os testes de Audição e nos testes de habilidade envolvendo idiomas (em situações em que ele precisa entender o que alguém está dizendo). Esta desvantagem não afeta o personagem quando ele está falando.";
            }
            else if (cbxAudicao.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem não é capaz de ouvir nada. Qualquer informação deve ser transmitida a ele por meio da escrita (se ele for alfabetizado) ou linguagem de sinais. Contudo, o tempo gasto para se comunicar dessa maneira conta integralmente para o aperfeiçoamento, por meio do estudo, das perícias relacionadas (Mímica/Pantomima, Leitura Labial etc.); v. Capítulo 9.";
            }
            string selectedText = cbxAudicao.GetItemText(cbxAudicao.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblAudicao.Text = _custo.ToString();
        }

        private void cbxOutras_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxOutras.SelectedIndex == 0)
            {
                tbxDeficiencia.Text = "";
            }
            else if (cbxOutras.SelectedIndex == 1)
            {
                tbxDeficiencia.Text = "O personagem tem uma deficiência na coluna que o obriga a assumir uma postura inclinada ou curvada — o que normalmente resulta em uma corcunda ou protuberância sobre um dos ombros, ou os dois. Isso reduz a altura do personagem em 15cm sem alterar seu peso ou estrutura física. As roupas e armaduras comuns não servem bem nele, impondo uma penalidade de -1 sobre a DX; para evitar esse problema, é necessário pagar mais 10% por equipamentos feitos sob medida. A maioria das pessoas se sente incomodada com a presença do personagem e reage a ele com uma penalidade de -1. Essa penalidade é cumulativa com os modificadores habituais de aparência (v. Aparência Física, pág. 20) — além disso, o personagem não pode ter uma aparência melhor que Média.Seu aspecto físico também é distinto, o que resulta em uma penalidade de -3 nas perícias Disfarce e Perseguição e um bônus de +3 nas tentativas de outras pessoas de identificá-lo ou rastreá-lo.Personagens corcundas realistas também podem ter a desvantagem Problemas na Coluna (pág. 153), mas isso não é obrigatório.";
            }
            else if (cbxOutras.SelectedIndex == 2)
            {
                tbxDeficiencia.Text = "O personagem não tem os órgãos sexuais típicos de sua raça, gênero e faixa etária, ou talvez seja genuinamente assexuado, e apenas se pareça com alguém de uma raça ou sexo em particular. Isso pode fazer com que ele tenha uma aparência diferente, Estigma Social ou Feições Estranhas em alguns cenários. No entanto, existem alguns benefícios menores: ele é imune à sedução e nunca terá um filho por acidente. Isso é muito mais que uma simples esterilidade (que é uma característica que vale 0 ponto).";
            }
            else if (cbxOutras.SelectedIndex == 3)
            {
                tbxDeficiencia.Text = "O personagem tem um dos vários distúrbios neurológicos que causam tremores, movimentos involuntários, contrações faciais, etc. A condição fica óbvia para qualquer pessoa que observe o personagem durante alguns segundos. Ele sofre uma penalidade de -2 em tarefas que envolverem uma manipulação precisa (v. Destreza Manual Elevada, pág. 53) e leva o dobro do tempo normal para finalizá-las. O personagem também sofre a mesma penalidade em perícias sociais como Atuação, Dissimulação, Liderança, Oratória e Sex Appeal, sempre que seu problema se tornar aparente (a critério do Mestre).";
            }
            else if (cbxOutras.SelectedIndex == 4)
            {
                tbxDeficiencia.Text = "O personagem tem um dos vários distúrbios neurológicos que causam tremores, movimentos involuntários, contrações faciais, etc. É muito difícil para o personagem conviver socialmente. Ele sofre uma penalidade de -4 em tarefas que envolverem uma manipulação precisa e leva quatro vezes o tempo normal para finalizá-las. Sua DX e Deslocamento Básico não podem exceder a média racial (DX 10 e Deslocamento 5 no caso de um ser humano), mas podem ser inferiores. O personagem também sofre uma penalidade de -4 em perícias sociais sempre que seu problema se tornar aparente.";
            }
            else if (cbxOutras.SelectedIndex == 5)
            {
                tbxDeficiencia.Text = "O personagem tem um dos vários distúrbios neurológicos que causam tremores, movimentos involuntários, contrações faciais, etc. É quase impossível para o personagem conviver socialmente. Ele sofre uma penalidade de -6 nas tarefas que envolverem uma manipulação precisa e leva seis vezes o tempo normal para finalizá-las. Sua DX e Deslocamento Básico não podem exceder 80% de sua média racial(DX 8 e Deslocamento 4 no caso de um ser humano), mas podem ser consideravelmente inferiores.Na maior parte do tempo, ele também sofre uma penalidade de -6 nas perícias sociais.";
            }
            else if (cbxOutras.SelectedIndex == 6)
            {
                tbxDeficiencia.Text = "O personagem está sujeito a crises, durante as quais seus membros tremem incontrolavelmente e ele se torna incapaz de falar ou pensar com clareza.Sempre que estiver em uma situação de tensão(principalmente se sua vida, ou a de um companheiro, estiver em perigo), ele deve fazer um teste de HT.Se o personagem tiver qualquer tipo de Fobia, a exposição ao motivo do medo também conta como uma situação de tensão; o teste de HT deve ser refeito a cada 10 minutos.Um fracasso ativa uma crise que dura 1d minutos e custa 1d pontos de fadiga.É desnecessário dizer que o personagem não é capaz de fazer nada durante esse período.É possível tentar induzir uma crise por meio da auto-hipnose.Isso exige um minuto de concentração e um sucesso em um teste de Vontade ou Auto - Hipnose.Uma crise em uma região com um alto nível de mana pode provocar visões.Cabe ao Mestre decidir se elas serão úteis. Por não entenderem suas causas, raças primitivas podem ficar atemorizadas diante de uma crise e achar que se trata de uma mensagem dos deuses.Nesses casos, faça os testes de reação com um bônus de +1.Um resultado melhor ou igual a Muito Bom indica adoração, enquanto um resultado igual ou pior a Ruim faz com que os primitivos fujam e nunca ataquem(a não ser que tenham outro motivo para isso). ";
            }
            else if (cbxOutras.SelectedIndex == 7)
            {
                tbxDeficiencia.Text = "O peso do personagem pesa aproximadamente 130% da média para sua ST. Ele sofre -1 em Disfarce — ou em Perseguição, se estiver tentando seguir alguém no meio da multidão. No entanto, essa gordura adicional concede +1 nos testes de Natação e +1 na ST para resistir a ser derrubado.";
            }
            else if (cbxOutras.SelectedIndex == 8)
            {
                tbxDeficiencia.Text = "O peso do personagem pesa aproximadamente 150% da média para sua ST. Ele sofre -2 em Disfarce — ou em Perseguição, se estiver tentando seguir alguém no meio da multidão. No entanto, essa gordura adicional concede +3 nos testes de Natação e +2 na ST para resistir a ser derrubado. O valor da HT do personagem não pode ser superior a 15.";
            }
            else if (cbxOutras.SelectedIndex == 9)
            {
                tbxDeficiencia.Text = "O peso do personagem pesa aproximadamente o dobro da média para sua ST. Ele sofre -3 em Disfarce — ou em Perseguição, se estiver tentando seguir alguém no meio da multidão. No entanto, essa gordura adicional concede +5 nos testes de Natação e +3 na ST para resistir a ser derrubado. O valor da HT do personagem não pode ser superior a 13.";
            }
            else if (cbxOutras.SelectedIndex == 10)
            {
                tbxDeficiencia.Text = "O personagem tem uma altura anormal em relação à sua espécie. Independente da ST, a altura do personagem está abaixo do menor valor da Tabela de Constituição Física — menos de 1,32 m para um ser humano. Isso impõe ao personagem um MT de -1. Utilize o peso indicado na primeira linha da Tabela de Constituição Física e reduza-o em 15%. O Deslocamento Básico do personagem também sofre uma penalidade de -1 (pernas curtas). Em combate, seu alcance também é reduzido em 1m. Isso ocorre em parte porque o personagem tem que usar armas de proporções menores (independentemente de sua ST, seus braços não têm capacidade de controlar armas de grandes proporções). O personagem sofre - 2 em Disfarce — ou em Perseguição, se estiver tentando seguir alguém no meio da multidão.Em cenários atrasados, o Mestre pode exigir que um personagem com nanismo compre a desvantagem Estigma Social. Um membro de qualquer raça pode ser um anão.Diminua a altura a 75 % da média racial e modifique o MT racial em -1.Sob todos os outros aspectos, a regra permanece a mesma.";
            }


            string selectedText = cbxOutras.GetItemText(cbxOutras.SelectedItem);
            decimal _custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblOutras.Text = _custo.ToString();
        }

        private void cbxMitigador_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMitigador.SelectedIndex > 0)
            {
                ckFonte.Enabled = true;
                ckReceita.Enabled = true;
            }
            else
            {
                ckFonte.Enabled = false;
                ckReceita.Enabled = false;
                ckFonte.Checked = false;
                ckReceita.Checked = false;
            }

            string selectedText = cbxMitigador.GetItemText(cbxMitigador.SelectedItem);
            decimal _mult = Convert.ToDecimal(selectedText.Split('-', '%')[1]);

            if (ckReceita.Checked == true) _mult = _mult - 5;
            if (ckFonte.Checked == true) _mult = _mult - 10;

            lblMitigador.Text = "-" + _mult.ToString() + "%";
            
        }
        private void lblPernas_TextChanged(object sender, EventArgs e)
        {
            decimal soma = 0;
            foreach (Control c in this.Controls)
            {
                if (c.Name.Contains("lbl") && c.Name != "lblCusto" && c.Name != "lblMitigador")
                {
                    soma = soma + Convert.ToDecimal(c.Text);
                }
            }

            // Mitigadores (exceto o do NT5+, da Visão
            decimal mult = Convert.ToDecimal(lblMitigador.Text.Split('-', '%')[1]);

            if (mult > 0)
            {
                soma = soma - soma * (mult / 100);
            }

            lblCusto.Text = Math.Round(soma).ToString();
        }
    }
}

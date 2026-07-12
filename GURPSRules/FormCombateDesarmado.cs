using System;
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormCombateDesarmado : Form
    {
        System.Drawing.Point posicao = new System.Drawing.Point(12, 277);
        public FormCombateDesarmado()
        {
            InitializeComponent();
            cbxDesarmados.SelectedIndex = 0;
            cbxAgarrar.SelectedIndex = 0;
            cbxAgarrado.SelectedIndex = 0;
        }

        private void cbxDesarmados_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnAgarrar.Visible = false;

            switch (cbxDesarmados.SelectedIndex)
            {
                case 0: // Golpear 
                    rtb.Text = "Veja a Tabela de Armas de Combate Corpo a Corpo (pág. 271) para obter o alcance, dano, etc., de socos, chutes, mordidas e outros ataques desarmados. Para opções adicionais, veja Exemplos de Técnicas de Combate (pág. 230) e Técnicas Especiais de Combate Desarmado (pág. 403). Veja também Machucando-se (pág. 379) para descobrir os efeitos de atacar um alvo blindado com as mãos nuas.";
                    Negritar("Armas de Combate Corpo a Corpo (pág. 271)", rtb);
                    Negritar("Exemplos de Técnicas de Combate (pág. 230)", rtb);
                    Negritar("Técnicas Especiais de Combate Desarmado (pág. 403)", rtb);
                    Negritar("Machucando-se (pág. 379)", rtb);
                    break;
                case 1: // Segurar
                    rtb.Text = "Para segurar um objeto que esteja com um oponente, é preciso uma mão desocupada (embora armas como chicotes possam ser usadas para segurar) e Atacar usando DX ou uma perícia de agarrar, com a penalidade normal para atingir a mão (-4).\n\nO oponente pode se defender normalmente.\n\nEm caso de sucesso, nos turnos seguintes, pode-se tentar tirá-lo do oponente com uma Disputa Normal de ST: se vencer, o atacante toma o objeto; se perder, ele o solta.";
                    Negritar("chicotes", rtb);
                    Negritar("Atacar usando DX ou uma perícia de agarrar", rtb);
                    Negritar("mão (-4)", rtb);
                    Negritar("Disputa Normal de ST", rtb);
                    break;
                case 2: // Agarrar
                    rtb.Text = "Para segurar o corpo do oponente é preciso pelo menos uma mão livre. No mapa de hexágonos, é preciso entrar no hexágono do oponente. Cada tentativa requer uma manobra Ataque, Ataque Total ou Avançar e Atacar e um teste contra a DX ou contra uma perícia de agarrar para atingir o alvo. Também é possível Avaliar ou Fintar de antemão para melhorar as chances de sucesso.\n\nO oponente pode se defender normalmente por Aparar, Bloquear ou Esquivar.\n\nA pessoa agarrada sofre uma penalidade de -4 na DX enquanto estiver agarrada, e não pode se mover até se desvencilhar ou ser solta. Exceção: Se agarrar um oponente com mais que o dobro de sua ST, o personagem não evita que ele se mova, ele é apenas carga adicional para ele!\n\nPode-se agarrar com um ou mais braços. Se estiver agarrando com mais de dois braços, cada braço além do segundo confere um bônus de +2 na jogada de ataque. Um braço que está sendo usado para agarrar não pode aparar desarmado até soltar sua vítima — uma ação livre em seu próprio turno.\nSe estiver agarrando um oponente com todos os braços, os únicos ataques que o personagem pode fazer são os listados em Ações Depois de Agarrar, a seguir.\n\nPosição: Para agarrar um oponente deitado de bruços, ajoelhado ou sentado, o personagem precisa se ajoelhar ou se deitar, a menos que tenha um Modificador de Tamanho duas ou mais categorias menor que o do alvo. Ele pode fazer isso como parte do componente \"passo\" de uma manobra Ataque.\n\nPonto de Impacto: As regras acima assumem que o personagem está agarrando o tronco do oponente. Se quiser agarrar outra parte do corpo, ele sofre metade da penalidade determinada em Ponto de Impacto. Em caso de sucesso, o oponente só sofre a penalidade de -4 na DX quando estiver usando a parte do corpo agarrada. É possível segurar o braço ou mão da arma (para desarmar o oponente), uma perna (para fazê-lo tropeçar) ou o pescoço (para estrangulá-lo). Ao agarrar um braço ou mão, não é possível tomar a arma para si, mas é possível forçar o oponente a largá-la ao vencer uma Disputa Normal de ST — um teste por turno, como explicado em Agarrar (acima).";
                    Negritar("No mapa de hexágonos, é preciso entrar no hexágono do oponente.", rtb);
                    Negritar("DX ou contra uma perícia de agarrar ", rtb);
                    Negritar("Aparar, Bloquear ou Esquivar", rtb);
                    Negritar("Avaliar ou Fintar", rtb);
                    Negritar("-4 na DX enquanto estiver agarrada", rtb);
                    Negritar("ele é apenas carga adicional para ele!", rtb);
                    Negritar("Ponto de Impacto: ", rtb);
                    Negritar("metade da penalidade determinada em Ponto de Impacto", rtb);
                    Negritar("mais de dois braços", rtb);
                    Negritar("Posição:", rtb);
                    Negritar("deitado de bruços, ajoelhado ou sentado", rtb);
                    Negritar("Modificador de Tamanho duas ou mais categorias menor", rtb);
                    Negritar("Disputa Normal de ST", rtb);
                    pnAgarrar.Location = posicao;
                    pnAgarrar.Visible = true;
                    break;
                case 3: // Encontrão
                    rtb.Text = "Encontrão requer uma manobra Ataque, Ataque Total ou Avançar e Atacar. Para atingir, o personagem faz um teste contra DX, Briga ou Sumô com -4 para atingir o alvo (o limite de NH efetivo de 9 comum à Avançar e Atacar não se aplica a encontrões).\n\nO oponente pode bloquear, esquivar ou aparar (embora o corpo seja considerado uma arma pesada; v. Aparando Armas Pesadas, pág. 376). Se o oponente se esquivar, o personagem se move pelo menos mais dois metros além dele, se tiver movimento suficiente. Se isso fizer com que ele atinja outra pessoa, veja Atingindo o Alvo Errado, pág. 389. Se o alvo for atingido, os dois causam ao outro um número de dados de dano por contusão igual a (PV x velocidade)/100. Aqui, “Velocidade” normalmente é apenas o número de metros que o personagem percorreu no turno — mas, em uma colisão frontal, adicione a distância que o oponente percorreu em direção ao personagem em seu último turno (ou seja, use a velocidade relativa). Se o dano for menor que 1d, considere as frações até 0,25 como 1d-3, frações até 0,5 como 1d-2 e qualquer fração maior como 1d-1. Caso contrário, arredonde apenas as frações de 0,5 ou mais para cima para obter 1d de dano completo. É permitido usar Ataque Total (Forte) para aumentar esse dano! Se o dano causado pelo personagem for maior ou igual ao dano causado pelo oponente, ele deve fazer um teste de DX ou cair. O oponente cai automaticamente se sofrer o dobro ou mais de dano. Contudo, se ele causar o dobro de dano ao personagem, é este quem vai ao chão! Se o oponente se esquivou e o personagem passou por ele e atingiu um obstáculo sólido, o personagem causa dano a si mesmo (e ao obstáculo, se for relevante).";
                    Negritar("DX, Briga ou Sumô com -4 para atingir o alvo", rtb);
                    Negritar("não se aplica a encontrões", rtb);
                    Negritar("Aparando Armas Pesadas, pág. 376", rtb);
                    Negritar("pelo menos mais dois metros além dele", rtb);
                    Negritar("Alvo Errado, pág. 389", rtb);
                    Negritar("(PV x velocidade)/100", rtb);
                    Negritar("Se o dano causado pelo personagem for maior ou igual ao dano causado pelo oponente, ele deve fazer um teste de DX ou cair. O oponente cai automaticamente se sofrer o dobro ou mais de dano. Contudo, se ele causar o dobro de dano ao personagem, é este quem vai ao chão!", rtb);
                    break;
                case 4: // Encontrão com Veiculo ou Montaria
                    rtb.Text = "Também é possível dar um encontrão usando um veículo ou montaria. Nesse caso, faça o teste usando o NH do personagem com a perícia de operação do veículo ou Cavalgar. Calcule o dano com base nos PV do veículo ou da montaria. Para regras adicionais e situações especiais, veja Colisões e Quedas (pág. 430).";
                    Negritar("NH do personagem com a perícia de operação do veículo ou Cavalgar", rtb);
                    Negritar("PV do veículo ou da montaria", rtb);
                    Negritar("Colisões e Quedas (pág. 430)", rtb);
                    break;
                case 5: // Voadora
                    rtb.Text = "Como o encontrão, mas o personagem precisa ter pelo menos duas pernas e um braço livre — a maior parte dos animais e veículos não é capaz disso! Uma voadora confere um bônus de +4 para atingir o alvo e um metro adicional de alcance; além disso, o personagem pode escolher usar seu NH em Salto para atingir. Entretanto, independente de ter fracassado ou atingido o alvo, o personagem sempre termina o movimento deitado (no mesmo hexágono que o oponente, caso esteja usando um mapa de combate).";
                    Negritar("duas pernas e um braço livre", rtb);
                    Negritar("bônus de +4", rtb);
                    Negritar("um metro adicional de alcance", rtb);
                    Negritar("NH em Salto", rtb);
                    Negritar("o personagem sempre termina o movimento deitado", rtb);
                    break;
                case 6: // Acometida
                    rtb.Text = "Funciona como a voadora, mas o personagem precisa ter quatro ou mais pernas. Depois do ataque, ele faz um teste de DX, Acrobacia ou Salto. Em caso de sucesso, o personagem termina o movimento em pé! Muitos animais atacam desta forma, especialmente os felinos: eles derrubam seus oponentes e depois atacam com as garras ou mordem. Se uma montaria tentar isso, o cavaleiro deve fazer um teste de Cavalgar-4 ou cair!";
                    Negritar("quatro ou mais pernas", rtb);
                    Negritar("DX, Acrobacia ou Salto", rtb);
                    Negritar("o personagem termina o movimento em pé", rtb);
                    Negritar("Cavalgar-4 ou cair", rtb);
                    break;
                case 7: // Arremetida com Escudo
                    rtb.Text = "Se estiver agarrado, um personagem não pode se afastar até conseguir se desvencilhar, vencendo uma Disputa Rápida de ST.\n\n* O oponente recebe um bônus de +5 se estiver agarrando com as duas mãos.\n\n* Se o personagem estiver imobilizado, o oponente recebe um bônus de +10 se estiver usando duas mãos ou +5 se estiver usando apenas uma e o personagem só pode tentar se desvencilhar uma vez a cada 10 segundos.\n\n* Se qualquer um dos dois combatentes possuir três ou mais braços, cada braço além do segundo confere um bônus de +2.\n\n* Se o oponente ficar atordoado, ele sofre uma penalidade de -4; se ficar inconsciente, o personagem se liberta automaticamente!\n\n* Se conseguir se desvencilhar, o personagem pode imediatamente se mover um metro em qualquer direção.";
                    Negritar("NH em Escudo", rtb);
                    Negritar("Bônus de Defesa (BD)", rtb);
                    Negritar("se o oponente causar o dobro ou mais de dano", rtb);
                    break;
                case 8: // Empurrão
                    rtb.Text = "O personagem pode empurrar um oponente com um ou dois braços, fazendo um teste contra a DX ou Sumô para atingir. O oponente pode bloquear, esquivar ou aparar. Se for atingido, o alvo sofre dano por GdP/Cont, com -1 por dado se o personagem só usou uma mão — e dobre o resultado. Esse ataque resulta em projeção (v. Projeção, pág. 378), nunca em lesões físicas.";
                    Negritar("DX ou a perícia Sumô", rtb);
                    Negritar("GdP/Cont", rtb);
                    Negritar("uma mão, aplique -1 por dado ao dano", rtb);
                    Negritar("Regra de Projeção", rtb);
                    Negritar("Para cada múltiplo completo da ST do alvo -2, ele é projetado um metro para trás.", rtb);
                    Negritar("Um alvo projetado deve fazer um teste contra o maior valor entre sua DX, Acrobacia ou Judô para permanecer em pé.", rtb);
                    Negritar("considere que ele colidiu com esse obstáculo a uma velocidade igual ao número de metros percorridos pela projeção.", rtb);
                    break;
            }
            rtbAgarrar.Select(0, 0);
            rtbAgarrar.ScrollToCaret();
        }
        private void Negritar(string termo, System.Windows.Forms.RichTextBox rtb)
        {
            int pos = rtb.Text.IndexOf(termo);

            if (pos >= 0)
            {
                rtb.SelectionStart = pos;
                rtb.SelectionLength = termo.Length;
                rtb.SelectionFont = new System.Drawing.Font(rtb.Font, FontStyle.Bold);
            }
        }

        private void cbxAgarrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbxAgarrar.SelectedIndex)
            {
                case 0: // Derrubar 
                    rtbAgarrar.Text = "Só é possível usar Derrubar se o oponente estiver em pé. Trata-se de uma Disputa Rápida, sendo que cada competidor usa o maior valor entre ST, DX ou o NH em uma perícia de Agarrar. Se o atacante não estiver em pé, ele sofre a penalidade normal de acordo com sua posição. Se ele vencer, a vítima cai ao lado dele (em um mapa hexagonal, ela ocupa o hexágono onde estava, mais um hexágono adjacente à escolha do personagem). Se ela o estava agarrando, o personagem se desvencilha. Se ele perder, sofre os mesmos efeitos! Num empate, nada acontece.";
                    Negritar("Derrubar", rtbAgarrar);
                    Negritar("Disputa Rápida", rtbAgarrar);
                    Negritar("o maior valor entre ST, DX ou o NH em uma perícia de Agarrar", rtbAgarrar);
                    break;
                case 1: // Imobilizar
                    rtbAgarrar.Text = "Só é possível imobilizar um oponente que estiver no chão, e somente se estiver agarrando o tronco dele. Trata-se de uma Disputa Normal de ST. O lutador maior recebe um bônus de +3 para cada categoria pela qual seu Modificador de Tamanho excede a do oponente. O lutador com a maior quantidade de mãos livres também recebe um bônus de +3. Se o personagem vencer, o oponente fica imobilizado e indefeso. O personagem precisa permanecer no local para segurar sua vítima, mas pode livrar uma de suas mãos para fazer outras ações. Se ele perder ou empatar, nada acontece.\r\n";
                    Negritar("Disputa Normal de ST", rtbAgarrar);
                    Negritar("+3 para cada categoria pela qual seu Modificador de Tamanho excede a do oponente", rtbAgarrar);
                    Negritar("pode livrar uma de suas mãos para fazer outras ações", rtbAgarrar);
                    break;
                case 2: // Asfixiar ou Estrangular
                    rtbAgarrar.Text = "O personagem precisa ter agarrado o oponente pelo pescoço. Ele normalmente precisa das mãos livres e não pode fazer mais nada com elas (como Aparar) enquanto estiver segurando a vítima. Trata-se de uma Disputa Rápida: a ST do personagem contra o maior valor entre a ST e HT do oponente. Existe uma penalidade de -5 ao se utilizar apenas de uma mão, e existe um bônus de +2 para cada mão além da segunda.\n\nSe o Modificador de Tamanho do personagem exceder o do oponente, ele pode agarrar e espremer o tronco da vítima em vez do pescoço, mas sofre uma penalidade de -5 (a menos que esteja usando Ataque Constritivo). Se o personagem vencer, causa dano por contusão ao oponente igual à sua margem de vitória.\n\nA RD protege normalmente contra esse dano. Multiplique o dano ao pescoço por 1,5. Se qualquer dano — mesmo de trauma por impacto (pág. 379) — penetrar a RD da vítima, ela começa a sufocar! No próximo turno dela e cada turno depois disso, até escapar, ela perde 1 PF; v. Sufocamento (pág. 437).";
                    Negritar("pescoço", rtbAgarrar);
                    Negritar("Disputa Rápida: a ST do personagem contra o maior valor entre a ST e HT do oponente", rtbAgarrar);
                    Negritar("-5", rtbAgarrar);
                    Negritar("uma mão", rtbAgarrar);
                    Negritar("+2 para cada mão além da segunda", rtbAgarrar);
                    Negritar("dano por contusão ao oponente igual à sua margem de vitória", rtbAgarrar);
                    break;
                case 3: // Aplicar Mata-Leão
                    rtbAgarrar.Text = "Consiste em aplicar uma chave usando o antebraço ao redor do pescoço do alvo e aplicando pressão à traqueia ‒ quanto mais a vítima se esforça para sair, mais apertada fica a chave.\n\nPara aplicar um mata-leão, o atacante precisa agarrar sua vítima por trás usando as duas mãos, usando Judô-2 ou Luta Greco-Romana-3. Uma vítima ciente do ataque pode tentar qualquer defesa ativa, com as penalidades normais por ter sido atacada por trás:\n\n* Não pode Aparar, a menos que possua alguma vantagem como Visão Periférica, Visão 360°, etc.\\n* Não pode Bloquear com um escudo voltado para a frente.\\n* Só pode esquivar, e apenas se souber que o ataque está vindo.\\n\r\n";
                    Negritar("Judô-2 ou Luta Greco-Romana-3", rtbAgarrar);
                    Negritar("qualquer defesa ativa", rtbAgarrar);
                    Negritar("Não pode Aparar", rtbAgarrar);
                    Negritar("Não pode Bloquear com um escudo voltado para a frente", rtbAgarrar);
                    Negritar("Só pode esquivar", rtbAgarrar);
                    break;
                case 4: // Aplicar Chave de Braço
                    rtbAgarrar.Text = "Esta técnica consiste em prender e torcer o braço de um oponente, forçando suas articulações até submetê-lo à dor ou incapacitar o membro, usando as perícias Judô ou Luta Greco-Romana.\n\nUma vez agarrado o membro, o atacante pode tentar aplicar a chave, atacando usando Judô ou Luta Greco-Romana. O alvo pode tentar qualquer defesa ativa permitida pelas circunstâncias. Se a defesa falhar, a chave é estabelecida.\n\nEnquanto a chave estiver mantida, o atacante pode, em cada turno, optar por causar dano ao membro preso. Isso exige uma Disputa Rápida entre o maior valor de ST ou da perícia utilizada pelo atacante e o maior valor de ST ou HT da vítima. Se o atacante vencer, ele causa dano por contusão igual à sua margem de vitória, diretamente no membro preso.\n\nArmaduras flexíveis não oferecem proteção contra uma chave de braço. Armaduras rígidas que cubram adequadamente a articulação afetada fornecem sua RD normalmente. A RD natural protege apenas se representar uma estrutura física resistente capaz de reforçar a articulação.\n\nCaso o membro sofra dano suficiente para ser incapacitado, a vítima deixa cair qualquer objeto que esteja segurando com aquela mão e não pode mais utilizar o braço normalmente até sua recuperação. Uma vez incapacitado o membro, a chave ainda pode ser mantida para controlar o oponente, mas não pode causar dano adicional ao mesmo braço.\n\nA vítima pode tentar escapar da chave em seu turno utilizando as regras normais para se desvencilhar de um agarrão. Enquanto mantiver a chave, o atacante continua controlando o membro afetado e pode impedir diversas ações da vítima, conforme as regras de combate corporal.\n\nPS: Outra forma de aplicar uma chave é um aparo bem-sucedido usando Judô ou Luta Greco-Romana contra um ataque corpo a corpo.";
                    Negritar("Judô ou Luta Greco-Romana", rtbAgarrar);
                    Negritar("Isso pode ser feito por meio de uma tentativa normal de agarrar ou após um aparo bem-sucedido com Judô ou Luta Greco-Romana contra um ataque corpo a corpo", rtbAgarrar);
                    Negritar("qualquer defesa ativa", rtbAgarrar);
                    Negritar("Se a defesa falhar, a chave é estabelecida.", rtbAgarrar);
                    Negritar("Disputa Rápida entre o maior valor de ST ou da perícia utilizada pelo atacante e o maior valor de ST ou HT da vítima", rtbAgarrar);
                    Negritar("dano por contusão igual à sua margem de vitória, diretamente no membro preso", rtbAgarrar);
                    Negritar("Uma vez incapacitado o membro, a chave ainda pode ser mantida para controlar o oponente, mas não pode causar dano adicional ao mesmo braço", rtbAgarrar);
                    break;
                case 5: // Aplicar Torção de Pescoço ou Membro
                    rtbAgarrar.Text = "Consiste em torcer a cabeça para quebrar o pescoço ou torcer um membro para deslocá-lo ou quebrá-lo.\n\nA vítima pode tentar se desvencilhar em seu turno. Se fracassar, no próximo turno do atacante os combatentes iniciam uma Disputa Rápida: usando a ST-4 do atacante contra o maior valor entre a ST ou HT da vítima. Se o atacante vencer, ele causa dano por GeB/Cont no pescoço ou no membro.\n\nO dano no pescoço sofre o modificador de ferimento normal de x1,5.\n\nA RD natural da vítima (a não ser que tenha a limitação Pele Resistente) e a RD de qualquer armadura rígida o protegem normalmente. Armaduras flexíveis não têm efeito nenhum!";
                    Negritar("Disputa Rápida: usando a ST-4 do atacante contra o maior valor entre a ST ou HT da vítima", rtbAgarrar);
                    Negritar("dano por GeB/Cont", rtbAgarrar);
                    Negritar("modificador de ferimento normal de x1,5", rtbAgarrar);
                    break;
                case 6: // Morder
                    rtbAgarrar.Text = "GdP/Cont";
                    break;
                case 7: // Usar Golpeador C ou C,1
                    rtbAgarrar.Text = "O dano do Golpeador";
                    break;
                case 8: // Realizar uma Ação Livre
                    rtbAgarrar.Text = "* Soltar: O personagem pode soltar o oponente se o estiver agarrando ou imobilizando.\n* Jogar fora uma arma preparada: O personagem consegue fazer isso automaticamente e sem gastar tempo. Ele pode fazer isso para se livrar de uma arma inútil ou para privar o oponente da chance de apanhar uma arma útil (como um cassetete).\n* Arrastar ou carregar uma vítima: Se tiver imobilizado o oponente, o personagem pode se mover ou dar um passo normalmente, arrastando ou carregando-o; veja Levantar e Mover Objetos (pág. 354) para saber quanto o personagem é capaz de levantar ou arrastar — nesse caso, o oponente conta como carga, reduzindo seu Deslocamento. Se o oponente não estiver imobilizado, afastar-se dele significa que ele automaticamente está solto, a menos que o personagem tenha pelo menos o dobro da ST dele. Um personagem forte assim, pode puxar ou carregar o oponente consigo!";
                    Negritar("* Soltar:", rtbAgarrar);
                    Negritar("* Jogar fora uma arma preparada:", rtbAgarrar);
                    Negritar("* Arrastar ou carregar uma vítima:", rtbAgarrar);
                    Negritar("Levantar e Mover Objetos (pág. 354)", rtbAgarrar);
                    Negritar("a menos que o personagem tenha pelo menos o dobro da ST dele", rtbAgarrar);
                    break;
            }
            rtbAgarrar.Select(0, 0);
            rtbAgarrar.ScrollToCaret();
        }

        private void cbxAgarrado_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbxAgarrado.SelectedIndex)
            {
                case 0: // Ataque ou Ataque Total
                    rtbAgarrado.Text = "As duas manobras são permitidas, com algumas limitações. O personagem não pode usar nenhum membro que foi agarrado — nem morder, se seu pescoço ou cabeça estiverem agarrados. Ele está limitado a ataques desarmados (golpear ou agarrar) ou ataques com armas de alcance C. É possível apunhalar com uma adaga, mas não golpear com uma espada!\r\n";
                    Negritar("não pode usar nenhum membro que foi agarrado", rtbAgarrado);
                    Negritar("ataques desarmados (golpear ou agarrar) ou ataques com armas de alcance C", rtbAgarrado);
                    break;
                case 1: // Preparar
                    rtbAgarrado.Text = "O personagem pode Preparar um objeto se tiver uma mão livre, mas precisa fazer um teste de DX. Em caso de fracasso, ele deixa o objeto cair. As manobras Preparar para ativar ou desativar vantagens tem sucesso automático.";
                    Negritar("teste de DX", rtbAgarrado);
                    Negritar("ele deixa o objeto cair", rtbAgarrado);
                    Negritar("As manobras Preparar para ativar ou desativar vantagens tem sucesso automático", rtbAgarrado);
                    break;
                case 2: // Desvencilhar-se
                    rtbAgarrado.Text = "Se estiver agarrado, um personagem não pode se afastar até conseguir se desvencilhar, vencendo uma Disputa Rápida de ST.\n\n* O oponente recebe um bônus de +5 se estiver agarrando com as duas mãos.\n\n* Se o personagem estiver imobilizado, o oponente recebe um bônus de +10 se estiver usando duas mãos ou +5 se estiver usando apenas uma e o personagem só pode tentar se desvencilhar uma vez a cada 10 segundos.\n\n* Se qualquer um dos dois combatentes possuir três ou mais braços, cada braço além do segundo confere um bônus de +2.\n\n* Se o oponente ficar atordoado, ele sofre uma penalidade de -4; se ficar inconsciente, o personagem se liberta automaticamente!\n\n* Se conseguir se desvencilhar, o personagem pode imediatamente se mover um metro em qualquer direção.";
                    Negritar("Disputa Rápida de ST", rtbAgarrado);
                    Negritar("+5 se estiver agarrando com as duas mãos", rtbAgarrado);
                    Negritar("o oponente recebe um bônus de +10 se estiver usando duas mãos ou +5 se estiver usando apenas uma", rtbAgarrado);
                    Negritar("atordoado, ele sofre uma penalidade de -4", rtbAgarrado);
                    Negritar("um metro ", rtbAgarrado);
                    break;
            }
        }

        private void cbxEncontrao_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}


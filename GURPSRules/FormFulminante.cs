using System;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormFulminante : Form
    {
        public FormFulminante()
        {
            InitializeComponent();
            cb_SelectedIndexChanged(null, null);
        }

        private void cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            int resultado = Convert.ToInt16(nudRolagem.Value);
            switch (resultado)
            {
                case 3:
                    lblGFulminante.Text = "O golpe causa o triplo do dano.";
                    lblGFulmCabeca.Text = "O golpe causa o máximo do dano normal e ignora a RD do alvo.";
                    lblFalha.Text = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano por\ncontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,\nmísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joga\nnovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    lblFalhaDesarmado.Text = "O combatente se nocauteia! Os detalhes ficam a critério do Mestre – talvez ele tenha tropeçado e caído de cabeça, ou deu com a\ncara no escudo ou no punho do oponente. Ele deve fazer um teste contra a HT a cada 30 minutos para se recuperar.";
                    lblFalhaMagia.Text = "A mágica fracassa completamente; o operador sofre 1d ponto de dano.";
                    break;
                case 4:
                    lblGFulminante.Text = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    lblGFulmCabeca.Text = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura. Se\nqualquer dano penetrar a RD, trate como ferimento grave, independente do dano causado. ";
                    lblFalha.Text = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano por\ncontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,\nmísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joga\nnovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    lblFalhaDesarmado.Text = "Se o combatente estiver atacando ou aparando com um membro, este fica estirado: ele sofre 1 ponto de dano e o membro fica incapacitado.\nEle não pode usá-lo para atacar ou defender durante 30 minutos. Se estiver dando uma mordida, cabeçada, etc; ele distende um\nmúsculo e sofre dor moderada (v. Condições Irritantes, pág. 428) pelos próximos (20 - HT) minutos, mínimo de um minuto.";
                    lblFalhaMagia.Text = "O feitiço se volta contra o feiticeiro (se for perigoso) ou contra um inimigo próximo qualquer (se for benéfica).";
                    break;
                case 5:
                    lblGFulminante.Text = "O golpe causa o dobro do dano.";
                    lblGFulmCabeca.Text = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura. Se\nqualquer dano penetrar a RD, trate como ferimento grave, independente do dano causado. ";
                    lblFalha.Text = "O combatente atinge a si mesmo no braço ou perna (50% de chance para cada). Exceção: se estiver realizando um ataque por perfuração ou\nperfurante com uma arma de combate corpo a corpo ou qualquer tipo de arma de combate à distância, jogue novamente. Se obtiver um\nresultado “atinge a si mesmo”  pela segunda vez, aí então assuma este resultado – metade ou todo o dano, conforme o caso (v. 6).\nNo caso de um resultado diferente de “atinge a si mesmo”, use o outro resultado.";
                    lblFalhaDesarmado.Text = "O combatente atinge um objeto sólido (parede, chão, etc.) em vez de atingir o oponente ou aparar o ataque. Ele sofre dano por contusão\nigual ao seu dano de GDP na parte do corpo que estava sendo usada; a RD protege normalmente. Exceção: se estiver atacando um\noponente armado com uma arma preparada que causa dano por perfuração, o combatente cai sobre a arma! Ele sofre o dano da arma, mas\ncom base em sua própria ST em vez da ST da pessoa portando a arma.";
                    lblFalhaMagia.Text = "A mágica tem efeito sobre um dos companheiros do operador (se for perigosa) ou sobre um inimigo próximo qualquer (se for benéfica).";
                    break;
                case 6:
                    lblGFulminante.Text = "O golpe causa o máximo do dano normal.";
                    lblGFulmCabeca.Text = "Se o ataque visava o rosto ou crânio, trate como se fosse contra o olho, mesmo que o ataque normalmente não pudesse atingir o olho!\nSe seria impossível atingir o olho (como num ataque por trás), trate como 4.";
                    lblFalha.Text = "Como 5, mas apenas metade do dano.";
                    lblFalhaDesarmado.Text = "Como 5, mas somente metade do dano. Exceção: se estiver atacando com armas naturais, como garras ou dentes, eles se quebram: -1 de\ndano nos próximos ataques até se curar (veja Duração de Lesões Incapacitantes, pág. 422, para informações sobre a recuperação).";
                    lblFalhaMagia.Text = "A mágica tem efeito sobre um dos companheiros do operador (se for perigosa) ou sobre um inimigo próximo qualquer (se for benéfica).";
                    break;
                case 7:
                    lblGFulminante.Text = "Trate qualquer dano que penetrar a RD como ferimento grave, independente do dano causado.";
                    lblGFulmCabeca.Text = "Se o ataque visava o rosto ou crânio, trate como se fosse contra o olho, mesmo que o ataque normalmente não pudesse atingir o olho!\nSe seria impossível atingir o olho (como num ataque por trás), trate como 4.";
                    lblFalha.Text = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas ativas\nsofrem penalidade de -2 até lá.";
                    lblFalhaDesarmado.Text = "O combatente dá um passo em falso. Se estiver atacando, ele avança um metro além do oponente e termina na direção oposta a ele;\no oponente agora está nas costas do combatente! Se estiver aparando, ele cai, veja 8.";
                    lblFalhaMagia.Text = "A mágica atinge alguém ou alguma coisa diferente do alvo original: um aliado, inimigo ou objeto. O Mestre deve decidir aleatoriamente ou\nescolher uma opção apropriada.";
                    break;
                case 8:
                    lblGFulminante.Text = "Se qualquer dano penetrar a RD, ele causa o dobro do choque normal (até uma penalidade máxima de -8). Se o ataque foi contra um\nmembro ou extremidade, a parte do corpo em questão fica incapacitada. Trata-se de um choque superficial: a parte incapacitada volta ao\nnormal em (16 - HT) segundos (mín. de 2 segundos), a não ser que o dano seja suficiente para incapacitar realmente a parte do corpo.";
                    lblGFulmCabeca.Text = "Dano normal na cabeça, mas a vítima fica desequilibrada: ela deve Fazer Nada no próximo turno (mas pode se defender normalmente).";
                    lblFalha.Text = "A arma gira na mão do combatente. Ele precisa executar uma manobra Preparar adicional antes de poder usá-la novamente.";
                    lblFalhaDesarmado.Text = "O combatente cai!";
                    lblFalhaMagia.Text = "A mágica fracassa completamente e o operador sofre 1 ponto de dano.";
                    break;
                case 9:
                    lblGFulminante.Text = "Apenas o dano normal.";
                    lblGFulmCabeca.Text = "Apenas o dano normal na cabeça.";
                    lblFalha.Text = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    lblFalhaDesarmado.Text = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas\nativas sofrem uma penalidade de -2 até lá.";
                    lblFalhaMagia.Text = "A mágica fracassa completamente e o operador fica atordoado (ele precisa de um sucesso em um teste de IQ para se recuperar).";
                    break;
                case 10:
                    lblGFulminante.Text = "Apenas o dano normal.";
                    lblGFulmCabeca.Text = "Apenas o dano normal na cabeça.";
                    lblFalha.Text = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    lblFalhaDesarmado.Text = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas\nativas sofrem uma penalidade de -2 até lá.";
                    lblFalhaMagia.Text = "A mágica não produz nada a não ser um ruído intenso, lampejo de luz colorida, cheiro desagradável etc.";
                    break;
                case 11:
                    lblGFulminante.Text = "Apenas o dano normal.";
                    lblGFulmCabeca.Text = "Apenas o dano normal na cabeça.";
                    lblFalha.Text = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    lblFalhaDesarmado.Text = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas\nativas sofrem uma penalidade de -2 até lá.";
                    lblFalhaMagia.Text = "A mágica não produz nada a não ser um ruído intenso, lampejo de luz colorida, cheiro desagradável etc.";
                    break;
                case 12:
                    lblGFulminante.Text = "Dano normal, mas a vítima deixa cair o que estiver segurando, independente do dano que penetrar a RD.";
                    lblGFulmCabeca.Text = "Dano normal na cabeça e, se qualquer dano penetrar a RD, um ataque por contusão deixa a vítima surda (veja Duração de Lesões\nIncapacitantes, pág. 422, para informações sobre a recuperação), ao passo que qualquer outro ataque causa cicatrizes profundas (a vítima\nperde um nível de Aparência Física, ou dois níveis no caso de um ataque por queimadura ou corrosão).";
                    lblFalha.Text = "A arma gira na mão do combatente. Ele precisa executar uma manobra Preparar adicional antes de poder usá-la novamente.";
                    lblFalhaDesarmado.Text = "O combatente tropeça. Ele precisa fazer um teste de DX para não cair – DX-4 se estiver chutando ou contra o dobro da penalidade\nnormal à DX no caso de técnicas que exigem um teste de DX para evitar um acidente até mesmo em fracassos comuns\n(ex., DX-8 para uma Voadora).";
                    lblFalhaMagia.Text = "A mágica produz um efeito tênue em relação ao desejado.";
                    break;
                case 13:
                    lblGFulminante.Text = "Se qualquer dano penetrar a RD, trate como se fosse um ferimento grave, independente do dano causado.";
                    lblGFulmCabeca.Text = "Dano normal na cabeça e, se qualquer dano penetrar a RD, um ataque por contusão deixa a vítima surda (veja Duração de Lesões\nIncapacitantes, pág. 422, para informações sobre a recuperação), ao passo que qualquer outro ataque causa cicatrizes profundas (a vítima\nperde um nível de Aparência Física, ou dois níveis no caso de um ataque por queimadura ou corrosão).";
                    lblFalha.Text = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas ativas\nsofrem penalidade de -2 até lá.";
                    lblFalhaDesarmado.Text = "O combatente baixa a guarda. Até seu próximo turno, suas defesas ativas sofrem uma penalidade de -2 e quaisquer bônus de Avaliar\nou penalidades de Fintar sobre ele contam em dobro! Isso fica bem óbvio para os oponentes próximos.";
                    lblFalhaMagia.Text = "A mágica produz o efeito inverso ao desejado.";
                    break;
                case 14:
                    lblGFulminante.Text = "Se qualquer dano penetrar a RD, trate como se fosse um ferimento grave, independente do dano causado.";
                    lblGFulmCabeca.Text = "Dano normal na cabeça, e a vítima deixa a arma cair (se ela estiver segurando duas armas, determine aleatoriamente qual caiu).";
                    lblFalha.Text = "Se o combatente estava desferindo um golpe em balanço com uma arma de combate corpo a corpo, a arma voa da mão dele 1d metros\n– 50% de chances para frente ou para trás. Qualquer pessoa no local atingida pela arma deve fazer um teste de DX ou sofre metade\ndo dano do ataque! Se o combatente estava desferindo um golpe de ponta ou qualquer tipo de ataque à distância, ou se estiver aparando,\nele simplesmente deixa a arma cair, como em 9.";
                    lblFalhaDesarmado.Text = "O combatente dá um passo em falso. Se estiver atacando, ele avança um metro além do oponente e termina na direção oposta a ele;\no oponente agora está nas costas do combatente! Se estiver aparando, ele cai, veja 8.";
                    lblFalhaMagia.Text = "A mágica parece ter funcionado, mas tudo não passa de uma ilusão. O Mestre deve se esforçar para convencer o mago e os companheiros\ndele que a magia funcionou de verdade.";
                    break;
                case 15:
                    lblGFulminante.Text = "O golpe causa o máximo do dano normal.";
                    lblGFulmCabeca.Text = "O golpe causa o máximo do dano normal.";
                    lblFalha.Text = "O combatente estira o ombro! Seu braço da arma fica “incapacitado”. Ele não precisa deixar a arma cair, mas não pode usá-la para atacar ou\ndefender durante 30 minutos.";
                    lblFalhaDesarmado.Text = "O combatente rompe um músculo. Ele sofre 1d-3 de dano no membro usado (ou a um dos membros usados, se ele estava usando dois), ou\nno pescoço se estava mordendo, dando uma cabeçada, etc. Ele perde o equilíbrio e sofre uma penalidade de -1 em todas as jogadas de\nataque e defesa durante o próximo turno. Ele também sofre uma penalidade de -3 em qualquer ação que envolva o membro em questão (ou\nem todas as ações se tiver ferido o pescoço!) até que o dano seja curado. Essa penalidade é reduzida para -1 se ele possuir Hipoalgia.";
                    lblFalhaMagia.Text = "A mágica produz o efeito inverso ao desejado e num alvo errado (decida aleatoriamente).";
                    break;
                case 16:
                    lblGFulminante.Text = "O golpe causa o dobro do dano.";
                    lblGFulmCabeca.Text = "O golpe causa o dobro do dano.";
                    lblFalha.Text = "O combatente cai! Se ele estava fazendo um ataque à distância, veja 7.";
                    lblFalhaDesarmado.Text = "O combatente atinge um objeto sólido (parede, chão, etc.) em vez de atingir o oponente ou aparar o ataque. Ele sofre dano por contusão\nigual ao seu dano de GDP na parte do corpo que estava sendo usada; a RD protege normalmente. Exceção: se estiver atacando um\noponente armado com uma arma preparada que causa dano por perfuração, o combatente cai sobre a arma! Ele sofre o dano da arma, mas\ncom base em sua própria ST em vez da ST da pessoa portando a arma.";
                    lblFalhaMagia.Text = "A mágica produz o efeito inverso ao desejado e num alvo errado (decida aleatoriamente).";
                    break;
                case 17:
                    lblGFulminante.Text = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    lblGFulmCabeca.Text = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    lblFalha.Text = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano por\ncontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,\nmísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joga\nnovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    lblFalhaDesarmado.Text = "O combatente estira um membro ou distende um músculo, como em 4. Exceção: um animal de IQ 3-5 fracassa tão desastrosamente que fica\nnervoso e perde a coragem. Ele se vira e foge no próximo turno, se possível. Se estiver encurralado em algum canto, ele assume uma\nposição de rendição (garganta descoberta, barriga exposta, etc.).";
                    lblFalhaMagia.Text = "A mágica fracassa completamente. O operador esquece temporariamente a magia. Ele deve fazer um teste de IQ por semana até se lembrar.";
                    break;
                case 18:
                    lblGFulminante.Text = "O golpe causa o triplo do dano.";
                    lblGFulmCabeca.Text = "O golpe causa o triplo do dano.";
                    lblFalha.Text = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano por\ncontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,\nmísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joga\nnovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    lblFalhaDesarmado.Text = "O combatente se nocauteia! Os detalhes ficam a critério do Mestre – talvez ele tenha tropeçado e caído de cabeça, ou deu com a\ncara no escudo ou no punho do oponente. Ele deve fazer um teste contra a HT a cada 30 minutos para se recuperar.";
                    lblFalhaMagia.Text = "A mágica fracassa completamente e um demônio ou outra entidade maligna típica do cenário aparece e ataca o operador – a menos que,\nna opinião do Mestre, a mágica e o operador tivessem a melhor e a mais pura das intenções.";
                    break;
            }

        }
    }
}

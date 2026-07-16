using System;
using System.Windows.Forms;
using System.Drawing;

namespace GURPSRules
{
    public partial class FormFulminante : Form
    {
        public FormFulminante()
        {
            InitializeComponent();
        }

        private void AtualizardgvResultados()
        {
            string golpeFulminante = string.Empty;
            string golpeFulminanteCabeca = string.Empty;
            string falhaCritica = string.Empty;
            string falhaCriticaDesarmado = string.Empty;
            string falhaCriticaMagia = string.Empty;
            string golpePescoco = string.Empty;
            string golpeCranio = string.Empty;
            string golpeVeiaArteria = string.Empty;
            string golpeOrgaosVitais = string.Empty;
            string decisivoMagiaClassica = string.Empty;
            string decisivoMagiaSintatica = string.Empty;

            dgvResultados.Rows.Clear();

            int resultado = Convert.ToInt32(nudResultado.Value);
            switch (resultado)
            {
                case 3:
                    golpeFulminante = "O golpe causa o triplo do dano.";
                    golpeFulminanteCabeca = "O golpe causa o máximo do dano normal e ignora a RD do alvo.";
                    falhaCritica = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano por contusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,mísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joganovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    falhaCriticaDesarmado = "O combatente se nocauteia! Os detalhes ficam a critério do Mestre – talvez ele tenha tropeçado e caído de cabeça, ou deu com a cara no escudo ou no punho do oponente. Ele deve fazer um teste contra a HT a cada 30 minutos para se recuperar.";
                    falhaCriticaMagia = "A mágica fracassa completamente; o operador sofre 1d ponto de dano.";
                    golpePescoco = "Problemas respiratórios ou circulatórios, dando -1 HT. Falha crítica no teste de recuperação significa morte tardia por aneurisma. Tratar como Doente Terminal (até dois anos); consulte pág. B135.";
                    golpeCranio = "Danos neurológicos generalizados, causando Epilepsia (pág. B138).";
                    golpeVeiaArteria = "Dano circulatório, causando -1 HT. Falha crítica no teste de recuperação significa morte lenta resultante de aneurisma. Tratar como Doente Terminal (até dois anos); consulte a pág. B135.";
                    golpeOrgaosVitais = "Órgão(s) vital(is) severamente enfraquecido(s), dando -1 no HT. Falha crítica no teste de recuperação significa eventual morte devido à falência de órgãos. Tratar como Doente Terminal (até dois anos); consulte pág. B135.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 4:
                    golpeFulminante = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    golpeFulminanteCabeca = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura. Sequalquer dano penetrar a RD, trate como ferimento grave, independente do dano causado. ";
                    falhaCritica = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano porcontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,mísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joganovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    falhaCriticaDesarmado = "Se o combatente estiver atacando ou aparando com um membro, este fica estirado: ele sofre 1 ponto de dano e o membro fica incapacitado.Ele não pode usá-lo para atacar ou defender durante 30 minutos. Se estiver dando uma mordida, cabeçada, etc; ele distende ummúsculo e sofre dor moderada (v. Condições Irritantes, pág. 428) pelos próximos (20 - HT) minutos, mínimo de um minuto.";
                    falhaCriticaMagia = "O feitiço se volta contra o feiticeiro (se for perigoso) ou contra um inimigo próximo qualquer (se for benéfica).";
                    golpePescoco = "AVC resultando em dano cerebral. Role na Tabela de Ferimentos no Crânio para obter os efeitos.";
                    golpeCranio = "Comprometimento cognitivo geral, causando -1 no IQ.";
                    golpeVeiaArteria = "Para uma artéria no braço ou perna, a falta de fluxo sanguíneo paralisa o membro; trate isso como um membro incapacitado. Para uma veia/artéria no pescoço, role na Tabela de Ferimentos do Pescoço.";
                    golpeOrgaosVitais = "Dores pontiagudas no peito ou abdômen que contam como Dor Crônica (pág. B135). O Mestre avalia efeitos que valem aproximadamente -1 ponto por PV perdido. Por exemplo, 21 PV de lesão pode causar Dor Crônica (Excruciante; 4 horas; 9 ou menos) [-22].";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 5:
                    golpeFulminante = "O golpe causa o dobro do dano.";
                    golpeFulminanteCabeca = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura. Sequalquer dano penetrar a RD, trate como ferimento grave, independente do dano causado. ";
                    falhaCritica = "O combatente atinge a si mesmo no braço ou perna (50% de chance para cada). Exceção: se estiver realizando um ataque por perfuração ouperfurante com uma arma de combate corpo a corpo ou qualquer tipo de arma de combate à distância, jogue novamente. Se obtiver umresultado “atinge a si mesmo”  pela segunda vez, aí então assuma este resultado – metade ou todo o dano, conforme o caso (v. 6).No caso de um resultado diferente de “atinge a si mesmo”, use o outro resultado.";
                    falhaCriticaDesarmado = "O combatente atinge um objeto sólido (parede, chão, etc.) em vez de atingir o oponente ou aparar o ataque. Ele sofre dano por contusãoigual ao seu dano de GDP na parte do corpo que estava sendo usada; a RD protege normalmente. Exceção: se estiver atacando umoponente armado com uma arma preparada que causa dano por perfuração, o combatente cai sobre a arma! Ele sofre o dano da arma, mascom base em sua própria ST em vez da ST da pessoa portando a arma.";
                    falhaCriticaMagia = "A mágica tem efeito sobre um dos companheiros do operador (se for perigosa) ou sobre um inimigo próximo qualquer (se for benéfica).";
                    golpePescoco = "AVC resultando em dano cerebral. Role na Tabela de Ferimentos no Crânio para obter os efeitos.";
                    golpeCranio = "Danos no córtex pré-frontal, causando Pouca Empatia (pág. B153).";
                    golpeVeiaArteria = "Para uma artéria no braço ou perna, a falta de fluxo sanguíneo paralisa o membro; trate isso como um membro incapacitado. Para uma veia/artéria no pescoço, role na Tabela de Ferimentos do Pescoço.";
                    golpeOrgaosVitais = "Danos nos rins, fígado, pâncreas ou outros órgãos, resultando em Dieta Restrita (pág. B134). A dieta especial equivale a um item “muito comum”.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 6:
                    golpeFulminante = "O golpe causa o máximo do dano normal.";
                    golpeFulminanteCabeca = "Se o ataque visava o rosto ou crânio, trate como se fosse contra o olho, mesmo que o ataque normalmente não pudesse atingir o olho!Se seria impossível atingir o olho (como num ataque por trás), trate como 4.";
                    falhaCritica = "Como 5, mas apenas metade do dano.";
                    falhaCriticaDesarmado = "Como 5, mas somente metade do dano. Exceção: se estiver atacando com armas naturais, como garras ou dentes, eles se quebram: -1 dedano nos próximos ataques até se curar (veja Duração de Lesões Incapacitantes, pág. 422, para informações sobre a recuperação).";
                    falhaCriticaMagia = "A mágica tem efeito sobre um dos companheiros do operador (se for perigosa) ou sobre um inimigo próximo qualquer (se for benéfica).";
                    golpePescoco = "Danos neurológicos graves, resultando em Entorpecido (pág. B137).";
                    golpeCranio = "Danos nos lobos temporais, causando Amnésia Parcial (pág. B122) – ou Amnésia Total, se ferido com -PV ou pior.";
                    golpeVeiaArteria = "Dano circulatório, causando um nível de Fácil de Matar (pág. B139) mais um nível adicional se ferido com -PV, dois níveis adicionais com -2xPV, e assim por diante.";
                    golpeOrgaosVitais = "Choque para o sistema imunológico, dando um nível de Suscetível a Doença (pág. B158) mais um nível adicional se ferido com -PV, dois níveis adicionais com -2xPV, e assim por diante.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 7:
                    golpeFulminante = "Trate qualquer dano que penetrar a RD como ferimento grave, independente do dano causado.";
                    golpeFulminanteCabeca = "Se o ataque visava o rosto ou crânio, trate como se fosse contra o olho, mesmo que o ataque normalmente não pudesse atingir o olho!Se seria impossível atingir o olho (como num ataque por trás), trate como 4.";
                    falhaCritica = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas ativassofrem penalidade de -2 até lá.";
                    falhaCriticaDesarmado = "O combatente dá um passo em falso. Se estiver atacando, ele avança um metro além do oponente e termina na direção oposta a ele;o oponente agora está nas costas do combatente! Se estiver aparando, ele cai, veja 8.";
                    falhaCriticaMagia = "A mágica atinge alguém ou alguma coisa diferente do alvo original: um aliado, inimigo ou objeto. O Mestre deve decidir aleatoriamente ouescolher uma opção apropriada.";
                    golpePescoco = "Danos neurológicos graves, resultando em Entorpecido (pág. B137).";
                    golpeCranio = "Danos no lobo parietal, causando Dislexia (pág. B134).";
                    golpeVeiaArteria = "Dano circulatório, causando um nível de Fácil de Matar (pág. B139) mais um nível adicional se ferido com -PV, dois níveis adicionais com -2xPV, e assim por diante.";
                    golpeOrgaosVitais = "Saúde cardiovascular reduzida, dando -1 PF mais -1 PF adicional se ferido com -PV, -2 PF com -2xPV, e assim por diante.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 8:
                    golpeFulminante = "Se qualquer dano penetrar a RD, ele causa o dobro do choque normal (até uma penalidade máxima de -8). Se o ataque foi contra ummembro ou extremidade, a parte do corpo em questão fica incapacitada. Trata-se de um choque superficial: a parte incapacitada volta aonormal em (16 - HT) segundos (mín. de 2 segundos), a não ser que o dano seja suficiente para incapacitar realmente a parte do corpo.";
                    golpeFulminanteCabeca = "Dano normal na cabeça, mas a vítima fica desequilibrada: ela deve Fazer Nada no próximo turno (mas pode se defender normalmente).";
                    falhaCritica = "A arma gira na mão do combatente. Ele precisa executar uma manobra Preparar adicional antes de poder usá-la novamente.";
                    falhaCriticaDesarmado = "O combatente cai!";
                    falhaCriticaMagia = "A mágica fracassa completamente e o operador sofre 1 ponto de dano.";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Danos ao cerebelo, causando fala arrastada. Trate isso como Gagueira (pág. B143).";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Coração enfraquecido, dando um nível de Fácil de Matar (pág. B139) mais um nível adicional se ferido com -PV, dois níveis extras com -2xPV, e assim por diante.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 9:
                    golpeFulminante = "Apenas o dano normal.";
                    golpeFulminanteCabeca = "Apenas o dano normal na cabeça.";
                    falhaCritica = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    falhaCriticaDesarmado = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesasativas sofrem uma penalidade de -2 até lá.";
                    falhaCriticaMagia = "A mágica fracassa completamente e o operador fica atordoado (ele precisa de um sucesso em um teste de IQ para se recuperar).";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Danos nos lobos occipitais, causando Disopia (pág. B134). Falha crítica no teste de recuperação significa Cegueira (pág. B125)!";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Sem efeito especial.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 10:
                    golpeFulminante = "Apenas o dano normal.";
                    golpeFulminanteCabeca = "Apenas o dano normal na cabeça.";
                    falhaCritica = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    falhaCriticaDesarmado = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesasativas sofrem uma penalidade de -2 até lá.";
                    falhaCriticaMagia = "A mágica não produz nada a não ser um ruído intenso, lampejo de luz colorida, cheiro desagradável etc.";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Sem efeito especial.";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Sem efeito especial.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 11:
                    golpeFulminante = "Apenas o dano normal.";
                    golpeFulminanteCabeca = "Apenas o dano normal na cabeça.";
                    falhaCritica = "O combatente deixa a arma cair. Exceção: no caso de uma arma barata ela se quebra; veja 3.";
                    falhaCriticaDesarmado = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesasativas sofrem uma penalidade de -2 até lá.";
                    falhaCriticaMagia = "A mágica não produz nada a não ser um ruído intenso, lampejo de luz colorida, cheiro desagradável etc.";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Sem efeito especial.";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Sem efeito especial.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 12:
                    golpeFulminante = "Dano normal, mas a vítima deixa cair o que estiver segurando, independente do dano que penetrar a RD.";
                    golpeFulminanteCabeca = "Dano normal na cabeça e, se qualquer dano penetrar a RD, um ataque por contusão deixa a vítima surda (veja Duração de LesõesIncapacitantes, pág. 422, para informações sobre a recuperação), ao passo que qualquer outro ataque causa cicatrizes profundas (a vítimaperde um nível de Aparência Física, ou dois níveis no caso de um ataque por queimadura ou corrosão).";
                    falhaCritica = "A arma gira na mão do combatente. Ele precisa executar uma manobra Preparar adicional antes de poder usá-la novamente.";
                    falhaCriticaDesarmado = "O combatente tropeça. Ele precisa fazer um teste de DX para não cair – DX-4 se estiver chutando ou contra o dobro da penalidadenormal à DX no caso de técnicas que exigem um teste de DX para evitar um acidente até mesmo em fracassos comuns(ex., DX-8 para uma Voadora).";
                    falhaCriticaMagia = "A mágica produz um efeito tênue em relação ao desejado.";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Tímpanos rompidos ou danos no lobo temporal, causando Duro de Ouvido (pág. B136). Falha crítica no teste de recuperação significa Surdez (pág. B158).";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Sem efeito especial.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 13:
                    golpeFulminante = "Se qualquer dano penetrar a RD, trate como se fosse um ferimento grave, independente do dano causado.";
                    golpeFulminanteCabeca = "Dano normal na cabeça e, se qualquer dano penetrar a RD, um ataque por contusão deixa a vítima surda (veja Duração de LesõesIncapacitantes, pág. 422, para informações sobre a recuperação), ao passo que qualquer outro ataque causa cicatrizes profundas (a vítimaperde um nível de Aparência Física, ou dois níveis no caso de um ataque por queimadura ou corrosão).";
                    falhaCritica = "O combatente perde o equilíbrio. Ele não pode fazer nada (nem mesmo uma ação livre) até seu próximo turno e todas as suas defesas ativassofrem penalidade de -2 até lá.";
                    falhaCriticaDesarmado = "O combatente baixa a guarda. Até seu próximo turno, suas defesas ativas sofrem uma penalidade de -2 e quaisquer bônus de Avaliarou penalidades de Fintar sobre ele contam em dobro! Isso fica bem óbvio para os oponentes próximos.";
                    falhaCriticaMagia = "A mágica produz o efeito inverso ao desejado.";
                    golpePescoco = "Sem efeito especial.";
                    golpeCranio = "Danos ao cerebelo, causando um nível de Atrapalhado (pág. B123) – ou dois níveis, se ferido com -PV ou pior.";
                    golpeVeiaArteria = "Sem efeito especial.";
                    golpeOrgaosVitais = "Um buraco profundo que conta como Ferido (pág. B140). Se isso se tornar permanente, pode ser deliberado (resultado de cirurgia) ou resultado de cicatrização incompleta.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 14:
                    golpeFulminante = "Se qualquer dano penetrar a RD, trate como se fosse um ferimento grave, independente do dano causado.";
                    golpeFulminanteCabeca = "Dano normal na cabeça, e a vítima deixa a arma cair (se ela estiver segurando duas armas, determine aleatoriamente qual caiu).";
                    falhaCritica = "Se o combatente estava desferindo um golpe em balanço com uma arma de combate corpo a corpo, a arma voa da mão dele 1d metros– 50% de chances para frente ou para trás. Qualquer pessoa no local atingida pela arma deve fazer um teste de DX ou sofre metadedo dano do ataque! Se o combatente estava desferindo um golpe de ponta ou qualquer tipo de ataque à distância, ou se estiver aparando,ele simplesmente deixa a arma cair, como em 9.";
                    falhaCriticaDesarmado = "O combatente dá um passo em falso. Se estiver atacando, ele avança um metro além do oponente e termina na direção oposta a ele;o oponente agora está nas costas do combatente! Se estiver aparando, ele cai, veja 8.";
                    falhaCriticaMagia = "A mágica parece ter funcionado, mas tudo não passa de uma ilusão. O Mestre deve se esforçar para convencer o mago e os companheirosdele que a magia funcionou de verdade.";
                    golpePescoco = "Danos na garganta, resultando em Voz Irritante (pág. B161) – ou Incapaz de Falar (pág. B145), se ferido com -PV ou pior.";
                    golpeCranio = "Danos cerebrais generalizados, causando Distúrbio Neurológico (Suave). Consulte pág. B135.";
                    golpeVeiaArteria = "Um rasgo grave que conta como Ferido (pág. B140). Isso pode se tornar permanente, como qualquer outra lesão incapacitante.";
                    golpeOrgaosVitais = "Danos gerais aos órgãos vitais, levando à Recuperação Lenta 1 (pág. B153).";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 15:
                    golpeFulminante = "O golpe causa o máximo do dano normal.";
                    golpeFulminanteCabeca = "O golpe causa o máximo do dano normal.";
                    falhaCritica = "O combatente estira o ombro! Seu braço da arma fica “incapacitado”. Ele não precisa deixar a arma cair, mas não pode usá-la para atacar oudefender durante 30 minutos.";
                    falhaCriticaDesarmado = "O combatente rompe um músculo. Ele sofre 1d-3 de dano no membro usado (ou a um dos membros usados, se ele estava usando dois), ouno pescoço se estava mordendo, dando uma cabeçada, etc. Ele perde o equilíbrio e sofre uma penalidade de -1 em todas as jogadas deataque e defesa durante o próximo turno. Ele também sofre uma penalidade de -3 em qualquer ação que envolva o membro em questão (ouem todas as ações se tiver ferido o pescoço!) até que o dano seja curado. Essa penalidade é reduzida para -1 se ele possuir Hipoalgia.";
                    falhaCriticaMagia = "A mágica produz o efeito inverso ao desejado e num alvo errado (decida aleatoriamente).";
                    golpePescoco = "Danos na garganta, resultando em Voz Irritante (pág. B161) – ou Incapaz de Falar (pág. B145), se ferido com -PV ou pior.";
                    golpeCranio = "Danos no tronco cerebral que prejudicam o tempo de reação (“resposta de sobressalto”), dando -1 na Velocidade Básica.";
                    golpeVeiaArteria = "Um rasgo grave que conta como Ferido (pág. B140). Isso pode se tornar permanente, como qualquer outra lesão incapacitante.";
                    golpeOrgaosVitais = "Saúde cardiovascular gravemente reduzida, dando Fora de Forma (pág. B142) – ou Muito Fora de Forma, se ferido para -4xPV ou pior.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 16:
                    golpeFulminante = "O golpe causa o dobro do dano.";
                    golpeFulminanteCabeca = "O golpe causa o dobro do dano.";
                    falhaCritica = "O combatente cai! Se ele estava fazendo um ataque à distância, veja 7.";
                    falhaCriticaDesarmado = "O combatente atinge um objeto sólido (parede, chão, etc.) em vez de atingir o oponente ou aparar o ataque. Ele sofre dano por contusãoigual ao seu dano de GDP na parte do corpo que estava sendo usada; a RD protege normalmente. Exceção: se estiver atacando umoponente armado com uma arma preparada que causa dano por perfuração, o combatente cai sobre a arma! Ele sofre o dano da arma, mascom base em sua própria ST em vez da ST da pessoa portando a arma.";
                    falhaCriticaMagia = "A mágica produz o efeito inverso ao desejado e num alvo errado (decida aleatoriamente).";
                    golpePescoco = "AVC resultando em dano cerebral. Role na Tabela de Ferimentos no Crânio para obter os efeitos.";
                    golpeCranio = "Danos graves ao cerebelo, causando -1 no DX.";
                    golpeVeiaArteria = "Para uma artéria no braço ou perna, a falta de fluxo sanguíneo paralisa o membro; trate isso como um membro incapacitado. Para uma veia/artéria no pescoço, role na Tabela de Ferimentos do Pescoço.";
                    golpeOrgaosVitais = "Problemas crônicos de saúde que requerem cuidados diários. Tratar como Manutenção (Médico; 1 pessoa; Diariamente); consulte pág. B149.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 17:
                    golpeFulminante = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    golpeFulminanteCabeca = "A RD do alvo protege apenas com metade do valor (arredondado para baixo) depois de aplicados quaisquer divisores de armadura.";
                    falhaCritica = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano porcontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,mísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joganovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    falhaCriticaDesarmado = "O combatente estira um membro ou distende um músculo, como em 4. Exceção: um animal de IQ 3-5 fracassa tão desastrosamente que ficanervoso e perde a coragem. Ele se vira e foge no próximo turno, se possível. Se estiver encurralado em algum canto, ele assume umaposição de rendição (garganta descoberta, barriga exposta, etc.).";
                    falhaCriticaMagia = "A mágica fracassa completamente. O operador esquece temporariamente a magia. Ele deve fazer um teste de IQ por semana até se lembrar.";
                    golpePescoco = "AVC resultando em dano cerebral. Role na Tabela de Ferimentos no Crânio para obter os efeitos.";
                    golpeCranio = "Como 14, mas Distúrbio Neurológico (Grave).";
                    golpeVeiaArteria = "Para uma artéria no braço ou perna, a falta de fluxo sanguíneo paralisa o membro; trate isso como um membro incapacitado. Para uma veia/artéria no pescoço, role na Tabela de Ferimentos do Pescoço.";
                    golpeOrgaosVitais = "Como 16, mas requer cuidados três vezes ao dia. Tratar como Manutenção (Médico; 1 pessoa; Três vezes ao dia.";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                case 18:
                    golpeFulminante = "O golpe causa o triplo do dano.";
                    golpeFulminanteCabeca = "O golpe causa o triplo do dano.";
                    falhaCritica = "A arma se quebra e fica inutilizável. Exceção: algumas armas são mais difíceis de quebrar. Estas incluem armas sólidas que causam dano porcontusão (maças, manguais, malhos, barras de metal, e etc.); armas mágicas; armas de fogo (exceto armas com mecanismo wheel-lock,mísseis teleguiados e armas de feixe); e armas de qualidade superior de todos os tipos. Se o combatente possuir uma arma dessas, ele joganovamente: apenas se obtiver esse resultado pela segunda vez é que a arma se quebra; se não, o combatente deixa a arma cair.";
                    falhaCriticaDesarmado = "O combatente se nocauteia! Os detalhes ficam a critério do Mestre – talvez ele tenha tropeçado e caído de cabeça, ou deu com acara no escudo ou no punho do oponente. Ele deve fazer um teste contra a HT a cada 30 minutos para se recuperar.";
                    falhaCriticaMagia = "A mágica fracassa completamente e um demônio ou outra entidade maligna típica do cenário aparece e ataca o operador – a menos que,na opinião do Mestre, a mágica e o operador tivessem a melhor e a mais pura das intenções.";
                    golpePescoco = "Mobilidade do pescoço severamente reduzida, dando -1 DX.";
                    golpeCranio = "Como 14, mas Distúrbio Neurológico (Incapacitante).";
                    golpeVeiaArteria = "Um coágulo de sangue viaja para o cérebro e causa um derrame. Role na Tabela de Ferimentos no Crânio para obter os efeitos.";
                    golpeOrgaosVitais = "Como 16, mas requer suporte de vida constante. Tratar como Manutenção (Médico; 1 pessoa; Constante).";
                    decisivoMagiaClassica = "O operador não paga o custo em FP da operação mágica.";
                    decisivoMagiaSintatica = "O operador obtém um resultado excepcionalmente favorável, mas ainda assim paga o custo em FP.";
                    break;
                default:
                    return;
            }

            dgvResultados.Rows.Add("Golpe fulminante", golpeFulminante);
            dgvResultados.Rows.Add("Golpe fulminante na cabeça", golpeFulminanteCabeca);
            dgvResultados.Rows.Add("Sucesso decisivo em magia clássica", decisivoMagiaClassica);
            dgvResultados.Rows.Add("Sucesso decisivo em magia caótica/sintática", decisivoMagiaSintatica);
            dgvResultados.Rows.Add("Falha crítica com arma", falhaCritica);
            dgvResultados.Rows.Add("Falha crítica desarmado", falhaCriticaDesarmado);
            dgvResultados.Rows.Add("Falha crítica em operação mágica", falhaCriticaMagia);
            dgvResultados.Rows.Add("Ferimento no pescoço", golpePescoco);
            dgvResultados.Rows.Add("Ferimento no crânio", golpeCranio);
            dgvResultados.Rows.Add("Ferimento nas veias e artérias", golpeVeiaArteria);
            dgvResultados.Rows.Add("Ferimento nos órgãos vitais", golpeOrgaosVitais);

            // Sucessos decisivos
            for (int i = 0; i < 4; i++)
            {
                dgvResultados.Rows[i].DefaultCellStyle.BackColor = Color.Honeydew;
                dgvResultados.Rows[i].DefaultCellStyle.ForeColor = Color.DarkGreen;
            }

            // Falhas críticas
            for (int i = 4; i < 7; i++)
            {
                dgvResultados.Rows[i].DefaultCellStyle.BackColor = Color.MistyRose;
                dgvResultados.Rows[i].DefaultCellStyle.ForeColor = Color.DarkRed;
            }

            // Ferimentos especiais
            for (int i = 7; i < 11; i++)
            {
                dgvResultados.Rows[i].DefaultCellStyle.BackColor = Color.AliceBlue;
                dgvResultados.Rows[i].DefaultCellStyle.ForeColor = Color.MidnightBlue;
            }

            dgvResultados.ClearSelection();
        }

        private void ConfigurardgvResultados()
        {
            dgvResultados.AutoGenerateColumns = false;
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeRows = false;
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.MultiSelect = false;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvResultados.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvResultados.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvResultados.Columns.Clear();

            var colunaResultado = new DataGridViewTextBoxColumn
            {
                Name = "colResultadoFulminante",
                HeaderText = "Resultado",
                FillWeight = 28,
                MinimumWidth = 145,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            var colunaDescricao = new DataGridViewTextBoxColumn
            {
                Name = "colDescricaoFulminante",
                HeaderText = "Efeito",
                FillWeight = 72,
                MinimumWidth = 250,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            dgvResultados.Columns.Add(colunaResultado);
            dgvResultados.Columns.Add(colunaDescricao);
        }

        private void FormFulminante_Load(object sender, EventArgs e)
        {
            ConfigurardgvResultados();
            AtualizardgvResultados();
        }

        private void nudResultado_ValueChanged(object sender, EventArgs e)
        {
            AtualizardgvResultados();
        }
    }
}

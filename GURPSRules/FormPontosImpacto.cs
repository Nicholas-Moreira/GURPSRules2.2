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
    public partial class FormPartesCorpo : Form
    {
        public FormPartesCorpo()
        {
            InitializeComponent();
            cbTipo.SelectedIndex = 6;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Rolagem");
            dt.Columns.Add("Área");
            dt.Columns.Add("Notas");

            if (cbTipo.SelectedIndex == 0) // Aracnideo
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Cérebro (-7)", "Errar por 1 atinge o tronco. RD adicional de 1. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("6", "Rosto (-5)", "Errar por 1 atinge o tronco. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("7-8", "Pata Frontal (-2)", "Role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Virilha (-3)", "Errar por 1 atinge o tronco. Machos recebem Choque x2 de danos por cont e sofrem -5 nos testes de nocaute. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("13-14", "Pata Centro-Frontal (-2)", "Role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pata Centro-Traseira (-2)", "Role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("17-18", "Pata Traseira (-2)", "Role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 1) // Aviário
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Asa (-2)", "Role 1d6: 1-3 é asa direita, 4-6 é asa esquerda. Trate como um membro, para fins de inutilização. Uma criatura com uma asa inutilizada não pode voar.");
                dt.Rows.Add("9-10", "Tronco (0)", "-");
                dt.Rows.Add("11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Virilha (-3)", "Errar por 1 atinge o tronco. Homens e machos de outras espécies recebem Choque x2 de danos por cont e sofrem -5 nos testes de nocaute. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("13-14", "Perna (-2)", "Role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pé ou Garra (-4)", "Dano acima de PV/3 inutiliza a extremidade. O dano superior a isso é perdido.");
                dt.Rows.Add("17-18", "Cauda (-3)", "Se conta como um braço extra ou golpeador, ou uma cauda de peixe, trate como membro, para fins de inutilização; senão, trate como extremidade (ex.: pé, mão). Uma cauda inutilizada afeta o equilíbrio: DX-1, para criaturas terrestres; para um ser nadador ou voador, DX-2 e Deslocamento reduzido à metade. Se a critura não possui cauda ou apenas uma muito curta (ex.: coelho), trate como Tronco.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 2) // Cancroide
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Braço (-2)", "Para um cancróide, um braço é um membro frontal dotado de pinça. Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0/-3)", "Para Escorpiões, trate como Cauda (-3).");
                dt.Rows.Add("13-14", "Pata (-2)", "Defina aleatoriamente a pata e role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pata (-2)", "Defina aleatoriamente a pata e role 1d6: 1-3 corresponde à pata direita, 4-6 à esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza a pata. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("17-18", "Pé (-4)", "Role a pata atingida aleatoriamente. Dano acima de PV/3 inutiliza a extremidade. O dano superior a isso é perdido.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 3) // Centauro
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("6", "Rosto (-5)", "Errar por 1 atinge o tronco. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio ao invés do Rosto.");
                dt.Rows.Add("7-8", "Perna Dianteira (-2/-4)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("9-10", "Tronco Animal (0)", "-");
                dt.Rows.Add("11", "Tronco Humano (0)", "-");
                dt.Rows.Add("12", "Virilha (-3)", "Errar por 1 atinge o tronco. Homens e machos de outras espécies recebem Choque x2 de danos por cont e sofrem -5 nos testes de nocaute. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("13-14", "Perna Traseira (-2/-4)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Braço (-2)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("17-18", "Extremidade (-4/-8)", "Role 1d: 1-2 é uma mão, 3-4 é um casco dianteiro e 5-6 é um casco traseiro. Números ímpares correspondem ao lado esquerdo, números pares ao lado direito. Dano acima de PV/3 inutiliza a extremidade. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 4) // Hexapode
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("6", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("7-8", "Perna Dianteira (-2)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro.");
                dt.Rows.Add("9-10", "Tronco (0)", "-");
                dt.Rows.Add("11", "Perna do Meio (-2)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("12", "Virilha (-3)", "Errar por 1 atinge o tronco. Homens e machos de outras espécies recebem Choque x2 de danos por cont e sofrem -5 nos testes de nocaute. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("13-14", "Perna Traseira (-2)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pé ou Pata (-4)", "Dano acima de PV/3 inutiliza a extremidade. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("17-18", "Perna Intermediária (-2)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido..");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 5) // Hexapode aereo
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("6", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("7-8", "Perna Dianteira (-2)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro.");
                dt.Rows.Add("9-10", "Tronco (0)", "-");
                dt.Rows.Add("11", "Perna do Meio (-2/-4)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("12", "Asa (-2)", "Trate como um membro, para fins de inutilização. Uma criatura com uma asa inutilizada não pode voar.");
                dt.Rows.Add("13-14", "Perna Traseira (-2)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pé ou Pata (-4)", "Dano acima de PV/3 inutiliza a extremidade. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("17-18", "Perna Intermediária (-2)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido..");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 6) // Humanoide
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("-", "Orelha (-7)", "Errar por 1 atinge o tronco. Trate como um acerto no rosto, exceto quando estver realizando um ataque por corte especificamente para decepar a orelha. Neste caso, todo dano superior a PV/4 é perdido, mas 2x esse dano remove a orelha. É um ferimento grave, mas SEM o redutor de -5 da rolagem de desatordoamento provocado pelo acerto na Rosto. Uma ou ambas as orelhas faltando reduzem permanentemente a Aparência em 1 nível. ");
                dt.Rows.Add("3-4", "Crânio (-7/-5)", "Errar por 1 atinge o tronco. Possui RD adicional de 2. Modificador de dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico. Atacando por trás, o redutor é de -5.");
                dt.Rows.Add("5", "Rosto (-5/7)", "Errar por 1 atinge o tronco. Se o alvo possui um elmo aberto no rosto, reduza a RD a 0. Rolagens para desatordoamento ocorrem com -5. Dano por corrosão recebe x1,5 e se provocar dano > PV/2 cega um olho; ou os dois, se provocar dano > PV. Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto. No caso de um acerto pela frente, role 1d: 1 significa um acerto no Crânio se o ataque foi imp, perf ou feixe; outro resultado representa um acerto no nariz. Atacando a Rosto por trás, o redutor é -7.");
                dt.Rows.Add("-", "Mandíbula (-6)", "Errar por 1 atinge o tronco. Só é válida num ataque pela frente. Trate como um acerto comum na Rosto, exceto que dano por esmagamento concede -1 adicional à rolagem de desatordoamento.");
                dt.Rows.Add("6-7", "Perna Direita (-2)", "Membro. Reduza o modificador de dano de pi++, pi+ e imp para x1. Dano superior a PV/2 inutiliza o membro, e qualquer dano maior que PV/2 é perdido. Em caso de acerto, role 1d: um resultado de 1 para um golpe por corte, impalamento, perfuração ou feixe concentrado indica que uma artéria foi atingida, enquanto um golpe por esmagamento atinge uma articulação.");
                dt.Rows.Add("8", "Braço Direito (-2/-4)", "Membro. Reduza o modificador de dano de pi++, pi+ e imp para x1. Dano superior a PV/2 inutiliza o membro, e qualquer dano maior que PV/2 é perdido. Em caso de acerto, role 1d: um resultado de 1 para um golpe por corte, impalamento, perfuração ou feixe concentrado indica que uma artéria foi atingida, enquanto um golpe por esmagamento atinge uma articulação. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("9-10", "Tronco (0)", "em um acerto por golpe de corte, perfuração, impalamento ou feixe concentrado, role 1d: um resultado de 1 indica que os Órgãos Vitais foram atingidos; se o golpe veio por trás, a coluna vertebral foi atingida.");
                dt.Rows.Add("11", "Virilha (-3)", "Errar por 1 atinge o tronco. Homens e machos de outras espécies recebem Choque x2 (max. -8) e sofrem -5 nos testes de nocaute no caso de dano por esmagamento. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("12", "Braço Esquerdo (-2/-4)", "Membro. Reduza o modificador de dano de pi++, pi+ e imp para x1. Dano superior a PV/2 inutiliza o membro, e qualquer dano maior que PV/2 é perdido. Em caso de acerto, role 1d: um resultado de 1 para um golpe por corte, impalamento, perfuração ou feixe concentrado indica que uma artéria foi atingida, enquanto um golpe por esmagamento atinge uma articulação. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("13-14", "Perna Esquerda (-2)", "Membro. Reduza o modificador de dano de pi++, pi+ e imp para x1. Dano superior a PV/2 inutiliza o membro, e qualquer dano maior que PV/2 é perdido. Em caso de acerto, role 1d: um resultado de 1 para um golpe por corte, impalamento, perfuração ou feixe concentrado indica que uma artéria foi atingida, enquanto um golpe por esmagamento atinge uma articulação.");
                dt.Rows.Add("-", "Junta, Membro (-5)", "Errar por 1 atinge o membro ou extremidade. Membros e extremidades contém juntas, que podem ser alvejadas por ataques por perf, corte, imp e feixe. Isso permite inutilizar o membro com dano acima de PV/3, ou uma extremidade com dano superior a PV/4. O dano em excesso é perdido. Desmembrar requer 2x o dano necessário para inutilizar o membro. Rolagens de HT para recuperar o membro ficam submetidas a um redutor de -2. ");
                dt.Rows.Add("-", "Veia ou Artéria (Membros) (-5)", "Errar por 1 atinge o membro, extremidade ou pescoço. Ataques por perf, corte, imp e feixe podem alvejar uma veia ou artéria importante no pescoço (veia jugular ou artéria carótida), no braço (artéria braquial) ou perna (artéria femoral). O ataque recebe um redutor extra de -3: -5 para um Membro, -8 para o Pescoço. Aumente em 0,5 o modificador de dano para aquela área (ex.: golpes por corte recebem x2 ao invés de x1,5 num membro, ou x2,5 ao invés de x2 no pescoço). Ignore efeitos de inutilização e limites de dano para o membro. ");
                dt.Rows.Add("15", "Mão (-4/-8)", "Dano acima de PV/3 inutiliza a mão. O dano superior a isso é perdido. Em caso de acerto, role 1d: um resultado de 1 para um golpe por corte, impalamento, perfuração ou feixe concentrado indica que uma artéria foi atingida, enquanto um golpe por esmagamento atinge uma articulação. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("16", "Pé (-4)", "Dano acima de PV/3 inutiliza o pé. O dano superior a isso é perdido.");
                dt.Rows.Add("-", "Junta, Extremidade) (-5)", "Errar por 1 atinge o membro ou extremidade. Membros e extremidades contém juntas, que podem ser alvejadas por ataques por perf, corte, imp e feixe. Isso permite inutilizar o membro com dano acima de PV/3, ou uma extremidade com dano superior a PV/4. O dano em excesso é perdido. Desmembrar requer 2x o dano necessário para inutilizar o membro. Rolagens de HT para recuperar o membro ficam submetidas a um redutor de -2. ");
                dt.Rows.Add("17-18", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("-", "Veia ou Artéria, Pescoço (-8)", "Errar por 1 atinge o membro, extremidade ou pescoço. Ataques por perf, corte, imp e feixe podem alvejar uma veia ou artéria importante no pescoço (veia jugular ou artéria carótida), no braço (artéria braquial) ou perna (artéria femoral). O ataque recebe um redutor extra de -3: -5 para um Membro, -8 para o Pescoço. Aumente em 0,5 o modificador de dano para aquela área (ex.: golpes por corte recebem x2 ao invés de x1,5 num membro, ou x2,5 ao invés de x2 no pescoço). Ignore efeitos de inutilização e limites de dano para o membro. ");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
                dt.Rows.Add("-", "Anéis da Armadura (-8/-10)", "Errar por 1 atinge o tronco. Juntas ou pontos fracos numa armadura, veículo, etc podem ser alvejados em golpes de perf, imp ou feixe. Role com -8 para atingir uma fenda no torso da armadura, ou com -10 para outros locais (rosto, olhos, órgãos vitais, etc.). No caso de acerto, reduza a RD pela metade, de forma cumulativa com quaquer divisor de armaduras.");
            }
            else if (cbTipo.SelectedIndex == 7) // Ictioide
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 1. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Nadadeira (-4)", "Ictióides normalmente possuem duas ou três Nadadeiras ou asas como uma raia. Trate como extremidade para fins de inutilização. Uma Nadadeira inutilizada afeta o equilíbrio e confere DX-3.");
                dt.Rows.Add("7-8", "Tronco (0)", "-");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0)", "-");
                dt.Rows.Add("13-14", "Nadadeira (-4)", "Ictióides normalmente possuem duas ou três Nadadeiras ou asas como uma raia. Trate como extremidade para fins de inutilização. Uma Nadadeira inutilizada afeta o equilíbrio e confere DX-3.");
                dt.Rows.Add("15-16", "Nadadeira (-4)", "Ictióides normalmente possuem duas ou três Nadadeiras ou asas como uma raia. Trate como extremidade para fins de inutilização. Uma Nadadeira inutilizada afeta o equilíbrio e confere DX-3.");
                dt.Rows.Add("17-18", "Cauda (-3)", "Para ictióides, a maior parte da cauda é considerada apenas Tronco. Neste caso, é apenas a ponta deste.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 8) // Octopode
            {
                dt.Rows.Add("-", "Olho (-8)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Cérebro (-7)", "Errar por 1 atinge o tronco. RD adicional de 1. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Tentáculo 1-2 (-2)", "Membro usado para manipulação. Role 1d6: 1-3 é direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0)", "-");
                dt.Rows.Add("13-14", "Tentáculo 3-4 (-2/-3)", "Membro usado para manipulação. Role 1d6: 1-3 é direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Para uma lula, trate como uma extremidade, com -3 para acertar.");
                dt.Rows.Add("15-16", "Tentáculo 5-6 (-2/-3)", "Membro usado para locomomoção. Role 1d6: 1-3 é direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Para uma lula, trate como uma extremidade, com -3 para acertar.");
                dt.Rows.Add("17-18", "Tentáculo 7-8 (-2/-3)", "Membro usado para locomomoção. Role 1d6: 1-3 é direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Para uma lula, trate como Tronco (0).");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 9) // Quadrupede
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Perna Dianteira (-2/-4)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("9-10", "Tronco (0)", "-");
                dt.Rows.Add("11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Virilha (-3)", "Errar por 1 atinge o tronco. Homens e machos de outras espécies recebem Choque x2 de danos por cont e sofrem -5 nos testes de nocaute. Para outros danos, trate como um acerto no Tronco.");
                dt.Rows.Add("13-14", "Perna Traseira (-2/-4)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pé ou Pata (-4/-8)", "Dano acima de PV/3 inutiliza a mão. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("17-18", "Cauda (-3)", "Se conta como um braço extra ou golpeador, ou uma cauda de peixe, trate como membro, para fins de inutilização; senão, trate como extremidade (ex.: pé, mão). Uma cauda inutilizada afeta o equilíbrio: DX-1, para criaturas terrestres; para um ser nadador ou voador, DX-2 e Deslocamento reduzido à metade. Se a critura não possui cauda ou apenas uma muito curta (ex.: coelho), trate como Tronco.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 10) // Quadrupede aereo
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Perna Dianteira (-2/-4)", "Role 1d6: 1-3 é perna direita, 4-6 é esquerda. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("9-10", "Tronco (0)", "-");
                dt.Rows.Add("11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Asa (-2)", "Trate como um membro, para fins de inutilização. Uma criatura com uma asa inutilizada não pode voar.");
                dt.Rows.Add("13-14", "Perna Traseira (-2/-4)", "Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido.");
                dt.Rows.Add("15-16", "Pé ou Pata (-4/-8)", "Dano acima de PV/3 inutiliza a mão. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("17-18", "Cauda (-3)", "Se conta como um braço extra ou golpeador, ou uma cauda de peixe, trate como membro, para fins de inutilização; senão, trate como extremidade (ex.: pé, mão). Uma cauda inutilizada afeta o equilíbrio: DX-1, para criaturas terrestres; para um ser nadador ou voador, DX-2 e Deslocamento reduzido à metade. Se a critura não possui cauda ou apenas uma muito curta (ex.: coelho), trate como Tronco.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 11) // Vermiforme
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0)", "-");
                dt.Rows.Add("13-14", "Tronco (0)", "-");
                dt.Rows.Add("15-16", "Tronco (0)", "-");
                dt.Rows.Add("17-18", "Tronco (0)", "-");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 12) // Vermiforme aereo
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0)", "-");
                dt.Rows.Add("13-14", "Tronco (0)", "-");
                dt.Rows.Add("15-18", "Asa (-2)", "Trate como um membro, para fins de inutilização. Uma criatura com uma asa inutilizada não pode voar.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if (cbTipo.SelectedIndex == 13) // Vermiforme humanoide
            {
                dt.Rows.Add("-", "Olho (-9)", "Errar por 1 atinge o tronco. Trate como Crânio, mas sem RD adicional. Apenas dano por imp, perf e queimadura por feixe concentrado podem atingir o olho, e apenas pela frente ou pelos lados. Dano acima de PV/10 cega o olho.");
                dt.Rows.Add("3-4", "Crânio (-7)", "Errar por 1 atinge o tronco. RD adicional de 2. Dano x4. Rolagens de desatordoamento com -10. Esses efeitos não se aplicam a dano tóxico.");
                dt.Rows.Add("5", "Rosto (-5)", "Errar por 1 atinge o tronco. Bochechas, queixo, nariz, orelhas, etc. Se o alvo possui um elmo aberto no rosto, RD = 0. Testes de nocaute recebem -5. Dano por corrosão recebe x1,5, e se infligir dano > PV/2 cega um olho (os dois, se dano > PV). Ataques aleatórios por trás atingem o Crânio, ao invés do Rosto.");
                dt.Rows.Add("6", "Pescoço (-5)", "Errar por 1 atinge o tronco. Aumente o modificador de dano por cor e cont para x1,5, e o de dano por corte para x2.");
                dt.Rows.Add("7-8", "Braço Direito (-2/-4)", "Membro. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("9-11", "Tronco (0)", "-");
                dt.Rows.Add("12", "Tronco (0)", "-");
                dt.Rows.Add("13-14", "Braço Esquerdo (-2/-4)", "Membro. Reduza o modificador de dano de pa++, pa+ e perf para x1. Dano superior a PV/2 inutiliza o membro. Dano maior que PV/2 é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("15-16", "Tronco (0)", "-");
                dt.Rows.Add("17-18", "Mão (-4/-8)", "Dano acima de PV/3 inutiliza a mão. O dano superior a isso é perdido. Se estiver segurando um escudo, a penalidade duplica: -8 para a mão do escudo, -4 para o braço do escudo.");
                dt.Rows.Add("-", "Órgãos Vitais (-3)", "Errar por 1 atinge o tronco. Aumente o modificador de dano para imp ou qualquer ataque perfurante para x3. Aumente o modificador para queimadura por feixe concentrado para x2. Outros ataques não podem acertar os órgãos vitais.");
            }
            else if ((cbTipo.SelectedIndex == 14) || (cbTipo.SelectedIndex == 15)) // Veículo
            {
                dt.Rows.Add("3-4", "Janela Pequena de Vidro [j] ou Arma Montada Exposta [Ar] (-7)", "[j] Uma janela ou capota é atingida. Verifique se algum tripulante foi atingido. Se sim, o ataque atinge o pocupante ao invés do veículo. Uma janela fechada confere metade da RD do veículo, arr. para cima. [Ar] Uma pequena arma ou sensor numa montagem externa é atingida. Qualquer dano além de PV/5 a incapacita, e qualquer dano em excesso é perdido.");
                dt.Rows.Add("5", "Estrutura Pequena [e] ou Torre Independente [t] (-5)", "Uma torre ou estrutura cuja perda não é tão importante para o veículo; por exemplos as torres da maioria das embarcações navais e de veículos de combate de infantaria. Qualquer dano além de PV/3 a incapacita, derrubando quaisquer armas ou inimigos contidos nela. Qualquer dano em excesso é perdido.");
                dt.Rows.Add("6-7", "Esteira [Es], Animal de Tração [Tr], Rotor de Helicóptero [R], Mastro [M] ou Asa [As] (-2)", "[Es] Uma esteira é atingida. A maioria dos veículos com esteira tem duas esteiras. Qualquer dano além de PV/2 incapacita a esteira, reduzindo a 0 o deslocamento terrestre. Qualquer dano em excesso é perdido. [Tr] Um animal arreado é atingido, ao invés do veículo. O veículo não sofre dano e sua RD não protege o animal. [R][As] Um rotor principal ou na cauda, ou uma asa principal ou parte da cauda é atingida. Qualquer dano além de PV/2 (asa) ou PV/3 (rotor)a incapacita, fazendo com que o veículo em pleno voo perca o controle e caia! Qualquer dano em excesso é perdido. [M] Um mastro e suas velas e cordames associados. Qualquer dano além de PV/(2 x nr. de mastros do veículo) incapacita o mastro, reduzindo o Desl de uma embarcação a vela em 1/(nr. de mastros), arr. para cima.");
                dt.Rows.Add("8", "Braço [B], Estrutura Grande [E] ou Torre Principal [T] (-2)", "[E] Uma torre de observação, uma elevação, etc. que frequentemente abriga as cabinas de oficiais ou salas de controle importantes. Em um dirigível ou balão, seria a gôndola. Se ela sofrer um ferimento grave, teste contra a HT do veículo: em caso de fracasso, um item importante do equipamento é derrubado (a critério do Mestre). [T] Um torre suficientemente grande para ser uma parte vital do veículo, como a torre de um tanque. Se ocorrer um ferimento grave, role contra a HT do veículo. em caso de fracasso, uma parte importante de torre (ex.: a arma principal do tanque) é derrubada, ou a torre emperra e não consegue girar (a critério do Mestre).");
                dt.Rows.Add("9", "Ocupante Exposto [O] ou Corpo (0)", "[O] É o chassi ou casco do veículo. Se o veículo sofrer um ferimento grave, role contra a HT do veículo: em caso de fracasso, o sistema de energia ou propulsão foi danificado, provocando Desl/2. [O] Uma pessoa em uma posição exposta (ex.: andando de bicicleta, sentada num jipe ou com a cabeça para fora de uma escotilha) é atingida em vez do veículo. O veículo não sofre dano e sua RD não protege o ocupante. Se ninguém estiver neste ponto, trate como um ataque contra o corpo.");
                dt.Rows.Add("10", "Corpo (0)", "É o chassi ou casco do veículo. Se o veículo sofrer um ferimento grave, role contra a HT do veículo: em caso de fracasso, o sistema de energia ou propulsão foi danificado, provocando Desl/2.");
                dt.Rows.Add("11", "Janela Grande de Vidro (J) ou Cabina Aberta (C) [-3]", "[J] Uma janela ou capota é atingida. Verifique se algum tripulante foi atingido. Se sim, o ataque atinge o pocupante ao invés do veículo. Uma janela fechada confere metade da RD do veículo, arr. para cima. [C] Uma pessoa em uma posição exposta (ex.: andando de bicicleta, sentada num jipe ou com a cabeça para fora de uma escotilha) é atingida em vez do veículo. O veículo não sofre dano e sua RD não protege o ocupante. Se ninguém estiver neste ponto, trate como um ataque contra o corpo.");
                dt.Rows.Add("12", "Braço [B], Estrutura Grande [E] ou Torre Principal [T] (-2)", "[E] Uma torre de observação, uma elevação, etc. que frequentemente abriga as cabinas de oficiais ou salas de controle importantes. Em um dirigível ou balão, seria a gôndola. Se ela sofrer um ferimento grave, teste contra a HT do veículo: em caso de fracasso, um item importante do equipamento é derrubado (a critério do Mestre). [T] Um torre suficientemente grande para ser uma parte vital do veículo, como a torre de um tanque. Se ocorrer um ferimento grave, role contra a HT do veículo. em caso de fracasso, uma parte importante de torre (ex.: a arma principal do tanque) é derrubada, ou a torre emperra e não consegue girar (a critério do Mestre).");
                dt.Rows.Add("13-14", "Esteira [Es], Animal de Tração [Tr], Rotor de Helicóptero [R], Mastro [M] ou Asa [As] (-2)", "[Es] Uma esteira é atingida. A maioria dos veículos com esteira tem duas esteiras. Qualquer dano além de PV/2 incapacita a esteira, reduzindo a 0 o deslocamento terrestre. Qualquer dano em excesso é perdido. [Tr] Um animal arreado é atingido, ao invés do veículo. O veículo não sofre dano e sua RD não protege o animal. [R][As] Um rotor principal ou na cauda, ou uma asa principal ou parte da cauda é atingida. Qualquer dano além de PV/2 (asa) ou PV/3 (rotor)a incapacita, fazendo com que o veículo em pleno voo perca o controle e caia! Qualquer dano em excesso é perdido. [M] Um mastro e suas velas e cordames associados. Qualquer dano além de PV/(2 x nr. de mastros do veículo) incapacita o mastro, reduzindo o Desl de uma embarcação a vela em 1/(nr. de mastros), arr. para cima.");
                dt.Rows.Add("15-16", "Deslizadores ou Bequilhas [D] ou Roda [Rd] (-4)", "[D] Uma bequilha, deslizador ou esqui é atingido. Qualquer dano além de PV/3 incapacitará o local, provocando reduzindo a 0 o Desl terrestre e tomabndo um veículo estacionado. Qualquer dano em excesso é perdido. [Rd] Uma roda é atingida. Qualquer dano além de PV/(2 x o nr. de rodas do veículo) incapacita a roda; os efeitos são os mesmos para uma pessoa com o mesmo número de pernas que perdesse uma perna. Qualquer dano em excesso é perdido. Se a roda de um veículo com pneu sofrer qualquer dano, faça um teste contra a HT do veículo: um fracasso significa que o pneu furou e a roda está incapacitada até ele ser trocado.");
                dt.Rows.Add("17-18", "Área Vital (-3)", "Um veículo motorizado (qualquer coisa com o atributo ST) possui áreas vitais: motores, tanques de combustível, etc. O modificador de ferimento para queimadura por feixe concentrado é x2; o de um ataque perf ou pa é x3! Veículos não-motorizados (ex.: carroças e veleiros) normalmente não têm áreas vitais; nestes casos, trate com um ataque ao corpo.");
            }

            dgv.DataSource = dt;
            dgv.Columns[0].Width = 100;
            if (cbTipo.SelectedIndex != 15)
            {
                dgv.Columns[1].Width = 150;
                dgv.Columns[2].Width = 700;
            }
            else
            {
                dgv.Columns[1].Width = 300;
                dgv.Columns[2].Width = 600;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            int dgv_width = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible);
            int dgv_height = dgv.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            this.Width = dgv_width + 10;
            if (cbTipo.SelectedIndex != 6)
            {
                this.Height = dgv_height + 200;
            }
            else
            {
                Height = Screen.PrimaryScreen.WorkingArea.Height;
            }
            dgv.ClearSelection();
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (Convert.ToInt16(e.RowIndex)%2 == 0)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            }
        }

        private void FormPartesCorpo_Shown(object sender, EventArgs e)
        {
            dgv.ClearSelection();
        }

        private void FormPartesCorpo_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class formAtribulacao : Form
    {
        decimal custoBase = 0, mult = 0, somaTabPages = 0;

        public formAtribulacao()
        {
            InitializeComponent();

            cbxTipoAtribulacao.DrawItem += new DrawItemEventHandler(cbxTipoAtribulacao_DrawItem);

            cbxTipoAtribulacao.SelectedIndex = 0;
        }

        private void cbxTipoAtribulacao_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font font  = cbxTipoAtribulacao.Font;
            font = new Font(font, FontStyle.Bold);

            /*
             * Sem a próxima linha, o texto continua se redesenhando a cada passada do mouse 
             */
            e.DrawBackground();

            string text = cbxTipoAtribulacao.Items[e.Index].ToString();
            if (text.Substring(0, 1) == "-")
            //if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                e.Graphics.DrawString(text, font, Brushes.Blue, e.Bounds);
            }
            else
            {
                e.Graphics.DrawString(text, cbxTipoAtribulacao.Font, Brushes.Black, e.Bounds);
            }
        }

        private void cbxTipoAtribulacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            mult = 0;
            somaTabPages = 0;

            // Precisa mudar sempre que é alterado o item, pois só aparecem em Penalidade de Atributos, Vantagem, Desvantagem ou Vantagem Anulada
            ckAtordoamento.Checked = false;
            ckCumulativo.Checked = false;
            ckAtordoamento.Visible = false;
            ckCumulativo.Visible = false;

            if (cbxTipoAtribulacao.SelectedIndex == 0) { lblDescricao.Text = "Essa é a Atribulação padrão. O personagem não faz nada no próximo turno.\n\nEle pode usar qualquer defesa ativa com -4 e não pode usar a opção de retirada.\n\nAo final do turno, o personagem faz um novo teste de HT, mas sem bônus de RD. Se ele tiver sucesso, se recupera do Atordoamento e pode agir normalmente no próximo turno."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 1) cbxTipoAtribulacao.SelectedIndex = 2;
            else if (cbxTipoAtribulacao.SelectedIndex == 2) { lblDescricao.Text = "DX-2 e IQ-4, exceto para resistir a Covardia.\n\nTimidez reduzida em 2 níveis."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 3) { lblDescricao.Text = "AC-2, DX-2 e IQ-2.\n\nHipoalgia reduz penalidades pela metade; Hiperalgia dobra."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 4) { lblDescricao.Text = "AC-4, DX-4 e IQ-4.\n\nHipoalgia reduz penalidades pela metade; Hiperalgia dobra."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 5) { lblDescricao.Text = "AC-6, DX-6 e IQ-6.\n\nHipoalgia reduz penalidades pela metade; Hiperalgia dobra."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 6) { lblDescricao.Text = "AC-2, DX-1 e IQ-1, exceto para resistir a Covardia.\n\nTimidez reduzida em 1 nível."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 7) { lblDescricao.Text = "DX-3 e IQ-1.\n\nNão pode usar Furtividade."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 8) { lblDescricao.Text = "AC-3, DX-3 e IQ-3."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 9) { lblDescricao.Text = "-2 em todos os atributos e -1 nas Defesas Ativas.\n\nRole contra HT após comer, ser exposto a podridão, fracassar numa Verificação de Pânico ou ficar Atordoado, e a cada hora se estiver em Gravidade Zero ou qualquer situação onde possa sofrer enjoo por movimento (se ingeriu uma refeição completa nesta hora, recebe redutor de -2 no teste; remédios contra náusea conferem +2). Se fracassar, vomita durante 25-HT segundos e sofre Per-5, DX-5 e IQ-5, e também não pode se Concentrar; ao final, perde 1 PF e perde os benefícios de remédios ou alimentos ingeridos."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 10) { lblDescricao.Text = "Teste de Vont a cada 2 hs de inatividade. Se tiver sucesso, se mantém acordado com AC-2, DX-2 e IQ-2; se fracassar, adormece até ser acordado ou completar um período completo de sono."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 11) cbxTipoAtribulacao.SelectedIndex = 12;
            else if (cbxTipoAtribulacao.SelectedIndex == 12) { lblDescricao.Text = "Se estiver em pé ou sentado, cai. Perde 1 PF por minuto.\n\nAtribui bonus de +3 em Interrogação ou Intimidação. Hiperalgia dobra esses valores.\n\nPenalidades: DX-3 e IQ-3."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 13) { lblDescricao.Text = "Teste de Vont antes de cada teste de habilidade. Em caso de sucesso, sofre 2d segundos de desorientação e -2 nos testes de habilidades. Se fracassar, alucina por 1d minutos e a penalidade é de -5.\n\nFalha Crítica: desvairamento completo por 3d minutos!"; }
            else if (cbxTipoAtribulacao.SelectedIndex == 14) { lblDescricao.Text = "DX-5, IQ-5 e Per-5 e fracasso automático em qualquer manobra Concentrar.\nAo final do acesso, perde 1 PF e perde os benefícios de remédios ou alimentos ingeridos."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 15) { lblDescricao.Text = "Se estiver completamente sem ar, perde 1 PF/seg.\nSe estiver se afogando após fracassar em Natação, faz um teste contra o NH a cada 5 seg; se fracassar, perde 1 PF. Com 0 PF, 1 teste de Vont/seg para se manter consciente e provavelmente irá morrer se não for resgatado. Independente de PF ou PV, morre após 4 seg sem ar.\nSe conseguir ar puro antes de morrer, para de perder PF e começa a recuperar PF em velocidade normal; se estiver inconsciente, acorda ao chegar a 1 PF.\nObs: Teste de Primeiros Socorros-2 para remover água dos pulmões da vítima.\nSe ficou mais de dois minutos sem ar: teste de HT para evitar danos cerebrais (-1 no IQ)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 16) { lblDescricao.Text = "Cai ao chão, não consegue falar ou pensar com clareza nem fazer nada. Ao final perde 1d PF."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 17) { lblDescricao.Text = "Como em Agonia, porém aqui nem Hiperalgia ou Hipoalgia fazem efeito.\nAtribui bonus de +3 em testes de Influência para quem se oferecer para continuar a Atribulação. Incapaza de Sentir Prazer é imune ao Êxtase."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 18) { lblDescricao.Text = "Personagem desmaia, como se tivesse sofrido dano."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 19) { lblDescricao.Text = "Fica consciente e continua de pé ou como estava antes, mas não consegue fazer mais nada. Se for esbofeteado ou sacudido, recupera-se no próximo turno."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 20) { lblDescricao.Text = "Não consegue se mover e pode cair ao chão, mas permanece consciente e pode usar Vantagens ou Mágicas que não exigem fala ou movimentação."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 21) cbxTipoAtribulacao.SelectedIndex = 22;
            else if (cbxTipoAtribulacao.SelectedIndex == 22) { lblDescricao.Text = "PV cai imediatamente para -1xPVInicial, e a vítima morrerá em PVInicial/3 minutos, a não ser que seja ressuscitada (Primeiros Socorros/NT7+ -4). Se sobreviver, volta ao PV que tinha antes do ataque ou a 0 PV, o que for pior, e recupera PV normalmente.\nTolerância a Ferimentos (Difuso, Homogêneo ou Sem Orgãos Vitais) confere imunidade a esta atribulação."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 23) { lblDescricao.Text = "Desfalece como se tivesse sido levado a -1xPVInicial e desmaiado.\nTeste de HT para acordar após 12 horas; se fracassar precisará de tratamento médico, e até receber tratamento, deverá realizar um teste de HT a cada 12 horas, e morrerá em caso de fracasso."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 24) cbxTipoAtribulacao.SelectedIndex = 25;
            else if (cbxTipoAtribulacao.SelectedIndex == 25) { lblDescricao.Text = "Reduz temporariamente a ST em 2, reduzindo também o dano e a BC.\n\nAtenção: NÂO afeta PV."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 26) { lblDescricao.Text = "Reduz temporariamente a ST em 4, reduzindo também o dano e a BC.\n\nAtenção: NÂO afeta PV."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 27) { lblDescricao.Text = "Reduz temporariamente a HT em 2.\n\nAtenção: NÂO afeta Velocidade Básica e PF."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 28) { lblDescricao.Text = "Reduz temporariamente a HT em 4.\n\nAtenção: NÂO afeta Velocidade Básica e PF."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 29) { lblDescricao.Text = "Reduz temporariamente a DX em 1.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 30) { lblDescricao.Text = "Reduz temporariamente a DX em 2.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 31) { lblDescricao.Text = "Reduz temporariamente a DX em 3.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 32) { lblDescricao.Text = "Reduz temporariamente a IQ em 1, reduzindo também WI e PE.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 33) { lblDescricao.Text = "Reduz temporariamente a IQ em 2, reduzindo também WI e PE.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 34) { lblDescricao.Text = "Reduz temporariamente a IQ em 3, reduzindo também WI e PE.\n\nTodos os NH das perícias baseadas nesse atributo sofrerão a mesma redução."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 35) cbxTipoAtribulacao.SelectedIndex = 36;
            else if (cbxTipoAtribulacao.SelectedIndex == 36) { lblDescricao.Text = "Produz temporariamente a Desvantagem citada até o nível especificado (se possui níveis)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 37) { lblDescricao.Text = "Produz temporariamente a Desvantagem citada até o nível especificado (se possui níveis)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 38) { lblDescricao.Text = "Produz temporariamente a Desvantagem citada até o nível especificado (se possui níveis)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 39) { lblDescricao.Text = "Produz temporariamente a Desvantagem citada até o nível especificado (se possui níveis)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 40) { lblDescricao.Text = "Remove ou reduz temporariamente o nível da Vantagem citada."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 41) { lblDescricao.Text = "Remove ou reduz temporariamente o nível da Vantagem citada."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 42) { lblDescricao.Text = "Remove ou reduz temporariamente o nível da Vantagem citada."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 43) { lblDescricao.Text = "Remove ou reduz temporariamente o nível da Vantagem citada."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 44) { lblDescricao.Text = "Produz temporariamente a Vantagem citada (até o nível especificado, se possui níveis)."; }
            else if (cbxTipoAtribulacao.SelectedIndex == 45) { lblDescricao.Text = "Produz temporariamente a Vantagem citada (até o nível especificado, se possui níveis)."; }
            //else if (cbxTipoAtribulacao.SelectedIndex == 44) { lblDescricao.Text = ""; lblCusto.Text = "/nivel"; }

            mult = Convert.ToDecimal(cbxTipoAtribulacao.Text.Split('[', ']')[1].Replace("%", "")) / 100 + 1;

            if (cbxTipoAtribulacao.SelectedIndex > 23)
            {
                ckAtordoamento.Visible = true;
                ckCumulativo.Visible = true;
            }
            else
            {
                ckAtordoamento.Visible = false;
                ckCumulativo.Visible = false;
            }

            if (cbxTipoAtribulacao.SelectedIndex > 0)
                lblDescricao.Text = lblDescricao.Text + "\n\nDura um número de minutos igual à margem de falha no teste de HT.";

            custoBase = nudNivel.Value * 10;
            lblCustoBase.Text = custoBase.ToString();

            if (nudNivel.Value > 1)
                lblRolagem.Text = "HT-" + (nudNivel.Value - 1) + " + RD";
            else
                lblRolagem.Text = "HT + RD";

            foreach (TabPage t in tabControl1.TabPages)
            {
                foreach (Control c in t.Controls)
                {
                    if (c is CheckBox)
                    {
                        if ((c as CheckBox).Checked == true)
                        {
                            somaTabPages = somaTabPages + Convert.ToInt16(c.Text.Split('[', ']')[1].Replace("%", ""));
                        }
                    }
                }
            }
            mult = mult + (somaTabPages / 100);

            if (ckAtordoamento.Checked == true)
                mult = mult + 0.1m;

            if (ckCumulativo.Checked == true)
                mult = mult + 4;

            //lblCusto.Text = (custoBase * mult).ToString().Split(',')[0] + " (" + ((mult - 1) * 100).ToString().Split(',')[0] + "%)";
            lblCusto.Text = (custoBase * mult).ToString().Split(',')[0];
        }
    }
}

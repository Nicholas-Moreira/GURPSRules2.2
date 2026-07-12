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
    public partial class formFadiga : Form
    {
        decimal pfOriginal = 1;
        public formFadiga()
        {
            InitializeComponent();

            /*
             * Configura o ComboBox para exibir itens coloridos e em negrito.
             * IMPORTANTE!! Esse tipo de combo não pode ser DropDownList, senão dá um pau fudido!
             */
            cbxItem.DrawMode = DrawMode.OwnerDrawFixed;
            nudHT_ValueChanged(null, null);
            cbxItem.SelectedIndex = 1;
        }

        private void cbxItem_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font font = cbxItem.Font;
            font = new Font(font, FontStyle.Bold);

            /*
             * Sem a próxima linha, o texto continua se redesenhando a cada passada do mouse 
             */
            e.DrawBackground();

            string text = cbxItem.Items[e.Index].ToString();
            if (text.Substring(0, 2) == "--")
            {
                e.Graphics.DrawString(text, font, Brushes.Blue, e.Bounds);
            }
            else
            {
                e.Graphics.DrawString(text, cbxItem.Font, Brushes.Black, e.Bounds);
            }
        }

        private void cbxItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxItem.SelectedIndex == 0) cbxItem.SelectedIndex = 1;
            else if (cbxItem.SelectedIndex == 1)
            {
                tbxDesc.Text = "Divida Deslocamento, Esquiva e ST pela metade, arredondado para cima. Não afeta PV e dano.";
                nudPFPerda.Value = Math.Truncate((pfOriginal / 3) - 1);
            }
            else if (cbxItem.SelectedIndex == 2)
            {
                tbxDesc.Text = "A partir deste ponto, cada PF perdido resulta na perda de 1 PV, podendo levar o personagem à morte.\n\nPara fazer qualquer coisa diferente de falar, role um teste de Vontade; em caso de sucesso, o personagem age normalmente; se fracassar, cai por esgotamento e não pode fazer mais nada até alcançar um PF positivo.\n\nEm caso de Falha Crítica, role HT: se falhar, o PdJ sofre uma parada cardíaca!";
                nudPFPerda.Value = 0;
            }
            else if (cbxItem.SelectedIndex == 3)
            {
                tbxDesc.Text = "O personagem perde a consciência e começa a recuperar PF normalmente até alcançar um valor positivo de PF.";
                nudPFPerda.Value = pfOriginal * -1;
            }
            else if (cbxItem.SelectedIndex == 4) cbxItem.SelectedIndex = 5;
            else if (cbxItem.SelectedIndex == 5) tbxDesc.Text = "Qualquer batalha que dure mais de 10 segundos custa PF. Ao final do combate, aplique o seguinte custo:\n\n*Sem Carga: 1 PF\n*Carga Leve: 2 PF\n*Carga Média: 3 PF\n*Carga Pesada: 4 PF\n*Carga Muito Pesada: 5 PF\n\nObservações:\n*Um dia quente adiciona +1 PF ao custo acima, ou +2 PF para quem estiver utilizando armadura de placas, sobretudo, etc.\n*Personagens \"Fora de Forma\" perdem PF com o dobro da velocidade normal, enquanto personagens \"Muito Fora de Forma\", além disso, recuperam PF no dobro do tempo normal! ";
            else if (cbxItem.SelectedIndex == 6) tbxDesc.Text = "Aplique o seguinte custo por hora de Caminhada em estrada:\n*Sem Carga: 1 PF\n*Carga Leve: 2 PF\n*Carga Média: 3 PF\n*Carga Pesada: 4 PF\n*Carga Muito Pesada: 5 PF\n\nObservações:\n*Um dia quente adiciona +1 PF ao custo acima, ou +2 PF para quem estiver utilizando armadura de placas, sobretudo, etc.\n*Personagens \"Fora de Forma\" perdem PF com o dobro da velocidade normal, enquanto personagens \"Muito Fora de Forma\", além disso, recuperam PF no dobro do tempo normal! ";
            else if (cbxItem.SelectedIndex == 7) tbxDesc.Text = "Carregar mais que Carga Muito Pesada ou empurrar/puxar algo muito pesado custa 1 PF por segundo.";
            else if (cbxItem.SelectedIndex == 8) tbxDesc.Text = "Funciona mediante teste de Vontade: o gasto de 1 PF aumenta em 5% as capacidades. Se o personagem estiver fatigado, sofre penalidade igual a quantidade de PF perdida; acrescente +5 se estiver motivado por medo, raiva ou envolvimento de um ente querido (normalmente quando fracassar numa Verificação de Pânico ou teste de AC, ou se foi vítima de uma Intimidação bem-sucedida). Ocusto em PF ocorre, independentemente de sucesso ou fracasso. Além disso, o personagem ainda pode fracassar no teste que requer esforço adicional. Ações instantâneas (ex. Arremesso) custam 1 PF por tentativa. Sucesso Decisivo elimina o custo do esforço adicional; Falha Crítica: perde PV = PF usado na tentativa, e a tarefa fracassa automaticamente (se o resultado for 18, faça teste de HT para não adquirir uma Desvantagem temporária adequada à tarefa; um resultado muito ruim pode provocar uma lesão permanente!).";
            else if (cbxItem.SelectedIndex == 9) tbxDesc.Text = "A cada 15 segundos de corrida em disparada ou natação ritmada, role HT (ou Corrida/Natação, o que for maior) para evitar perder 1 PF. A cada 1 seg nadando em velocidade máxima, teste entre o maior valor entre ST e Nh em Natação; se fracassar, o personagem perde 1 PF (2 PF, se estiver \"Fora de Forma\", ou 3 PF se for \"Muito Fora de Forma\").";
            else if (cbxItem.SelectedIndex == 10) cbxItem.SelectedIndex = 11;
            else if (cbxItem.SelectedIndex == 11) tbxDesc.Text = "Se uma das três refeições por dia for pulada, adicione 1 PF gasto. Este ponto gasto, porém, só é recuperado com 1 dia completo de descanso; cada dia de descanso compensa 3 refeições perdidas.";
            else if (cbxItem.SelectedIndex == 12) tbxDesc.Text = "O necessário é 2 litros de água por dia (3 litros em climas quentes, 5 litros no calor do deserto). Se beber menos que o necessário, perde 1 PF/8hs; menos que 1 litro num dia, perde-se 1 PF e um PV adicional por dia. O PF perdido por sede só é recuperado com descanso e água em abundância.";
            else if (cbxItem.SelectedIndex == 13) cbxItem.SelectedIndex = 14;
            else if (cbxItem.SelectedIndex == 14) tbxDesc.Text = "Se ficar acordado mais tempo que um dia normal (16hs), perde 1 PF se não dormir, mais 1 PF a cada 4hs que continuar acordado. Se perder mais da metade do PF em função da perda de sono, deve fazer teste de Vont a cada duas horas de inatividade: em caso de fracasso, adormece; em caso de sucesso, continua acordado com DX-2, IQ-2 e AC-2. Se estiver com menos de 1/3 do PFInicial devido a sono perdido, o teste precisa ser a cada 30min de inatividade ou a cada 2hs de ação. Personagens com Dorminhoco sofrem -1 adicional.";
            else if (cbxItem.SelectedIndex == 15) tbxDesc.Text = "Se dormir menos tempo que seu período completo de sono, subtraia o DOBRO das horas de sono perdidas do tempo útil (normalmente, 16hs) para determinar quanto tempo poderá ficar acordado. Ex.: Um PdJ com período de sono de 8hs que dormiu apenas 6hs sofrerá os efeitos de carência de sono após 12hs acordado.";
            else if (cbxItem.SelectedIndex == 16) cbxItem.SelectedIndex = 17;
            else if (cbxItem.SelectedIndex == 17) tbxDesc.Text = "O PF perdido normalmente é recuperado à razão de 1 PF/10 min de descanso. Comer uma refeição decente permite ganhar 1 PF adicional. Fadiga provocada por sono só é recuperada por um período completo de sono (1 PF/hora). Fadiga perdida por fome ou desidratação também só é recuperada com comida e água.";
            else tbxDesc.Text = "";
        }

        private void nudHT_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if ((sender as NumericUpDown).Name == "nudST")
                {
                    nudPV.Value = nudST.Value;
                }
                else if ((sender as NumericUpDown).Name == "nudIQ")
                {
                    nudVont.Value = nudIQ.Value;
                    nudPer.Value = nudIQ.Value;
                }
                else if ((sender as NumericUpDown).Name == "nudHT")
                {
                    nudPF.Value = nudHT.Value;
                }
            }
            catch { }

            lblST.Text = nudST.Value.ToString();
            lblDX.Text = nudDX.Value.ToString();
            lblIQ.Text = nudIQ.Value.ToString();
            lblHT.Text = nudHT.Value.ToString();
            lblPV.Text = nudPV.Value.ToString();
            lblVont.Text = nudVont.Value.ToString();
            lblPer.Text = nudPer.Value.ToString();
            lblVBOriginal.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
            lblDeslOriginal.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
            lblDanoOriginal.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
            lblVB.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
            lblDesl.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
            lblDano.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
            lblEsquivaOriginal.Text = lblEsquiva.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3).ToString();

            nudPFPerda.Maximum = nudPF.Value;
            nudPFPerda.Minimum = (nudPF.Value * -1) - 1;
            nudPFPerda.Value = nudPF.Value;
            pfOriginal = nudPF.Value;
        }

        private void nudPFPerda_ValueChanged(object sender, EventArgs e)
        {
            decimal umterco = (pfOriginal / 3);

            if (nudPFPerda.Value >= umterco)
            {
                lblST.Text = nudST.Value.ToString();
                lblDX.Text = nudDX.Value.ToString();
                lblIQ.Text = nudIQ.Value.ToString();
                lblHT.Text = nudHT.Value.ToString();
                lblPV.Text = nudPV.Value.ToString();
                lblVont.Text = nudVont.Value.ToString();
                lblPer.Text = nudPer.Value.ToString();
                lblVBOriginal.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
                lblDeslOriginal.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
                lblDanoOriginal.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
                lblVB.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
                lblDesl.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
                lblDano.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
                lblEsquivaOriginal.Text = lblEsquiva.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3).ToString();
                lblSituacao.ForeColor = lblPV.ForeColor = lblST.ForeColor = lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Navy;
                lblSituacao.Text = "Consciente";
                cbxItem.SelectedIndex = -1;
            }
            else if (nudPFPerda.Value < umterco && nudPFPerda.Value > 0)
            {
                lblST.Text = Math.Ceiling(nudST.Value / 2).ToString();
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblST.ForeColor = lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblPV.ForeColor = Color.Navy;
                lblSituacao.ForeColor = Color.Goldenrod;
                lblSituacao.Text = "Muito cansado";
                cbxItem.SelectedIndex = 1;
            }
            else if (nudPFPerda.Value <= 0 && nudPFPerda.Value > (-1 * pfOriginal))
            {
                lblST.Text = Math.Ceiling(nudST.Value / 2).ToString();
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblPV.Text = (nudPV.Value + nudPFPerda.Value).ToString();
                lblPV.ForeColor = lblST.ForeColor = lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.Crimson;
                lblSituacao.Text = "Prestes a desmaiar";
                cbxItem.SelectedIndex = 2;
            }
            else if (nudPFPerda.Value <= (-1 * pfOriginal))
            {
                lblST.Text = Math.Ceiling(nudST.Value / 2).ToString();
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblPV.Text = (nudPV.Value + nudPFPerda.Value).ToString();
                lblPV.ForeColor = lblST.ForeColor = lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.DarkRed;
                lblSituacao.Text = "Inconsciente";
                cbxItem.SelectedIndex = 3;
            }
        }
    }
}

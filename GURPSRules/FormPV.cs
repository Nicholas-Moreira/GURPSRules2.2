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
    public partial class FormPV : Form
    {
        decimal pvOriginal = 1;
        public FormPV()
        {
            InitializeComponent();

            /*
 * Configura o ComboBox para exibir itens coloridos e em negrito.
 * IMPORTANTE!! Esse tipo de combo não pode ser DropDownList, senão dá um pau fudido!
 */
            cbxItem.DrawMode = DrawMode.OwnerDrawFixed;
            nudST_ValueChanged(null, null);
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
            else if (cbxItem.SelectedIndex == 1) tbxDesc.Text = "O personagem está cambaleando, devido aos ferimentos. Seu Deslocamento e Esquiva são reduzidos pela metade (arredondado para cima).";
            else if (cbxItem.SelectedIndex == 2) tbxDesc.Text = "Com zero ou menos PV, o personagem só consegue se manter consciente por pura força de vontade e adrenalina ou, se for uma máquina, ele mal consegue ficar em pé sem se desmantelar. Ele precisa rolar HT a cada turno para não perder a consciência.";
            else if (cbxItem.SelectedIndex == 3) tbxDesc.Text = "Se estiver com um número negativo de PV igual ao seu PV Inicial, (por exemplo -10 para um personagem com PV 10), o personagem está correndo risco de morte! Ele precisa de um sucesso num teste de HT para não morrer. Ele também deverá refazer esse teste sempre que alcançar um novo multiplicador negativo desse valor, ou seja, -2xPVInicial, -3xPVInicial e assim por diante. Se chegar a -5xPVInicial o personagem morre automaticamente.";
            else if (cbxItem.SelectedIndex == 4) cbxItem.SelectedIndex = 5;
            else if (cbxItem.SelectedIndex == 5) tbxDesc.Text = "Quando o personagem fica atordoado, suas defesas ativas sofrem -4 e ele é obrigado a realizar a manobra Fazer Nada em seu próximo turno. Ao final desse turno, ele pode fazer um teste de HT para tentar se recuperar. No caso de um fracasso, o personagem continua atordoado e novamente é obrigado a realizar a manobra Fazer Nada em seu próximo turno — quando novamente ele pode tentar se livrar do efeito, e assim por diante.";
            else if (cbxItem.SelectedIndex == 6) tbxDesc.Text = "Qualquer lesão que cause a perda de PV também causa \"choque\", uma penalidade aplicada sobre a DX, IQ e as perícias baseadas nesses atributos, mas apenas no próximo turno. Esta penalidade é de -1 para cada PV perdido, a menos que o personagem tenha 20 PV ou mais — a partir daí, a penalidade é de -1 para cada PVInicial/10 perdidos, arredondado para baixo. A penalidade devido ao choque não pode exceder -4, independentemente da quantidade de dano sofrido.";
            else if (cbxItem.SelectedIndex == 7) tbxDesc.Text = "Um ferimento grave é qualquer lesão que provoca uma perda de PV maior que o 1/2 do PVInicial do personagem. Se sofrer um ferimento grave no tronco, o personagem precisa fazer um teste de HT. Se fracassar, ele fica atordoado ou derrubado; no caso de uma margem de fracasso maior ou igual a 5, ele perde a consciência.";
            else if (cbxItem.SelectedIndex == 8) cbxItem.SelectedIndex = 9;
            else if (cbxItem.SelectedIndex == 9) tbxDesc.Text = "O personagem desperta automaticamente após 15 minutos.";
            else if (cbxItem.SelectedIndex == 10) tbxDesc.Text = "O personagem deve rolar um teste de HT/hora para tentar despertar. Quando conseguir um sucesso, ele pode agir normalmente. Ele não precisa fazer um novo teste de HT por segundo para permanecer consciente, a menos que sofra uma nova lesão. Mas como ele continua abaixo de 1/3 do PVInicial, seu Deslocamento e Esquiva continuam reduzidos à metade.";
            else if (cbxItem.SelectedIndex == 11) tbxDesc.Text = "O personagem está em maus lençóis. Ele tem direito a um único teste de HT para despertar após 12 horas. Se conseguir um sucesso, ele recobra a consciência e pode agir de acordo com as regras vistas anteriormente. Se fracassar, ele não recuperará a consciência sem tratamento médico. Além disso, até receber ajuda, ele deve fazer um novo teste de HT a cada 12 horas; se fracassar alguma vez, o personagem morre!";
            else if (cbxItem.SelectedIndex == 12) tbxDesc.Text = "O descanso permite que o personagem recupere PV perdidos, a não ser que o dano seja de um tipo específico que não pode ser curado naturalmente (v. Doenças, pág 442). O personagem deve fazer um teste de HT no final de cada dia de descanso e alimentação decente. Se conseguir um sucesso, ele recupera 1 PV. O Mestre pode impor uma penalidade a esse teste se as condições forem ruins, ou um bônus se as condições forem muito boas.";
            else tbxDesc.Text = "";
        }

        private void nudST_ValueChanged(object sender, EventArgs e)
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
            lblPF.Text = nudPF.Value.ToString();
            lblVont.Text = nudVont.Value.ToString();
            lblPer.Text = nudPer.Value.ToString();
            lblVBOriginal.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
            lblDeslOriginal.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
            lblDanoOriginal.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
            lblVB.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
            lblDesl.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
            lblDano.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
            lblEsquivaOriginal.Text = lblEsquiva.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3).ToString();

            nudPVPerda.Maximum = nudPV.Value;
            nudPVPerda.Minimum = (nudPV.Value * -10);
            nudPVPerda.Value = nudPV.Value;
            pvOriginal = nudPV.Value;
        }

        private void nudPVPerda_ValueChanged(object sender, EventArgs e)
        {
            decimal umterco = (pvOriginal / 3);

            if (nudPVPerda.Value >= umterco)
            {
                lblST.Text = nudST.Value.ToString();
                lblDX.Text = nudDX.Value.ToString();
                lblIQ.Text = nudIQ.Value.ToString();
                lblHT.Text = nudHT.Value.ToString();
                lblPF.Text = nudPF.Value.ToString();
                lblVont.Text = nudVont.Value.ToString();
                lblPer.Text = nudPer.Value.ToString();
                lblVBOriginal.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
                lblDeslOriginal.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
                lblDanoOriginal.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
                lblVB.Text = ((nudHT.Value + nudDX.Value) / 4).ToString();
                lblDesl.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4)).ToString();
                lblDano.Text = "GdP: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP + "\nGeB: " + Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GeB;
                lblEsquivaOriginal.Text = lblEsquiva.Text = (Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3).ToString();
                lblSituacao.ForeColor = lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Navy;
                lblSituacao.Text = "Ok";
                cbxItem.SelectedIndex = -1;
            }
            else if (nudPVPerda.Value < umterco && nudPVPerda.Value > 0)
            {
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.Goldenrod;
                lblSituacao.Text = "Cambaleante";
                cbxItem.SelectedIndex = 1;
            }
            else if (nudPVPerda.Value <= 0 && nudPVPerda.Value > (-1 * pvOriginal))
            {
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.Crimson;
                lblSituacao.Text = "A ponto de desmaiar";
                cbxItem.SelectedIndex = 2;
            }
            else if (nudPVPerda.Value <= (-1 * pvOriginal) && nudPVPerda.Value > (-5 * pvOriginal))
            {
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.DarkRed;
                lblSituacao.Text = "A ponto de morrer";
                cbxItem.SelectedIndex = 3;
            }
            else if (nudPVPerda.Value <= (-5 * pvOriginal) && nudPVPerda.Value > (-10 * pvOriginal))
            {
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.Black;
                lblSituacao.Text = "Inapelavelmente morto";
                cbxItem.SelectedIndex = 3;
            }
            else if (nudPVPerda.Value <= (-10 * pvOriginal))
            {
                lblDesl.Text = Math.Ceiling(((Math.Truncate((nudHT.Value + nudDX.Value) / 4)) / 2)).ToString();
                lblEsquiva.Text = Math.Ceiling((Math.Truncate((nudHT.Value + nudDX.Value) / 4) + 3) / 2).ToString();
                lblDesl.ForeColor = lblEsquiva.ForeColor = Color.Red;
                lblSituacao.ForeColor = Color.DarkGray;
                lblSituacao.Text = "Destruição completa do corpo";
                cbxItem.SelectedIndex = 3;
            }

        }
    }
}

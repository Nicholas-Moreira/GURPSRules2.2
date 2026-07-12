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
    public partial class FormPanico : Form
    {
        int modificador = 0;

        public FormPanico()
        {
            InitializeComponent();
            lblTemor_TextChanged(null, null);
            nudComplemento_ValueChanged(null, null);
        }

        private void nudDestemor_ValueChanged(object sender, EventArgs e)
        {
            lblDestemor.Text = "+" + nudDestemor.Value.ToString();
        }

        private void nudTemor_ValueChanged(object sender, EventArgs e)
        {
            lblTemor.Text = nudTemor.Value.ToString();
        }

        private void cbxCovardia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cbxCovardia.SelectedValue) > 0)
                MessageBox.Show("Apenas se a integridade física do personagem estiver em jogo");

            if (cbxCovardia.Text == "6")
                lblCovardia.Text = "-4";
            else if (cbxCovardia.Text == "9")
                lblCovardia.Text = "-3";
            else if (cbxCovardia.Text == "12")
                lblCovardia.Text = "-2";
            else if (cbxCovardia.Text == "15")
                lblCovardia.Text = "-1";
            else
                lblCovardia.Text = "0";
        }

        private void cbxXenofilia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cbxXenofilia.SelectedValue) > 0)
                MessageBox.Show("Apenas se estiver cofrontando monstros");

            if (cbxXenofilia.Text == "6")
                lblXenofilia.Text = "-4";
            else if (cbxXenofilia.Text == "9")
                lblXenofilia.Text = "-3";
            else if (cbxXenofilia.Text == "12")
                lblXenofilia.Text = "-2";
            else if (cbxXenofilia.Text == "15")
                lblXenofilia.Text = "-1";
            else
                lblXenofilia.Text = "0";
        }

        private void ckVenturoso_CheckedChanged(object sender, EventArgs e)
        {
            if (ckVenturoso.Checked == true)
                lblVenturoso.Text = "+1";
            else
                lblVenturoso.Text = "0";
        }

        private void ckPropositoMaior_CheckedChanged(object sender, EventArgs e)
        {
            if (ckPropositoMaior.Checked == true)
            {
                MessageBox.Show("Apenas se estiver confrontando ameaças às quais jurou combater");

                lblPropositoMaior.Text = "+1";
            }
            else
                lblPropositoMaior.Text = "0";
        }

        private void ckPacifico_CheckedChanged(object sender, EventArgs e)
        {
            if (ckPacifico.Checked == true)
                lblPacifico.Text = "+6";
            else
                lblPacifico.Text = "0";
        }

        private void ckSemViolencia_CheckedChanged(object sender, EventArgs e)
        {
            if (ckSemViolencia.Checked == true)
                lblSemViolencia.Text = "+2";
            else
                lblSemViolencia.Text = "0";
        }

        private void ckDependente_CheckedChanged(object sender, EventArgs e)
        {
            if (ckDependente.Checked == true)
                lblDependente.Text = "-6";
            else
                lblDependente.Text = "0";
        }

        private void rbReflexos_CheckedChanged(object sender, EventArgs e)
        {
            if (rbReflexos.Checked == true)
                lblReflexos.Text = "+2";
            else if (rbParalisia.Checked == true)
                lblReflexos.Text = "-2";
            else
                lblReflexos.Text = "0";
        }

        private void ckMutilado_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMutilado.Checked == true)
                lblMutilacao.Text = "-1";
            else if (rbMuitoMutilado.Checked == true)
                lblMutilacao.Text = "-2";
            else if (rbMutilacaoEspantosa.Checked == true)
                lblMutilacao.Text = "-3";
            else
                lblMutilacao.Text = "0";
        }

        private void ckEmCombate_CheckedChanged(object sender, EventArgs e)
        {
            if (ckEmCombate.Checked == true)
                lblEmCombate.Text = "+5";
            else
                lblEmCombate.Text = "0";
        }

        private void nudMonstro_ValueChanged(object sender, EventArgs e)
        {
            lblMonstro.Text = nudMonstro.Value.ToString();
        }

        private void rb1Monstro_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMonstro5.Checked == true)
                lblQtMonstros.Text = "-1";
            else if (rbMonstro10.Checked == true)
                lblQtMonstros.Text = "-2";
            else if (rbMonstro20.Checked == true)
                lblQtMonstros.Text = "-3";
            else if (rbMonstro50.Checked == true)
                lblQtMonstros.Text = "-4";
            else if (rbMonstro100.Checked == true)
                lblQtMonstros.Text = "-5";
            else
                lblQtMonstros.Text = "0";
        }

        private void rbContato_CheckedChanged(object sender, EventArgs e)
        {
            if (rbContato.Checked == true)
                lblContato.Text = "-1";
            else if (rbTerror100m.Checked == true)
                lblContato.Text = "+1";
            else if (rbTerrorRemotamente.Checked == true)
                lblContato.Text = "+3";
            else
                lblContato.Text = "0";
        }

        private void ckIsolado_CheckedChanged(object sender, EventArgs e)
        {
            if (ckIsolado.Checked == true)
                lblIsolado.Text = "-1";
            else
                lblIsolado.Text = "0";
        }

        private void ckNoite_CheckedChanged(object sender, EventArgs e)
        {
            if (ckNoite.Checked == true)
                lblNoite.Text = "-1";
            else
                lblNoite.Text = "0";
        }

        private void ckSozinho_CheckedChanged(object sender, EventArgs e)
        {
            if (ckSozinho.Checked == true)
                lblSozinho.Text = "-2";
            else
                lblSozinho.Text = "0";
        }

        private void ckExperiencia_CheckedChanged(object sender, EventArgs e)
        {
            if (ckExperiencia.Checked == true)
                lblExperiencia.Text = "+1";
            else
                lblExperiencia.Text = "0";
        }

        private void ckExposicao_CheckedChanged(object sender, EventArgs e)
        {
            if (ckExposicao.Checked == true)
                lblExposicao.Text = "+1";
            else
                lblExposicao.Text = "0";
        }

        private void nudRelatorio_ValueChanged(object sender, EventArgs e)
        {
            lblRelatorio.Text = "+" + nudRelatorio.Value.ToString();
        }

        private void ckFleuma_CheckedChanged(object sender, EventArgs e)
        {
            if (ckFleuma.Checked == true)
                MessageBox.Show("Personagens com a vantagem Fleuma são isentos de Verificações de Pânico!");

            ckFleuma.Checked = false;
        }

        private void lblTemor_TextChanged(object sender, EventArgs e)
        {
            int mod = 0;
            int valor = 0;

            foreach (GroupBox gb in this.Controls.OfType<GroupBox>())
            {
                foreach (Label lbl in gb.Controls.OfType<Label>())
                {
                    if (lbl.ForeColor == SystemColors.ControlDarkDark)
                    {
                        int.TryParse(lbl.Text, out valor);
                        mod = mod + valor;
                    }
                }

                foreach (Panel pn in gb.Controls.OfType<Panel>())
                {
                    foreach (Label lbl in pn.Controls.OfType<Label>())
                    {
                        if (lbl.ForeColor == SystemColors.ControlDarkDark)
                        {
                            int.TryParse(lbl.Text, out valor);
                            mod = mod + valor;
                        }
                    }
                }
            }

            Gurps.TrataLabel(mod, lblModificador);
        }

        private void nudComplemento_ValueChanged(object sender, EventArgs e)
        {
            int indice = Convert.ToInt16(nudComplemento.Value + nudFracasso.Value);
            lblIndice.Text = indice.ToString();

            if (indice <= 5)
                pnResultado.BackColor = Color.PaleGreen;
            else if ((indice >= 6) && (indice <= 11))
                pnResultado.BackColor = Color.Khaki;
            else if ((indice >= 12) && (indice <= 16))
                pnResultado.BackColor = Color.Coral;
            else if ((indice >= 17) && (indice <= 20))
                pnResultado.BackColor = Color.OrangeRed;
            else if ((indice >= 21) && (indice <= 30))
                pnResultado.BackColor = Color.IndianRed;
            else
                pnResultado.BackColor = Color.Red;

            tbxResultado.BackColor = pnResultado.BackColor;

            if (indice <= 5)
                tbxResultado.Text = "Atordoado por um segundo. Depois se recupera automaticamente.";
            else if ((indice == 6) || (indice == 7))
                tbxResultado.Text = "Atordoado por um segundo. A cada segundo depois disso, faz um teste contra Vontade (não-modificada) para sair do atordoamento.";
            else if ((indice == 8) || (indice == 9))
                tbxResultado.Text = "Atordoado por um segundo. A cada segundo depois disso, faz um teste contra a Vontade, mais qualquer bônus ou penalidades que teve no teste original para sair do atordoamento.";
            else if (indice == 10)
                tbxResultado.Text = "Atordoado por 1d segundo. A cada segundo depois disso, faz um teste contra a vontade, mais qualquer bônus ou penalidades que teve no teste original para sair do atordoamento.";
            else if (indice == 11)
                tbxResultado.Text = "Atordoado por 2d segundos. A cada segundo depois disso, faz um teste contra a vontade, mais qualquer bônus ou penalidades que teve no teste original para sair do atordoamento.";
            else if (indice == 12)
                tbxResultado.Text = "Acesso de vômito. Trate isso como ânsia por 25-HT segundos e, depois disso, a cada segundo, o personagem faz um teste contra HT para se recuperar (v. pag.428). Ansia: O personagem está com ânsia de vômito, e sofre -5 em DX, IQ e Per, além de fracassar em qualquer manobra que envolva Concentrar. No final do acesso, perde 1 PF. Também perde os benefícios de refeições ou medicamentos orais tomados recentemente.";
            else if (indice == 13)
                tbxResultado.Text = "Adquire uma nova Peculiaridade mental. Essa é a única maneira de se adquirir uma nova Peculiaridade.";
            else if ((indice == 14) || (indice == 15))
                tbxResultado.Text = "Perde 1d PF e fica atordoado por 1d segundo. A cada segundo depois disso, faz um teste contra a vontade, mais qualquer bônus ou penalidades que teve no teste original para sair do atordoamento.";
            else if (indice == 16)
                tbxResultado.Text = "Atordoado por 1d segundo. A cada segundo depois disso, faz um teste contra a vontade, mais qualquer bônus ou penalidades que teve no teste original para sair do atordoamento. Também adquire uma nova Pecualiaridade mental.";
            else if (indice == 17)
                tbxResultado.Text = "Desmaia por 1d minuto. Depois disso, a cada segundo, faz um teste contra HT para se recuperar.";
            else if (indice == 18)
                tbxResultado.Text = "Desmaia por 1d minuto. Faz um teste de HT imediatamente. Em caso de fracasso, sofre 1 ponto de dano ao cair.";
            else if (indice == 19)
                tbxResultado.Text = "Desmaio grave de 2d minutos. A cada minuto depois disso, faz um teste de HT para se recuperar. Também sofre um ferimento de 1 ponto de dano.";
            else if (indice == 20)
                tbxResultado.Text = "Desmaio de 4d minutos e quase entra em choque. Além disso perde 1d PV.";
            else if (indice == 21)
                tbxResultado.Text = "Pânico. O personagem corre erraticamente gritando, senta e chora, ou faz alguma outra igualmente sem sentido durante 1d minuto. Ao final desse período, faz um teste contra Vontade (não-modificada) para se recuperar.";
            else if (indice == 22)
                tbxResultado.Text = "Adquire uma Fantasia de -10 pontos (v. pag.139).";
            else if (indice == 23)
                tbxResultado.Text = "Adquire uma Fobia de -10 pontos (v. pag.140) ou outra desvantagem mental de -10 pontos.";
            else if (indice == 24)
                tbxResultado.Text = "Ocorre um grande efeito físico definido pelo Mestre: o cabelo do personagem fica branco, ele envelhece 5 anos numa noite, fica parcialmente surdo, etc. Em termos de regras, ele adquire -15 pontos em desvantagens físicas (-3 pontos para cada ano de envelhecimento).";
            else if (indice == 25)
                tbxResultado.Text = "Se o personagem já tem alguma Fobia ou outra desvantagem mental relacionada ao incidente, o número de autocontrole da desvantagem piora uma categoria. Se ele não possuir nenhuma desvantagem relacionada, ou se o número de autocontrole já for 6, ele adquire uma nova Fobria de -10 pontos ou outra desvantagem mental de -10 pontos.";
            else if (indice == 26)
                tbxResultado.Text = "Desmaia por 1d minuto. Faz um teste de HT imediatamente. Em caso de fracasso, sofre 1 ponto de dano ao cair. Também adquire uma Fantasia de -10 pontos (v. pag.139).";
            else if (indice == 27)
                tbxResultado.Text = "Desmaia por 1d minuto. Faz um teste de HT imediatamente. Em caso de fracasso, sofre 1 ponto de dano ao cair. Também adquire uma Fobia de -10 pontos (v. pag.140) ou outra desvantagem mental de -10 pontos.";
            else if (indice == 28)
                tbxResultado.Text = "Coma leve. O personagem perde a consciência e faz um teste contra a HT a cada 30 minutos para se recuperar. Quando o personagem recobrar os sentidos, durante 6 horas, todos os seus testes de perícias de atributos recebem -2 de penalidade.";
            else if (indice == 29)
                tbxResultado.Text = "Coma. O personagem fica inconsciente por 1d hora. Depois disso, ele faz um teste contra a HT. Em caso de fracasso, ele permanece em coma por mais 1d hora, e assim por diante. Quando o personagem recobrar os sentidos, durante 6 horas, todos os seus testes de perícias de atributos recebem -2 de penalidade.";
            else if (indice == 30)
                tbxResultado.Text = "Catatonia. O personagem fica olhando para o vazio por 1d dia. Depois disso, ele faz um teste contra a HT. Em caso de fracasso ele permanece catatônico por mais 1d dia e assim por diante. Se não receber cuidados médicos, ele perde 1 PV no primeiro dia, 2 PV no segundo dia, e assim por diante. Se o personagem sobreviver e despertar, todos os seus testes de perícia e de atributo sofrem uma penalidade de -2 durante um número de dias igual à duração do estado catatônico.";
            else if (indice == 31)
                tbxResultado.Text = "Ataque apoplético. O personagem perde o controle do seu corpo e cai, numa crise que dura 1d minuto e custa 1d PF. Além disso, também faz um teste contra HT. Em caso de fracasso, ele sofre 1d ponto de dano. No caso de Falha Crítica, perde 1 de HT permanentemente.";
            else if (indice == 32)
                tbxResultado.Text = "Uma pontada de dor. O personagem cai e sofre 2d pontos de dano na forma de um leve derrame ou colapso cardíaco.";
            else if (indice == 33)
                tbxResultado.Text = "Pânico total. O personagem perde o controle e pode fazer qualquer coisa (o Mestre joga 3d; quanto maior o resultado, mais inútil será sua reação). Por exemplo, ele pode saltar de um penhasco para evitar o monstro. Se ele sobreviver à sua primeira reação, pode fazer outro teste contra Vontade para se recuperar do pânico. Em caso de fracasso, o Mestre joga outra reação de pânico, e assim por diante.";
            else if (indice == 34)
                tbxResultado.Text = "Adquire uma Fantasia de -15 pontos (v. pag.139).";
            else if (indice == 35)
                tbxResultado.Text = "Adquire uma Fobia de -15 pontos (v. pag.140) ou outra desvantagem mental de -15 pontos.";
            else if (indice == 36)
                tbxResultado.Text = "Ocorre um grande efeito físico definido pelo Mestre: o cabelo do personagem fica branco, ele envelhece 5 anos numa noite, fica parcialmente surdo, etc. Em termos de regras, ele adquire -20 pontos em desvantagens físicas (-4 pontos para cada ano de envelhecimento).";
            else if (indice == 37)
                tbxResultado.Text = "Ocorre um grande efeito físico definido pelo Mestre: o cabelo do personagem fica branco, ele envelhece 5 anos numa noite, fica parcialmente surdo, etc. Em termos de regras, ele adquire -30 pontos em desvantagens físicas (-6 pontos para cada ano de envelhecimento).";
            else if (indice == 38)
                tbxResultado.Text = "Coma. O personagem fica inconsciente por 1d hora. Depois disso, ele faz um teste contra a HT. Em caso de fracasso, ele permanece em coma por mais 1d hora, e assim por diante. Quando o personagem recobrar os sentidos, durante 6 horas, todos os seus testes de perícias de atributos recebem -2 de penalidade. Também adquire uma Fantasia de -15 pontos (v. pag.139).";
            else if (indice == 39)
                tbxResultado.Text = "Coma. O personagem fica inconsciente por 1d hora. Depois disso, ele faz um teste contra a HT. Em caso de fracasso, ele permanece em coma por mais 1d hora, e assim por diante. Quando o personagem recobrar os sentidos, durante 6 horas, todos os seus testes de perícias de atributos recebem -2 de penalidade. Também adquire uma Fobia de -15 pontos (v. pag.140) ou outra desvantagem mental de -15 pontos.";
            else if (indice >= 40)
                tbxResultado.Text = "Coma. O personagem fica inconsciente por 1d hora. Depois disso, ele faz um teste contra a HT. Em caso de fracasso, ele permanece em coma por mais 1d hora, e assim por diante. Quando o personagem recobrar os sentidos, durante 6 horas, todos os seus testes de perícias e atributos recebem -2 de penalidade. Também adquire uma Fobia de -15 pontos (v. pag.140) ou outra desvantagem mental de -15 pontos. A vítima também perde 1 ponto de IQ permanentemente, reduzindo automaticamente em 1 o NH de todas as perícias baseadas em IQ, incluindo as mágicas.";

        }
    }
}

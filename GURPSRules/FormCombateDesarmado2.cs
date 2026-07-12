using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormCombateDesarmado2 : Form
    {
        public FormCombateDesarmado2()
        {
            InitializeComponent();

            nudSTSoco_ValueChanged(nudSTSoco, null);

            lblGolpeLetalChute.Text = lblGolpeLetalSoco.Text = "É um golpe que concentra toda a força em um único ponto: um dedo do pé, " +
                "alguns dedos esticados, etc.\nEsse é uma opção válida para qualquer soco ou chute com Caratê. Como é Perf, pode visar " +
                "olhos ou órgãos vitais!\nAplique a regra de Machucando-se (pág. 379) se o alvo tiver RD 1+ (não RD 3+).";

            lblObsSegurar.Text = "É feito um Ataque normal, e o oponente pode se defender normalmente.\n\nEm caso de sucesso, o personagem segurou o objeto desejado, " +
                "e nos turnos seguintes pode tentar tirá-lo do oponente, com uma Disputa de ST a cada tentativa.";

            nudEncontraoAtacante_ValueChanged(null, null);
        }

        private void nudSTSoco_ValueChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.Control controle = sender as System.Windows.Forms.Control;
            int somaMod = 0;
            int somaModPorDado = 0;
            String dano = "";
            String tipoDano = "Cont";
            lblGolpeLetalChute.Visible = lblGolpeLetalSoco.Visible = false;

            if (sender == nudSTSoco || sender == ckGolpeLetalSoco ||
                (controle?.Parent != null && controle.Parent.Name.IndexOf("soco", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                if (rbCarateDX.Checked == true || rbCarateDX1.Checked == true)
                {
                    ckGolpeLetalSoco.Enabled = true;
                }
                else
                {
                    ckGolpeLetalSoco.Enabled = false;
                    ckGolpeLetalSoco.Checked = false;
                }

                somaModPorDado = Gurps.SomarCustosMarcados(pnSoco, "dado", true);
                somaMod = Gurps.SomarCustosMarcados(pnSoco, "dado", false);

                dano = Gurps.DanoBasicoPorST(nudSTSoco.Value).GdP;
                dano = Gurps.AjustarDano(dano, somaMod, false);
                dano = Gurps.AjustarDano(dano, somaModPorDado, true);
                dano = Gurps.AjustarDano(dano, -1, false);
                if (ckGolpeLetalSoco.Checked)
                {
                    dano = Gurps.AjustarDano(dano, -1, false);
                    tipoDano = "Perf";
                    lblGolpeLetalSoco.Visible = true;
                }
                lblDanoSoco.Text = dano;

                if (rbGarra1.Checked) tipoDano = "Corte";
                else if (rbGarra2.Checked || rbGarra4.Checked) tipoDano = "Corte ou Perf";
                lblTipoDanoSoco.Text = tipoDano;
            }
            else if (sender == nudSTChute || sender == ckGolpeLetalChute ||
                (controle?.Parent != null && controle.Parent.Name.IndexOf("chute", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                if (rbCarateChute1.Checked == true || rbCarateChute2.Checked == true)
                {
                    ckGolpeLetalChute.Enabled = true;
                }
                else
                {
                    ckGolpeLetalChute.Enabled = false;
                    ckGolpeLetalChute.Checked = false;
                }

                somaModPorDado = Gurps.SomarCustosMarcados(pnChute, "dado", true);
                somaMod = Gurps.SomarCustosMarcados(pnChute, "dado", false);

                dano = Gurps.DanoBasicoPorST(nudSTChute.Value).GdP;
                dano = Gurps.AjustarDano(dano, somaMod, false);
                dano = Gurps.AjustarDano(dano, somaModPorDado, true);
                dano = Gurps.AjustarDano(dano, 0, false);
                if (ckGolpeLetalChute.Checked)
                {
                    dano = Gurps.AjustarDano(dano, -1, false);
                    tipoDano = "Perf";
                    lblGolpeLetalChute.Visible = true;
                }
                lblDanoChute.Text = dano;

                if (rbGarraChute1.Checked) tipoDano = "Corte";
                else if (rbGarraChute2.Checked) tipoDano = "Corte ou Perf";
                lblTipoDanoChute.Text = tipoDano;
            }
            else if (sender == nudCotovelada || (controle?.Parent != null && controle.Parent.Name.IndexOf("cotovelada", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                lblDanoCotovelada.Text = Gurps.DanoBasicoPorST(nudCotovelada.Value).GdP;
            }
            else if (sender == nudJoelhada)
            {
                lblDanoJoelhada.Text = Gurps.DanoBasicoPorST(nudJoelhada.Value).GdP;
            }
            else if (sender == nudVoadora)
            {
                dano = Gurps.DanoBasicoPorST(nudVoadora.Value).GdP;
                dano = Gurps.AjustarDano(dano, 2, false);
                lblDanoVoadora.Text = dano;
            }
            else if (sender == nudBenca)
            {
                lblDanoBenca.Text = Gurps.DanoBasicoPorST(nudBenca.Value).GdP;
            }
            else if (sender == nudAcometida)
            {
                lblDanoAcometida.Text = Gurps.DanoBasicoPorST(nudAcometida.Value).GdP;
            }
            else if (sender == nudEmpurrao || sender == ckMaos)
            {
                dano = Gurps.DanoBasicoPorST(nudEmpurrao.Value).GdP;

                if (ckMaos.Checked == false) dano = Gurps.AjustarDano(dano, -1, true);

                lblDanoEmpurrao.Text = dano;
            }
            else if (sender == nudTorcao)
            {
                lblDanoTorcao.Text = Gurps.DanoBasicoPorST(nudTorcao.Value).GeB;
            }

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage aba = tc.SelectedTab;

            foreach (System.Windows.Forms.Control ctrl in aba.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    try
                    {
                        nudSTSoco_ValueChanged(nud, null);
                    }
                    catch { };
                }
            }
        }

        private void nudEncontraoAtacante_ValueChanged(object sender, EventArgs e)
        {
            decimal pvAtacante = nudEncontraoAtacante.Value;
            decimal pvAlvo = nudEncontraoAlvo.Value;
            decimal velocidade = nudVelocidadeEncontrao.Value;

            string danoCausadoPeloAtacante = DanoEncontrão(pvAtacante, velocidade);
            string danoCausadoPeloAlvo = DanoEncontrão(pvAlvo, velocidade);

            danoCausadoPeloAtacante = Gurps.AjustarDano(danoCausadoPeloAtacante, Convert.ToInt16(nudBD.Value), false);

            lblDanoAtacanteEncontrao.Text = danoCausadoPeloAlvo;
            lblDanoAlvoEncontrao.Text = danoCausadoPeloAtacante;
        }

        private string DanoEncontrão(decimal pv, decimal velocidade)
        {
            decimal dados = (pv * velocidade) / 100m;

            if (dados <= 0)
                return "0";

            // Menor que 1d: usa dano fracionário
            if (dados < 1m)
            {
                if (dados <= 0.25m)
                    return "1d-3";

                if (dados <= 0.50m)
                    return "1d-2";

                return "1d-1";
            }

            // 1d ou mais: arredonda frações de 0,5 ou mais para cima
            int dadosInteiros = (int)Math.Floor(dados);
            decimal fracao = dados - dadosInteiros;

            if (fracao >= 0.5m)
                dadosInteiros++;

            return $"{dadosInteiros}d";
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabEncontrao;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabDerrubar;
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabAgarrar; // Agarrar
        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabImobilizar;
        }

        private void linkLabel7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabEstrangulamento;
        }

        private void linkLabel10_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabMataLeao;
        }

        private void linkLabel11_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabJoelhada;
        }

        private void linkLabel10_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabChave;
        }

        private void linkLabel12_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabAgarrar;
        }

        private void linkLabel13_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabChave;
        }

        private void linkLabel14_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabAparar;
        }

        private void tc_DrawItem(object sender, DrawItemEventArgs e)
        {
            System.Windows.Forms.TabControl tc = (System.Windows.Forms.TabControl)sender;
            TabPage tab = tc.TabPages[e.Index];

            bool selecionada = (e.Index == tc.SelectedIndex);

            Color corTexto = selecionada
                ? Color.Red
                : SystemColors.ControlText;

            TextRenderer.DrawText(
                e.Graphics,
                tab.Text,
                tc.Font,
                e.Bounds,
                corTexto,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter
            );
        }

        private void FormCombateDesarmado2_Load(object sender, EventArgs e)
        {
        }

        private void linkLabel17_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tc.SelectedTab = tabChave;
        }

        private void linkLabel18_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}

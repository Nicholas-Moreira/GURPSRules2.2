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
    public partial class FormProjecao : Form
    {
        public FormProjecao()
        {
            InitializeComponent();
            alteraEfeito();
        }

        private void rbContusao_CheckedChanged(object sender, EventArgs e)
        {
            alteraEfeito();
        }

        private void alteraEfeito()
        {
            int projecao = 0;
            int dano = (Int16)nudDano.Value;
            int pvAlvo = (Int16)nudPV.Value;

            if (rbContusao.Checked == true)
            {
                pnPenetracao.Enabled = false;
            }
            else if (rbCorte.Checked == true)
            {
                pnPenetracao.Enabled = true;
            }
            else // Outros danos
            {
                pnPenetracao.Enabled = true;
            }

            if (pnPenetracao.Enabled == true)
            {
                if (rbSimRD.Checked == true)
                {
                    gbAlvo.Enabled = false;
                    nudDano.Enabled = false;
                }
                else
                {
                    gbAlvo.Enabled = true;
                    nudDano.Enabled = true;
                }
            }

            int multiplo = pvAlvo - 2;

            if (pvAlvo > 3) // Projecao de 1m para cada PV-2 de dano
            {
                projecao = dano/multiplo;
            }
            else // Projecao de 1m para cada ponto de dano
            {
                projecao = dano;
            }

            if ((pnPenetracao.Enabled == false) || (rbSimRD.Checked == false))
            {
                if (projecao > 0)
                {
                    lblEfeitos.Text = "O Alvo é projetado " + projecao + " metro(s).";
                    lblEfeitos.Text = lblEfeitos.Text + "\n\nO alvo deve fazer um teste contra Acrobacia, Judô ou\nDX-" + (projecao - 1) + ". Equilíbrio Perfeito concede +4 ao teste. Em caso de\nfalha, o alvo cairá.";
                    lblEfeitos.Text = lblEfeitos.Text + "\n\nAo se chocar contra um objeto sólido durante a projeção\no alvo sofre " + Gurps.DanoColisao(pvAlvo, projecao, 1) + " pontos de dano.";
                }
                else
                {
                    lblEfeitos.Text = "O Alvo se mantém parado.";
                }

                if (rbOutros.Checked == true)
                {
                    lblEfeitos.Text = lblEfeitos.Text + "\n\nProjeção ocorre normalmente, porém a arma não produz\ndano real.";
                }
            }
            else
            {
                lblEfeitos.Text = "Não ocorre projeção quando o dano por Corte ultrapassa\na RD do alvo.";
            }
        }

        private void tbDano_TextChanged(object sender, EventArgs e)
        {
            alteraEfeito();
        }
    }
}

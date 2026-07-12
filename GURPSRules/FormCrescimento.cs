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
    public partial class FormCrescimento : Form
    {
        public FormCrescimento()
        {
            InitializeComponent();

            nudNivel_ValueChanged(null, null);
        }

        private void nudNivel_ValueChanged(object sender, EventArgs e)
        {
            decimal custoVantagem = nudNivel.Value * 10;

            lblCustoVantagem.Text = custoVantagem.ToString();

            decimal alturaMaxima = Gurps.AlturaMaxima(nudNivel.Value);

            if (ckTamanhoMaximo.Checked == true)
                lblTempo.Text = "1 seg";
            else
                lblTempo.Text = nudNivel.Value + " seg";

            lblAltura.Text = alturaMaxima + " m";

            lblAlcance.Text = (Math.Round(alturaMaxima - 1) * 0.9m) + " m";

            lblST.Text = (alturaMaxima * 5).ToString();

            decimal diferencaST = (alturaMaxima * 5) - nudSTPadrao.Value;

            decimal descontoST = (nudNivel.Value * 10) / 100; // Desconto = MT%
            if (descontoST > 0.8m) descontoST = 0.8m; // Desconto maximo no preço da ST de 80%

            lblCustoSTAdicional.Text = Math.Ceiling(((diferencaST * 10) - (diferencaST * 10 * descontoST))).ToString();

            lblDesconto.Text = "(-" + (descontoST * 100) + "%)";

            lblCusto.Text = (Convert.ToInt16(lblCustoSTAdicional.Text) + Convert.ToInt16(lblCustoSTPadrao.Text) + Convert.ToInt16(lblCustoVantagem.Text)).ToString();
        }

        private void ckLimitacaoST_CheckedChanged(object sender, EventArgs e)
        {
            nudNivel_ValueChanged(null, null);
        }

        private void nudSTPadrao_ValueChanged(object sender, EventArgs e)
        {
            lblCustoSTPadrao.Text = ((nudSTPadrao.Value - 10) * 10).ToString();

            nudNivel_ValueChanged(null, null);
        }
    }
}

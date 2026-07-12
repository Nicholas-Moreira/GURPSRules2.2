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
    public partial class FormReputacao : Form
    {
        public FormReputacao()
        {
            InitializeComponent();

            cbxReacao.SelectedIndex = 2;
            cbxPessoas.SelectedIndex = 0;
            cbxFrequencia.SelectedIndex = 0;
        }

        private void cbxReacao_DropDownClosed(object sender, EventArgs e)
        {
            double reacao, pessoas, freq, custo;

            if (cbxReacao.SelectedIndex == 0) reacao = 20;
            else if (cbxReacao.SelectedIndex == 1) reacao = 15;
            else if (cbxReacao.SelectedIndex == 2) reacao = 10;
            else if (cbxReacao.SelectedIndex == 3) reacao = 5;
            else if (cbxReacao.SelectedIndex == 4) reacao = 0;
            else if (cbxReacao.SelectedIndex == 5) reacao = -5;
            else if (cbxReacao.SelectedIndex == 6) reacao = -10;
            else if (cbxReacao.SelectedIndex == 7) reacao = -15;
            else if (cbxReacao.SelectedIndex == 8) reacao = -20;
            else reacao = 0;
            lblReacao.Text = reacao.ToString();

            if (cbxPessoas.SelectedIndex == 0)
            {
                pessoas = 1;
                lblPessoas.Text = "x1";
            }
            else if (cbxPessoas.SelectedIndex == 1)
            {
                pessoas = 2d/3d;
                lblPessoas.Text = "x2/3";
            }
            else if (cbxPessoas.SelectedIndex == 2)
            {
                pessoas = 1d/2d;
                lblPessoas.Text = "x1/2";
            }
            else if (cbxPessoas.SelectedIndex == 3)
            {
                pessoas = 1d/3d;
                lblPessoas.Text = "x1/3";
            }
            else
            {
                pessoas = 0;
                lblPessoas.Text = "x0";
            }

            if (cbxFrequencia.SelectedIndex == 0)
            {
                freq = 1;
                lblFrequencia.Text = "x1";
            }
            else if (cbxFrequencia.SelectedIndex == 1)
            {
                freq = 1d/2d;
                lblFrequencia.Text = "x1/2";
            }
            else if (cbxFrequencia.SelectedIndex == 2)
            {
                freq = 1d/3d;
                lblFrequencia.Text = "x1/3";
            }
            else
            {
                freq = 0;
                lblFrequencia.Text = "x0";
            }

            custo = freq * pessoas * reacao;

            custo = Convert.ToInt32(Math.Ceiling(custo));

            lblCusto.Text = custo.ToString();
        }
    }
}

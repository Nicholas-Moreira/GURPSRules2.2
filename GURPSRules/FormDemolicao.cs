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
    public partial class FormDemolicao : Form
    {
        public FormDemolicao()
        {
            InitializeComponent();
            cbxExplosivo.SelectedIndex = 6;
        }

        private void tbxDanoEstrutural_TextChanged(object sender, EventArgs e)
        {
            decimal FER = 1;
            if (cbxExplosivo.SelectedIndex == 0) FER = 0.3M;
            else if (cbxExplosivo.SelectedIndex == 1) FER = 0.4M;
            else if (cbxExplosivo.SelectedIndex == 2) FER = 0.4M;
            else if (cbxExplosivo.SelectedIndex == 3) FER = 0.5M;
            else if (cbxExplosivo.SelectedIndex == 4) FER = 0.5M;
            else if (cbxExplosivo.SelectedIndex == 5) FER = 0.8M;
            else if (cbxExplosivo.SelectedIndex == 6) FER = 1;
            else if (cbxExplosivo.SelectedIndex == 7) FER = 1.2M;
            else if (cbxExplosivo.SelectedIndex == 8) FER = 1.5M;
            else if (cbxExplosivo.SelectedIndex == 9) FER = 1.3M;
            else if (cbxExplosivo.SelectedIndex == 10) FER = 1.4M;
            else if (cbxExplosivo.SelectedIndex == 11) FER = 1.4M;
            else if (cbxExplosivo.SelectedIndex == 12) FER = 4;
            else if (cbxExplosivo.SelectedIndex == 13) FER = 6;
            else FER = 1;

            if (rbQtdDano.Checked == true)
            {
                int danoEstrutural = 0;
                decimal mult = 0;
                try
                {
                    danoEstrutural = Convert.ToInt32(tbxQt.Text);
                }
                catch { }
                mult = Math.Ceiling(danoEstrutural / 36M);
                lblDano.Text = "6dx" + mult;

                lblQuantidade.Text = (((mult * mult) / 8) / FER).ToString() + " Kg";

                lblTamanho.Text = (36 * mult).ToString() + " PV";
            }
            else
            {
                int peso = 0;
                double mult = 0;
                try
                {
                    peso = Convert.ToInt32(tbxQt.Text);
                }
                catch { }
                mult = Math.Ceiling(Math.Sqrt(Convert.ToDouble(peso * 8 * FER)));
                lblDano.Text = "6dx" + mult;

                lblQuantidade.Text = tbxQt.Text + " Kg";

                lblTamanho.Text = (36 * mult).ToString() + " PV";
            }
        }

        private void rbQtdDano_CheckedChanged(object sender, EventArgs e)
        {
            if (rbQtdDano.Checked == true)
            {
                lblDescricao.Text = "Quantidade de dano que se deseja provocar (PV+RD da estrutura, Tab. de Dano Estrutural, pag. 558)";
            }
            else
            {
                lblDescricao.Text = "Peso total do explosivo em Kg (Tabela de Força Explosiva Relativa, pag. 415)";
            }
            tbxDanoEstrutural_TextChanged(null, null);
        }
    }
}

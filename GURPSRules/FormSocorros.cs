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
    public partial class FormSocorros : Form
    {
        public FormSocorros()
        {
            InitializeComponent();
            cbNt.SelectedIndex = 1;
            lblObs.Text = "Obs.:\n\nA aplicação de torniquete para estancar sangramentos leva 1 min e restaura 1 PV.\n\nA realização de Primeiros Socorros no primeiro minuto após o sangramento evita a perda de PV.";
        }

        private void cbNt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNt.SelectedIndex == 0)
            {
                lblTempo.Text = "30 minutos";
                lblHT.Text = "1d-4";
            }
            else if (cbNt.SelectedIndex == 1)
            {
                lblTempo.Text = "30 minutos";
                lblHT.Text = "1d-3";
            }
            else if (cbNt.SelectedIndex == 2)
            {
                lblTempo.Text = "30 minutos";
                lblHT.Text = "1d-2";
            }
            else if (cbNt.SelectedIndex == 3)
            {
                lblTempo.Text = "20 minutos";
                lblHT.Text = "1d-2";
            }
            else if (cbNt.SelectedIndex == 4)
            {
                lblTempo.Text = "20 minutos";
                lblHT.Text = "1d-1";
            }
            else if (cbNt.SelectedIndex == 5)
            {
                lblTempo.Text = "10 minutos";
                lblHT.Text = "1d";
            }
            else if (cbNt.SelectedIndex == 6)
            {
                lblTempo.Text = "10 minutos";
                lblHT.Text = "1d+1";
            }
        }
    }
}

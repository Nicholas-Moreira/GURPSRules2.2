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
    public partial class FormDorCronica : Form
    {
        public FormDorCronica()
        {
            InitializeComponent();

            cbxGravidade.SelectedIndex = 0;
            cbxIntervalo.SelectedIndex = 1;
            cbxFrequencia.SelectedIndex = 2;
        }

        private void cbxGravidade_DropDownClosed(object sender, EventArgs e)
        {
            int custo = 0;
            decimal multfreq = 1, multint = 1;

            string selectedText = cbxGravidade.GetItemText(cbxGravidade.SelectedItem);
            custo = Convert.ToInt16(selectedText.Split('(')[1].Split(')')[0]);
            lblGravidade.Text = custo.ToString();

            if (cbxIntervalo.SelectedIndex == 0) multint = 0.5m;
            else if (cbxIntervalo.SelectedIndex == 1) multint = 1m;
            else if (cbxIntervalo.SelectedIndex == 2) multint = 1.5m;
            else if (cbxIntervalo.SelectedIndex == 3) multint = 2m;
            else multint = 0;
            lblIntervalo.Text = "x" + multint.ToString();

            if (cbxFrequencia.SelectedIndex == 0) multfreq = 3m;
            else if (cbxFrequencia.SelectedIndex == 1) multfreq = 2m;
            else if (cbxFrequencia.SelectedIndex == 2) multfreq = 1m;
            else if (cbxFrequencia.SelectedIndex == 3) multfreq = 0.5m;
            else multfreq = 0;
            lblFrequencia.Text = "x" + multfreq.ToString();

            lblCusto.Text = Convert.ToInt16((custo * multint * multfreq)).ToString();
        }
    }
}

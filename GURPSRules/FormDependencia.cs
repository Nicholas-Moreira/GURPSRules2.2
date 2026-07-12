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
    public partial class FormDependencia : Form
    {
        decimal custo = 0;
        public FormDependencia()
        {
            InitializeComponent();

            cbxRaridade.SelectedIndex = 3;
            cbxFrequencia.SelectedIndex = 4;
        }

        private void cbxRaridade_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedText = cbxRaridade.GetItemText(cbxRaridade.SelectedItem);
            custo = Convert.ToDecimal(selectedText.Split('[', ']')[1]);
            lblRaridade.Text = custo.ToString();

            if (ckIlegal.Checked == true) custo = custo - 5;

            decimal mult = 0;
            if (cbxFrequencia.SelectedIndex == 0) { mult = 5; lblFrequencia.Text = "x5"; }
            else if (cbxFrequencia.SelectedIndex == 1) { mult = 4; lblFrequencia.Text = "x4"; }
            else if (cbxFrequencia.SelectedIndex == 2) { mult = 3; lblFrequencia.Text = "x3"; }
            else if (cbxFrequencia.SelectedIndex == 3) { mult = 2; lblFrequencia.Text = "x2"; }
            else if (cbxFrequencia.SelectedIndex == 4) { mult = 1; lblFrequencia.Text = "x1"; }
            else if (cbxFrequencia.SelectedIndex == 5) { mult = 0.333m; lblFrequencia.Text = "x1/3"; }
            else if (cbxFrequencia.SelectedIndex == 6) { mult = 0.1m; lblFrequencia.Text = "x1/10"; }

            custo = custo * mult;

            if (ckEnvelhecimento.Checked == true) custo = custo + (custo * 0.3m);

            lblCusto.Text = Math.Truncate(custo).ToString();

        }
    }
}

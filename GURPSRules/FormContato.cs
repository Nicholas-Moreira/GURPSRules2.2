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
    public partial class FormContato : Form
    {
        public FormContato()
        {
            InitializeComponent();

            cbxNH.SelectedIndex = 0;
            cbxConfiabilidade.SelectedIndex = 2;
            cbxFrequencia.SelectedIndex = 3;
        }

        private void cbxPoder_DropDownClosed(object sender, EventArgs e)
        {
            int custo = 0, sobrenatural = 0;
            decimal multfreq = 1, multint = 1;

            if (ckSobrenatural.Checked == true) sobrenatural = 1;
            else sobrenatural = 0;

            string selectedText = cbxNH.GetItemText(cbxNH.SelectedItem);
            custo = Convert.ToInt16(selectedText.Split('(')[1].Split(')')[0]);
            custo = custo + sobrenatural;
            lblPoder.Text = custo.ToString();

            if (cbxConfiabilidade.SelectedIndex == 0) multint = 3;
            else if (cbxConfiabilidade.SelectedIndex == 1) multint = 2;
            else if (cbxConfiabilidade.SelectedIndex == 2) multint = 1;
            else if (cbxConfiabilidade.SelectedIndex == 3) multint = 0.5m;
            else multint = 0;
            lblIntencao.Text = "x" + multint.ToString();

            if (cbxFrequencia.SelectedIndex == 0) multfreq = 4m;
            else if (cbxFrequencia.SelectedIndex == 1) multfreq = 3m;
            else if (cbxFrequencia.SelectedIndex == 2) multfreq = 2m;
            else if (cbxFrequencia.SelectedIndex == 3) multfreq = 1m;
            else if (cbxFrequencia.SelectedIndex == 4) multfreq = 0.5m;
            else multfreq = 0;
            lblFrequencia.Text = "x" + multfreq.ToString();

            lblCusto.Text = Convert.ToInt16(custo * multint * multfreq).ToString();
        }
    }
}

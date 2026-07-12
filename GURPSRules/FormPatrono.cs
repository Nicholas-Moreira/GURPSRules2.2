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
    public partial class FormPatrono : Form
    {
        public FormPatrono()
        {
            InitializeComponent();

            ckSegredo.Text = "Age em segredo: o PdJ não sabe quem ele é,\r\nnem pode pedir auxílio diretamente (-50%)";
            ckHabilidades.Text = "Detém poderes mágicos em um mundo sem magia;\r\npossui equipamentos de um NT superior;\r\nconcede poderes especiais (+100%)";
            cbxPoder.SelectedIndex = 0;
            cbxFrequencia.SelectedIndex = 3;
        }

        private void cbxPoder_DropDownClosed(object sender, EventArgs e)
        {
            int custo = 0;
            decimal multfreq = 1;

            string selectedText = cbxPoder.GetItemText(cbxPoder.SelectedItem);
            custo = Convert.ToInt16(selectedText.Split('(')[1].Split(')')[0]);
            lblPoder.Text = custo.ToString();

            if (cbxFrequencia.SelectedIndex == 0) multfreq = 4m;
            else if (cbxFrequencia.SelectedIndex == 1) multfreq = 3m;
            else if (cbxFrequencia.SelectedIndex == 2) multfreq = 2m;
            else if (cbxFrequencia.SelectedIndex == 3) multfreq = 1m;
            else if (cbxFrequencia.SelectedIndex == 4) multfreq = 0.5m;
            else multfreq = 0;
            lblFrequencia.Text = "x" + multfreq.ToString();

            double mult = 0, div = 0;

            if (ckAcessivel.Checked == true) mult = mult + 50;
            if (ckEquipamentos.Checked == true) mult = mult + 50;
            if (ckPoderes.Checked == true) mult = mult + 50;
            if (ckHabilidades.Checked == true) mult = mult + 100;

            if (ckMenosUtil.Checked == true) div = div - 50;
            if (ckCoercao.Checked == true) div = div - 50;
            if (ckSegredo.Checked == true) div = div - 50;

            custo = Convert.ToInt32(Math.Ceiling(custo * multfreq));

            custo = Convert.ToInt32(Math.Ceiling(custo + (custo * mult / 100D) + (custo * div / 100D)));

            if (custo < 1) custo = 1;

            lblCusto.Text = custo.ToString();
        }
    }
}

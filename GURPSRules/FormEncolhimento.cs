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
    public partial class FormEncolhimento : Form
    {
        public FormEncolhimento()
        {
            InitializeComponent();

            cbxAfetaOutros.SelectedIndex = 0;
            cbxCarregarObjetos.SelectedIndex = 0;
        }

        private void nudNivel_ValueChanged(object sender, EventArgs e)
        {
            lblMT.Text = (nudMT.Value - nudNivel.Value).ToString();
            lblTempo.Text = nudNivel.Value.ToString() + " seg";
            decimal alturaMinima = Gurps.AlturaMaxima(nudMT.Value - nudNivel.Value);

            decimal custoVantagem = nudNivel.Value * 5;
            lblCustoVantagem.Text = custoVantagem.ToString();

            try
            {
                double factor = Math.Pow(1.75, -(double)(nudNivel.Value));
                double novoPeso = Math.Round((double)nudPeso.Value * factor, 2);
                if (novoPeso > 1)
                    lblRedPeso.Text = novoPeso +" Kg";
                else
                    lblRedPeso.Text = novoPeso * 100 + " g";
            }
            catch { }

            if (alturaMinima >= 1)
                lblAltura.Text = alturaMinima + " m";
            else if (alturaMinima >= 0.1m)
                lblAltura.Text = Math.Round(alturaMinima*100) + " cm";
            else
                lblAltura.Text = Math.Round(alturaMinima * 1000) + " mm";

            // Mods
            decimal modAfeta = Convert.ToInt16(cbxAfetaOutros.Text.Split('+')[1].Split('%')[0]);
            decimal modCarrega = 0;
            try
            {
                modCarrega = Convert.ToInt16(cbxCarregarObjetos.Text.Split('+')[1].Split('%')[0]);
            }
            catch { }

            decimal modsum = 0;
            foreach (Control c in groupBox1.Controls)
            {
                if (c is CheckBox)
                {
                    if (((CheckBox)c).Checked == true)
                    {
                        modsum = modsum + Convert.ToInt16(((CheckBox)c).Text.Split('+')[1].Split('%')[0]);
                    }
                }
            }

            decimal mod = (modAfeta + modCarrega + modsum)/100;

            lblCusto.Text = Math.Ceiling(custoVantagem + (mod * custoVantagem)).ToString();
        }

        private void nudMT_ValueChanged(object sender, EventArgs e)
        {
            if (nudMT.Value - nudNivel.Value == -10)
            {
                MessageBox.Show("MT -10 é o limite!");
            }
            else
            {
                lblAlturaMT.Text = (Gurps.AlturaMaxima(nudMT.Value - 1) + 0.01m).ToString() + " m";
            }

            nudNivel_ValueChanged(null, null);
        }

        private void cbxAfetaOutros_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudNivel_ValueChanged(null, null);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            nudNivel_ValueChanged(null, null);
        }
    }
}

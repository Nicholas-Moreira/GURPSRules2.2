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
    public partial class FormVelocidadeBasica : Form
    {
        public FormVelocidadeBasica()
        {
            InitializeComponent();

            //tbxHT_TextChanged(null, null);
            nudHT_ValueChanged(null, null);
        }
        private void nudHT_ValueChanged(object sender, EventArgs e)
        {
            decimal ht = 0, dx = 0, velbas = 0, esquiva = 0, deslocamentoBasico = 0, deslocamento = 0, nivelEsquivaAmp = -1, nivelModVelBas = -1, nivelDeslAmp = -1, nivelModDeslBas = -1;

            ht = nudHT.Value;
            dx = nudDX.Value;

            nivelModDeslBas = nudModDeslBas.Value;
            nivelEsquivaAmp = nudEsquivaAmpliada.Value;
            nivelDeslAmp = nudDeslAmpliado.Value;

            if (ht > 0 && dx > 0 && nivelEsquivaAmp > -1 && nivelDeslAmp > -1)
            {
                lblCustoDX.Text = "[" + ((dx - 10) * 20).ToString() + "]";
                lblCustoHT.Text = "[" + ((ht - 10) * 10).ToString() + "]";

                lblCustoModDeslBas.Text = "[" + (nivelModDeslBas * 5).ToString() + "]";
                lblCustoModVelBas.Text = "[" + (nudModVelBas.Value * 5).ToString() + "]";
                lblCustoEsquivaAmp.Text = "[" + (nivelEsquivaAmp * 15).ToString() + "]";
                lblCustoDeslAmp.Text = "[" + (nivelDeslAmp * 20).ToString() + "]";

                decimal modTipoMovimento;
                if (rbNatacao.Checked == true) modTipoMovimento = 0.2M;
                else if (rbVoo.Checked == true) modTipoMovimento = 2;
                else modTipoMovimento = 1;

                decimal modDeslBas = 0, modVelBas = 0, modEsquivaAmpliada = 0, modDeslAmpliado = 0;

                modDeslBas = nivelModDeslBas; // +1 no Deslocamento Básico por nivel

                modVelBas = nudModVelBas.Value * 0.25M; // +- 0,25 na Vel Bas por nivel

                modEsquivaAmpliada = nivelEsquivaAmp; // +1 na Esquiva por nivel

                modDeslAmpliado = Convert.ToDecimal(Math.Pow(2, Convert.ToDouble(nivelDeslAmp))); // Dist percorrida num segundo * 2^nivel

                velbas = Math.Round((((ht + dx) / 4) + modVelBas) * modTipoMovimento, 2);
                esquiva = Math.Truncate(velbas) + 3 + modEsquivaAmpliada;
                deslocamentoBasico = Math.Truncate(velbas) + modDeslBas;
                deslocamento = (Math.Truncate(velbas) + modDeslBas) * modDeslAmpliado;

                lblVelBasica.Text = velbas.ToString();
                lblEsquiva.Text = esquiva.ToString();
                lblDeslBas.Text = deslocamentoBasico.ToString() + " m/s";
                lblDeslAmp.Text = deslocamento.ToString() + " m/s";

                try
                {
                    int a, b, c, h, f, g;

                    a = Convert.ToInt32(lblCustoModDeslBas.Text.Replace("[", "").Replace("]", ""));
                    h = Convert.ToInt32(lblCustoModVelBas.Text.Replace("[", "").Replace("]", ""));
                    b = Convert.ToInt32(lblCustoDX.Text.Replace("[", "").Replace("]", ""));
                    c = Convert.ToInt32(lblCustoHT.Text.Replace("[", "").Replace("]", ""));
                    f = Convert.ToInt32(lblCustoEsquivaAmp.Text.Replace("[", "").Replace("]", ""));
                    g = Convert.ToInt32(lblCustoDeslAmp.Text.Replace("[", "").Replace("]", ""));

                    lblCustoFinal.Text = (a + b + c + h + f + g).ToString();
                }
                catch { lblCustoFinal.Text = "0"; }
            }
        }
    }
}

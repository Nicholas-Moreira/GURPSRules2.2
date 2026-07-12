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
    public partial class FormReguaVelocidadeDistancia : Form
    {
        decimal redutorTam = 0;
        decimal redutorVelDist = 0;

        public FormReguaVelocidadeDistancia()
        {
            InitializeComponent();
            tbDistancia_Scroll(null, null);
        }

        private void tbTamanho_Scroll(object sender, EventArgs e)
        {
            redutorTam = Gurps.RedutorTamanho(nudTamanho.Value, ckForma.Checked);

            if (redutorTam == 0)
            {
                lblRedutorMT.ForeColor = Color.Black;
                lblRedutorMT.Text = redutorTam.ToString();
            }
            else if (redutorTam > 0)
            {
                lblRedutorMT.ForeColor = Color.Blue;
                lblRedutorMT.Text = "+" + redutorTam.ToString();
            }
            else
            {
                lblRedutorMT.ForeColor = Color.Crimson;
                lblRedutorMT.Text = redutorTam.ToString();
            }
        }

        private void tbDistancia_Scroll(object sender, EventArgs e)
        {
            if (nudVelocidade.Value == 0)
            {
                redutorVelDist = Gurps.RedutorVelocidadeDistancia(nudVelocidade.Value + nudDistancia.Value);
            }

            tbVelocidade_Scroll(null, null);
        }

        private void tbVelocidade_Scroll(object sender, EventArgs e)
        {
            if (nudVelocidade.Value > 0)
            {
                if (nudVelocidade.Value >= 3)
                {
                    decimal velKm = nudVelocidade.Value * 3.6M;
                    lblVelocidade.Text = nudVelocidade.Value.ToString() + " m/s (" + velKm + " km/h)";
                }
                else
                {
                    lblVelocidade.Text = nudVelocidade.Value.ToString() + " m/s";
                }
            }
            else
            {
                lblVelocidade.Text = "0 m/s";
            }

            redutorVelDist = Gurps.RedutorVelocidadeDistancia(nudVelocidade.Value + nudDistancia.Value);
            lblRedutorVelDist.Text = Gurps.RedutorVelocidadeDistancia(nudVelocidade.Value + nudDistancia.Value).ToString();
        }

        private void lblRedutorVelDist_TextChanged(object sender, EventArgs e)
        {
            if (redutorVelDist + redutorTam <= 0)
            {
                lblRedutorFinal.ForeColor = Color.Crimson;
                lblRedutorFinal.Text = (redutorVelDist + redutorTam).ToString();
            }
            else
            {
                lblRedutorFinal.ForeColor = Color.Blue;
                lblRedutorFinal.Text = "+" + (redutorVelDist + redutorTam).ToString();
            }
        }

        private void ckForma_CheckedChanged(object sender, EventArgs e)
        {
            tbTamanho_Scroll(null, null);
        }
    }
}

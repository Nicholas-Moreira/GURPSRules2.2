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
    public partial class FormIniciativa : Form
    {
        public FormIniciativa()
        {
            InitializeComponent();
        }

        private void rbSurpresaTotal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSurpresaTotal.Checked == true)
            {
                pnGrupo1.Enabled = false;
                pnGrupo2.Enabled = false;
                MessageBox.Show("O grupo surpreendido fica mentalmente atordoado por 1d segundos (com exceção de personagens com Reflexos em Combate; neste caso, a surpresa será sempre parcial). Após a paralisia inicial, cada defensor faz um teste de IQ básico até conseguir se recuperar.");
            }
            else
            {
                pnGrupo1.Enabled = true;
                pnGrupo2.Enabled = true;
                MessageBox.Show("Os dois lados devem determinar a iniciativa! O líder de cada grupo joga 1d e soma os modificadores listados abaixo. O grupo que tiver o menor resultado fica surpreendido fica mentalmente atordoado, restando a cada um de seus componentes fazer testes de IQ em seus respectivos turnos para conseguir reagir.\n\nNesse caso, ocorre bônus de +1 no teste de IQ no segundo turno, +2 no terceiro e assim por diante.");
            }
        }

        private void ckReflexosLider1_CheckedChanged(object sender, EventArgs e)
        {
            int iq1 = 0, iq2 = 0, mod = 0;
            try
            {
                iq1 = Convert.ToInt32(tbxIQ1.Text);
                iq2 = Convert.ToInt32(tbxIQ2.Text);
            }
            catch { }

            if (iq1 > iq2) mod = mod + 1;

            if (ckReflexosLider1.Checked == true) mod = mod + 2;
            if (ckReflexosAliado1.Checked == true) mod = mod + 1;
            if (ckTatica1.Checked == true) mod = mod + 1;
            if (ckTaticaNH201.Checked == true) mod = mod + 2;
            if (ckSemLider1.Checked == true) mod = mod - 2;
            if (ckIQ51.Checked == true) mod = mod + 1;

            lblMod1.Text = mod.ToString();
        }

        private void ckReflexosLider1_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckReflexosLider1.Checked == true) 
            {
                ckReflexosAliado1.Checked = false;
                ckSemLider1.Checked = false;
            }
        }

        private void ckReflexosAliado1_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckReflexosAliado1.Checked == true) ckReflexosLider1.Checked = false;
        }

        private void ckTatica1_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckTatica1.Checked == true)
            {
                ckTaticaNH201.Checked = false;
                ckSemLider1.Checked = false;
            }
        }

        private void ckTaticaNH201_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckTaticaNH201.Checked == true)
            {
                ckTatica1.Checked = false;
                ckSemLider1.Checked = false;
            }
        }

        private void ckSemLider1_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckSemLider1.Checked == true)
            {
                ckReflexosLider1.Checked = false;
                ckTatica1.Checked = false;
                ckTaticaNH201.Checked = false;
                ckIQ51.Checked = false;
                tbxIQ1.Text = "0";
            }
        }

        private void ckIQ51_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckIQ51.Checked == true)
            {
                ckSemLider1.Checked = false;
            }
        }

        private void ckReflexosLider2_CheckedChanged(object sender, EventArgs e)
        {
            int iq1 = 0, iq2 = 0, mod = 0;
            try
            {
                iq1 = Convert.ToInt32(tbxIQ1.Text);
                iq2 = Convert.ToInt32(tbxIQ2.Text);
            }
            catch { }

            if (iq2 > iq1) mod = mod + 1;

            if (ckReflexosLider2.Checked == true) mod = mod + 2;
            if (ckReflexosAliado2.Checked == true) mod = mod + 1;
            if (ckTatica2.Checked == true) mod = mod + 1;
            if (ckTaticaNH202.Checked == true) mod = mod + 2;
            if (ckSemLider2.Checked == true) mod = mod - 2;
            if (ckIQ52.Checked == true) mod = mod + 1;

            lblMod2.Text = mod.ToString();
        }

        private void ckReflexosLider2_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckReflexosLider2.Checked == true)
            {
                ckReflexosAliado2.Checked = false;
                ckSemLider2.Checked = false;
            }
        }

        private void ckReflexosAliado2_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckReflexosAliado2.Checked == true) ckReflexosLider2.Checked = false;
        }

        private void ckTatica2_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckTatica2.Checked == true)
            {
                ckTaticaNH202.Checked = false;
                ckSemLider2.Checked = false;
            }
        }

        private void ckTaticaNH202_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckTaticaNH202.Checked == true)
            {
                ckTatica2.Checked = false;
                ckSemLider2.Checked = false;
            }
        }

        private void ckSemLider2_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckSemLider2.Checked == true)
            {
                ckReflexosLider2.Checked = false;
                ckTatica2.Checked = false;
                ckTaticaNH202.Checked = false;
                ckIQ52.Checked = false;
                tbxIQ2.Text = "0";
            }
        }

        private void ckIQ52_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckIQ52.Checked == true)
            {
                ckSemLider2.Checked = false;
            }
        }
    }
}

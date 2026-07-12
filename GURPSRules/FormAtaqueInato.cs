using System;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormAtaqueInato : Form
    {
        int custo = 0;
        decimal dadoParcial = 0; // Cada 1 de dano vale 0.3 de um dado. Ex.: 1d+2 conta como 1,6 dados. 
        Decimal custoBruto = 5;
        Decimal dados = 0;

        public FormAtaqueInato()
        {
            InitializeComponent();

            checkBox1_CheckedChanged(checkBox1, null);
            cbxPerfurante.SelectedIndex = 0;
            cbxPerigo.SelectedIndex = 0;
            cbxRadiacao.SelectedIndex = 0;
        }

        private void nudNivel_ValueChanged(object sender, EventArgs e)
        {
            dados = 0;

            if (ck1Ponto.Checked == true)
            {
                lblDano.Text = "1";
                custoBruto = 0.25m * custo;
            }
            else
            {
                if (nudDanoAdicional.Value == 0)
                    lblDano.Text = nudNivel.Value + "d";
                else if (nudDanoAdicional.Value < 0)
                    lblDano.Text = nudNivel.Value + "d-" + nudDanoAdicional.Value;
                else
                    lblDano.Text = nudNivel.Value + "d+" + nudDanoAdicional.Value;

                dadoParcial = nudDanoAdicional.Value * 0.3m;
                dados = nudNivel.Value + dadoParcial;
                custoBruto = dados * custo;
            }

            lblDanoBruto.Text = custoBruto.ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            int contagemCusto = 0;

            cbxPerigo.Enabled = false;
            cbxRadiacao.Enabled = false;

            foreach (Control c in gbAtaque.Controls)
            {
                if (c is CheckBox cbx)
                {
                    if (cbx.Checked == true)
                    {
                        contagemCusto = contagemCusto + Convert.ToInt16(cbx.Text.Split('[')[1].Split('/')[0]);

                        if (cbx.Text.Contains("Fadiga"))
                            cbxPerigo.Enabled = true;

                        if (cbx.Text.Contains("Toxina") || cbx.Text.Contains("Queimadura"))
                            cbxRadiacao.Enabled = true;
                    }
                }
            }

            try
            {
                contagemCusto = contagemCusto + Convert.ToInt16(cbxPerfurante.Text.Split('[')[1].Split('/')[0]);
            }
            catch { }

            custo = contagemCusto;

            nudNivel_ValueChanged(null, null);
        }

        private void cbxPerfurante_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkBox1_CheckedChanged(null, null);
        }

        private void cbxRadiacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDanoBruto_TextChanged(null, null);
        }

        private void lblDanoBruto_TextChanged(object sender, EventArgs e)
        {
            int contagemMod = 0;
            Boolean explosao = false;
            Boolean fragmentacao = false;

            foreach (Control c in gbMod.Controls)
            {
                if (c is CheckBox cbx)
                {
                    if (cbx.Checked == true)
                    {
                        if (cbx.Text.Contains("exp"))
                            explosao = true;

                        if (cbx.Text.Contains("frag"))
                            fragmentacao = true;

                        if (!cbx.Text.Contains("exp") && !cbx.Text.Contains("frag"))
                            contagemMod = contagemMod + Convert.ToInt16(cbx.Text.Split('+')[1].Split('%')[0]);
                       
                    }
                }
            }

            try
            {
                contagemMod = contagemMod + Convert.ToInt16(cbxPerigo.Text.Split('+')[1].Split('%')[0]);
                contagemMod = contagemMod + Convert.ToInt16(cbxRadiacao.Text.Split('+')[1].Split('%')[0]);
            }
            catch { }

            if (explosao == true)
            {
                for (int i = 0; i < nudNivel.Value; i++)
                {
                    contagemMod = contagemMod + 50;
                }
            }

            if (fragmentacao == true)
            {
                contagemMod = contagemMod + (15 * Convert.ToInt16(Math.Floor(dados)));
            }

            lblCusto.Text = (Math.Ceiling(custoBruto + (custoBruto * contagemMod/100))).ToString();
        }
    }
}

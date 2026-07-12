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
    public partial class FormItensMagicos : Form
    {
        public FormItensMagicos()
        {
            InitializeComponent();
            cbxClasse_SelectedIndexChanged(null, null);
            rbPressas_CheckedChanged(null, null);
            lblCusto.Text = "";
            lblPoder.Text = "";
            lblTempo.Text = "";
            lblPreco.Text = "";
        }

        private void tbxPontosEnergia_TextChanged(object sender, EventArgs e)
        {
            int pontos, custo;
            if (tbxEnergizar.Text != "")
            {
                pontos = 0;
                custo = 0;

                try
                {
                    pontos = Convert.ToInt32(tbxEnergizar.Text);
                }
                catch { }

                // Os calculos são diferentes para energizar um objeto (mesmo joia) e uma gema de energia!
                if (cbxClasse.SelectedIndex != 5) // Gema de energia
                {
                    if (pontos > 0)
                    {
                        if (pontos < 20)
                        {
                            custo = 500 * Convert.ToInt32(Math.Pow(2, (pontos - 1)));
                            lblEnergizar.Text = custo.ToString();
                        }
                        else
                        {
                            custo = 0;
                            lblEnergizar.Text = "NO WAY";
                        }
                    }
                }
            }
            else
            {
                custo = 0;
                lblEnergizar.Text = custo.ToString();
            }
        }

        private void rbPrecisao1_CheckedChanged(object sender, EventArgs e)
        {
            int divisor, custo = 0;
            if (ckPrecisaoProjetil.Checked == true) divisor = 10;
            else divisor = 1;

            if (rbPrecisao1.Checked == true) custo = 250;
            else if (rbPrecisao2.Checked == true) custo = 1000;
            else if (rbPrecisao3.Checked == true) custo = 5000;
            else custo = 0;

            lblPrecisao.Text = (custo/divisor).ToString();
        }

        private void rbDesviar1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDesviar1.Checked == true) lblDesviar.Text = "100";
            else if (rbDesviar2.Checked == true) lblDesviar.Text = "500";
            else if (rbDesviar3.Checked == true) lblDesviar.Text = "2000";
            else if (rbDesviar4.Checked == true) lblDesviar.Text = "8000";
            else if (rbDesviar5.Checked == true) lblDesviar.Text = "20000";
            else lblDesviar.Text = "0";
        }

        private void rbPujanca0_CheckedChanged(object sender, EventArgs e)
        {
            int divisor, custo = 0, multiplicador = 1;

            if (ckPujancaProjetil.Checked == true)
            {
                ckPujancaArmaProjetil.Checked = false;
                divisor = 10;
            }
            else
            {
                divisor = 1;
            }

            if (ckPujancaArmaProjetil.Checked == true)
            {
                ckPujancaProjetil.Checked = false;
                multiplicador = 2;
            }
            else
            {
                multiplicador = 1;
            }

            if (rbPujanca1.Checked == true) custo = 250;
            else if (rbPujanca2.Checked == true) custo = 1000;
            else if (rbPujanca3.Checked == true) custo = 5000;
            else custo = 0;

            lblPujanca.Text = ((custo * multiplicador) / divisor).ToString();
        }

        private void tbxAssistentes_TextChanged(object sender, EventArgs e)
        {
            int nh = 0, assistentes = 0;
            nh = Convert.ToInt32(tbxNHOperador.Text);
            assistentes = Convert.ToInt32(tbxAssistentes.Text);

            if (assistentes > 0)
            {
                lblAssistentes.Text = (assistentes * -1).ToString();
                nh = nh + (assistentes * -1);
                lblNHOperador.Text = nh.ToString();
            }
            else
            {
                lblAssistentes.Text = "0";
                lblNHOperador.Text = tbxNHOperador.Text;
            }

            if (nh < 15)
            {
                MessageBox.Show("O NH efetivo do operador não pode ser menor que 15, para que o encantamento funcione!");
                btnProduzir.Enabled = false;
            }
            else
            {
                btnProduzir.Enabled = true;
            }
        }

        private void rbFortificar0_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFortificar1.Checked == true) lblFortificar.Text = "50";
            else if (rbFortificar2.Checked == true) lblFortificar.Text = "200";
            else if (rbFortificar3.Checked == true) lblFortificar.Text = "800";
            else if (rbFortificar4.Checked == true) lblFortificar.Text = "3000";
            else if (rbFortificar5.Checked == true) lblFortificar.Text = "8000";
            else lblFortificar.Text = "0";
        }

        private void tbxApressar_TextChanged(object sender, EventArgs e)
        {
            int bonus = Convert.ToInt32(tbxApressar.Text);
            if (bonus > 0) lblApressar.Text = (bonus * 250).ToString();
            else lblApressar.Text = "0";
        }

        private void tbxRedutor_TextChanged(object sender, EventArgs e)
        {
            int bonus = Math.Abs(Convert.ToInt32(tbxNublar.Text));
            if (bonus > 0) lblNublar.Text = (bonus * 100).ToString();
            else lblNublar.Text = "0";
        }

        private void ckBolaFogo_CheckedChanged(object sender, EventArgs e)
        {
            if (ckBolaFogo.Checked == true) lblBolaFogo.Text = "800+$400";
            else lblBolaFogo.Text = "0";
        }

        private void ckBolaFogoExplosiva_CheckedChanged(object sender, EventArgs e)
        {
            if (ckBolaFogoExplosiva.Checked == true) lblBolaFogoExplosiva.Text = "1200+$500";
            else lblBolaFogoExplosiva.Text = "0";
        }

        private void ckDesviarProjetil_CheckedChanged(object sender, EventArgs e)
        {
            if (ckDesviarProjetil.Checked == true) lblDesviarProjetil.Text = "200";
            else lblDesviarProjetil.Text = "0";
        }

        private void ckDesviarEnergia_CheckedChanged(object sender, EventArgs e)
        {
            if (ckDesviarEnergia.Checked == true) lblDesviarEnergia.Text = "200";
            else lblDesviarEnergia.Text = "0";
        }

        private void ckArmaCongelante_CheckedChanged(object sender, EventArgs e)
        {
            if (ckArmaCongelante.Checked == true) lblArmaCongelante.Text = "750+$2000";
            else lblArmaCongelante.Text = "0";
        }

        private void ckRelampago_CheckedChanged(object sender, EventArgs e)
        {
            if (ckRelampago.Checked == true) lblRelampago.Text = "800+$1200";
            else lblRelampago.Text = "0";
        }

        private void rbPressas_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPressas.Checked == true) lblTempoPorTipo.Text = "1 hora/100 pontos de energia (arr. cima)";
            else lblTempoPorTipo.Text = "1 dia/ponto de energia (apenas 1 encantamento por vez)";
        }

        private void ckCajado_CheckedChanged(object sender, EventArgs e)
        {
            if (ckCajado.Checked == true) lblCajado.Text = "30";
            else lblCajado.Text = "0";
        }

        private void cbxClasse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxClasse.SelectedIndex == 0) // Arma
            {
                gbxEnergizar.Enabled = true;
                gbxPrecisao.Enabled = true;
                gbxDesviar.Enabled = true;
                gbxPujanca.Enabled = true;
                gbxFortificar.Enabled = false;
                gbxApressar.Enabled = false;
                gbxNublar.Enabled = false;

                foreach (Control c in pnOutras.Controls)
                {
                    if ((c.Name.Contains("ArmaCongelante")) || (c.Name.Contains("DesviarEnergia")) ||
                        (c.Name.Contains("DesviarProjetil")))
                    {
                        c.Enabled = true;
                    }
                    else
                    {
                        c.Enabled = false;
                    }
                }
            }
            else if (cbxClasse.SelectedIndex == 1) // Cajado
            {
                gbxEnergizar.Enabled = false;
                gbxPrecisao.Enabled = false;
                gbxDesviar.Enabled = false;
                gbxPujanca.Enabled = false;
                gbxFortificar.Enabled = false;
                gbxApressar.Enabled = false;
                gbxNublar.Enabled = true;

                foreach (Control c in pnOutras.Controls)
                {
                    if ((c.Name.Contains("BolaFogo")) || (c.Name.Contains("BolaFogoExplosiva")) ||
                        (c.Name.Contains("Cajado")))
                    {
                        c.Enabled = true;
                    }
                    else
                    {
                        c.Enabled = false;
                    }
                }

                ckCajado.Checked = true;
            }
            else if (cbxClasse.SelectedIndex == 2) // Escudo
            {
                gbxEnergizar.Enabled = true;
                gbxDesviar.Enabled = true;
                gbxPujanca.Enabled = false;
                gbxPrecisao.Enabled = false;
                gbxFortificar.Enabled = false;
                gbxApressar.Enabled = false;
                gbxNublar.Enabled = false;

                foreach (Control c in pnOutras.Controls)
                {
                    if ((c.Name.Contains("DesviarEnergia")) || (c.Name.Contains("DesviarProjetil")))
                    {
                        c.Enabled = true;
                    }
                    else
                    {
                        c.Enabled = false;
                    }
                }
            }
            else if (cbxClasse.SelectedIndex == 3) // Joia (não é gema de energia!)
            {
                gbxEnergizar.Enabled = false;
                gbxDesviar.Enabled = false;
                gbxPujanca.Enabled = false;
                gbxPrecisao.Enabled = false;
                gbxFortificar.Enabled = false;
                gbxApressar.Enabled = true;
                gbxNublar.Enabled = true;

                foreach (Control c in pnOutras.Controls)
                {
                    if ((c.Name.Contains("DesviarEnergia")) ||
                        (c.Name.Contains("DesviarProjetil")))
                    {
                        c.Enabled = true;
                    }
                    else
                    {
                        c.Enabled = false;
                    }
                }
            }
            else if (cbxClasse.SelectedIndex == 4) // Vestimenta
            {
                gbxEnergizar.Enabled = true;
                gbxDesviar.Enabled = true;
                gbxPujanca.Enabled = false;
                gbxPrecisao.Enabled = false;
                gbxFortificar.Enabled = true;
                gbxApressar.Enabled = true;
                gbxNublar.Enabled = false;

                foreach (Control c in pnOutras.Controls)
                {
                    c.Enabled = false;
                }
            }
            else
            {
                gbxEnergizar.Enabled = false;
                gbxDesviar.Enabled = false;
                gbxPujanca.Enabled = false;
                gbxPrecisao.Enabled = false;
                gbxFortificar.Enabled = false;
                gbxApressar.Enabled = false;
                gbxNublar.Enabled = false;

                foreach (Control c in pnOutras.Controls)
                {
                    c.Enabled = false;
                }
            }
        }

        private void btnProduzir_Click(object sender, EventArgs e)
        {
            int tempo = 0, custo = 0, nh = 0;
            decimal preco = 0;

            custo = Convert.ToInt32(lblPrecisao.Text) + Convert.ToInt32(lblDesviar.Text) + Convert.ToInt32(lblFortificar.Text) +
                Convert.ToInt32(lblEnergizar.Text) + Convert.ToInt32(lblApressar.Text) + Convert.ToInt32(lblNublar.Text) +
                Convert.ToInt32(lblPujanca.Text);

            foreach (Control c in pnOutras.Controls)
            {
                try
                {
                    if ((c is Label) && (c.Font.Bold == true))
                    {
                        if (c.Text.Contains("+$"))
                        {
                            int cost, money;
                            cost = Convert.ToInt32(c.Text.Split('+')[0]);
                            money = Convert.ToInt32(c.Text.Split('$')[1]);
                            custo = custo + cost;
                            preco = preco + money;
                        }
                        else
                        {
                            custo = custo + Convert.ToInt32(c.Text);
                        }
                    }
                }
                catch { }
            }

            int operadores = 0; 
            operadores = Convert.ToInt32(tbxAssistentes.Text) + 1;

            tempo = custo / operadores;

            String custoS = String.Format("{0:N0}", custo);
            if (rbPressas.Checked == true)
            {
                tempo = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(tempo / 100)));
                lblCusto.Text = "Custo: " + custoS + " pontos de energia, dispendendo todo o PF/PV do(s) operador(es)\ne pervertendo o Encantamento, em caso de fracasso.";
            }
            else
            {
                lblCusto.Text = "Custo: " + custoS + " pontos de energia, sem dispender PF/PV do(s) operador(es)\nem caso de sucesso.";
            }

            if (tempo < 8)
            {
                lblTempo.Text = "Tempo de Operação: " + tempo + " horas";
            }
            else
            {
                String tempoS = String.Format("{0:N0}", tempo);
                String tempodS = String.Format("{0:N0}", (Math.Ceiling(tempo/8d)).ToString());
                lblTempo.Text = "Tempo de Operação: " + tempoS + " horas (" + tempodS + " \"dias de mago\")";
            }

            nh = Convert.ToInt32(lblNHOperador.Text);
            lblPoder.Text = "NH da(s) Magia(s) no Item: " + nh;

            preco = preco + Convert.ToDecimal(tbxPreco.Text) + (custo * 25);
            String precoS = String.Format("{0:C}", preco);
            lblPreco.Text = ("Preco Sugerido: " + precoS).Remove(16,1);
        }

        private void gbxPrecisao_EnabledChanged(object sender, EventArgs e)
        {
            rbPrecisao0.Checked = true;
            ckPrecisaoProjetil.Checked = false;
        }

        private void gbxDesviar_EnabledChanged(object sender, EventArgs e)
        {
            rbDesviar0.Checked = true;
        }

        private void gbxFortificar_EnabledChanged(object sender, EventArgs e)
        {
            rbFortificar0.Checked = true;
        }

        private void gbxEnergizar_EnabledChanged(object sender, EventArgs e)
        {
            tbxEnergizar.Text = "0";
        }

        private void gbxApressar_EnabledChanged(object sender, EventArgs e)
        {
            tbxApressar.Text = "0";
        }

        private void gbxNublar_EnabledChanged(object sender, EventArgs e)
        {
            tbxNublar.Text = "0";
        }

        private void gbxPujanca_EnabledChanged(object sender, EventArgs e)
        {
            rbPujanca0.Checked = true;
            ckPujancaArmaProjetil.Checked = false;
            ckPujancaProjetil.Checked = false;
        }

        private void lblBolaFogo_EnabledChanged(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            lbl.Text = "0";
        }

        private void ckBolaFogo_EnabledChanged(object sender, EventArgs e)
        {
            CheckBox ck = (CheckBox)sender;
            ck.Checked = false;
        }
    }
}

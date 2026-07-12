using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ExtensionMethods;

namespace GURPSRules
{
    public partial class FormVoo : Form
    {
        double custoOutros, mult, custoVoo;
        public FormVoo()
        {
            InitializeComponent();
        }

        public override string ToString()
        {
            return this.ToString().Replace("[", "").Replace("]", "");
        }
        private void nudDeslocamento_ValueChanged(object sender, EventArgs e)
        {
            ckSomenteVooEspacial.Checked = false; // Tem que desmarcar, pois ele exige que o DB Atmosferico seja 0... Melhor simplesmente jogar fora a configiração do usuario

            custoOutros = 0;
            custoVoo = 40;
            mult = 100;

            lblCustoModDeslocamento.Text = (nudModDeslocamento.Value * 2).ToString().InsertBrackets(); 

            double deslocamentoAtmosferico = Convert.ToDouble(Math.Floor(((nudVB.Value + nudModVB.Value) * 2) + nudModDeslocamento.Value)); // Deslocamento após as modificações; faltam as ampliações

            double deslocamentoEspacial = deslocamentoAtmosferico;

            deslocamentoAtmosferico = deslocamentoAtmosferico * (Math.Pow(2, Convert.ToDouble(nudDeslAmpliadoAr.Value)));

            if (deslocamentoAtmosferico >= 1000)
                lblDeslVooAtmosferico.Text = deslocamentoAtmosferico/1000 + " km/s";
            else
                lblDeslVooAtmosferico.Text = deslocamentoAtmosferico + " m/s";

            deslocamentoEspacial = deslocamentoEspacial * (Math.Pow(2, Convert.ToDouble(nudDeslAmpliadoEspaco.Value)));

            Boolean espaco = false;
            if (nudDeslAmpliadoEspaco.Value > 0 || ckEspacialNewtoniano.Checked == true || ckEspacial.Checked == true || ckSomenteVooEspacial.Checked == true)
            {
                foreach (Control c in groupBox2.Controls)
                {
                    if (c is CheckBox)
                    {
                        if (c.Name.Contains("Espacial") && (c as CheckBox).Checked == true)
                        {
                            espaco = true;
                            break;
                        }
                    }
                }

                if (espaco == false)
                {
                    lblDeslVooEspacial.Text = "0";

                    this.ckEspacial.CheckedChanged -= new System.EventHandler(this.ckEspacial_CheckedChanged);
                    ckEspacial.Checked = true;
                    this.ckEspacial.CheckedChanged += new System.EventHandler(this.ckEspacial_CheckedChanged);
                }

                if (deslocamentoEspacial >= 1000)
                    lblDeslVooEspacial.Text = deslocamentoEspacial / 1000 + " km/s";
                else
                    lblDeslVooEspacial.Text = deslocamentoEspacial + " m/s";

            }
            else
            {
                lblDeslVooEspacial.Text = "0";
            }

            foreach (Control c in groupBox2.Controls)
            {
                if (c is CheckBox)
                {
                    if ((c as CheckBox).Checked == true)
                    {
                        mult = mult + Convert.ToDouble(c.Text.Split('[', ']')[1].Replace("%",""));
                    }
                }
            }

            foreach (Control d in groupBox1.Controls)
            {
                if (d is RadioButton)
                {
                    if ((d as RadioButton).Checked == true)
                    {
                        mult = mult + Convert.ToDouble(d.Text.Split('[', ']')[1].Replace("%", ""));
                    }
                }
            }

            if (rbSemLimiteVoo.Checked == false)
            {
                desmarcaCheckBoxesEspaciais(); // Porque não faz sentido pra teto de voo
            }

            custoOutros = Convert.ToDouble(lblCustoDeslAmpliadoAr.Text.RemoveBrackets()) + Convert.ToDouble(lblCustoDeslAmpliadoEspaco.Text.RemoveBrackets()) + Convert.ToDouble(lblCustoModDeslocamento.Text.RemoveBrackets()) + Convert.ToDouble(lblCustoModVB.Text.RemoveBrackets());

            custoVoo = Math.Ceiling(custoVoo * (mult / 100));

            lblCusto.Text = (custoVoo + custoOutros).ToString();
        }

        private void ckEspacial_CheckedChanged(object sender, EventArgs e)
        {
            if (ckEspacial.Checked == true) // Desmarca tudo que nao for espacial
            {
                foreach (Control c in groupBox2.Controls)
                {
                    if (c is CheckBox)
                    {
                        if (!c.Name.Contains("Espacial"))
                        {
                            (c as CheckBox).Checked = false;
                        }
                    }
                }

                rbSemLimiteVoo.Checked = true;
            }
            else
            {
                // Se nenhum modificador espacial estiver checado, tira o deslocamento espacial ampliado
                Boolean espaco = false;
                foreach (Control c in groupBox2.Controls)
                {
                    if (c is CheckBox)
                    {
                        if (c.Name.Contains("Espacial") && (c as CheckBox).Checked == true)
                        {
                            espaco = true;
                            break;
                        }
                    }
                }

                if (espaco == false) nudDeslAmpliadoEspaco.Value = 0;
            }

            nudDeslocamento_ValueChanged(null, null);
        }

        private void ckIncapazPairar_CheckedChanged(object sender, EventArgs e)
        {
            lblDeslVooMin.Text = "0";

            if (ckIncapazPairar.Checked == true)
            {
                lblDeslVooMin.Text = Math.Ceiling(((nudVB.Value * 2) + nudModDeslocamento.Value) / 4).ToString();

                foreach (Control c in this.Controls)
                {
                    if (c is CheckBox)
                    {
                        if (c.Name.Contains("Espacial") || c.Name.Contains("Planar"))
                        {
                            (c as CheckBox).Checked = false;
                        }
                    }
                }

                MessageBox.Show("O personagem sempre se desloca a uma velocidade igual a pelo menos 1/4 de sua velocidade aérea máxima quando está voando. É incompatível com Planar Controlado e Planar.");
            }
            nudDeslocamento_ValueChanged(null, null);
        }

        private void ckSomenteVooEspacial_CheckedChanged(object sender, EventArgs e)
        {
            if (ckSomenteVooEspacial.Checked == true)
            {
                // Desmarca tudo que nao for espacial
                foreach (Control c in this.Controls)
                {
                    if (c is CheckBox)
                    {
                        if (!c.Name.Contains("Espacial"))
                        {
                            (c as CheckBox).Checked = false;
                        }
                    }
                }
                rbSemLimiteVoo.Checked = true;

                // Marca ao menos voo espacial, se ambos estiverem desmarcados... É bem chato
                if (ckEspacial.Checked == false && ckEspacialNewtoniano.Checked == false)
                {
                    this.ckEspacial.CheckedChanged -= new System.EventHandler(this.ckEspacial_CheckedChanged);
                    ckEspacial.Checked = true;
                    this.ckEspacial.CheckedChanged += new System.EventHandler(this.ckEspacial_CheckedChanged);
                }

                lblDeslVooEspacial.Text = lblDeslVooAtmosferico.Text;
                lblDeslVooAtmosferico.Text = "0";

                MessageBox.Show("O personagem só consegue voar no espaço; o deslocamento dele no ar é igual a 0. Ele precisa ser alçado até o espaço para partir de um planeta com atmosfera e é incapaz de reentrar na atmosfera.");
            }
            else
            {
                nudDeslocamento_ValueChanged(null, null);
            }
        }

        private void ckPlanar_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckPlanar.Checked == true)
            {
                ckPlanarControlado.Checked = false;
                ckSomenteVooEspacial.Checked = false;
                lblDeslVooAtmosferico.Text = (Convert.ToDouble(lblDeslVooAtmosferico.Text.Split(' ')[0]) * 2) + " m/s, mas pode ir mais rápido se for impulsionado";
                MessageBox.Show("Depois de uma corrida e um salto, o personagem é capaz de se lançar ao ar e adquirir um Deslocamento igual ao seu Deslocamento Básico. A cada turno, o personagem é capaz de alterar sua velocidade em até 10 metros/segundo X a gravidade local em Gs (a gravidade da Terra é igual a 1G). Para acelerar, ele precisa descer 1 metro para cada metro/segundo adicionado à velocidade; sua velocidade máxima é igual ao Deslocamento Básico X 4 (mas o personagem pode ir mais rápido, se for impulsionado). Maiores informações no MB pag. 100.");
            }
        }

        private void ckPlanarControlado_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckPlanarControlado.Checked == true)
            {
                ckPlanar.Checked = false;
                ckSomenteVooEspacial.Checked = false;
                lblDeslVooAtmosferico.Text = (Convert.ToDouble(lblDeslVooAtmosferico.Text.Split(' ')[0]) * 2) + " m/s, mas pode ir mais rápido se for impulsionado";
                MessageBox.Show("Funciona da mesma maneira que Planar, mas o personagem pode ganhar altitude pegando correntes de ar ascendentes ou “ondas de calor”. Uma taxa de subida típica é de um metro por segundo. O personagem é capaz de localizar ondas de calor, se houver alguma, com um sucesso num teste de IQ ou Meteorologia (uma tentativa por minuto).");
            }
        }

        private void ckMaisLeve_CheckStateChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckMaisLeve.Checked == true)
            {
                lblDeslVooAtmosferico.Text = lblDeslVooAtmosferico.Text + " ±1 m/s para cada 8 km/h de velocidade do vento";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckAlado.Checked == true)
            {
                ckAsasPequenas.Checked = false;
                MessageBox.Show("O personagem usa asas grandes ou flaps de pele para voar. A envergadura desses elementos é no mínimo o dobro da altura do personagem. Para poder decolar, aterrissar ou fazer uma manobra, ele precisa de uma área aberta com um raio igual à sua envergadura em todas as direções. Vide MB pag.99.");
            }
        }

        private void ckAsasPequenas_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckAsasPequenas.Checked == true)
            {
                ckAlado.Checked = false;
                MessageBox.Show("Como em Alado, mas a envergadura do personagem não pode ser mais que a metade de sua altura. O personagem usa as asas para manobrar e estabilizar o voo, não para voar ais alto.Vide MB pag.99.");
            }
        }

        private void ckNewtoniano_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckEspacialNewtoniano.Checked == true)
            {
                ckPlanetario.Checked = false;
                MessageBox.Show("Como Voo Espacial, mas o Deslocamento do personagem no espaço — ou sua velocidade máxima espacial, se ele tiver Deslocamento Ampliado (Espaço) — é, na verdade, seu “delta-v”: a variação na velocidade total que ele é capaz de realizar antes de ficar sem massa de reação, como um míssil ou uma nave espacial comum. Vide MB pag.99.");
            }
        }

        private void ckPlanetario_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckPlanetario.Checked == true)
            {
                desmarcaCheckBoxesEspaciais();
                MessageBox.Show("O Voo do personagem funciona “fazendo força” contra o campo gravitacional ou magnético de um planeta. Ele é inútil na ausência de um planeta, e é incompatível com todos os tipos de Voo Espacial.");
            }
        }

        private void nudAumentoVB_ValueChanged(object sender, EventArgs e)
        {
            lblCustoModVB.Text = ((Convert.ToDouble(nudModVB.Value) / 0.25)*5).ToString().InsertBrackets();

            nudModVB.Minimum = (nudVB.Value-1) * -1;

            nudDeslocamento_ValueChanged(null, null);
        }

        private void nudDeslAmpliadoAr_ValueChanged(object sender, EventArgs e)
        {
            lblCustoDeslAmpliadoAr.Text = (Convert.ToDouble(nudDeslAmpliadoAr.Value) * 20).ToString().InsertBrackets();

            nudDeslocamento_ValueChanged(null, null);
        }

        private void nudDeslAmpliadoEspaco_ValueChanged(object sender, EventArgs e)
        {
            lblCustoDeslAmpliadoEspaco.Text = (Convert.ToDouble(nudDeslAmpliadoEspaco.Value) * 20).ToString().InsertBrackets();

            nudDeslocamento_ValueChanged(null, null);
        }

        private void nudVB_ValueChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);
        }

        private void ckExigeSuperficie_CheckedChanged(object sender, EventArgs e)
        {
            nudDeslocamento_ValueChanged(null, null);

            if (ckExigeSuperficie.Checked == true)
            {
                desmarcaCheckBoxesEspaciais();

                MessageBox.Show("O personagem voa “fazendo força” contra superfícies. Ele pode permanecer no ar por no máximo cinco segundos. Depois disso, ele deverá fazer força novamente aproximando-se o suficiente de uma superfície rígida (parede, tronco de bambu, etc.) -- ou mesmo água, em uma campanha cinematográfica, para que parte de seu corpo a toque. Isto não exige uma manobra. Caso contrário, ele começará a cair!");
            }
        }

        private void desmarcaCheckBoxesEspaciais()
        {
            foreach (Control c in this.Controls)
            {
                if (c is CheckBox)
                {
                    if (c.Name.Contains("Espacial"))
                    {
                        (c as CheckBox).Checked = false;
                    }
                }
            }
        }
    }
}

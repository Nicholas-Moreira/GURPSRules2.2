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
    public partial class FormParacronica : Form
    {
        double peso, custo, carga, potencia, pesoProjetor, bateria, sistPotencia;

        private void cbxFontes_SelectedIndexChanged(object sender, EventArgs e)
        {
            double t1000kW = 0;
            double producaoKwh = 0;
            double tRecarga = 0;

            if (cbxFontes.SelectedIndex == 0)
            {
                t1000kW = 61.7;
            }
            else if (cbxFontes.SelectedIndex == 1)
            {
                t1000kW = 10.2;
            }
            else if (cbxFontes.SelectedIndex == 2)
            {
                t1000kW = 0.9; // Assumido, já que não consegui reproduzir o calculo
            }
            else if (cbxFontes.SelectedIndex == 3)
            {
                t1000kW = 1.7;
            }
            else if (cbxFontes.SelectedIndex == 4)
            {
                t1000kW = 4.1;
            }
            else if (cbxFontes.SelectedIndex == 5)
            {
                t1000kW = 68.6;
            }
            else if (cbxFontes.SelectedIndex == 6)
            {
                t1000kW = 0.236;
            }
            else if (cbxFontes.SelectedIndex == 7)
            {
                t1000kW = 0.103;
            }
            else if (cbxFontes.SelectedIndex == 8)
            {
 
            }
            else if (cbxFontes.SelectedIndex == 9)
            {

            }
            else if (cbxFontes.SelectedIndex == 10)
            {

            }
            else if (cbxFontes.SelectedIndex == 11)
            {

            }
            else if (cbxFontes.SelectedIndex == 1)
            {

            }
            producaoKwh = 1000 / t1000kW;
            tRecarga = bateria/producaoKwh;

            lblTempo.Text = "Produzindo " + Math.Round(producaoKwh, 2) + " kW/h, abastece a bateria em " + tRecarga + " horas";
        }

        public FormParacronica()
        {
            InitializeComponent();
            cbxTipo.SelectedIndex = 0;
            cbxTipo_SelectedIndexChanged(null, null);
        }

        private void cbxTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            carga = Convert.ToDouble(nudTransportador.Value);
            int cl = 0;

            if (cbxTipo.SelectedIndex == 0)
            {
                peso = Convert.ToDouble(nudTransportador.Value) * 5;
                custo = 10000000 + Convert.ToDouble(nudTransportador.Value) * 10000000;
                cl = 2;
            }
            else if (cbxTipo.SelectedIndex == 1)
            {
                peso = Convert.ToDouble(nudTransportador.Value) * 5;
                custo = 20000000 + Convert.ToDouble(nudTransportador.Value) * 150000000;
                cl = 1;
            }
            else if (cbxTipo.SelectedIndex == 2)
            {
                peso = Convert.ToDouble(nudTransportador.Value) * 15;
                custo = 30000000 + Convert.ToDouble(nudTransportador.Value) * 300000000;
                cl = 0;
            }
            else
            {

            }

            peso = peso + Convert.ToDouble(nudCarga.Value);

            if (ckFurtividade.Checked == true) custo = custo + 500000;

            if (nudProjetor.Value > 0)
            {
                pesoProjetor = Convert.ToDouble(nudProjetor.Value) * 1000;
                custo = custo + Convert.ToDouble(nudProjetor.Value) * 50000000;

                peso = peso + pesoProjetor;
            }

            potencia = 200 * (peso / 1000);

            bateria = Convert.ToDouble(nudTransportador.Value) * 200;

            string distancia = "";
            if (cbxTipo.Text.ToLower().Contains("sub")) distancia = "Mesmo nível quântico";
            else if (cbxTipo.Text.ToLower().Contains("biq")) distancia = "Até dois níveis quânticos";
            else distancia = "Mesmo nível, ou nível quântico adjacente";

            lblDados.Text = "Distância possível: " + distancia + "\n\nCarga Máxima: " + carga + " ton\n\nCusto: US$ " + (custo/1000000) + " milhões\n\nPotência necessária: " + potencia + " kJ\n\nPeso do sist. de potência (para o gerador de campo): " + sistPotencia + " kg\n\nEnergia necessária (bateria): "+ bateria + "kW\n\nPeso total: " + peso + " kg\n\nCL " + cl;

            sistPotencia = potencia * 2.5;
            peso = peso + sistPotencia;

            if ((carga*1000) < peso)
            {
                lblDados.ForeColor = Color.Red;
            }
            else
            {
                lblDados.ForeColor = Color.Black;
            }
        }
    }
}

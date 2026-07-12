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
    public partial class formEscavacao : Form
    {
        public formEscavacao()
        {
            InitializeComponent();
            tbxST_TextChanged(null, null);
        }

        private void tbxST_TextChanged(object sender, EventArgs e)
        {
            decimal ST = nudST.Value;
            decimal BC = ((ST * ST) / 10);
            lblBC.Text = "Base de Carga: " + BC.ToString() + " Kg";

            decimal alt = nudAltura.Value;
            decimal larg = nudLargura.Value;
            decimal prof = nudProfundidade.Value;
            decimal volume = alt * larg * prof;
            lblVolume.Text = "Volume: " + volume + " m³";

            decimal terraFofa = 0, soloComum = 0, soloComumPicareta = 0, terraDura = 0, terraDuraDuasFerramentas = 0, rochaDura = 0, multFerramenta = 1;

            if (rbtnMetal.Checked == true) multFerramenta = 1;
            else if (rbtnMadeira.Checked == true) multFerramenta = 0.5M;
            else if (rbtnImprovisado.Checked == true) multFerramenta = 0.25M;
            else multFerramenta = 1;

            terraFofa = Math.Round(volume / (BC * 0.11M * multFerramenta));
            soloComum = Math.Round(volume / (BC * 0.05M * multFerramenta));
            soloComumPicareta = Math.Round(volume / (BC * 0.22M * multFerramenta));
            terraDura = Math.Round(volume / (BC * 0.11M * multFerramenta));
            terraDuraDuasFerramentas = Math.Round(volume / (BC * 0.03M * multFerramenta));
            rochaDura = Math.Round(volume / (BC * 0.05M * multFerramenta));

            lblTerraFofa.Text = "Um homem escava " + (0.11M * BC) + " m³/h. Assim, o buraco gastará " + terraFofa + " horas e " + terraFofa + " PF.";
            lblSoloComumPa.Text = "Um homem consegue escavar " + (0.05M * BC) + " m³/h usando uma pá. Nisso, o buraco leverá " + soloComum + " horas e gastará " + (soloComum * 2) + " PF.";
            lblSoloComumPicareta.Text = "Porém, com uma picareta, ele pode quebrar " + (0.22M * BC) + " m³/h. Assim, o buraco levará " + soloComumPicareta + " horas e gastará " + (soloComumPicareta * 2) + " PF.";
            lblTerraDura.Text = "Precisa ser quebrada a " + (0.11M * BC) + "m³/h, e removida com uma pá à mesma velocidade. Nisso, o buraco levará " + terraDura + " horas e gastará " + (terraDura * 3) + " PF.";
            lblTerraDuraUmHomem.Text = "Porém, um único homem com as duas ferramentas remove apenas " + (0.03M * BC) + "m³/h, pois ele gasta tempo na troca das ferramentas. Assim, o buraco levará " + terraDuraDuasFerramentas + " horas e gastará " + (terraDuraDuasFerramentas * 3) + " PF.";
            lblRochaDura.Text = "Precisa ser quebrada com uma picareta a " + (0.05M * BC) + "m³/h, e removida à mesma velocidade. Esse buraco levará " + rochaDura + " horas e gastará " + (rochaDura * 4) + " PF.";
        }

        private void rbtnMetal_CheckedChanged(object sender, EventArgs e)
        {
            tbxST_TextChanged(null, null);
        }
    }
}

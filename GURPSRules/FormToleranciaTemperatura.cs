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
    public partial class formToleranciaTemperatura : Form
    {
        public formToleranciaTemperatura()
        {
            InitializeComponent();
            nudHT_ValueChanged(null, null);
        }

        private void nudHT_ValueChanged(object sender, EventArgs e)
        {
            Double minNormal = 2;
            Double maxNormal = 32;
            Double variacao = (double)Math.Round(nudHT.Value / 2, 0);

            lblCustoHT.Text = "[" + ((nudHT.Value - 10) * 10) + "]";
            lblCustoRTFrio.Text = "[" + nudRTFrio.Value + "]";
            lblCustoRTCalor.Text = "[" + nudRTCalor.Value + "]";
            lblCusto.Text = "Custo: " + (((nudHT.Value - 10) * 10) + nudRTFrio.Value + nudRTCalor.Value);

            maxNormal = maxNormal + (variacao * (double)nudRTCalor.Value);
            minNormal = minNormal - (variacao * (double)nudRTFrio.Value);

            lblVariacao.Text = minNormal + "°C a "+ maxNormal +"°C";
        }
    }
}
